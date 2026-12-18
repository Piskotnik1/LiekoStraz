using System.Collections.Generic;
using System.Linq;
using LiekoStraz.Models;

namespace LiekoStraz.Services
{
    // Závažnosť upozornenia – podľa nej sa upozornenia zoraďujú a farbia.
    public enum Zavaznost
    {
        Vysoka = 0,
        Stredna = 1,
        Nizka = 2
    }

    // Známa interakcia: ak pacient užíva látku zo skupiny A a zároveň látku zo skupiny B.
    public class Interakcia
    {
        public string[] SkupinaA { get; set; }
        public string[] SkupinaB { get; set; }
        public Zavaznost Zavaznost { get; set; }
        public string Popis { get; set; }
    }

    // Výsledok kontroly – jedno upozornenie, ktoré sa zobrazí používateľovi.
    public class Upozornenie
    {
        public Zavaznost Zavaznost { get; set; }
        public string Nadpis { get; set; }
        public string Text { get; set; }
        public List<Liek> Lieky { get; } = new List<Liek>();

        public string ZavaznostText()
        {
            switch (Zavaznost)
            {
                case Zavaznost.Vysoka: return "VYSOKÉ RIZIKO";
                case Zavaznost.Stredna: return "Stredné riziko";
                default: return "Nízke riziko";
            }
        }
    }

    // Malá zabudovaná databáza: účinné látky, obchodné názvy a známe interakcie.
    // DÔLEŽITÉ: ide o orientačnú kontrolu len pre vybrané, všeobecne známe kombinácie.
    // Nenahrádza lekára ani lekárnika – preto to aplikácia pri každom upozornení pripomína.
    public static class DatabazaLiekov
    {
        // Skupiny látok, ktoré sa v interakciách opakujú.
        private static readonly string[] Nsaid = { "ibuprofén", "diklofenak", "naproxén" };
        private static readonly string[] NsaidAAspirin = { "ibuprofén", "diklofenak", "naproxén", "kyselina acetylsalicylová" };
        private static readonly string[] AceInhibitory = { "enalapril", "ramipril", "perindopril" };
        private static readonly string[] Antidepresiva = { "sertralín", "citalopram", "escitalopram", "fluoxetín" };
        private static readonly string[] Benzodiazepiny = { "alprazolam", "diazepam" };
        private static readonly string[] Nitraty = { "nitroglycerín", "izosorbid-mononitrát" };

        // Zoznam účinných látok pre výber v ComboBoxe.
        public static readonly string[] Latky =
        {
            "alprazolam", "amlodipín", "atorvastatín", "bisoprolol", "ciprofloxacín", "citalopram",
            "diazepam", "diklofenak", "draslík", "enalapril", "escitalopram", "fluoxetín", "horčík",
            "ibuprofén", "izosorbid-mononitrát", "klaritromycín", "klopidogrel", "kyselina acetylsalicylová",
            "levotyroxín", "metformín", "naproxén", "nitroglycerín", "omeprazol", "paracetamol",
            "perindopril", "ramipril", "sertralín", "sildenafil", "simvastatín", "spironolaktón",
            "tramadol", "vápnik", "warfarín", "železo"
        };

