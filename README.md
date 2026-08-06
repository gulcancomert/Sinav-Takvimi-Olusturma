# Sınav Takvimi Oluşturma

Üniversite ya da kurum içi sınav süreçlerini yönetmek için geliştirilmiş masaüstü uygulaması. Proje, sınav programı oluşturma, oturma planı hazırlama, kullanıcı/bölüm/derslik yönetimi ve raporlama gibi işlemleri tek bir çözüm altında toplar.

## Özellikler

- Admin ve bölüm koordinatörü için ayrı giriş akışları
- Kullanıcı, bölüm, ders, derslik ve öğrenci yönetimi
- Sınav oluşturma ve sınav programı görüntüleme
- Oturma planı oluşturma
- Rapor üretme
- Şifreli kullanıcı işlemleri ve hata yönetimi
- Material Design temalı modern WPF arayüzü

## Teknolojiler

- C#
- .NET Framework 4.8
- Windows Forms
- WPF
- SQL Server LocalDB
- MaterialDesignThemes / MaterialDesignColors

## Çözüm Yapısı

- `SinavTakvimi.UI`: WPF tabanlı ana giriş ve yönetim ekranları
- `Proje`: İş katmanı, veri erişimi, modeller, raporlama ve yardımcı sınıflar

## Gereksinimler

- Visual Studio 2022 veya uyumlu bir sürüm
- .NET Framework 4.8 SDK / hedef çerçeve desteği
- SQL Server LocalDB

## Kurulum ve Çalıştırma

1. Depoyu bilgisayarınıza alın.
2. `Proje.sln` dosyasını Visual Studio ile açın.
3. NuGet paketlerinin geri yüklendiğinden emin olun.
4. Veritabanı bağlantı adını `SinavTakvimiDB` olarak oluşturun veya mevcut veritabanı adıyla eşleştirin.
5. Başlangıç projesi olarak `SinavTakvimi.UI` seçin.
6. Uygulamayı çalıştırın.

## Veritabanı Bağlantısı

Uygulama LocalDB kullanır ve bağlantı cümlesi şu yapıdadır:

```text
Data Source=(localdb)\MSSQLLocalDB;Initial Catalog=SinavTakvimiDB;Integrated Security=True;
```

Bu nedenle SSMS veya LocalDB üzerinde `SinavTakvimiDB` adlı veritabanının bulunması gerekir.

## Not

`SinavTakvimi.UI` çözümün başlangıç projesidir. Ana pencere buradan açılır ve kullanıcı rolüne göre admin ya da koordinatör giriş ekranına yönlendirme yapılır.
