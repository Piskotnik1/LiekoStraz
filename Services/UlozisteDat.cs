using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;
using LiekoStraz.Models;

namespace LiekoStraz.Services
{
    // Stará sa o uloženie a načítanie dát do súboru, aby sa po zatvorení programu nič nestratilo.
    // Dáta ukladáme ako XML do priečinka %AppData%\LiekoStraz\data.xml.
    public static class UlozisteDat
    {
        private static readonly string Priecinok =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "LiekoStraz");

        public static readonly string Cesta = Path.Combine(Priecinok, "data.xml");

        // XmlSerializer vie celý objekt UlozeneData (aj so zoznamami) zapísať do XML a späť.
        private static readonly XmlSerializer Serializer = new XmlSerializer(typeof(UlozeneData));

        // Načíta dáta zo súboru.
        // prvySpustenie = true, ak súbor ešte neexistuje (program beží prvýkrát).
        // chyba = text chyby, ak bol súbor poškodený (inak null).
        public static UlozeneData Nacitaj(out bool prvySpustenie, out string chyba)
        {
            prvySpustenie = false;
            chyba = null;

            if (!File.Exists(Cesta))
            {
                prvySpustenie = true;
                return new UlozeneData();
            }

            try
            {
                UlozeneData data;
                using (StreamReader citac = new StreamReader(Cesta, Encoding.UTF8))
                {
                    data = (UlozeneData)Serializer.Deserialize(citac);
                }
                return Oprav(data);
            }
            catch (Exception ex)
            {
                // Poškodený súbor nezmažeme – premenujeme ho, aby sa dal prípadne obnoviť.
                try
                {
                    string zaloha = Path.Combine(Priecinok, "data.poskodene-" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".xml");
                    File.Move(Cesta, zaloha);
                    chyba = "Súbor s dátami bol poškodený (" + ex.Message + ").\n" +
                            "Bol odložený ako:\n" + zaloha + "\nAplikácia začína bez uložených liekov.";
                }
                catch (Exception ex2)
                {
                    chyba = "Súbor s dátami sa nepodarilo načítať: " + ex2.Message;
                }
                return new UlozeneData();
            }
        }

        // Doplní chýbajúce časti a odstráni nezmyselné údaje (napr. z ručne upraveného súboru).
        private static UlozeneData Oprav(UlozeneData data)
        {
            if (data == null) data = new UlozeneData();
            if (data.Lieky == null) data.Lieky = new List<Liek>();
            if (data.Zaznamy == null) data.Zaznamy = new List<ZaznamDavky>();
            if (data.Pacient == null) data.Pacient = new Pacient();
            if (data.ToleranciaMin < 15 || data.ToleranciaMin > 240) data.ToleranciaMin = 60;

            data.Lieky.RemoveAll(l => l == null || string.IsNullOrWhiteSpace(l.Nazov));
            foreach (Liek l in data.Lieky)
            {
                if (l.Casy == null) l.Casy = new List<int>();
                if (l.Dni == null) l.Dni = new List<DayOfWeek>();
                if (l.Latka == null) l.Latka = "";
                l.Casy.RemoveAll(c => c < 0 || c >= 24 * 60);
                if (l.Zasoba < 0) l.Zasoba = 0;
            }
            data.Zaznamy.RemoveAll(z => z == null);
            return data;
        }

        // Uloží dáta. Najprv do dočasného súboru a až potom ním nahradí pôvodný,
        // takže ak by program spadol uprostred zápisu, staré dáta zostanú celé.
        // Vracia null, ak sa všetko podarilo, inak text chyby.
        public static string Uloz(UlozeneData data)
        {
            try
            {
                Directory.CreateDirectory(Priecinok);
                string docasny = Cesta + ".tmp";
                using (StreamWriter zapisovac = new StreamWriter(docasny, false, new UTF8Encoding(false)))
                {
                    Serializer.Serialize(zapisovac, data);
                }

                if (File.Exists(Cesta))
                {
                    File.Replace(docasny, Cesta, null);
                }
                else
                {
                    File.Move(docasny, Cesta);
                }
                return null;
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }
    }
}
