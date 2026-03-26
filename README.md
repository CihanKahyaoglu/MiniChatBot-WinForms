# MiniChatBot-WinForms

Basit bir **C# WinForms** mini chatbot örneği.  
Kullanıcı mesajı girer, önceden tanımlı sorulara yanıt verir.  
Eşleşme yoksa `"Soru Yanıtı Bulunamadı"` mesajı gösterilir.

## Özellikler

- Kullanıcı mesajı giriş alanı (TextBox)  
- Gönder butonu ile mesaj gönderme  
- Önceden tanımlı sorulara karşılık cevaplar  
- Boş mesaj uyarısı (label + timer)  
- Basit görsel geri bildirim (Label ve PictureBox)

## Kullanım

1. Projeyi Visual Studio ile açın.  
2. `Form1` üzerindeki TextBox’a mesaj yazın.  
3. Gönder butonuna basın veya Enter tuşu ekleyebilirsiniz (opsiyonel).  
4. Cevaplar `Class1` içerisinde tanımlı sorulara göre gösterilir.

### Örnek Sorular ve Cevaplar
| Soru      | Cevap                       |
|-----------|-----------------------------|
| naber     | Ram yiyorum senden naber     |
| merhaba   | merhaba!                     |
| nasılsın  | iyiyim boynun kısılsın       |
| adın ne  | Ben Kahya Otomat!            |

## Geliştirme İpuçları (Opsiyonel)

- Daha fazla soru-cevap eklemek için `Class1` listelerini güncelleyin.  
- Uzun mesajlar için dinamik Label veya Panel + AutoScroll ekleyebilirsiniz.  
- Dictionary kullanarak daha hızlı eşleşme ve yönetim sağlayabilirsiniz.  
- WhatsApp tarzı UI için mesaj balonları ve kullanıcı/bot ayrımı ekleyebilirsiniz.

## Lisans

Bu proje [MIT Lisansı](LICENSE) altında lisanslanmıştır.  
Dilediğiniz şekilde kullanabilirsiniz, fakat orijinal yazarı belirtmek gereklidir.
