namespace logical_operations
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Yaşınızı Öğrenebilir miyim: ");
            int yaş= int.Parse(Console.ReadLine());

            Console.WriteLine("Sağlık raporunuz var mı: ");
            string cevap= Console.ReadLine();

            if (cevap.ToLower() == "evet")
            {
                if (yaş >= 18)
                {
                    Console.WriteLine("Ehliyeti Alabilirsiniz.");
                }
                else
                {
                    {
                        Console.WriteLine("Ehliyet alma şartını karşılamıyorsunuz !!");
                    }
                }
            }
            else if (cevap.ToLower() == "hayır")
            {
                if (yaş >= 18)
                {
                    Console.WriteLine("Sağlık raporunuz yok. Aile hekiminden randevu almalısınız");
                }
                else
                {
                    Console.WriteLine("Şartları sağlamıyorsunuz!!");
                }
            }
            else
            {
                Console.WriteLine("Lütfen sadece evet veya hayır giriniz");
            }
            
        }
    }
}
