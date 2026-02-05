using System.Collections.Generic;
using System.IO;
using System.Text;

namespace FlotaPojazdów_
{
    public class FileRepository
    {
        public void ZapiszRaportFloty(List<Pojazd> flota, string sciezka)
        {
            using (StreamWriter sw = new StreamWriter(sciezka, false, Encoding.UTF8))
            {
                sw.WriteLine("RAPORT FLOTY");
                foreach (var p in flota)
                {
                    
                    sw.WriteLine($"{p.Id} | {p.Marka} {p.Model} | {p.VIN} | {p.Status}");
                }
            }
        }
    }
}