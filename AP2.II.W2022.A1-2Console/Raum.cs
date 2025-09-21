namespace AP2.II.W2022.A1_2Console
{
    public class Raum
    {
        int Belegung;

        public Raum()
        {
            Random random = new();
            Belegung = random.Next(30);
        }

        public int GetBelegung()
        {
            return Belegung;
        }

        public override string ToString()
        {
            return $"{nameof(Belegung)}: {Belegung}";
        }
    }
}
