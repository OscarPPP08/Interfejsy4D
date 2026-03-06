using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejsy4D
{
    internal class DrukarkaLaserowa : IPrinter
    {
        string marka;
        string model;
        bool kolor;
        int[] adresIpV4 = new int[15];
        string trescDomyslnejStrony = "domyślna treść";

        public void CzyszczenieKolejki()
        {
            throw new NotImplementedException();
        }

        public void Drukowanie(string tresc)
        {
            Console.WriteLine(tresc);
        }

        public void DrukowanieStronyDomyslnej()
        {
            Console.WriteLine(trescDomyslnejStrony);
        }

        // z wlasciwosci
        public void UstawienieAdresuIp(string ip)
        {
            string[] tablicaString = ip.Split('.');

            int id = 0;
            foreach (string str in tablicaString)
            {
                adresIpV4[0] += int.Parse(str);
                id++;
            }
        }
        // 3 cyfry. 3 cyfry. itd
        public string WyswietlenieAdresuIp()
        {
           string wynik = "";
           for(int i = 0;  i < adresIpV4.Length; i++)
            {
                wynik += adresIpV4[i];
                wynik += ".";
            }
           return wynik;
        }
    }
}
