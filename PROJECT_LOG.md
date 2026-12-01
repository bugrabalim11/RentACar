Sıradaki Adım: RentalView.xaml arayüzünü ve code-behind (OnAppearing → LoadOfficesAsync) bağlantısını kurmak; MauiProgram ve AppShell rota kayıtlarını yapıp 
CarDetailView'a "Kirala" butonu ekleyerek uçtan uca kiralama testini tamamlamak. (feat/maui-rental merge sonrası refactor/maui-base-viewmodel branch'i açılacak.)

Branch: feat/maui-rental (devam ediyor)

 01.12.2026: RentalManager.AddAsync içinde araç varlık kontrolü öne alındı. MAUI tarafında RentalCreateDto, CreditCardInformationDto ve OfficeResultDto modelleri 
 oluşturuldu. IRentalService/RentalService (PostAsJsonAsync + AuthHeaderHandler) ve IOfficeService/OfficeService yazılıp AddHttpClient ile MauiProgram.cs'ye kaydedildi.
 RentalViewModel (QueryProperty, ofis listeleme, InvariantCulture ile dinamik TotalPrice hesabı, Fail-Fast validasyonlu RentCarAsync ve finally IsBusy koruması) 
 tamamlandı.

Branch: main (feat/maui-car-detail tamamlandi)

 28.11.2026: CarDetailViewModel (INotifyPropertyChanged, QueryProperty ve 10.0.2.2 resim URL dönüşümü) yazıldı. 
 DashboardView'dan CarDetailView'a navigasyon bağlandı (x:Reference ile geri dönüşteki NullReferenceException çözüldü). 
 CarDetailView için CarouselView fotoğraf galerisi, teknik özellikler (Grid) ve kiralama şartları arayüzü tamamlandı.

 26.11.2026: CarDto → CarResultDto refactor'u yapıldı, CarDetailDto eklendi, ICarService ve CarService içine hata/null korumalı 
 GetCarDetailAsync(int carId) metodu yazıldı ve build alındı.