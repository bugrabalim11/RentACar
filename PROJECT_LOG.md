Sıradaki Adım: refactor/maui-base-viewmodel branch'i açıp tüm ViewModel'lerdeki ortak INotifyPropertyChanged ve 
IsBusy/IsNotBusy altyapısını BaseViewModel çatısı altında toplamak.

Branch: main (feat/maui-rental tamamlandı)

 03.12.2026: RentalView.xaml (ofis Picker, tarih DatePicker, 3 sütunlu kart Grid'i, canlı TotalPrice ve 
 IsNotBusy kilitli buton) ve RentalView.xaml.cs (OnAppearing → LoadOfficesAsync) tamamlandı. MauiProgram.cs DI 
 ve AppShell rota kayıtları yapıldı. CarDetailViewModel'e InvariantCulture destekli GoToRentalCommand ve 
 CarDetailView'a "Bu Aracı Kirala" butonu eklendi. Android emülatör üzerinden uçtan uca canlı test yapılarak PostgreSQL Rentals ve
 Payments tablolarına hatasız kayıt düşüldüğü doğrulandı.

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