# YMH219 - İstemci-Sunucu Chat Uygulaması (Nexus Chat)

## Proje Açıklaması
Bu proje, YMH 219 - Nesne Tabanlı Programlama dersi kapsamında geliştirilmiş, TCP/IP protokolü üzerinden çalışan çok istemcili (multi-client) bir masaüstü sohbet uygulamasıdır. Sunucu (ChatServer) ve istemci (ChatClient) olmak üzere iki ayrı Windows Forms uygulamasından oluşmaktadır.

## Kullanılan Teknolojiler ve Kavramlar
- Dil & Platform: C# / .NET Windows Forms
- Ağ İletişimi: System.Net.Sockets (TcpListener, TcpClient), StreamReader, StreamWriter
- Asenkron Programlama: async / await yapısı ile arayüz donmadan eş zamanlı mesaj dinleme ve dağıtma (broadcast)
- Nesne Tabanlı Tasarım: İstemci oturumlarının ConnectedClient sınıfı ile modellenmesi ve kapsüllenmesi

## Kurulum ve Çalıştırma Adımları
1. Repoyu bilgisayarınıza klonlayın: git clone https://github.com/Avsin-Pelin-Bilgic/YMH219-ChatApp.git
2. YMH219-ChatApp.sln dosyasını Visual Studio ile açın.
3. Solution Explorer üzerinden Configure Startup Projects menüsünden Multiple startup projects seçeneğini işaretleyip hem ChatServer hem de ChatClient projelerini Start konumuna getirin.
4. F5 tuşuna basarak uygulamaları başlatın.
5. Önce Nexus Chat Server penceresinde Start Server butonuna tıklayın (Varsayılan Port: 5000).
6. Ardından Nexus Chat Client penceresinde kullanıcı adınızı girip Connect butonuna tıklayarak sohbete katılın. Birden fazla istemci açmak için ChatClient projesine sağ tıklayıp Debug -> Start New Instance seçeneğini kullanabilirsiniz.

## Uygulamanın Temel Özellikleri
- Aynı bilgisayarda (127.0.0.1) veya aynı yerel ağda çoklu istemci desteği
- İstemcilerin özel kullanıcı adı belirleyerek sunucuya bağlanabilmesi
- Gönderilen ve alınan tüm mesajların anlık zaman damgası (HH:mm:ss) ile listelenmesi
- Sunucu panelinde bağlı istemcilerin kullanıcı adı, IP:Port bilgisi ve bağlantı saati ile canlı takibi
- Sunucu ve istemci tarafında anlık bağlantı durumu göstergeleri (ONLINE/OFFLINE, CONNECTED/DISCONNECTED)
- Bağlantı kopması veya sunucuya ulaşılamaması durumlarında uygulamanın çökmesini önleyen try-catch hata yönetimi

## Ekran Görüntüleri
![Sunucu ve İstemci Bekleme Ekranı](screenshots/ekran1.png)
![Aktif Mesajlaşma Ekranı](screenshots/ekran2.png)

## Bilinen Sınırlamalar / Geliştirme Notları
- Uygulama şu an için düz metin (plain-text) üzerinden yerel ağ veya localhost haberleşmesi sağlamaktadır.
- İlerleyen sürümlerde özel mesajlaşma (DM) ve sohbet geçmişinin .txt dosyasına aktarılması özellikleri eklenebilir.

## Geliştirici Bilgileri
- Ad Soyad: Avşin Pelin Bilgiç
- Öğrenci No: 250541067