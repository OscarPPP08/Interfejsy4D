using Interfejsy4D;

DrukarkaLaserowa drukarkaLas = new DrukarkaLaserowa();

drukarkaLas.Drukowanie("tresc bla bla bla");
drukarkaLas.DrukowanieStronyDomyslnej();
drukarkaLas.UstawienieAdresuIp("192.205.111.111");
Console.WriteLine(drukarkaLas.WyswietlenieAdresuIp());