        // Obchodné názvy a ich účinná látka (kľúče sú bez diakritiky a malými písmenami).
        private static readonly Dictionary<string, string> Znacky = new Dictionary<string, string>
        {
            { "ibalgin", "ibuprofén" }, { "nurofen", "ibuprofén" }, { "brufen", "ibuprofén" }, { "ibuprofen", "ibuprofén" },
            { "paralen", "paracetamol" }, { "panadol", "paracetamol" }, { "paracetamol", "paracetamol" },
            { "voltaren", "diklofenak" }, { "diklofenak", "diklofenak" }, { "diclofenac", "diklofenak" },
            { "nalgesin", "naproxén" }, { "naproxen", "naproxén" },
            { "anopyrin", "kyselina acetylsalicylová" }, { "aspirin", "kyselina acetylsalicylová" },
            { "acylpyrin", "kyselina acetylsalicylová" }, { "kyselina acetylsalicylova", "kyselina acetylsalicylová" },
            { "warfarin", "warfarín" },
            { "plavix", "klopidogrel" }, { "trombex", "klopidogrel" }, { "klopidogrel", "klopidogrel" }, { "clopidogrel", "klopidogrel" },
            { "helicid", "omeprazol" }, { "omeprazol", "omeprazol" },
            { "zocor", "simvastatín" }, { "simgal", "simvastatín" }, { "simvastatin", "simvastatín" },
            { "sortis", "atorvastatín" }, { "atoris", "atorvastatín" }, { "atorvastatin", "atorvastatín" },
            { "klacid", "klaritromycín" }, { "fromilid", "klaritromycín" }, { "klaritromycin", "klaritromycín" }, { "clarithromycin", "klaritromycín" },
            { "ciprinol", "ciprofloxacín" }, { "ciphin", "ciprofloxacín" }, { "ciprofloxacin", "ciprofloxacín" },
            { "euthyrox", "levotyroxín" }, { "letrox", "levotyroxín" }, { "levotyroxin", "levotyroxín" }, { "levothyroxin", "levotyroxín" },
            { "calcium", "vápnik" }, { "kalcium", "vápnik" }, { "vapnik", "vápnik" },
            { "magne", "horčík" }, { "magnesium", "horčík" }, { "horcik", "horčík" },
            { "sorbifer", "železo" }, { "tardyferon", "železo" }, { "ferrum", "železo" }, { "zelezo", "železo" },
            { "viagra", "sildenafil" }, { "sildenafil", "sildenafil" },
            { "nitromint", "nitroglycerín" }, { "nitroglycerin", "nitroglycerín" },
            { "monosan", "izosorbid-mononitrát" }, { "izosorbid", "izosorbid-mononitrát" },
            { "tramal", "tramadol" }, { "tramadol", "tramadol" },
            { "zoloft", "sertralín" }, { "asentra", "sertralín" }, { "sertralin", "sertralín" },
            { "cipralex", "escitalopram" }, { "escitalopram", "escitalopram" }, { "citalopram", "citalopram" },
            { "prozac", "fluoxetín" }, { "deprex", "fluoxetín" }, { "fluoxetin", "fluoxetín" },
            { "xanax", "alprazolam" }, { "neurol", "alprazolam" }, { "frontin", "alprazolam" }, { "alprazolam", "alprazolam" },
            { "apaurin", "diazepam" }, { "diazepam", "diazepam" },
            { "enap", "enalapril" }, { "enalapril", "enalapril" },
            { "tritace", "ramipril" }, { "ramipril", "ramipril" },
            { "prestarium", "perindopril" }, { "perindopril", "perindopril" },
            { "verospiron", "spironolaktón" }, { "spironolakton", "spironolaktón" }, { "spironolacton", "spironolaktón" },
            { "kalium", "draslík" }, { "draslik", "draslík" },
            { "metformin", "metformín" }, { "glucophage", "metformín" }, { "siofor", "metformín" },
            { "amlodipin", "amlodipín" }, { "norvasc", "amlodipín" },
            { "concor", "bisoprolol" }, { "bisoprolol", "bisoprolol" }
        };

        // Bežne uvádzané maximálne denné množstvá pre dospelých (pri voľnopredajnom užívaní).
        private static readonly Dictionary<string, decimal> DenneLimityMg = new Dictionary<string, decimal>
        {
            { "paracetamol", 4000m },
            { "ibuprofén", 1200m }
        };

