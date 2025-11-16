# 📝 C# Basit Not Defteri Uygulaması (Windows Forms)

Bu depo, C# programlama dili ve Windows Forms (.NET) kullanılarak geliştirilmiş temel bir masaüstü Not Defteri uygulamasını içermektedir. Proje, Git ve GitHub süreçlerini öğrenmek amacıyla bir deneme (Proof of Concept) projesi olarak geliştirilmiştir.

---

## ✨ Özellikler

Uygulama, standart bir metin düzenleyicinin aşağıdaki temel işlevlerini destekler:

* **Yeni:** Yeni, boş bir metin alanı açar.
* **Aç:** Kullanıcının bilgisayarından mevcut bir `.txt` dosyasını açıp içeriğini gösterir.
* **Kaydet:** Metin alanındaki içeriği kullanıcının belirlediği bir dosyaya kaydeder.
* **Çıkış:** Uygulamayı kapatır.

---

## 🛠️ Kurulum ve Çalıştırma

Projeyi yerel bilgisayarınızda çalıştırmak için aşağıdaki adımları izleyin:

1.  **Visual Studio:** Bilgisayarınızda **Visual Studio Community** (veya Professional) kurulu olmalıdır.
2.  **Projeyi Klonlama:** Bu depoyu yerel bilgisayarınıza klonlayın (veya ZIP olarak indirin).
3.  **Açma:** `WinFormsNotepad.sln` çözüm dosyasını Visual Studio ile açın.
4.  **Çalıştırma:** Visual Studio içinde `F5` tuşuna basarak veya `Başlat` butonuna tıklayarak uygulamayı çalıştırın.

---

## 🛑 Görmezden Görülen Dosyalar (`.gitignore` içeriği)

Proje, gereksiz derleme çıktılarını, geçici dosyaları ve kişisel ayarları GitHub'a göndermemek için özel bir `.gitignore` dosyası kullanmaktadır:

* `.vs/` (Visual Studio yerel ayarları)
* `bin/` (Derleme çıktıları)
* `obj/` (Geçici derleme dosyaları)
* `*.csproj.user` (Kullanıcıya özel proje ayarları)
