namespace FlotaPojazdów_
{
    public class PojazdBezsilnikowy : Pojazd
    {
        public int Ladownosc_kg { get; set; }

        
        public override string PobierzSzczegoly()
        {
            return $"{Ladownosc_kg}kg ładowności";
        }
    }
}