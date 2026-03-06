using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfejsy4D
{
    internal interface IPrinter
    {
        void Drukowanie(string tresc);
        void DrukowanieStronyDomyslnej();
        void UstawienieAdresuIp(string ip);
        string WyswietlenieAdresuIp();
        void CzyszczenieKolejki();
    }
}
