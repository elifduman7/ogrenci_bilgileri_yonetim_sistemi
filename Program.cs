using System.ComponentModel.Design;
using System.Diagnostics;
using System.Net.WebSockets;

namespace öğrenci_yönetim_bilgi_sistemi
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Dictionary<string, List<string>> bilgiler = new Dictionary<string, List<string>>();
            string no = " ";
            string ad = " ";
            string soyad = " ";
            string vize = " ";
            string final = " ";
            string devamsizlik = " ";

            if (Directory.Exists("C:\\ogrenciler"))
            {
                string[] dosyalar = Directory.GetFiles("C:\\ogrenciler");
                
                 foreach (string e in dosyalar)
                 {
                    string[] satirlar = File.ReadAllLines(e);
                    no = satirlar[0].Split(':')[1].Trim();
                    if (!bilgiler.ContainsKey(no))
                    {
                        ad = satirlar[1].Split(':')[1].Trim();
                        soyad = satirlar[2].Split(':')[1].Trim();
                        vize = satirlar[3].Split(':')[1].Trim();
                        final = satirlar[4].Split(':')[1].Trim();
                        devamsizlik = satirlar[5].Split(':')[1].Trim();
                        bilgiler.Add(no, new List<string> { no, ad, soyad, vize, final, devamsizlik });
                    }
                }

                while (true)
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.WriteLine("-------------------------------------");
                    Console.WriteLine("ÖĞRENCİ YÖNETİM BİLGİ SİSTEMİ");
                    Console.WriteLine("-------------------------------------");
                    Console.ResetColor();
                    Console.WriteLine();
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    Console.WriteLine("lütfen bir seçenek seçiniz:");
                    Console.WriteLine("1- Öğrenci ekle");
                    Console.WriteLine("2- Öğrenci sil");
                    Console.WriteLine("3- Tüm öğrencileri listele");
                    Console.WriteLine("4- Öğrenci bilgilerini göster");
                    Console.WriteLine("5- Not girişi");
                    Console.WriteLine("6- Devamsızlık ekle");
                    Console.WriteLine("7- Başarı raporu oluştur");
                    Console.WriteLine("8- En başarılı öğrenciyi bul");
                    Console.WriteLine("9- En başarısız öğrenciyi bul");
                    Console.WriteLine("10- Sınıf ortalamasını göster");
                    Console.WriteLine("11- Not ortalaması histogramı");
                    Console.WriteLine("12- Öğrenci not grafiğini göster");
                    Console.WriteLine("13- Toplam öğrenci sayısı(recursive)");
                    Console.WriteLine("0- Çıkış");
                    Console.ResetColor();
                try
                {
                    Console.WriteLine("seçiminiz:");
                    int secim = Convert.ToInt32(Console.ReadLine());
                    if (secim < 0 || secim > 13)
                    {
                        throw new Exception("Lüften doğru bir seçim giriniz !");
                    }
                    if (secim == 0)
                    {
                        Console.WriteLine("çıkış yapılıyor, İyi günler...");
                        break;
                    }
                    else if (secim == 1)
                    {
                        metot1(out ad, out soyad, out vize, out final, out devamsizlik, ref bilgiler);
                    }
                    else if (secim == 2)
                    {
                        metot2(ref bilgiler);
                    }
                    else if (secim == 3)
                    {
                        metot3(ref bilgiler);
                    }
                    else if (secim == 4)
                    {
                        metot4(ref bilgiler);
                    }
                    else if (secim == 5)
                    {
                        metot5(ref bilgiler);
                    }
                    else if (secim == 6)
                    {
                        metot6(ref bilgiler);
                    }
                    else if (secim == 7)
                    {
                        metot7(ref bilgiler);
                    }
                    else if (secim == 8)
                    {
                        metot8(ref bilgiler);
                    }
                    else if (secim == 9)
                    {
                        metot9(ref bilgiler);
                    }
                    else if (secim == 10)
                    {
                        metot10(ref bilgiler);
                    }
                    else if (secim == 11)
                    {
                        metot11(ref bilgiler);
                    }
                    else if (secim == 12)
                    {
                        metot12(ref bilgiler);
                    }
                    else if (secim == 13)
                    {
                        int sonuc = metot13(ref bilgiler, 0);
                        Console.WriteLine("Öğrenci Sayısı: " + sonuc);
                    }
                }
                    catch (Exception b)
                    {
                        Console.WriteLine(b.Message);
                    }
                    Console.WriteLine("devam etmek için bir tuşa basınız");
                    string tus = Console.ReadLine();
                    if (tus != null)
                    {
                        Console.Clear();
                    }
                    else
                    {
                        Console.WriteLine("klasör bulunamadı");
                    }
                }
            }
            static void metot1(out string ad, out string soyad, out string vize, out string final, out string devamsizlik, ref Dictionary<string, List<string>> bilgiler)
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine("eklemek istediğiniz öğrencinin numarasını giriniz:");
                        int numara = Convert.ToInt16(Console.ReadLine());

                        if (bilgiler.ContainsKey(numara.ToString()))
                        {
                            throw new Exception("bu numaraya sahip bir öğrenci vardır başka numara giriniz.");
                        }
                        FileStream fs = File.Create("C:\\ogrenciler\\" + numara.ToString() + ".txt");
                        fs.Close();
                        Console.WriteLine("ad:");
                        ad = Console.ReadLine();
                        Console.WriteLine("soyad:");
                        soyad = Console.ReadLine();
                        Console.WriteLine("vize:");
                        vize = Console.ReadLine();
                        Console.WriteLine("final:");
                        final = Console.ReadLine();
                        Console.WriteLine("devamsızlık:");
                        devamsizlik = Console.ReadLine();
                        File.WriteAllText("C:\\ogrenciler\\" + numara.ToString() + ".txt", "Numara: " + numara.ToString() + "\n" + "Ad: " + ad + "\n" + "Soyad: " + soyad + "\n" + "Vize: " + vize + "\n" + "Final: " + final + "\n" + "Devamsızlık: " + devamsizlik);
                        bilgiler.Add(numara.ToString(), new List<string> { numara.ToString(), ad, soyad, vize, final, devamsizlik });
                        Console.WriteLine("öğrenci eklendi");
                        break;
                    }
                    catch (Exception b)
                    {

                        Console.WriteLine(b.Message);
                    }
                }

            }
            static void metot2(ref Dictionary<string, List<string>> bilgiler)
            {
                while (true)
                {
                    try
                    {
                        Console.WriteLine("silmek istediğiniz öğrencinin numarasını giriniz:");
                        int numara = Convert.ToInt32(Console.ReadLine());
                        if (File.Exists("C:\\ogrenciler\\" + numara.ToString() + ".txt"))
                        {
                            File.Delete("C:\\ogrenciler\\" + numara.ToString() + ".txt");
                            bilgiler.Remove(numara.ToString());
                            Console.WriteLine("öğrenci silindi");
                            break;
                        }
                        else
                        {
                            Console.WriteLine(numara.ToString() + " numarasına sahip öğrenci bulunamadı");
                        }
                    }
                    catch (Exception e)
                    {

                        Console.WriteLine(e.Message);
                    }
                }
            }

            static void metot3(ref Dictionary<string, List<string>> bilgiler)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("------------------");
                Console.WriteLine("Öğrenci bilgileri");
                Console.WriteLine("------------------");
                Console.ResetColor();
                Console.WriteLine();
                foreach (KeyValuePair<string, List<string>> k in bilgiler)
                {
                    Console.WriteLine(k.Value[0] + " : " + k.Value[1] + "  " + k.Value[2]);
                }
            }
            static void metot4(ref Dictionary<string, List<string>> bilgiler)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("----------------------");
                Console.WriteLine("Öğrenciler listesi");
                Console.WriteLine("----------------------");
                Console.ResetColor();
                foreach (var i in bilgiler)
                {
                    Console.WriteLine(i.Value[0] + " : " + i.Value[1] + "  " + i.Value[2]);
                }
                try
                {
                    Console.WriteLine("Bilgilerini görmek istediğiniz öğrenci numarası:");
                    int numara = Convert.ToInt32(Console.ReadLine());
                    if (bilgiler.ContainsKey(numara.ToString()))
                    {
                        Console.ForegroundColor = ConsoleColor.Yellow;
                        Console.WriteLine("------------------");
                        Console.WriteLine("Öğrenci bilgileri");
                        Console.WriteLine("------------------");
                        Console.ResetColor();
                        Console.WriteLine();
                        {
                            foreach (KeyValuePair<string, List<string>> i in bilgiler)
                            {
                                if (i.Key == numara.ToString())
                                {
                                    Console.WriteLine("Numara: " + i.Value[0] + "\n" + "Ad: " + i.Value[1] + "\n" + "Soyad: " + i.Value[2] + "\n" + "Vize: " + i.Value[3] + "\n" + "Final: " + i.Value[4] + "\n" + "Devamsızlık: " + i.Value[5]);
                                }
                            }
                        }
                    }
                    else
                    {
                        throw new Exception(numara.ToString() + " numarasına sahip öğrenci bulunamadı");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }
            }
            static void metot5(ref Dictionary<string, List<string>> bilgiler)
            {
                try
                {
                    Console.WriteLine("vize ve final notunu değiştirmek istediğiniz öğrencinin numarasını giriniz:");
                    int numara = Convert.ToInt32(Console.ReadLine());
                    if (bilgiler.ContainsKey(numara.ToString()))
                    {
                        Console.WriteLine("yeni vize notu giriniz:");
                        int yeniVize = Convert.ToInt32(Console.ReadLine());
                        Console.WriteLine("yeni final notu giriniz:");
                        int yeniFinal = Convert.ToInt32(Console.ReadLine());

                        foreach (var i in bilgiler)
                        {
                            if (i.Key == numara.ToString())
                            {
                                i.Value[3] = yeniVize.ToString();
                                i.Value[4] = yeniFinal.ToString();
                                File.WriteAllText("C:\\ogrenciler\\" + numara.ToString() + ".txt", "Numara: " + i.Value[0] + "\n" + " Ad: " + i.Value[1] + "\n" + " Soyad: " + i.Value[2] + "\n" + " Vize: " + i.Value[3] + "\n" + " Final: " + i.Value[4] + "\n" + " Devamsızlık: " + i.Value[5]);
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine(numara.ToString() + " numarasına sahip öğrenci bulunamadı");
                    }
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message);
                }


            }
            static void metot6(ref Dictionary<string, List<string>> bilgiler)
            {
                try
                {
                    Console.WriteLine("devamsızlık eklemek istediğiniz öğrencinin numarasını giriniz:");
                    int numara = Convert.ToInt32(Console.ReadLine());
                    if (bilgiler.ContainsKey(numara.ToString()))
                    {
                        Console.WriteLine("kaç devamsızlık ekleyeceksiniz:");
                        int yenidevamsizlik = Convert.ToInt32(Console.ReadLine());

                        foreach (var i in bilgiler)
                        {
                            if (i.Key == numara.ToString())
                            {
                                yenidevamsizlik = Convert.ToInt16(i.Value[5]) + yenidevamsizlik;
                                i.Value[5] = yenidevamsizlik.ToString();
                                File.WriteAllText("C:\\ogrenciler\\" + numara + ".txt", "Numara: " + i.Value[0] + "\n" + "Ad: " + i.Value[1] + "\n" + "Soyad: " + i.Value[2] + "\n" + "Vize: " + i.Value[3] + "\n" + "Final: " + i.Value[4] + "\n" + "Devamsızlık: " + i.Value[5]);
                            }

                        }
                        Console.WriteLine("devamsızlık eklendi");
                    }
                    else
                    {
                        Console.WriteLine(numara.ToString() + " numarasına sahip öğrenci bulunmamaktadır");
                    }
                }
                catch (Exception d)
                {
                    Console.WriteLine(d.Message);
                }
            }
            static void metot7(ref Dictionary<string, List<string>> bilgiler)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("--------------");
                Console.WriteLine("Başarı Raporu");
                Console.WriteLine("--------------");
                Console.ResetColor();
                foreach (var i in bilgiler)
                {
                    string durum = " ";
                    double ortalama = 0;
                    double yeniVize = Convert.ToDouble(i.Value[3]);
                    double yeniFinal = Convert.ToDouble(i.Value[4]);
                    ortalama = (40 * yeniVize) / 100 + (60 * yeniFinal) / 100;
                    int yeniDevamsizlik = Convert.ToInt16(i.Value[5]);
                    if (yeniDevamsizlik >= 4 && ortalama < 60)
                    {
                        durum = "devamsızlıktan ve ortalamadan kaldı.";
                    }
                    else if (ortalama < 60)
                    {
                        durum = "kaldı.";
                    }
                    else if (yeniDevamsizlik >= 4)
                    {
                        durum = "devamsızlıktan kaldı";
                    }
                    else
                    {
                        durum = "geçti.";
                    }
                    Console.WriteLine(i.Value[0] + " : " + i.Value[1] + " " + i.Value[2] + " - ort: " + ortalama + " - Devamsızlık: " + i.Value[5] + " - Durum: " + durum);
                }
            }
            static void metot8(ref Dictionary<string, List<string>> bilgiler)
            {
                double enb = 0;
                string no = " ";
                string ad = "";
                string soyad = " ";
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("------------------------------------");
                Console.WriteLine("En Yüksek Ortalamaya Sahip Öğrenci");
                Console.WriteLine("------------------------------------");
                Console.ResetColor();
                foreach (var i in bilgiler)
                {
                    double ortalama = 0;

                    double yeniVize = Convert.ToDouble(i.Value[3]);
                    double yeniFinal = Convert.ToDouble(i.Value[4]);
                    ortalama = (yeniVize * 40) / 100 + (yeniFinal * 60) / 100;
                    if (enb < ortalama)
                    {
                        enb = ortalama;
                        no = i.Key;
                        ad = i.Value[1];
                        soyad = i.Value[2];
                    }
                }
                Console.WriteLine(no + " : " + ad + " " + soyad + " ortalama: " + enb);
            }
            static void metot9(ref Dictionary<string, List<string>> bilgiler)
            {
                double enk = double.MaxValue;
                string no = " ";
                string ad = " ";
                string soyad = " ";
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-------------------------------------");
                Console.WriteLine("En Düşük Ortalamaya Sahip Öğrenci");
                Console.WriteLine("-------------------------------------");
                Console.ResetColor();
                foreach (var i in bilgiler)
                {
                    double ortalama = 0;
                    double yeniVize = Convert.ToDouble(i.Value[3]);
                    double yeniFinal = Convert.ToDouble(i.Value[4]);
                    ortalama = (yeniVize * 40) / 100 + (yeniFinal * 60) / 100;
                    if (ortalama < enk)
                    {
                        enk = ortalama;
                        no = i.Key;
                        ad = i.Value[1];
                        soyad = i.Value[2];
                    }
                }
                Console.WriteLine(no + " : " + ad + " " + soyad + " ortalama: " + enk);
            }
            static void metot10(ref Dictionary<string, List<string>> bilgiler)
            {
                double toplamOrtalama = 0;
                double toplam = 0;
                double sayac = 0;
                foreach (var i in bilgiler)
                {
                    double ortalama = 0;
                    double vize = Convert.ToDouble(i.Value[3]);
                    double final = Convert.ToDouble(i.Value[4]);
                    ortalama = (vize * 40) / 100 + (final * 60) / 100;
                    toplam = toplam + ortalama;
                    sayac++;
                    Console.WriteLine(i.Value[0] + " : " + i.Value[1] + " " + i.Value[2] + " Vize: " + i.Value[3] + " Final: " + i.Value[4] + " Ortalama: " + ortalama);
                }
                toplamOrtalama = toplam / sayac;
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("-------------------------------");
                Console.WriteLine("Toplam Ortalama");
                Console.WriteLine("-------------------------------");
                Console.ResetColor();
                Console.WriteLine(toplamOrtalama);
            }
            static void metot11(ref Dictionary<string, List<string>> bilgiler)
            {
                List<char> list1 = new List<char>();
                List<char> list2 = new List<char>();
                List<char> list3 = new List<char>();
                List<char> list4 = new List<char>();
                List<char> list5 = new List<char>();
                List<char> list6 = new List<char>();
                foreach (var i in bilgiler)
                {
                    double ortalama = 0;
                    double vize = Convert.ToDouble(i.Value[3]);
                    double final = Convert.ToDouble(i.Value[4]);
                    ortalama = (vize * 40) / 100 + (final * 60) / 100;
                    if (ortalama >= 90 && ortalama <= 100)
                    {
                        list1.Add('*');
                    }
                    else if (ortalama >= 80 && ortalama < 90)
                    {
                        list2.Add('*');
                    }
                    else if (ortalama >= 70 && ortalama < 80)
                    {
                        list3.Add('*');
                    }
                    else if (ortalama >= 60 && ortalama < 70)
                    {
                        list4.Add('*');
                    }
                    else if (ortalama >= 50 && ortalama < 60)
                    {
                        list5.Add('*');
                    }
                    else if (ortalama >= 1 && ortalama < 50)
                    {
                        list6.Add('*');
                    }
                }
                Console.WriteLine("[90 - 100]  " + string.Join(" ", list1));
                Console.WriteLine("[80 - 89]   " + string.Join(" ", list2));
                Console.WriteLine("[70 - 79]   " + string.Join(" ", list3));
                Console.WriteLine("[60 - 69]   " + string.Join(" ", list4));
                Console.WriteLine("[50 - 59]   " + string.Join(" ", list5));
                Console.WriteLine("[1 - 49]    " + string.Join(" ", list6));
            }
            static void metot12(ref Dictionary<string, List<string>> bilgiler)
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("--------------------");
                Console.WriteLine("Öğrenci Not Grafiği");
                Console.WriteLine("--------------------");
                Console.ResetColor();
                foreach (var i in bilgiler)
                {
                    double ortalama = 0;
                    double vize = Convert.ToDouble(i.Value[3]);
                    double final = Convert.ToDouble(i.Value[4]);
                    ortalama = (vize * 40) / 100 + (final * 60) / 100;
                    int adet = Convert.ToInt16(ortalama / 5);
                    List<char> list = new List<char>(20);
                    for (int j = 0; j < adet; j++)
                    {
                        list.Add('#');
                    }
                    for (int j = adet; j < 20; j++)
                    {
                        list.Add('-');
                    }
                    Console.WriteLine(i.Value[1] + " " + i.Value[2] + "            [" + string.Join("", list) + "]" + "  " + ortalama);
                }
            }
            static int metot13(ref Dictionary<string, List<string>> bilgiler, int index)
            {
                if (index == bilgiler.Count)
                {
                    return 0;
                }
                return 1 + metot13(ref bilgiler, index + 1);
            }
        }
    }
}