        // Zoznam známych interakcií.
        private static readonly List<Interakcia> Interakcie = new List<Interakcia>
        {
            new Interakcia { SkupinaA = new[] { "warfarín" }, SkupinaB = NsaidAAspirin, Zavaznost = Zavaznost.Vysoka,
                Popis = "Lieky proti bolesti a zápalu (alebo aspirín) spolu s warfarínom výrazne zvyšujú riziko krvácania." },
            new Interakcia { SkupinaA = new[] { "warfarín" }, SkupinaB = new[] { "klaritromycín", "ciprofloxacín" }, Zavaznost = Zavaznost.Stredna,
                Popis = "Antibiotikum môže zosilniť účinok warfarínu a zvýšiť riziko krvácania. Lekár zvyčajne odporučí kontrolu zrážanlivosti (INR)." },
            new Interakcia { SkupinaA = new[] { "klopidogrel" }, SkupinaB = Nsaid, Zavaznost = Zavaznost.Stredna,
                Popis = "Kombinácia zvyšuje riziko krvácania, najmä do žalúdka." },
            new Interakcia { SkupinaA = new[] { "klopidogrel" }, SkupinaB = new[] { "omeprazol" }, Zavaznost = Zavaznost.Stredna,
                Popis = "Omeprazol môže oslabiť účinok klopidogrelu (ochrana pred zrazeninami)." },
            new Interakcia { SkupinaA = Nsaid, SkupinaB = NsaidAAspirin, Zavaznost = Zavaznost.Stredna,
                Popis = "Dva lieky z rovnakej skupiny (proti bolesti a zápalu) zvyšujú riziko vredov a krvácania do žalúdka. Ibuprofén môže navyše oslabiť ochranný účinok aspirínu na srdce." },
            new Interakcia { SkupinaA = new[] { "simvastatín" }, SkupinaB = new[] { "klaritromycín" }, Zavaznost = Zavaznost.Vysoka,
                Popis = "Klaritromycín zvyšuje hladinu simvastatínu – hrozí vážne poškodenie svalov (rabdomyolýza)." },
            new Interakcia { SkupinaA = new[] { "atorvastatín" }, SkupinaB = new[] { "klaritromycín" }, Zavaznost = Zavaznost.Stredna,
                Popis = "Klaritromycín zvyšuje hladinu atorvastatínu – riziko bolesti a poškodenia svalov." },
            new Interakcia { SkupinaA = new[] { "sildenafil" }, SkupinaB = Nitraty, Zavaznost = Zavaznost.Vysoka,
                Popis = "Kombinácia môže spôsobiť nebezpečný pokles krvného tlaku. Tieto lieky sa spolu nesmú užívať." },
            new Interakcia { SkupinaA = new[] { "tramadol" }, SkupinaB = Antidepresiva, Zavaznost = Zavaznost.Vysoka,
                Popis = "Riziko serotonínového syndrómu (nepokoj, triaška, horúčka, kŕče)." },
            new Interakcia { SkupinaA = new[] { "tramadol" }, SkupinaB = Benzodiazepiny, Zavaznost = Zavaznost.Vysoka,
                Popis = "Obe látky tlmia centrálnu nervovú sústavu – riziko silnej ospalosti a útlmu dýchania." },
            new Interakcia { SkupinaA = new[] { "levotyroxín" }, SkupinaB = new[] { "vápnik", "železo" }, Zavaznost = Zavaznost.Nizka,
                Popis = "Vápnik a železo znižujú vstrebávanie levotyroxínu. Užívajte ich s odstupom aspoň 4 hodín." },
            new Interakcia { SkupinaA = new[] { "ciprofloxacín" }, SkupinaB = new[] { "vápnik", "horčík", "železo" }, Zavaznost = Zavaznost.Stredna,
                Popis = "Minerály znižujú vstrebávanie antibiotika, ktoré potom nemusí účinkovať. Ciprofloxacín užite 2 hodiny pred nimi alebo 6 hodín po nich." },
            new Interakcia { SkupinaA = AceInhibitory, SkupinaB = new[] { "spironolaktón", "draslík" }, Zavaznost = Zavaznost.Stredna,
                Popis = "Riziko vysokej hladiny draslíka v krvi. Lekár by mal hladinu draslíka pravidelne kontrolovať." },
            new Interakcia { SkupinaA = new[] { "spironolaktón" }, SkupinaB = new[] { "draslík" }, Zavaznost = Zavaznost.Vysoka,
                Popis = "Spironolaktón zadržiava draslík v tele – doplnok draslíka môže viesť k nebezpečne vysokej hladine." },
            new Interakcia { SkupinaA = AceInhibitory, SkupinaB = Nsaid, Zavaznost = Zavaznost.Stredna,
                Popis = "Lieky proti bolesti a zápalu oslabujú účinok liekov na tlak a zaťažujú obličky." },
        };

        // Kľúče obchodných názvov zoradené od najdlhšieho, aby „escitalopram“ vyhral nad „citalopram“.
        private static readonly List<string> ZnackyPodlaDlzky = Znacky.Keys.OrderByDescending(k => k.Length).ToList();

