namespace AP2.II.W2022.A1_2Console
{
    public class Mitarbeiter
    {
        double Gehalt;

        public Mitarbeiter()
        {
            Random random = new();
            Gehalt = (random.NextDouble() * 1500) + 1500;
        }

        public double getGehalt() 
        { 
            return Gehalt; 
        }

        public override string ToString()
        {
            return $"{nameof(Gehalt)}: {Gehalt:C2}";
        }
    }
}
