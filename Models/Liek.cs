using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Xml.Serialization;

namespace LiekoStraz.Models
{
    // Ako sa má liek užívať vzhľadom na jedlo.
    public enum PokynJedlo
    {
        Kedykolvek,
        Nalacno,
        PredJedlom,
        SJedlom
    }

    // Jeden liek, ktorý pacient pravidelne užíva.
    public class Liek
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        // Názov z krabičky, napr. „Ibalgin 400“.
        public string Nazov { get; set; } = "";

        // Účinná látka, napr. „ibuprofén“. Podľa nej kontrolujeme interakcie.
        public string Latka { get; set; } = "";

        // Množstvo účinnej látky v 1 tablete v mg (0 = neuvedené).
        public decimal SilaMg { get; set; }

        // Koľko tabliet sa užije naraz (napr. 1 alebo 0,5).
        public decimal TabletNaDavku { get; set; } = 1;

        // Časy užívania v minútach od polnoci (napr. 8:00 = 480).
        // Pozor: zoznamy necháme pri vytvorení prázdne – XmlSerializer by pri načítaní
        // pridal uložené položky k predvoleným a vznikli by duplikáty.
        public List<int> Casy { get; set; } = new List<int>();

        // Dni v týždni, kedy sa liek užíva.
        public List<DayOfWeek> Dni { get; set; } = new List<DayOfWeek>();

        public PokynJedlo Jedlo { get; set; } = PokynJedlo.Kedykolvek;

        // Koľko tabliet zostáva doma.
        public decimal Zasoba { get; set; }

        // Farba tabletky (ako číslo ARGB, lebo Color sa do XML uložiť nedá).
        public int FarbaArgb { get; set; } = Color.White.ToArgb();

        // Od kedy platí aktuálny rozpis. Dávky naplánované skôr (v deň pridania alebo úpravy)
        // sa nepočítajú ako vynechané.
        public DateTime PlatneOd { get; set; } = DateTime.Now;

        [XmlIgnore]
        public Color Farba
        {
            get { return Color.FromArgb(FarbaArgb); }
            set { FarbaArgb = value.ToArgb(); }
        }

        // Či sa liek užíva v daný deň v týždni.
        public bool UzivaVDen(DayOfWeek den)
        {
            return Dni.Contains(den);
        }

        // Priemerný počet tabliet za deň (berie do úvahy aj dni, kedy sa neužíva).
        public decimal TabletDenne()
        {
            return TabletNaDavku * Casy.Count * Dni.Count / 7m;
        }

        // Na koľko dní ešte vystačí zásoba. null = liek sa neužíva pravidelne.
        public int? ZasobaNaDni()
        {
            decimal denne = TabletDenne();
            if (denne <= 0)
            {
                return null;
            }
            return (int)Math.Floor(Zasoba / denne);
        }

        // Najväčšie množstvo látky v mg, ktoré pacient užije za jeden deň.
        public decimal DennaDavkaMg()
        {
            return SilaMg * TabletNaDavku * Casy.Count;
        }

        // Časy ako text, napr. „07:00, 12:00, 19:00“.
        public string CasyText()
        {
            return string.Join(", ", Casy.OrderBy(c => c).Select(CasNaText));
        }

        // Dni ako text: „každý deň“ alebo napr. „Po, St, Pi“.
        public string DniText()
        {
            if (Dni.Count == 7)
            {
                return "každý deň";
            }
            // Zoradíme od pondelka po nedeľu (v .NET je nedeľa prvá, preto ju posunieme na koniec).
            return string.Join(", ", Dni.OrderBy(d => ((int)d + 6) % 7).Select(SkratkaDna));
        }

        public string DavkaText()
        {
            string tablety = TabletNaDavku.ToString("0.#") + " tbl";
            return SilaMg > 0 ? tablety + " (" + SilaMg.ToString("0.#") + " mg)" : tablety;
        }

        public string PokynText()
        {
            switch (Jedlo)
            {
                case PokynJedlo.Nalacno: return "nalačno";
                case PokynJedlo.PredJedlom: return "pred jedlom";
                case PokynJedlo.SJedlom: return "s jedlom";
                default: return "";
            }
        }

        // Prevedie minúty od polnoci na text „HH:mm“.
        public static string CasNaText(int minuty)
        {
            return (minuty / 60).ToString("00") + ":" + (minuty % 60).ToString("00");
        }

        public static string SkratkaDna(DayOfWeek den)
        {
            string[] skratky = { "Ne", "Po", "Ut", "St", "Št", "Pi", "So" };
            return skratky[(int)den];
        }
    }
}