        // Skúsi z názvu lieku (napr. „Ibalgin 400“) zistiť účinnú látku. Ak ju nepozná, vráti null.
        public static string Rozpoznaj(string nazovLieku)
        {
            string n = TextPomocnik.Normalizuj(nazovLieku);
            if (n.Length < 3)
            {
                return null;
            }
            foreach (string znacka in ZnackyPodlaDlzky)
            {
                if (n.Contains(znacka))
                {
                    return Znacky[znacka];
                }
            }
            return null;
        }

        // Či je látka v skupine (porovnáva sa bez diakritiky).
        private static bool JeVSkupine(string latka, string[] skupina)
        {
            return skupina.Any(s => TextPomocnik.Normalizuj(s) == latka);
        }

        // Skontroluje všetky lieky pacienta a vráti zoznam upozornení zoradený od najzávažnejšieho.
        public static List<Upozornenie> Skontroluj(List<Liek> lieky)
        {
            List<Upozornenie> vysledok = new List<Upozornenie>();

            // 1. Dvojice liekov: rovnaká látka (predávkovanie) alebo známa interakcia.
            for (int i = 0; i < lieky.Count; i++)
            {
                for (int j = i + 1; j < lieky.Count; j++)
                {
                    Liek a = lieky[i];
                    Liek b = lieky[j];
                    string la = TextPomocnik.Normalizuj(a.Latka);
                    string lb = TextPomocnik.Normalizuj(b.Latka);
                    if (la.Length == 0 || lb.Length == 0)
                    {
                        continue;
                    }

                    if (la == lb)
                    {
                        Upozornenie u = new Upozornenie
                        {
                            Zavaznost = Zavaznost.Vysoka,
                            Nadpis = a.Nazov + " + " + b.Nazov,
                            Text = "Oba lieky obsahujú rovnakú účinnú látku (" + a.Latka + "). " +
                                   "Pri súčasnom užívaní hrozí predávkovanie."
                        };
                        u.Lieky.Add(a);
                        u.Lieky.Add(b);
                        vysledok.Add(u);
                        continue;
                    }

                    foreach (Interakcia inter in Interakcie)
                    {
                        bool zhoda = (JeVSkupine(la, inter.SkupinaA) && JeVSkupine(lb, inter.SkupinaB)) ||
                                     (JeVSkupine(lb, inter.SkupinaA) && JeVSkupine(la, inter.SkupinaB));
                        if (zhoda)
                        {
                            Upozornenie u = new Upozornenie
                            {
                                Zavaznost = inter.Zavaznost,
                                Nadpis = a.Nazov + " + " + b.Nazov,
                                Text = inter.Popis
                            };
                            u.Lieky.Add(a);
                            u.Lieky.Add(b);
                            vysledok.Add(u);
                            break;   // jedna dvojica liekov = jedno upozornenie
                        }
                    }
                }
            }

            // 2. Prekročenie bežného denného maxima (súčet zo všetkých liekov s rovnakou látkou).
            foreach (KeyValuePair<string, decimal> limit in DenneLimityMg)
            {
                List<Liek> sLatkou = lieky
                    .Where(l => TextPomocnik.Normalizuj(l.Latka) == TextPomocnik.Normalizuj(limit.Key) && l.SilaMg > 0)
                    .ToList();
                decimal spolu = sLatkou.Sum(l => l.DennaDavkaMg());
                if (spolu > limit.Value)
                {
                    Upozornenie u = new Upozornenie
                    {
                        Zavaznost = Zavaznost.Vysoka,
                        Nadpis = "Príliš vysoká denná dávka: " + limit.Key,
                        Text = "Podľa rozpisu môžete za deň užiť až " + spolu.ToString("0") + " mg, " +
                               "čo je viac ako bežne uvádzané maximum " + limit.Value.ToString("0") + " mg pre dospelých. " +
                               "Overte si dávkovanie u lekára."
                    };
                    u.Lieky.AddRange(sLatkou);
                    vysledok.Add(u);
                }
            }

            return vysledok.OrderBy(u => u.Zavaznost).ToList();
        }
    }
}
