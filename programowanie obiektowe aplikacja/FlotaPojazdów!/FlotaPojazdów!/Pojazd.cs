using System;

namespace FlotaPojazdów_
{
    public abstract class Pojazd
    {
        public int Id { get; set; }
        public string Typ { get; set; } = "";
        public string Marka { get; set; } = "";
        public string Model { get; set; } = "";
        public int RokProdukcji { get; set; }
        public string VIN { get; set; } = "";
        public string Status { get; set; } = "Wolny";

      
        public abstract string PobierzSzczegoly();
    }
}