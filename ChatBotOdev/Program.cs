using System;
using System.Net.Http;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Newtonsoft.Json;

namespace ModernChatbot
{
    internal class Program
    {
        
        private static readonly string ApiKey = "AIzaSyBV3rtWfjAmQEABXAAEM9mcurwGxt0Zieo";
        private static readonly string ApiUrl = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent";

        static async Task Main(string[] args)
        {
            // --- GÖRÜNÜM AYARLARI ---
            Console.Title = "Yapay Zeka Asistanı";
            Console.BackgroundColor = ConsoleColor.White; // Arka plan Beyaz
            Console.Clear(); // Ekranı beyaza boya
            Console.ForegroundColor = ConsoleColor.Black; // Genel yazı rengi Siyah

            BaslikYazdir();

            while (true)
            {
                // Kullanıcı Kısmı (Koyu Mavi - Beyaz üstünde net görünsün diye)
                Console.ForegroundColor = ConsoleColor.DarkBlue;
                Console.Write("\nSEN: ");
                Console.ForegroundColor = ConsoleColor.Black; // Yazdığın yazı siyah olsun

                string soru = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(soru)) continue;
                if (soru.ToLower() == "exit") break;

                // Düşünüyor efekti (Gri)
                Console.ForegroundColor = ConsoleColor.DarkGray;
                Console.Write("Cevap hazırlanıyor");
                for (int i = 0; i < 3; i++) { Thread.Sleep(200); Console.Write("."); }
                Console.WriteLine();

                string cevap = await GeminiyeSor(soru);

                // Bot Cevabı Kısmı (Koyu Yeşil başlık, Siyah metin)
                Console.WriteLine();
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write("ASİSTAN: ");

                Console.ForegroundColor = ConsoleColor.Black;
                // Cevabı harf harf yazdır
                EfektliYaz(cevap);

                // Ayıraç çizgisi
                Console.ForegroundColor = ConsoleColor.Gray;
                Console.WriteLine("\n__________________________________________________");
            }
        }

        static void EfektliYaz(string metin)
        {
            foreach (char harf in metin)
            {
                Console.Write(harf);
                Thread.Sleep(15); // Yazı hızı
            }
            Console.WriteLine();
        }

        static void BaslikYazdir()
        {
            Console.ForegroundColor = ConsoleColor.Black;
            Console.WriteLine("==================================================");
            Console.WriteLine("           YAPAY ZEKA SOHBET ROBOTU               ");
            Console.WriteLine("==================================================");
            Console.WriteLine(" Çıkmak için 'exit' yazabilirsin.");
            Console.WriteLine("__________________________________________________");
        }

        static async Task<string> GeminiyeSor(string metin)
        {
            using (var client = new HttpClient())
            {
                var requestBody = new
                {
                    contents = new[] { new { parts = new[] { new { text = metin } } } }
                };

                var jsonContent = JsonConvert.SerializeObject(requestBody);
                string urlWithKey = $"{ApiUrl}?key={ApiKey}";

                try
                {
                    var response = await client.PostAsync(urlWithKey, new StringContent(jsonContent, Encoding.UTF8, "application/json"));
                    var responseString = await response.Content.ReadAsStringAsync();

                    if (response.IsSuccessStatusCode)
                    {
                        dynamic jsonResponse = JsonConvert.DeserializeObject(responseString);
                        if (jsonResponse.candidates != null && jsonResponse.candidates.Count > 0)
                        {
                            return jsonResponse.candidates[0].content.parts[0].text;
                        }
                        return "...";
                    }
                    else
                    {
                        return "Hata oluştu.";
                    }
                }
                catch
                {
                    return "Bağlantı hatası.";
                }
            }
        }
    }
}