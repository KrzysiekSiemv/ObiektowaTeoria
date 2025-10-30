namespace ObiektowaTeoria
{
    // Klasa bazowa
    public class Zwierze
    {
        public virtual void WydajDzwiek()
        {
            Console.WriteLine("Zwierzę wydaje dźwięk.");
        }
    }
    
    // Klasa pochodna
    public class Kot : Zwierze
    {
        public override void WydajDzwiek()
        {
            Console.WriteLine("Miau");
        }
    }
}