using System;
using System.Globalization;
using System.Text;

namespace LiekoStraz.Services
{
    // Pomocné funkcie na prácu s textom.
    public static class TextPomocnik
    {
        // Odstráni diakritiku, medzery na okrajoch a zmení písmená na malé: „ Ibuprofén “ -> „ibuprofen“.
        // Vďaka tomu aplikácia spozná liek aj vtedy, keď ho používateľ napíše bez mäkčeňov
        // alebo veľkými písmenami.
        public static string Normalizuj(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
            {
                return "";
            }

            // FormD rozloží napr. „é“ na „e“ + samostatnú čiarku, ktorú potom vynecháme.
            string rozlozeny = text.Trim().Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder(rozlozeny.Length);
            foreach (char c in rozlozeny)
            {
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC).ToLowerInvariant();
        }

        // Slovenské skloňovanie slova „deň“: 1 deň, 2 dni, 5 dní.
        public static string Dni(int pocet)
        {
            int n = Math.Abs(pocet);
            if (n == 1) return pocet + " deň";
            if (n >= 2 && n <= 4) return pocet + " dni";
            return pocet + " dní";
        }

        // Koľko zostáva do udalosti, napr. „o 45 min“ alebo „o 2 h 10 min“.
        public static string ZostavaCas(TimeSpan zostava)
        {
            int minuty = (int)Math.Ceiling(zostava.TotalMinutes);
            if (minuty <= 0) return "teraz";
            if (minuty < 60) return "o " + minuty + " min";
            int hodiny = minuty / 60;
            int zvysok = minuty % 60;
            return "o " + hodiny + " h" + (zvysok > 0 ? " " + zvysok + " min" : "");
        }
    }
}
