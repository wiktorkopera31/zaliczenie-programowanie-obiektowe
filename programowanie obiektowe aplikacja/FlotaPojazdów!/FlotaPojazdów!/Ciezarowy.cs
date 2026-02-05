namespace FlotaPojazdów_
{
    public class Ciezarowy : PojazdSilnikowy
    {
        public int Ladownosc_kg { get; set; }

        
        public override string PobierzSzczegoly()
        {
            return $"{Ladownosc_kg}kg ład., {IloscMiejsc} miejsc";
        }
    }
}