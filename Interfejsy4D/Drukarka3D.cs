using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejsy4D
{
    internal class Drukarka3D : IPrinter
    {
        string marka;
        string model;
        double gruboscFilamentu;
        string adresIpv6;

        public void CzyszczenieKolejki()
        {
            throw new NotImplementedException();
        }

        //wydruk z wlasciwosci
        public void Drukowanie(string tresc)
        {
            Console.WriteLine("Brak Wydruku Domyślnego");
        }

        public void DrukowanieStronyDomyslnej()
        {
            Console.WriteLine("Brak Wydruku Domyślnego");
        }

        public void UstawienieAdresuIp(string ip)
        {
            adresIpv6 = ip;
        }

        public string WyswietlenieAdresuIp()
        {
            return adresIpv6;
        }
    }
}
