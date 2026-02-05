namespace FlotaPojazdów_
{
    public class Osobowy : PojazdSilnikowy
    {
       
        public override string PobierzSzczegoly()
        {
            return $"{IloscMiejsc} miejsc";
        }
    }
}