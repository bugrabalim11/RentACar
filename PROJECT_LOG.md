Sıradaki Adım:
1) Yeni feature dalında (feat/forgot-password-otp) Login ekranına MailKit + 6 haneli hash'li OTP ile "Şifremi Unuttum" akışı ve şifre değişikliğinde (ChangePasswordAsync / ResetPasswordAsync) tüm aktif Refresh Token'ların toplu iptali (RevokeAllUserTokensAsync + [TransactionScopeAspect]).
2) Genel mimari röntgen çekilmesi (CustomerRepository Include/Projection optimizasyonu ve backlog'daki kod kalitesi/UI cilaları).
3) API/PostgreSQL'in Docker ile canlıya alınması, imzalı Release APK üretimi ve temel Unit Testler (xUnit + Moq).

Not / Backlog:
- Login ekranına "Şifremi Unuttum" akışının (MailKit + 6 haneli hash'li OTP) eklenmesi ve ChangePasswordAsync + ResetPasswordAsync içinde tüm aktif Refresh Token'ların toplu iptali ([TransactionScopeAspect] ile).
- İleriki API iyileştirmesi: Süresi dolmuş / iptal edilmiş eski RefreshToken kayıtları için periyodik temizlik BackgroundService'i.
- Ufak arayüz cilaları (ProfileView kart boşlukları ve ekran tutarlılığı kontrolleri).
- Genel mimari inceleme (röntgen):
  - CustomerRepository Include(Rentals) -> Projection optimizasyonu ve kalan NuGet paket kontrolleri.
  - TokenService içindeki GetValidTokenAsync / GetValidRefreshTokenAsync tekrarının ortak yardımcı metoda (DRY) çekilmesi.
  - ChangePasswordViewModel, LoginViewModel ve RegisterViewModel property'lerinde OnPropertyChanged() kontrolü ve gereksiz `this.` ön eklerinin temizliği.
  - PersonalInfoView.xaml TotalRentals etiketinde IsVisible="{Binding HasCustomerProfile}" kontrolü.
  - ContactMessageManager içindeki .ToLower() -> .ToLowerInvariant() kontrolü.
  - CarDetailViewModel.GoToRentalAsync içinde IsBusy kilidinin metodun en üstüne taşınması ve RentalView geçişinde query string yerine IDictionary<string, object> değerlendirilmesi.
  - DashboardViewModel.GoToCarDetailAsync parametresinin nullable (CarResultDto?) işaretlenmesi ve büyük listeler için toplu ekleme/sayfalama notu.
  - MyRentalViewModel.MyRentals koleksiyonunun `{ get; }` salt okunur referans yapılması.
- İleriki projeler notu: Anonim mesaj uçlarında gereksiz sıralı ID dönmemek için IDataResult<int> yerine IResult tercih edilmesi.
- MVP tamamlandıktan sonra API/PostgreSQL'in Docker ile canlıya alınması, imzalı Release APK üretimi ve temel Unit Testler (xUnit + Moq).

---> feat/maui-refresh-token (tamamlandı) <---

 31.12.2026 (MAUI Logout Entegrasyonu, Anonim Uç Muafiyeti, ClockSkew & Canlı Emülatör Doğrulaması):
 Faz 2 tamamlandı. IAuthService ve AuthService içine RefreshTokenRequestDto alıp ApiResponse dönen
 LogoutAsync (POST api/auths/logout) metodu eklendi. ProfileViewModel.LogoutAsync IAuthService ile
 entegre edildi; internet kesintisi veya API hatasında dahi yerel SecureStorage kasasının ve oturum
 durumunun (IsLoggedIn = false) kesin temizlenmesi için temizlik adımları finally bloğuna alındı.
 AuthHeaderHandler içine IsAnonymousAuthEndpoint yardımcı metodu (/api/auths/login, /register, /logout)
 eklenerek anonim auth uçları token ekleme/yenileme akışından muaf tutuldu ve süresi dolmuş JWT ile
 çıkış yaparken arkada "Zombi Refresh Token" üretilme riski kapatıldı. API tarafında SecurityExtensions.cs
 içine kalıcı olarak ClockSkew = TimeSpan.Zero eklendi. Geçici 1 dakikalık JWT süresiyle Android emülatörü
 ve PostgreSQL (pgAdmin) üzerinden 4 senaryolu canlı test yapıldı; sessiz Token Rotation (RT1->RT2->RT3->RT4)
 ve Logout sonrası tüm kayıtların iptali doğrulandı. Test sırasında TokenService.IsAuthenticatedAsync içinde
 eksik await sebebiyle Task nesnesinin her zaman != null dönmesi (oturumun açık kalması) bug'ı breakpoint
 ile tespit edilip early-return yapısıyla düzeltildi. Test sonrası AccessTokenExpiration normal süresine
 geri alınıp dal main'e merge edildi.

 28.12.2026 (MAUI Refresh Token Çekirdek Altyapısı — TokenService, TokenRefreshService & AuthHeaderHandler):
 feat/maui-refresh-token dalında çift token saklama ve sessiz yenileme altyapısı kuruldu.
 RentACar.MAUI/Models altında TokenResponseDto (RefreshToken, RefreshTokenExpiration) güncellendi
 ve RefreshTokenRequestDto eklendi. ITokenService / TokenService 4 anahtarlı SecureStorage yapısına
 geçirildi (GetValidRefreshTokenAsync eklendi, GetValidTokenAsync içinden ClearToken kaldırıldı,
 IsAuthenticatedAsync çift token kontrolüne güncellendi); LoginViewModel ve RegisterViewModel yeni
 SaveTokenAsync imzasına uyarlandı. Circular Dependency'yi önlemek için MauiProgram.cs'te
 requiresAuth: false ile kayıtlı ITokenRefreshService / TokenRefreshService eklendi; static
 SemaphoreSlim(1, 1) kilidi ve failedAccessToken çift kontrolü (double-check) ile eşzamanlı 401
 yarış durumu (Race Condition) koruması, yalnızca 400/401 yanıtlarında ClearToken() disiplini
 kuruldu. AuthHeaderHandler proaktif (istek öncesi) ve reaktif (401 sonrası CloneRequestAsync ile
 gövde/başlık kopyalayıp tek seferlik tekrar deneme) çift katmanlı sessiz yenileme yapısına geçirildi.

---> Branch (feat/api-refresh-token tamamlandı) <---

 27.12.2026 (Token Rotation, Logout & API Uçları):
 IAuthService ve AuthManager içine [TransactionScopeAspect] korumalı RefreshTokenAsync
 (gelen ham token'ı SHA-256 ile özetleyip DB'de doğrulama, IsActive kontrolü, eski token'a
 RevokedDate basarak Token Rotation uygulama ve CreateAccessTokenAsync ile yeni çift token üretme)
 ve idempotent LogoutAsync (RevokedDate ile oturum sonlandırma) eklendi. RentACar.Dtos/AuthDtos
 altında RefreshTokenRequestDto oluşturuldu; AuthsController içine [Authorize] olmadan çalışan
 POST /api/auths/refresh-token ve POST /api/auths/logout uçları eklendi. Scalar üzerinden Login,
 Token Rotation (RT1 -> RT2), eski token reddi (BusinessException) ve Logout + iptal doğrulaması
 canlı test edilip PostgreSQL üzerinden teyit edildi.

 26.12.2026 (Refresh Token Altyapısı — Core, Güvenlik Yaması, Migration, Repository & AuthManager Giriş):
 main üzerinden feat/api-refresh-token dalı açıldı. Core katmanında RefreshToken entity'si
 (BaseEntity/IEntity, UserId, TokenHash, ExpirationDate, RevokedDate ve salt okunur IsExpired/IsRevoked/IsActive),
 TokenOptions.RefreshTokenExpiration (appsettings.json: 7 gün), AccessToken alanları,
 ITokenHelper/JwtHelper.CreateRefreshToken (64 byte RandomNumberGenerator + Base64) ve
 HashingHelper.CreateSha256Hash eklendi. Migration'ı engelleyen Microsoft.Bcl.Cryptography (10.0.2)
 NU1903 yüksek güvenlik açığı 6 projede güvenli 10.x sürümüne yükseltilerek giderildi.
 RentACarContext içine RefreshTokens DbSet, global soft-delete filtresi ve TokenHash Unique Index
 eklenip AddRefreshTokenTable migration'ı PostgreSQL'e basıldı. IRefreshTokenRepository ve
 RefreshTokenRepository oluşturuldu (Autofac assembly scanning ile otomatik kayıt). AuthManager'a
 IRefreshTokenRepository ve IConfiguration üzerinden TokenOptions enjekte edilerek CreateAccessTokenAsync
 içinde ham Refresh Token üretimi, SHA-256 hash'leyerek DB'ye kayıt ve AccessToken paketine ekleme
 tamamlandı (LoginAsync ve RegisterAsync otomatik kapsandı).

---> Branch (refactor/maui-global-navigation tamamlandı) <---

 25.12.2026 (Tüm ViewModel'lerde INavigationService Geçişi & Çoklu Geri Dönüş):
 main üzerinden refactor/maui-global-navigation dalı açıldı. Birden fazla sayfa geri dönüş
 gerektiren "../.." sihirli metinlerini (magic string) kaldırmak için INavigationService.GoBackAsync
 imzasına isteğe bağlı steps parametresi (int steps = 1) eklendi; NavigationService içinde
 steps <= 0 için Task.CompletedTask koruması ve string.Join("/", Enumerable.Repeat("..", steps))
 ile tek merkezden NavigateToAsync çağrısı kuruldu. Kalan 8 ViewModel içindeki toplam 12
 Shell.Current.GoToAsync çağrısı INavigationService üzerine taşındı (CarDetailViewModel: 3,
 ChangePasswordViewModel: 1, DashboardViewModel: 1, LoginViewModel: 2, MyRentalViewModel: 1,
 PersonalInfoViewModel: 1, RegisterViewModel: 2, RentalViewModel: 1). INavigationService üzerindeki
 gereksiz metot içi XML summary yorumları sadeleştirildi. Emülatörde tüm yönlendirmeler, çift
 tıklama kilidi ve 2 adımlı geri dönüşler canlı test edildi.

---> Branch (refactor/maui-profile-navigation tamamlandı) <---

 25.12.2026 (INavigationService Altyapısı, requiresAuth Temizliği & ProfileViewModel Refactor):
 main üzerinden refactor/maui-profile-navigation dalı açıldı. Sayfa geçişlerini merkezi ve
 test edilebilir hale getirmek (Dependency Inversion) için INavigationService (NavigateToAsync,
 GoBackAsync) ve tek turnikeli (_isNavigating), null/boş rota korumalı, try/catch/finally
 güvenceli NavigationService oluşturulup MauiProgram.cs içine AddSingleton olarak kaydedildi
 (parametreli geçişte çift çağrıyı önleyen if/else akışı ve Türkçe XML summary eklendi).
 Ayrı bir commit ile anonim IContactInfoService ve IContactMessageService kayıtlarına
 requiresAuth: false eklendi (IOfficeService ile tutarlılık). ProfileViewModel içine
 INavigationService enjekte edilerek 6 yönlendirme komutu (Login, Register, MyRentals,
 PersonalInfo, ChangePassword, Contact) NavigateToAsync üzerine taşındı.

---> Branch (feat/maui-contact-and-about tamamlandı) <---

 24.12.2026 (ContactView, ContactViewModel & ProfileView DRY Yönlendirmesi):
 ContactViewModel (IContactInfoService, IContactMessageService, IDialogService) BaseViewModel'den
 türetilerek oluşturuldu; dinamik liste için ObservableCollection<ContactInfoResultDto>, göz kırpma
 önleyici 3 durumlu görünürlük (HasContactInfos / ShowEmptyContactMessage) ve OnPropertyChanged()
 bildirimli form alanları eklendi. LoadContactInfosAsync ikincil bilgi olduğu için hata/boş durumda
 popup yerine sessizce Debug.WriteLine ve yedek etiketle yönetildi; SendMessageAsync içine IsBusy kilidi,
 MailAddress.TryCreate + Host.Contains('.') doğrulaması ve başarılı gönderimde 4 alanın sıfırlanması
 eklendi. ContactView.xaml tarafında ScrollView içinde CollectionView yerine iki katmanlı BindableLayout
 (x:DataType="models:ContactInfoResultDto"), Keyboard="Email" ve çok satırlı Editor (HeightRequest="150")
 kuruldu. ProfileView.xaml dış Grid yapısı RowDefinitions="*,Auto,Auto" olarak düzleştirilip "Bize Ulaşın"
 kartı Row="1" ortak alanına tek kaynak (DRY) olarak taşındı (misafir ve üye görünürlüğü sağlandı; Row="2"
 Çıkış Yap/Hesabımı Sil butonları IsVisible="{Binding IsLoggedIn}" ve Margin="0,15,0,0" ile ayrıldı;
 ActivityIndicator için Grid.RowSpan="3" eklendi). ProfileViewModel'e GoToContactCommand bağlandı.

 24.12.2026 (main Dal Standardı, MAUI Contact Servisleri & API İsimlendirme Refactor):
 GitHub ve yerel repoda varsayılan ana dal adı master'dan main'e taşındı (feat/maui-contact-message
 dalı kapsam genişlemesiyle feat/maui-contact-and-about olarak yeniden adlandırıldı). API tarafında
 ContactMessagesController.CreateAsync, IContactMessageService.AddAsync ve ContactMessageManager.AddAsync
 parametre adı contactMessageAddDto -> contactMessageCreateDto olarak standartlaştırılıp tamamlanan TODO
 yorumu temizlendi (SlugifyParameterTransformer kebab-case rotaları ve [AllowAnonymous] misafir erişimi
 doğrulandı; IDataResult<int> dönüş tipi korundu). MAUI tarafında ContactInfoResultDto,
 ContactMessageCreateDto ve AddApiClient ile kayıtlı IContactInfoService / ContactInfoService
 (GET api/contact-infos) ile IContactMessageService / ContactMessageService (POST api/contact-messages)
 oluşturuldu; ReadFromJsonAsync başındaki eksik await (CS0029) giderildi.

---> Branch (feat/maui-customer-onboarding tamamlandı) <---

 24.12.2026 (TotalRentals Gösterimi, Kiralama Yönlendirmesi & Dal Birleştirme):
 PersonalInfoViewModel ve PersonalInfoView üzerine sadece mevcut müşterilerde (HasCustomerProfile)
 görünen read-only TotalRentals (Toplam Kiralama) bilgisi eklendi. CarDetailViewModel içine
 ICustomerService enjekte edilerek GoToRentalAsync akışında müşteri profili kontrolü kuruldu;
 profili eksik kullanıcıya ShowConfirmationAsync ile onay sorulup PersonalInfoView'a yönlendirme
 sağlandı (catch bloğunda erken çıkış ile hata durumunda yönlendirme engellendi). Emülatörde
 canlı test edilip feat/maui-customer-onboarding dalı master'a birleştirildi.

 23.12.2026 (MAUI Customer Altyapısı & PersonalInfoView Sürücü Bilgileri Kartı):
 master üzerinden feat/maui-customer-onboarding dalı açıldı. CustomerDetailDto, CustomerCreateDto
 ve CustomerUpdateMyProfileDto modelleri ile ICustomerService / CustomerService (GetMyCustomerProfileAsync,
 AddAsync, UpdateMyProfileAsync) JWT tabanlı AddApiClient kaydıyla oluşturuldu.
 PersonalInfoViewModel içine ICustomerService enjekte edilerek sayfa açılışında çift yükleme,
 HasCustomerProfile bayrağına bağlı dinamik buton metni (CustomerButtonText) ve POST/PUT ayrımı
 yapan SaveCustomerProfileAsync akışı eklendi. PersonalInfoView.xaml üzerine ikinci Border kartı
 ("Sürücü Bilgileri" — Numeric klavye, MaxLength doğrulamaları, ortalanmış ActivityIndicator)
 yerleştirilip emülatörde canlı test edildi. API tarafında CustomerManager.GetMyCustomerProfileAsync
 metodu, müşteri kaydı olmayan kullanıcıda BusinessException fırlatmak yerine ErrorDataResult
 dönecek şekilde düzeltildi.

---> Branch: master (refactor/general-cleanup tamamlandı) <---

 23.12.2026 (API Async İsimlendirme & MAUI Login Hata Metni Temizliği):
 Mimari inceleme öncesi kalan MVP özellikleri (Customer kaydı, ContactMessage, Refresh Token)
 sıraya alındı. refactor/general-cleanup dalında iki ayrı atomic commit ile:
 (1) API tarafında IAuthService ve ilgili Manager/Controller metotlarına TAP standardına uygun
 Async son ekleri eklendi,
 (2) MAUI LoginViewModel içindeki hatalı "Kayıt Hatası" uyarı metni "Giriş Hatası" olarak
 düzeltildi. Yeşil build doğrulanıp dal master'a birleştirildi.

---> Branch: master (feat/maui-account-security tamamlandı) <---

 22.12.2026 (MAUI Hesabımı Sil Akışı & Dal Birleştirme):
 ProfileViewModel içine IUserService bağımlılığı ve DeleteMyAccountCommand eklendi.
 ShowConfirmationAsync ile kullanıcı onayı alındıktan sonra DeleteMyAccountAsync çağrısı,
 başarısız durumda (ör. aktif kiralama engeli) token'ı korumaya devam eden erken çıkış,
 başarılı durumda ise ClearToken -> IsLoggedIn = false (misafir mod) akışı kuruldu.
 ProfileView.xaml içinde Çıkış Yap ve Hesabımı Sil butonları Grid.Row="1" altında
 VerticalStackLayout (Spacing="10") ile ayrıştırılıp çerçeveli (BorderWidth="1") görsel
 hiyerarşi sağlandı. Vazgeçme, aktif kiralamalı engelleme ve aktif kiralamasız silme
 senaryoları canlı test edilip dal master'a birleştirildi.

 21.12.2026 (MAUI Şifre Değiştirme Ekranı & Profil Bağlantısı):
 Mevcut BaseViewModel + ICommand/Command standardı korunarak ChangePasswordViewModel yazıldı;
 boş alan, eski/yeni şifre eşitliği ve şifre tekrarı doğrulamaları, IAuthService.ChangePasswordAsync
 çağrısı, merkezi hata yönetimi (ToUserFriendlyMessage) ve başarılı işlem sonrası geri yönlendirme
 (GoToAsync("..")) akışı kuruldu. PersonalInfoView ile uyumlu Border kart tasarımına sahip
 ChangePasswordView (IsPassword="True", Keyboard="Password", IsBusy/IsNotBusy bağlamaları)
 geliştirildi; MauiProgram.cs (AddTransient) ve AppShell.xaml.cs rota kayıtları tamamlandı.
 ProfileViewModel (GoToChangePasswordCommand) ve ProfileView (IsLoggedIn alanında "Şifremi Değiştir"
 kartı) üzerinden ekran bağlantısı sağlandı. Emülatörde istemci doğrulama, hatalı mevcut şifre ve
 başarılı şifre güncelleme senaryoları canlı test edilip commit'lendi.

 20.12.2026 (MAUI Hesap Güvenliği Altyapı & Servis Katmanı):
 master üzerinden feat/maui-account-security dalı açıldı. Backend sözleşmesine birebir uyumlu
 UserChangePasswordDto (OldPassword, NewPassword) oluşturuldu. IAuthService/AuthService içine
 ChangePasswordAsync (PUT api/auths/change-password), IUserService/UserService içine
 DeleteMyAccountAsync (DELETE api/users/profile) metotları standart ApiResponse, using var response
 ve merkezi ExtractErrorMessageAsync yapısıyla eklendi. MauiProgram.cs içinde IAuthService kaydındaki
 requiresAuth: false parametresi kaldırılarak JWT iletimi açıldı (AuthHeaderHandler'ın token yokken
 Login/Register isteklerini engellemediği doğrulandı). IDialogService/DialogService yapısına
 ShowConfirmationAsync (Evet/Hayır) eklendi; her iki metot da Windows.FirstOrDefault()?.Page ile
 null-safe ve fail-safe (sayfa yoksa false) yapıya geçirildi, uyarı penceresi canlı test edilip
 altyapı commit'i atıldı.

---> Branch: master (feat/api-account-security tamamlandı) <---

 20.12.2026 (Hesap Silme Aktif Kiralama Kuralı, Circular Dependency Çözümü & ChangePassword Temizliği):
 Kullanıcının hesabını silmeden önce aktif kiralama kontrolü eklenirken UserManager -> UserBusinessRules ->
 IRentalService -> CustomerManager -> CustomerBusinessRules -> IUserService zincirinde tespit edilen
 Circular Dependency riski, mevcut IUserOperationClaimReferenceService standardına uygun olarak açılan
 hafif IRentalReferenceService / RentalReferenceManager (yalnızca IRentalRepository bağımlı) yapısıyla
 kırıldı. CheckIfUserHasActiveRentalAsync(int userId) kuralı EF Core navigation property (Customer.UserId)
 ve (ReturnDate == null || ReturnDate >= DateTime.UtcNow) şartıyla yazılıp UserBusinessRules ve
 UserManager.DeleteMyAccountAsync akışına bağlandı. AuthsController.ChangePassword metodundaki manuel
 ClaimTypes.NameIdentifier okuma kodu User.GetUserId() extension metoduna geçirildi. Swagger üzerinden
 aktif kiralamalı engelleme (400), aktif kiralamasız soft-delete + giriş engeli (200) ve ChangePassword
 testleri doğrulandı.

---> Branch: master (refactor/maui-service-cleanup tamamlandı) <---

 19.12.2026 (Login/Car Standartlaştırma, MauiProgram DRY, 15 sn Timeout & ExceptionExtensions): 
 AuthService.LoginAsync ve CarService.GetAllCarsAsync metotları standart ApiResponse<T> zarfı, 
 using var response ve merkezi ExtractErrorMessageAsync yapısına geçirildi; AuthService 
 (Login/Register), LoginViewModel, RegisterViewModel ve DashboardViewModel Early Return 
 (Guard Clause) kalıbıyla sadeleştirildi, LoginViewModel e-posta alanına Trim eklendi. 
 Constants/ApiConstants (#if DEBUG/#else BaseUrl ve 15 sn Timeout) ile 
 Extensions/ServiceCollectionExtensions (AddApiClient<TInterface, TImplementation> generic 
 extension metodu; BaseAddress, Timeout, #if DEBUG SSL ve opsiyonel AuthHeaderHandler) 
 oluşturularak MauiProgram.cs içindeki 5 tekrarlı HttpClient kaydı tek satırlık yapıya indirildi. 
 Extensions/ExceptionExtensions.ToUserFriendlyMessage metodu (Debug.WriteLine teknik log + 
 TaskCanceledException / HttpRequestException / genel Türkçe mesaj switch pattern matching) 
 eklenip 8 ViewModel'de ham ex.Message kullanımı kaldırıldı. XML summary dokümantasyonları 
 tamamlandı; normal akış ve API kapalıyken 15 saniyelik Timeout + Türkçe uyarı mesajı 
 dayanıklılık testleri doğrulandı.

 18.12.2026 (HttpResponseMessageExtensions & Servis Hata Yönetimi Refactoring): Extensions 
 klasörü altında HttpResponseMessageExtensions.ExtractErrorMessageAsync extension metodu 
 oluşturuldu. Metot, ErrorDetails modeli üzerinden FluentValidation kaynaklı çoklu 
 ValidationErrors listesini satır satır birleştirecek, yoksa tekil Message alanını, o da yoksa 
 modern switch expression ile yaygın HttpStatusCode değerlerine (400, 401, 403, 404, 429, 500, 
 503 ve fallback durum kodu) göre kullanıcı dostu mesaj dönecek şekilde yapılandırıldı; JSON 
 ayrıştırma hataları Debug.WriteLine ile loglandı. UserService, RentalService, OfficeService, 
 CarService (GetCarDetailAsync) ve AuthService (RegisterAsync) merkezi ExtractErrorMessageAsync 
 metoduna geçirildi; tekrar eden özel ExtractErrorMessageAsync / ReadErrorMessageAsync metotları 
 kaldırıldı ve HTTP yanıt nesnelerinde using var response ile kaynak temizliği sağlandı.

---> Branch: master (feat/maui-profile-settings tamamlandı) <---

 17.12.2026 (PersonalInfo ViewModel/View, 401 Fix & Timeout Test): PersonalInfoViewModel (LoadProfileAsync, 
 UpdateProfileAsync, Trim ve IsNullOrWhiteSpace ön validasyonu), PersonalInfoView.xaml / .xaml.cs 
 (Compiled Binding, OnAppearing tetiklemesi ve alan etiketleri) oluşturuldu; MauiProgram.cs DI ve 
 AppShell rota kayıtları eklendi. ProfileView Hub ekranına "Kullanıcı Bilgilerim" kartı ve 
 GoToPersonalInfoCommand eklendi; LoginView.xaml giriş alanlarına Label eklendi. Test sırasında alınan 
 401 Unauthorized hatası breakpoint ile incelenip giden Headers'ın boş olduğu görülerek MauiProgram.cs 
 içinde IUserService kaydına .AddHttpMessageHandler<Handlers.AuthHeaderHandler>() eklendi. API süreci 
 ayrıca kapatılarak (Start without debugging) dayanıklılık testi yapıldı; varsayılan 100 sn Timeout 
 sonrası hata uyarısı ve ekran kilidinin açılması doğrulandı (kısa Timeout ayarı refactoring backlog'una 
 eklendi).

 14.12.2026 (User Profile Service & Models): API'den dönen veri taşımayan IResult cevaplarını karşılamak 
 için generic olmayan ApiResponse taban sınıfı oluşturuldu ve ApiResponse<T> bu sınıftan türetilerek 
 kod tekrarı önlendi. MAUI katmanına UserResultDto ve UserProfileUpdateDto modelleri eklendi. 
 IUserService sözleşmesi ve UserService sınıfı oluşturularak api/users/profile uç noktasına yönelik 
 GET (GetMyProfileAsync) ve PUT (UpdateMyProfileAsync) metotları yazıldı; MauiProgram.cs içerisine 
 DI kaydı eklendi.

---> Branch: master (refactor/maui-profile-and-rental-ux tamamlandı) <---

 10.12.2026 (ReturnDate UX & Timezone Fix): RentalViewModel içine IsReturnDateSpecified / IsReturnDateNotSpecified 
 şalter mantığı eklendi; dönüş tarihi seçilmediğinde backend kuralıyla uyumlu şekilde 1 günlük ücret hesaplanıp 
 ReturnDate null gönderilecek hale getirildi. RentalView.xaml üzerine Switch ve koşullu DatePicker/bilgilendirme 
 metni eklendi. RentDate ve ReturnDate gönderiminde DateTime.SpecifyKind(..., DateTimeKind.Utc) kullanılarak 
 saat dilimi kaynaklı 1 gün geriye kayma (timezone shift) sorunu giderildi ve uçtan uca test edildi.

 10.12.2026 (Refactor): Profil ekranı Tek Sorumluluk Prensibi (SRP) gereği Hub/Menü yapısına geçirildi. 
 Kiralama listeleme sorumluluğu (IRentalService, MyRentals, LoadMyRentalsAsync ve GoToRentalDetailCommand) 
 yeni oluşturulan MyRentalViewModel ve MyRentalView sayfalarına taşındı; MauiProgram.cs (Transient DI) ve 
 AppShell.xaml.cs rota kayıtları eklendi. ProfileViewModel sadeleştirilerek GoToRegisterCommand ve 
 GoToMyRentalsCommand eklendi. ProfileView.xaml misafir (Giriş Yap / Kayıt Ol) ve giriş yapmış kullanıcı 
 (Kiralamalarım kartı / Çıkış Yap) akışlarına göre yenilenip emülatörde uçtan uca test edildi.

---> Branch: master (feat/maui-rental-detail tamamlandı) <---

 09.12.2026: Kiralama Detay ekranı (RentalDetailView + RentalDetailViewModel) geliştirildi. 
 RentalDetailViewModel içine [QueryProperty] ile RentalId alımı, BaseViewModel tabanlı IsBusy/IsNotBusy yönetimi ve 
 GetMyRentalByIdAsync çağrısı eklendi. RentalDetailView.xaml kart tabanlı tasarım diliyle oluşturuldu; 
 MauiProgram.cs (Transient DI) ve AppShell.xaml.cs rota kayıtları tamamlandı. ProfileViewModel'e GoToRentalDetailCommand, 
 ProfileView.xaml içindeki kiralama kartlarına ise x:Reference tabanlı TapGestureRecognizer bağlanarak karttan detaya geçiş sağlandı. 
 Backend tarafında RentalManager.GetMyRentalByIdAsync içine Customer null güvenlik kontrolü eklendi ve emülatörde uçtan uca test edildi.

---> Branch: master (feat/maui-guest-auth-flow tamamlandı)  <---

 07.12.2026: RegisterViewModel (otomatik giriş ve "../.." göreceli navigasyon), ScrollView destekli RegisterView.xaml arayüzü, 
 LoginView ↔ RegisterView geçiş komutu (GoToRegisterCommand), AppShell rota kaydı ve MauiProgram.cs Transient DI kayıtları tamamlandı. 
 Android emülatör üzerinden uçtan uca test edilip yeni kullanıcının PostgreSQL veritabanına eklendiği doğrulandı.

 06.12.2026: LoginViewModel, CarDetailViewModel ve AuthHeaderHandler sınıfları Constructor Injection ile ITokenService'e bağlanarak 
 doğrudan SecureStorage bağımlılıkları kaldırıldı. AuthHeaderHandler içine 401 Unauthorized yanıtında token'ı otomatik temizleyen 
 kalkan eklendi ve XML dokümantasyonu güncellendi; emülatörde uçtan uca test edildi. Ardından kayıt akışının altyapısı için 
 RegisterRequestDto ve ErrorDetails modelleri oluşturuldu; IAuthService ve AuthService içine PostAsJsonAsync/ReadFromJsonAsync tabanlı 
 RegisterAsync metodu ile backend ValidationErrors/Message yanıtlarını ayrıştıran, hedefli (JsonException / NotSupportedException)
 hata yakalamalı private ReadErrorMessageAsync yardımcısı eklendi ve build doğrulandı.

 04.12.2026: Uygulama başlangıcı App.xaml.cs üzerinden doğrudan AppShell (DashboardView) açılacak şekilde misafir moduna geçirildi; 
 LoginView rotası AppShell.xaml.cs'ye eklendi ve Transient kaydı doğrulandı. CarDetailViewModel.GoToRentalAsync içine Auth Guard eklendi, 
 LoginViewModel giriş sonrası uygulamayı yeniden başlatmak yerine ".." ile önceki sayfaya dönecek şekilde güncellendi ve 
 emülatörde uçtan uca test edildi. Token saklama ve süre yönetimini merkezileştirmek için 
 ITokenService ve TokenService (UTC ISO-8601 "O" formatı, 30 saniye güvenlik payı, süresi dolan token'ı otomatik temizleme) 
 yazılıp MauiProgram.cs'ye Singleton olarak kaydedildi.

---> Branch: master (refactor/maui-base-viewmodel tamamlandı) <---

 03.12.2026 (Refactor): Tüm ViewModel'lerdeki ortak INotifyPropertyChanged ve IsBusy/IsNotBusy altyapısı 
 abstract BaseViewModel sınıfında toplandı. Login, Dashboard, CarDetail ve Rental ViewModel'leri BaseViewModel'den miras alacak şekilde
 sadeleştirildi; tüm asenkron API çağrılarına if (IsBusy) return bariyeri ve try/catch/finally kilidi eklendi. 
 4 XAML ekranı (LoginView, DashboardView, CarDetailView, RentalView) Compiled Bindings (xmlns:vm + x:DataType), 
 tema uyumlu ActivityIndicator (#2b3c5a), Grid overlay ve IsNotBusy kilitleriyle standartlaştırıldı. 
 Emülatörde tüm ekran geçişleri test edilip doğrulandı.

---> Branch: master (feat/maui-rental tamamlandı) <---

 03.12.2026: RentalView.xaml (ofis Picker, tarih DatePicker, 3 sütunlu kart Grid'i, canlı TotalPrice ve 
 IsNotBusy kilitli buton) ve RentalView.xaml.cs (OnAppearing → LoadOfficesAsync) tamamlandı. MauiProgram.cs DI 
 ve AppShell rota kayıtları yapıldı. CarDetailViewModel'e InvariantCulture destekli GoToRentalCommand ve 
 CarDetailView'a "Bu Aracı Kirala" butonu eklendi. Android emülatör üzerinden uçtan uca canlı test yapılarak PostgreSQL Rentals ve
 Payments tablolarına hatasız kayıt düşüldüğü doğrulandı.

 01.12.2026: RentalManager.AddAsync içinde araç varlık kontrolü öne alındı. MAUI tarafında RentalCreateDto, CreditCardInformationDto veOfficeResultDto modelleri 
 oluşturuldu. IRentalService/RentalService (PostAsJsonAsync + AuthHeaderHandler) ve IOfficeService/OfficeService yazılıp AddHttpClient ile MauiProgram.cs'ye kaydedildi.
 RentalViewModel (QueryProperty, ofis listeleme, InvariantCulture ile dinamik TotalPrice hesabı, Fail-Fast validasyonlu RentCarAsync ve finally IsBusy koruması) 
 tamamlandı.

---> Branch: master (feat/maui-car-detail tamamlandi) <---

 28.11.2026: CarDetailViewModel (INotifyPropertyChanged, QueryProperty ve 10.0.2.2 resim URL dönüşümü) yazıldı. 
 DashboardView'dan CarDetailView'a navigasyon bağlandı (x:Reference ile geri dönüşteki NullReferenceException çözüldü). 
 CarDetailView için CarouselView fotoğraf galerisi, teknik özellikler (Grid) ve kiralama şartları arayüzü tamamlandı.

 26.11.2026: CarDto → CarResultDto refactor'u yapıldı, CarDetailDto eklendi, ICarService ve CarService içine hata/null korumalı 
 GetCarDetailAsync(int carId) metodu yazıldı ve build alındı.