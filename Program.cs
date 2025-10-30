namespace ObiektowaTeoria
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // Tworzenie obiektu klasy Samochod
            Samochod samochod = new Samochod();
            samochod.Marka = "Renualt";
            samochod.RokProdukcji = 2007;

            // Wywołanie metody uruchomienia silnika
            samochod.UruchomSilnik();
            samochod.UruchomSilnik();   // Próba ponownego uruchomienia silnika

            Zwierze zwierze = new Kot();
            zwierze.WydajDzwiek();      // Wywołanie metody przesłoniętej

            // Tworzenie obiektów klasy Pracownik przy użyciu różnych konstruktorów
            Pracownik pracownik1 = new("Jan");
            Pracownik pracownik2 = new("Anna", "Kowalska");
        }
    }
}