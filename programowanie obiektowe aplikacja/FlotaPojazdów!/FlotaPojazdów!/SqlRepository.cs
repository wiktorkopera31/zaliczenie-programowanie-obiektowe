using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace FlotaPojazdów_
{
    public class SqlRepository
    {
        private string connString = @"Server=WIKTOR\SQLEXPRESS;Database=FlotaPojazdow;Trusted_Connection=True;";

        public List<Pojazd> PobierzWszystko()
        {
            List<Pojazd> lista = new List<Pojazd>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT * FROM Pojazdy ORDER BY Id", conn);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string typ = r["TypPojazdu"].ToString();
                        Pojazd p;

                        if (typ == "Ciezarowy" || typ == "Naczepa" || typ == "Dostawczy")
                        {
                            p = new Ciezarowy();
                            ((Ciezarowy)p).Ladownosc_kg = r["Ladownosc_kg"] != DBNull.Value ? (int)r["Ladownosc_kg"] : 0;
                            ((Ciezarowy)p).IloscMiejsc = r["IloscMiejsc"] != DBNull.Value ? (int)r["IloscMiejsc"] : 0;
                        }
                        else if (typ == "Przyczepa")
                        {
                            p = new PojazdBezsilnikowy();
                            ((PojazdBezsilnikowy)p).Ladownosc_kg = r["Ladownosc_kg"] != DBNull.Value ? (int)r["Ladownosc_kg"] : 0;
                        }
                        else
                        {
                            p = new Osobowy();
                            ((Osobowy)p).IloscMiejsc = r["IloscMiejsc"] != DBNull.Value ? (int)r["IloscMiejsc"] : 0;
                        }

                        p.Id = (int)r["Id"];
                        p.Typ = typ;
                        p.Marka = r["Marka"].ToString();
                        p.Model = r["Model"].ToString();
                        p.RokProdukcji = r["RokProdukcji"] != DBNull.Value ? (int)r["RokProdukcji"] : 0;
                        p.VIN = r["NumerVIN"].ToString();
                        p.Status = r["Status"].ToString();

                        lista.Add(p);
                    }
                }
            }
            return lista;
        }

        private int PobierzNajnizszeWolneId(SqlConnection conn)
        {
            string sql = @"IF NOT EXISTS (SELECT 1 FROM Pojazdy WHERE Id = 1) SELECT 1 ELSE SELECT MIN(t1.Id + 1) FROM Pojazdy t1 WHERE NOT EXISTS (SELECT 1 FROM Pojazdy t2 WHERE t2.Id = t1.Id + 1)";
            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 1;
            }
        }

        public void Dodaj(string t, string ma, string mo, int r, string v, int mi, int l, string s)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                int wolneId = PobierzNajnizszeWolneId(conn);

                string sql = "SET IDENTITY_INSERT Pojazdy ON; INSERT INTO Pojazdy (Id, TypPojazdu, Marka, Model, RokProdukcji, NumerVIN, IloscMiejsc, Ladownosc_kg, Status) VALUES (@id, @t, @ma, @mo, @r, @v, @mi, @l, @s); SET IDENTITY_INSERT Pojazdy OFF;";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@id", wolneId);
                    cmd.Parameters.AddWithValue("@t", t);
                    cmd.Parameters.AddWithValue("@ma", ma);
                    cmd.Parameters.AddWithValue("@mo", mo);
                    cmd.Parameters.AddWithValue("@r", r);
                    cmd.Parameters.AddWithValue("@v", v);
                    cmd.Parameters.AddWithValue("@mi", mi);
                    cmd.Parameters.AddWithValue("@l", l);
                    cmd.Parameters.AddWithValue("@s", s);

                    try
                    {
                        cmd.ExecuteNonQuery();
                    }
                    catch (SqlException ex)
                    {
                        if (ex.Number == 2627 || ex.Number == 2601) throw new Exception($"BŁĄD: Pojazd z numerem VIN {v} już istnieje!");
                        else throw;
                    }
                }
            }
        }

        public void Edytuj(int id, string kolumna, object wartosc)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand($"UPDATE Pojazdy SET {kolumna} = @v WHERE Id = @id", conn);
                cmd.Parameters.AddWithValue("@v", wartosc);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void UsunZBazy(int id)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "DELETE FROM HistoriaSerwisowa WHERE PojazdId = @id; DELETE FROM Pojazdy WHERE Id = @id;";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        public void DodajSerwis(int pojazdId, string opis, decimal koszt, int przebieg, DateTime data)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "INSERT INTO HistoriaSerwisowa (PojazdId, OpisNaprawy, Koszt, Przebieg, DataSerwisu) VALUES (@id, @o, @k, @p, @d)";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", pojazdId);
                cmd.Parameters.AddWithValue("@o", opis);
                cmd.Parameters.AddWithValue("@k", koszt);
                cmd.Parameters.AddWithValue("@p", przebieg);
                cmd.Parameters.AddWithValue("@d", data);
                cmd.ExecuteNonQuery();
            }
        }

        public List<string> PobierzHistoriePojazdu(int pojazdId)
        {
            List<string> historia = new List<string>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "SELECT SerwisId, DataSerwisu, OpisNaprawy, Koszt, Przebieg FROM HistoriaSerwisowa WHERE PojazdId = @id ORDER BY DataSerwisu DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@id", pojazdId);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        historia.Add($"ID WPISU:{r["SerwisId"]} | {Convert.ToDateTime(r["DataSerwisu"]):yyyy-MM-dd} | {r["Koszt"]} zł | {r["OpisNaprawy"]}");
                    }
                }
            }
            return historia;
        }

        public Dictionary<string, List<string>> PobierzWszystkieSerwisyGrupowane()
        {
            var grupy = new Dictionary<string, List<string>>();
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = @"SELECT P.Marka, P.Model, P.NumerVIN, S.DataSerwisu, S.OpisNaprawy, S.Koszt, S.Przebieg FROM HistoriaSerwisowa S JOIN Pojazdy P ON S.PojazdId = P.Id ORDER BY P.Marka, S.DataSerwisu DESC";
                SqlCommand cmd = new SqlCommand(sql, conn);
                using (SqlDataReader r = cmd.ExecuteReader())
                {
                    while (r.Read())
                    {
                        string klucz = $"{r["Marka"]} {r["Model"]} (VIN: {r["NumerVIN"]})";
                        if (!grupy.ContainsKey(klucz)) grupy[klucz] = new List<string>();
                        string data = Convert.ToDateTime(r["DataSerwisu"]).ToShortDateString();
                        grupy[klucz].Add($"{data} | {r["Przebieg"],8} km | {r["Koszt"],10} zł | {r["OpisNaprawy"]}");
                    }
                }
            }
            return grupy;
        }

        public void EdytujSerwis(int sId, string o, decimal k, int p, DateTime d)
        {
            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                string sql = "UPDATE HistoriaSerwisowa SET OpisNaprawy=@o, Koszt=@k, Przebieg=@p, DataSerwisu=@d WHERE SerwisId=@id";
                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@o", o); cmd.Parameters.AddWithValue("@k", k);
                cmd.Parameters.AddWithValue("@p", p); cmd.Parameters.AddWithValue("@d", d);
                cmd.Parameters.AddWithValue("@id", sId);
                cmd.ExecuteNonQuery();
            }
        }
    }
}