namespace OdevKodu
{
    internal class Program
    {
            static void Main(string[] args)
            {
                Console.Write("N sayısını giriniz: ");
                int N = Convert.ToInt32(Console.ReadLine());

                int[,] dizi = new int[N, N];

                Random rnd = new Random();


                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        dizi[i, j] = rnd.Next(-9, 10);
                    }
                }


                for (int i = 0; i < N; i++)
                {
                    Console.Write("|");
                    for (int j = 0; j < N; j++)
                    {
                        Console.Write(dizi[i, j] + " ");
                    }
                    Console.WriteLine("|");
                }


                int toplam = 0;
                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        if (i == j)
                        {
                            toplam += dizi[i, j];
                        }
                    }
                }
                Console.WriteLine("\nAna köşegen toplamı: " + toplam);


                int carpim = 1;
                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        if (i + j == N - 1)
                        {
                            carpim *= dizi[i, j];
                        }
                    }
                }
                Console.WriteLine("\nYardımcı köşegen çarpımı: " + carpim);


                int sayac = 0;
                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        if (dizi[i, j] < 0)
                        {
                            sayac++;
                        }
                    }
                }
                Console.WriteLine("\nNegatif sayı adedi: " + sayac);


                int asalToplam = 0;
                int asalSayac = 0;

                for (int i = 0; i < N; i++)
                {
                    for (int j = 0; j < N; j++)
                    {
                        int sayi = dizi[i, j];
                        int asalKontrol = 0;

                        if (sayi > 1)
                        {
                            for (int k = 2; k < sayi; k++)
                            {
                                if (sayi % k == 0)
                                {
                                    asalKontrol = 1;
                                }
                            }

                            if (asalKontrol == 0)
                            {
                                asalToplam += sayi;
                                asalSayac++;
                            }
                        }
                    }
                }

                if (asalSayac == 0)
                {
                    Console.WriteLine("Asal sayı yoktur.");
                }
                else
                {
                    double ortalama = asalToplam / asalSayac;
                    Console.WriteLine("\nAsal sayıların ortalaması: " + ortalama);
                }


                int[,] yeniDizi = new int[N, N];

                for (int i = 0; i < N; ++i)
                {
                    for (int j = 0; j < N; ++j)
                    {
                        yeniDizi[i, j] = dizi[N - 1 - j, i];
                    }
                }


                Console.WriteLine("\nSaat yönünde 90 derece döndürülmüş hali: ");
                for (int i = 0; i < N; i++)
                {
                    Console.Write("|");
                    for (int j = 0; j < N; j++)
                    {
                        Console.Write(yeniDizi[i, j] + " ");
                    }
                    Console.WriteLine("|");
                }
                Console.ReadLine();
            }
        }
    }

    

