using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using System.Globalization;
using System.Linq;
using System.Media;
using System.Runtime.InteropServices;
using System.Windows.Forms;
using LiekoStraz.Models;
using LiekoStraz.Services;

namespace LiekoStraz
{
    // Hlavné okno aplikácie LiekoStráž.
    // Rozloženie ovládacích prvkov je v súbore Form1.Designer.cs,
    // tu je všetka logika – čo sa stane, keď používateľ niečo urobí.
    public partial class Form1 : Form
    {
        // ------------------------------------------------------------------
        //  Stav aplikácie
        // ------------------------------------------------------------------

        private static readonly CultureInfo Sk = new CultureInfo("sk-SK");

        // Ako často (v minútach) opakovať pripomienku, kým pacient liek neužije.
        private const int OpakovaniePripomienkyMin = 15;

        // Pri koľkých dňoch zásoby upozorniť, že liek dochádza.
        private const int MalaZasobaDni = 7;

        // Farby riadkov (definované v triede Vzhlad).
        private static readonly Color FarbaUzite = Vzhlad.RiadokUzite;
        private static readonly Color FarbaVynechane = Vzhlad.RiadokVynechane;
        private static readonly Color FarbaTeraz = Vzhlad.RiadokTeraz;
        private static readonly Color FarbaMalaZasoba = Vzhlad.RiadokMalaZasoba;

        // Ikony bočného menu z písma „Segoe MDL2 Assets“, ktoré je vo Windows 10 a 11.
        private static readonly string[] IkonyMenu = { "\uE80F", "\uE95E", "\uE81C", "\uE77B" };
        private Font pismoIkon;
        private int dnesUzite;        // pre krúžok v bočnom paneli
        private int dnesSpolu;

        private UlozeneData data;                  // všetky lieky, záznamy a nastavenia
        private Guid? upravovaneId;                // liek, ktorý práve upravujeme (null = pridávame nový)
        private readonly List<int> pracovneCasy = new List<int>();   // časy vo formulári (minúty od polnoci)
        private Color zvolenaFarba = Color.White;  // farba tabletky vo formulári
        private bool nacitavam;                    // true počas načítania – vtedy ignorujeme udalosti nastavení
        private bool plnimDnes;                    // true, keď kód plní zoznam „Dnes“ (nie používateľ)
        private bool menimProgramovo;              // true, keď hodnoty formulára nastavuje kód
        private bool latkaAutomaticky = true;      // či účinnú látku doplnila aplikácia (vtedy ju smie prepísať)
        private bool ukoncit;                      // true = zavrieť bez otázky (menu Koniec)
        private bool infoOListeZobrazene;
        private DateTime aktualnyDen = DateTime.Today;
        private DateTime poslednaKontrolaZasob = DateTime.MinValue;
        private int poslednyPocetVynechanych = -1;
        private readonly Dictionary<Guid, DateTime> poslednePripomenutie = new Dictionary<Guid, DateTime>();
        private Icon ikona;

        // Stav tlače (tlač môže mať viac strán, preto si pamätáme, kde sme skončili).
        private List<Liek> tlacLieky;
        private List<Upozornenie> tlacUpozornenia;
        private int tlacIndexLieku;
        private int tlacIndexUpozornenia;
        private int tlacStrana;

        public Form1()
        {
            InitializeComponent();

            // Ikonu (tyrkysová kapsula) nakreslíme v kóde, aby projekt nepotreboval súbor .ico.
            ikona = VytvorIkonu();
            Icon = ikona;
            notifyIcon.Icon = ikona;
        }

        // ------------------------------------------------------------------
        //  Spustenie a zatvorenie
        // ------------------------------------------------------------------

        private void Form1_Load(object sender, EventArgs e)
        {
            nacitavam = true;

            // 1. Načítame uložené dáta.
            bool prvySpustenie;
            string chyba;
            data = UlozisteDat.Nacitaj(out prvySpustenie, out chyba);
            if (chyba != null)
            {
                MessageBox.Show(chyba, "Problém s dátami", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }

            // 2. Nastavenia a údaje pacienta prenesieme do ovládacích prvkov.
            chkZvuk.Checked = data.Zvuk;
            numTolerancia.Value = Obmedz(data.ToleranciaMin, (int)numTolerancia.Minimum, (int)numTolerancia.Maximum);
            ZobrazPacienta();
            cmbLatka.Items.AddRange(DatabazaLiekov.Latky);

            // 3. Vzhľad, ktorý sa nedá nastaviť v návrhári.
            NastavVzhlad();

            nacitavam = false;
            VycistiFormular();

            // 4. Pri prvom spustení ponúkneme ukážkové dáta.
            if (prvySpustenie)
            {
                DialogResult odpoved = MessageBox.Show(
                    "Vitajte v aplikácii LiekoStráž!\n\n" +
                    "Aplikácia pripomína, kedy užiť ktorý liek, kontroluje nebezpečné kombinácie liekov, " +
                    "stráži zásoby a vytlačí kartu liekov pre lekára či záchranárov.\n\n" +
                    "Chcete načítať ukážkové dáta, aby ste si všetko mohli hneď vyskúšať?",
                    "Vitajte", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (odpoved == DialogResult.Yes)
                {
                    PridajUkazkoveData();
                }
                else
                {
                    tabControl.SelectedTab = tabLieky;
                }
            }

            ZabezpecDnesneZaznamy();
            Uloz();
            ObnovVsetko();
            SkontrolujPripomienky();
            SkontrolujZasoby(true);
            timerPripomienky.Start();
        }

        // Zavretie okna: pripomienky fungujú len vtedy, keď aplikácia beží, preto ponúkneme lištu.
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (!ukoncit && e.CloseReason == CloseReason.UserClosing && data.Lieky.Count > 0)
            {
                DialogResult odpoved = MessageBox.Show(
                    "Ak aplikáciu zavriete, nebude vám pripomínať lieky.\n\n" +
                    "Áno – skryť ju do lišty (pripomienky budú fungovať)\n" +
                    "Nie – úplne ju zavrieť",
                    "Zavrieť LiekoStráž?", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                if (odpoved == DialogResult.Cancel)
                {
                    e.Cancel = true;
                    return;
                }
                if (odpoved == DialogResult.Yes)
                {
                    e.Cancel = true;
                    SkryDoListy();
                    return;
                }
            }

            timerPripomienky.Stop();
            Uloz();
            // Bez skrytia by ikona zostala v lište „visieť“, kým na ňu používateľ neprejde myšou.
            notifyIcon.Visible = false;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized && data != null)
            {
                SkryDoListy();
            }
            else if (data != null && tabControl.SelectedTab == tabHistoria)
            {
                UsporiadajHistoriu();   // pri zväčšení okna sa karty v histórii prispôsobia
            }
        }

        // Skryje okno – aplikácia beží ďalej a pripomína lieky bublinami pri hodinách.
        private void SkryDoListy()
        {
            Hide();
            if (!infoOListeZobrazene)
            {
                notifyIcon.ShowBalloonTip(5000, "LiekoStráž stráži ďalej",
                    "Aplikácia beží v lište pri hodinách a pripomenie vám lieky. Okno otvoríte dvojklikom na ikonu.",
                    ToolTipIcon.Info);
                infoOListeZobrazene = true;
            }
        }

        // Dvojklik na ikonu v lište (alebo klik na bublinu) okno znova zobrazí na karte „Dnes“.
        private void notifyIcon_DoubleClick(object sender, EventArgs e)
        {
            Show();
            WindowState = FormWindowState.Normal;
            tabControl.SelectedTab = tabDnes;
            Activate();
        }

        // ------------------------------------------------------------------
        //  Časovač a pripomienky
        // ------------------------------------------------------------------

        // Beží každých 15 sekúnd: aktualizuje odpočet, pripomína dávky a o polnoci pripraví nový deň.
        private void timerPripomienky_Tick(object sender, EventArgs e)
        {
            if (DateTime.Today != aktualnyDen)
            {
                aktualnyDen = DateTime.Today;
                poslednePripomenutie.Clear();
                ZabezpecDnesneZaznamy();
                Uloz();
                ObnovVsetko();
                SkontrolujZasoby(true);
            }
            else
            {
                AktualizujStavyDnes();

                // Históriu prekreslíme len vtedy, keď niektorá dávka práve prešla do stavu „vynechaná“.
                int vynechane = data.Zaznamy.Count(z => z.JeVynechana(DateTime.Now, data.ToleranciaMin));
                if (vynechane != poslednyPocetVynechanych)
                {
                    ObnovHistoriu();
                }
            }
            SkontrolujPripomienky();
        }

        // Ukáže bublinu s liekmi, ktoré treba užiť práve teraz. Kým liek nie je užitý,
        // pripomienka sa opakuje každých 15 minút (až do hranice, kedy sa dávka berie ako vynechaná).
        private void SkontrolujPripomienky()
        {
            DateTime teraz = DateTime.Now;
            List<ZaznamDavky> naUzitie = data.Zaznamy
                .Where(z => z.Planovane.Date == teraz.Date && !z.Uzite && z.Planovane <= teraz &&
                            !z.JeVynechana(teraz, data.ToleranciaMin))
                .Where(z => !poslednePripomenutie.ContainsKey(z.Id) ||
                            (teraz - poslednePripomenutie[z.Id]).TotalMinutes >= OpakovaniePripomienkyMin)
                .OrderBy(z => z.Planovane)
                .ToList();

            if (naUzitie.Count == 0)
            {
                return;
            }

            List<string> riadky = new List<string>();
            foreach (ZaznamDavky z in naUzitie.Take(4))
            {
                Liek liek = NajdiLiek(z.LiekId);
                string pokyn = liek != null && liek.PokynText().Length > 0 ? ", " + liek.PokynText() : "";
                riadky.Add(z.Planovane.ToString("HH:mm") + "  " + z.NazovLieku + " – " + z.Tablety.ToString("0.##") + " tbl" + pokyn);
            }
            if (naUzitie.Count > 4)
            {
                riadky.Add("... a ďalšie (" + (naUzitie.Count - 4) + ")");
            }

            notifyIcon.ShowBalloonTip(10000, "Čas na lieky", string.Join("\n", riadky), ToolTipIcon.Info);
            if (data.Zvuk)
            {
                SystemSounds.Exclamation.Play();
            }
            foreach (ZaznamDavky z in naUzitie)
            {
                poslednePripomenutie[z.Id] = teraz;
            }
        }

        // Raz za deň upozorní na lieky, ktorým dochádza zásoba.
        private void SkontrolujZasoby(bool vynutit)
        {
            if (!vynutit && poslednaKontrolaZasob == DateTime.Today)
            {
                return;
            }
            poslednaKontrolaZasob = DateTime.Today;

            List<Liek> dochadza = LiekySMalouZasobou();
            if (dochadza.Count == 0)
            {
                return;
            }
            string text = string.Join("\n", dochadza.Take(4).Select(l =>
                l.Nazov + " – vystačí na " + TextPomocnik.Dni(l.ZasobaNaDni() ?? 0)));
            notifyIcon.ShowBalloonTip(10000, "Dochádzajú lieky – zabezpečte si recept", text, ToolTipIcon.Warning);
        }

        private List<Liek> LiekySMalouZasobou()
        {
            return data.Lieky
                .Where(l => l.ZasobaNaDni().HasValue && l.ZasobaNaDni().Value < MalaZasobaDni)
                .OrderBy(l => l.ZasobaNaDni().Value)
                .ToList();
        }

        // ------------------------------------------------------------------
        //  Plán dávok na dnešný deň
        // ------------------------------------------------------------------

        // Zabezpečí, aby pre každý dnešný čas každého lieku existoval záznam,
        // a odstráni neužité záznamy, ktoré už nezodpovedajú rozpisu (liek bol zmenený alebo vymazaný).
        private void ZabezpecDnesneZaznamy()
        {
            DateTime dnes = DateTime.Today;

            // 1. Neužité dnešné záznamy, ktoré už neplatia, zmažeme. Užité záznamy nikdy nemažeme.
            data.Zaznamy.RemoveAll(z => z.Planovane.Date == dnes && !z.Uzite && !JeZaznamPlatny(z));

            // 2. Doplníme chýbajúce záznamy a aktualizujeme názov a dávku tých neužitých.
            foreach (Liek liek in data.Lieky.Where(l => l.UzivaVDen(dnes.DayOfWeek)))
            {
                foreach (int cas in liek.Casy)
                {
                    DateTime planovane = dnes.AddMinutes(cas);
                    if (planovane < liek.PlatneOd)
                    {
                        continue;   // liek bol pridaný/zmenený až po tomto čase – dávku nerátame
                    }

                    ZaznamDavky existujuci = data.Zaznamy.FirstOrDefault(z => z.LiekId == liek.Id && z.Planovane == planovane);
                    if (existujuci == null)
                    {
                        data.Zaznamy.Add(new ZaznamDavky
                        {
                            LiekId = liek.Id,
                            NazovLieku = liek.Nazov,
                            Tablety = liek.TabletNaDavku,
                            Planovane = planovane
                        });
                    }
                    else if (!existujuci.Uzite)
                    {
                        existujuci.NazovLieku = liek.Nazov;
                        existujuci.Tablety = liek.TabletNaDavku;
                    }
                }
            }
        }

        // Či záznam stále zodpovedá rozpisu svojho lieku.
        private bool JeZaznamPlatny(ZaznamDavky z)
        {
            Liek liek = NajdiLiek(z.LiekId);
            int minuty = (int)z.Planovane.TimeOfDay.TotalMinutes;
            return liek != null &&
                   liek.UzivaVDen(z.Planovane.DayOfWeek) &&
                   liek.Casy.Contains(minuty) &&
                   z.Planovane >= liek.PlatneOd;
        }

        private Liek NajdiLiek(Guid id)
        {
            return data.Lieky.FirstOrDefault(l => l.Id == id);
        }

        private List<ZaznamDavky> DnesneZaznamy()
        {
            return data.Zaznamy
                .Where(z => z.Planovane.Date == DateTime.Today)
                .OrderBy(z => z.Planovane)
                .ThenBy(z => z.NazovLieku)
                .ToList();
        }

        // ------------------------------------------------------------------
        //  Obnovenie zobrazení
        // ------------------------------------------------------------------

        private void ObnovVsetko()
        {
            ObnovDnes();
            ObnovLieky();
            ObnovUpozornenia();
            ObnovHistoriu();
            ObnovStatus();
        }

        // Karta „Dnes“: zoznam dnešných dávok so zaškrtávacími políčkami.
        private void ObnovDnes()
        {
            plnimDnes = true;
            lvDnes.BeginUpdate();
            lvDnes.Items.Clear();
            foreach (ZaznamDavky z in DnesneZaznamy())
            {
                Liek liek = NajdiLiek(z.LiekId);
                ListViewItem riadok = new ListViewItem(z.Planovane.ToString("HH:mm"));
                riadok.SubItems.Add(z.NazovLieku);
                string sila = liek != null && liek.SilaMg > 0 ? " (" + liek.SilaMg.ToString("0.#") + " mg)" : "";
                riadok.SubItems.Add(z.Tablety.ToString("0.##") + " tbl" + sila);
                riadok.SubItems.Add(liek != null ? liek.PokynText() : "");
                riadok.SubItems.Add("");
                riadok.Checked = z.Uzite;
                riadok.Tag = z.Id;
                NastavStav(riadok, z);
                lvDnes.Items.Add(riadok);
            }
            lvDnes.EndUpdate();
            plnimDnes = false;
            AktualizujDnesSuhrn();
        }

        // Nastaví text a farbu stĺpca „Stav“ podľa toho, či je dávka užitá, vynechaná alebo čaká.
        private void NastavStav(ListViewItem riadok, ZaznamDavky z)
        {
            DateTime teraz = DateTime.Now;
            string stav;
            Color farba;
            if (z.Uzite)
            {
                stav = "užité o " + z.CasUzitia.ToString("HH:mm");
                farba = FarbaUzite;
            }
            else if (z.JeVynechana(teraz, data.ToleranciaMin))
            {
                stav = "VYNECHANÉ – ďalšiu dávku nezdvojujte";
                farba = FarbaVynechane;
            }
            else if (z.Planovane <= teraz)
            {
                stav = "TERAZ – užite liek";
                farba = FarbaTeraz;
            }
            else
            {
                stav = "čaká (" + TextPomocnik.ZostavaCas(z.Planovane - teraz) + ")";
                farba = Color.White;
            }
            riadok.SubItems[4].Text = stav;
            riadok.BackColor = farba;
        }

        // Aktualizuje stavy v zozname bez jeho prestavania (zachová posun aj výber).
        private void AktualizujStavyDnes()
        {
            foreach (ListViewItem riadok in lvDnes.Items)
            {
                ZaznamDavky z = data.Zaznamy.FirstOrDefault(x => x.Id == (Guid)riadok.Tag);
                if (z != null)
                {
                    NastavStav(riadok, z);
                }
            }
            AktualizujDnesSuhrn();
        }

        // Pozdrav, ďalšia dávka a lišta s počtom užitých dávok.
        private void AktualizujDnesSuhrn()
        {
            DateTime teraz = DateTime.Now;
            string pozdrav = teraz.Hour < 10 ? "Dobré ráno" : (teraz.Hour < 18 ? "Dobrý deň" : "Dobrý večer");
            string meno = data.Pacient.Meno.Trim();
            lblPozdrav.Text = pozdrav + (meno.Length > 0 ? ", " + meno : "") + "! Dnes je " + teraz.ToString("dddd d. MMMM", Sk) + ".";

            List<ZaznamDavky> dnes = DnesneZaznamy();
            int uzite = dnes.Count(z => z.Uzite);
            int vynechane = dnes.Count(z => z.JeVynechana(teraz, data.ToleranciaMin));
            ZaznamDavky dalsia = dnes.FirstOrDefault(z => !z.Uzite && !z.JeVynechana(teraz, data.ToleranciaMin));

            if (dnes.Count == 0)
            {
                lblDalsia.Text = data.Lieky.Count == 0
                    ? "Zatiaľ nemáte zadané žiadne lieky. Pridajte ich na karte „Moje lieky“."
                    : "Na dnes nemáte naplánované žiadne lieky.";
                lblDalsia.ForeColor = Color.DimGray;
            }
            else if (dalsia == null)
            {
                lblDalsia.Text = vynechane == 0
                    ? "Všetky dnešné lieky sú užité. Výborne!"
                    : "Dnes ste vynechali " + vynechane + " " + (vynechane == 1 ? "dávku" : (vynechane < 5 ? "dávky" : "dávok")) +
                      ". Ďalšiu dávku si nezdvojnásobujte – pri nejasnostiach sa poraďte s lekárom.";
                lblDalsia.ForeColor = vynechane == 0 ? Color.FromArgb(46, 125, 50) : Color.FromArgb(198, 40, 40);
            }
            else if (dalsia.Planovane <= teraz)
            {
                lblDalsia.Text = "TERAZ: užite " + dalsia.NazovLieku + " – " + dalsia.Tablety.ToString("0.##") + " tbl (naplánované na " +
                                 dalsia.Planovane.ToString("HH:mm") + ")";
                lblDalsia.ForeColor = Color.FromArgb(191, 54, 12);
            }
            else
            {
                lblDalsia.Text = "Ďalšia dávka: " + dalsia.Planovane.ToString("HH:mm") + " – " + dalsia.NazovLieku + ", " +
                                 dalsia.Tablety.ToString("0.##") + " tbl (" + TextPomocnik.ZostavaCas(dalsia.Planovane - teraz) + ")";
                lblDalsia.ForeColor = Vzhlad.Primarna;
            }

            lblDnesPercent.Text = uzite + " / " + dnes.Count;
            lblDnesPercentPopis.Text = "dávok užitých dnes" + (vynechane > 0 ? "\nvynechané: " + vynechane : "");
            lblDnesPercentPopis.ForeColor = vynechane > 0 ? Vzhlad.Cervena : Vzhlad.TextSlaby;

            // Krúžok v bočnom paneli ukazuje to isté graficky.
            dnesUzite = uzite;
            dnesSpolu = dnes.Count;
            pnlKruh.Invalidate();
        }

        // ------------------------------------------------------------------
        //  Vzhľad: bočné menu, krúžok s postupom, rozloženie histórie
        // ------------------------------------------------------------------

        // Nastaví to, čo sa nedá nastaviť v návrhári (vlastné farby menu, logo, rozloženie podľa kalendára).
        private void NastavVzhlad()
        {
            float m = DeviceDpi / 96f;   // mierka pri zväčšenom zobrazení (napr. 125 %)

            // Horné menu a stavový riadok bez staromódnych šedých prechodov.
            ToolStripProfessionalRenderer renderer = new ToolStripProfessionalRenderer(new FarbyMenu());
            renderer.RoundedEdges = false;
            menuStrip.Renderer = renderer;
            statusStrip.Renderer = renderer;

            // Logo v bočnom paneli = väčšia verzia ikony aplikácie.
            picLogo.Image = VytvorLogo(64);

            // Ikony menu – ak písmo s ikonami chýba (starší Windows), menu bude fungovať aj bez nich.
            pismoIkon = new Font("Segoe MDL2 Assets", 14f);
            if (pismoIkon.Name != "Segoe MDL2 Assets")
            {
                pismoIkon.Dispose();
                pismoIkon = null;
            }

            UsporiadajHistoriu();
            ObnovNavigaciu();
        }

        // Kalendár si veľkosť určuje sám (podľa písma a mierky obrazovky) až po vytvorení.
        // Karty na karte „História“ preto rozmiestnime podľa jeho skutočnej veľkosti.
        private void UsporiadajHistoriu()
        {
            IntPtr vytvor = monthCalendar.Handle;   // vynúti vytvorenie kalendára, aby mal správnu veľkosť
            float m = DeviceDpi / 96f;
            int okraj = (int)(16 * m);

            kartaKalendar.Width = monthCalendar.Right + okraj;
            lblKalendarInfo.Top = monthCalendar.Bottom + (int)(10 * m);
            kartaKalendar.Height = lblKalendarInfo.Bottom + okraj;
            kartaDen.Left = kartaKalendar.Right + okraj;
            kartaDen.Width = Math.Max((int)(200 * m), tabHistoria.ClientSize.Width - kartaDen.Left - (int)(24 * m));
            kartaDen.Height = kartaKalendar.Height;
            kartaDodrziavanie.Top = kartaKalendar.Bottom + okraj;
            kartaDodrziavanie.Height = Math.Max((int)(200 * m), tabHistoria.ClientSize.Height - kartaDodrziavanie.Top - (int)(20 * m));
        }

        // Kliknutie na položku bočného menu prepne kartu (číslo karty je uložené v Tag tlačidla).
        private void NavTlacidlo_Click(object sender, EventArgs e)
        {
            tabControl.SelectedIndex = Convert.ToInt32(((Button)sender).Tag);
        }

        private void tabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObnovNavigaciu();
            if (tabControl.SelectedTab == tabHistoria)
            {
                UsporiadajHistoriu();
            }
        }

        // Zvýrazní v bočnom menu položku aktuálnej karty.
        private void ObnovNavigaciu()
        {
            foreach (Button b in new[] { btnNavDnes, btnNavLieky, btnNavHistoria, btnNavPacient })
            {
                bool vybrana = Convert.ToInt32(b.Tag) == tabControl.SelectedIndex;
                b.BackColor = vybrana ? Vzhlad.Primarna : Vzhlad.PrimarnaTmava;
                b.FlatAppearance.MouseOverBackColor = vybrana ? Vzhlad.Primarna : Vzhlad.BocnyHover;
                b.Invalidate();
            }
        }

        // Dokreslí na tlačidlo menu ikonu a pri vybranej položke svetlý pásik vľavo.
        private void NavTlacidlo_Paint(object sender, PaintEventArgs e)
        {
            Button b = (Button)sender;
            int index = Convert.ToInt32(b.Tag);
            float m = b.DeviceDpi / 96f;

            if (index == tabControl.SelectedIndex)
            {
                using (SolidBrush pasik = new SolidBrush(Vzhlad.Mata))
                {
                    e.Graphics.FillRectangle(pasik, 0, 0, 5 * m, b.Height);
                }
            }
            if (pismoIkon != null)
            {
                Rectangle miesto = new Rectangle((int)(16 * m), 0, (int)(32 * m), b.Height);
                TextRenderer.DrawText(e.Graphics, IkonyMenu[index], pismoIkon, miesto, Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }
        }

        // Krúžok v bočnom paneli: koľko dnešných dávok je už užitých.
        private void pnlKruh_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float m = pnlKruh.DeviceDpi / 96f;

            float hrubka = 14 * m;
            float priemer = Math.Min(pnlKruh.ClientSize.Width, pnlKruh.ClientSize.Height - 30 * m) - hrubka - 2;
            if (priemer <= 10)
            {
                return;
            }
            RectangleF kruh = new RectangleF((pnlKruh.ClientSize.Width - priemer) / 2f, hrubka / 2 + 1, priemer, priemer);

            using (Pen podklad = new Pen(Color.FromArgb(30, 255, 255, 255), hrubka))
            {
                g.DrawEllipse(podklad, kruh);
            }
            if (dnesSpolu > 0 && dnesUzite > 0)
            {
                float uhol = 360f * dnesUzite / dnesSpolu;
                using (Pen postup = new Pen(Vzhlad.Mata, hrubka))
                {
                    postup.StartCap = LineCap.Round;
                    postup.EndCap = LineCap.Round;
                    if (uhol >= 360f)
                    {
                        g.DrawEllipse(postup, kruh);
                    }
                    else
                    {
                        g.DrawArc(postup, kruh, -90, uhol);
                    }
                }
            }

            // Text v strede krúžku a popis pod ním.
            string stred = dnesSpolu == 0 ? "–" : dnesUzite + "/" + dnesSpolu;
            using (Font velke = new Font(Font.FontFamily, 20f, FontStyle.Bold))
            {
                TextRenderer.DrawText(g, stred, velke, Rectangle.Round(kruh), Color.White,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            string popis = dnesSpolu == 0 ? "dnes bez liekov"
                         : dnesUzite == dnesSpolu ? "všetko užité!" : "dnes užité";
            Rectangle popisMiesto = new Rectangle(0, (int)(kruh.Bottom + hrubka / 2 + 4 * m), pnlKruh.ClientSize.Width, (int)(24 * m));
            TextRenderer.DrawText(g, popis, Font, popisMiesto, Color.FromArgb(167, 215, 207), TextFormatFlags.HorizontalCenter);
        }

        // Karta „Moje lieky“: zoznam liekov s farebnou ikonou tabletky.
        private void ObnovLieky()
        {
            lvLieky.BeginUpdate();
            lvLieky.Items.Clear();
            imageListLieky.Images.Clear();
            foreach (Liek liek in data.Lieky.OrderBy(l => l.Nazov, StringComparer.CurrentCultureIgnoreCase))
            {
                string kluc = liek.Id.ToString();
                imageListLieky.Images.Add(kluc, VytvorObrazokTabletky(liek.Farba));

                ListViewItem riadok = new ListViewItem(liek.Nazov, kluc);
                riadok.SubItems.Add(liek.Latka.Length > 0 ? liek.Latka : "–");
                riadok.SubItems.Add(liek.DavkaText());
                // Stĺpec „Kedy“: časy, a ak sa liek neužíva každý deň, aj dni.
                riadok.SubItems.Add(liek.CasyText() + (liek.Dni.Count == 7 ? "" : " (" + liek.DniText() + ")"));
                riadok.SubItems.Add(liek.Zasoba.ToString("0.#") + " tbl");
                riadok.Tag = liek.Id;

                int? dni = liek.ZasobaNaDni();
                if (dni.HasValue && dni.Value < MalaZasobaDni)
                {
                    riadok.BackColor = liek.Zasoba <= 0 ? FarbaVynechane : FarbaMalaZasoba;
                }
                lvLieky.Items.Add(riadok);
            }
            lvLieky.EndUpdate();
            ObnovTlacidla();
        }

        private void ObnovTlacidla()
        {
            bool vybrany = lvLieky.SelectedItems.Count == 1;
            btnUpravit.Enabled = vybrany;
            btnOdstranit.Enabled = vybrany;
        }

        // Vypíše výsledok kontroly interakcií farebne do RichTextBoxu.
        private void ObnovUpozornenia()
        {
            List<Upozornenie> upozornenia = DatabazaLiekov.Skontroluj(data.Lieky);
            rtbUpozornenia.Clear();
            Font zakladne = rtbUpozornenia.Font;
            using (Font tucne = new Font(zakladne, FontStyle.Bold))
            {
                if (upozornenia.Count == 0)
                {
                    PridajText(rtbUpozornenia, "Nenašli sa žiadne známe interakcie ani prekročené denné dávky.\n", tucne, Color.FromArgb(46, 125, 50));
                }
                foreach (Upozornenie u in upozornenia)
                {
                    Color farba = u.Zavaznost == Zavaznost.Vysoka ? Color.FromArgb(198, 40, 40)
                                : (u.Zavaznost == Zavaznost.Stredna ? Color.FromArgb(230, 81, 0) : Color.FromArgb(120, 120, 0));
                    PridajText(rtbUpozornenia, "[" + u.ZavaznostText() + "] " + u.Nadpis + "\n", tucne, farba);
                    PridajText(rtbUpozornenia, u.Text + "\n\n", zakladne, Color.Black);
                }
                PridajText(rtbUpozornenia,
                    "Ide o orientačnú kontrolu vybraných známych kombinácií. Nenahrádza lekára ani lekárnika – " +
                    "lieky nikdy nevysadzujte ani nemeňte bez porady s nimi.", zakladne, Color.Gray);
            }
            rtbUpozornenia.SelectionStart = 0;
            rtbUpozornenia.ScrollToCaret();
        }

        // Pridá na koniec RichTextBoxu text v zadanom písme a farbe.
        private static void PridajText(RichTextBox rtb, string text, Font pismo, Color farba)
        {
            rtb.SelectionStart = rtb.TextLength;
            rtb.SelectionLength = 0;
            rtb.SelectionFont = pismo;
            rtb.SelectionColor = farba;
            rtb.AppendText(text);
        }

        // Karta „História“: kalendár, dodržiavanie liečby a graf.
        private void ObnovHistoriu()
        {
            DateTime teraz = DateTime.Now;
            int tol = data.ToleranciaMin;

            List<ZaznamDavky> vynechane = data.Zaznamy.Where(z => z.JeVynechana(teraz, tol)).ToList();
            poslednyPocetVynechanych = vynechane.Count;
            monthCalendar.BoldedDates = vynechane.Select(z => z.Planovane.Date).Distinct().ToArray();
            monthCalendar.UpdateBoldedDates();
            ZobrazDen(monthCalendar.SelectionStart.Date);

            // Dodržiavanie za 30 dní: rátame len dávky, o ktorých je už rozhodnuté.
            List<ZaznamDavky> uzavrete = data.Zaznamy
                .Where(z => z.Planovane >= DateTime.Today.AddDays(-29) && z.JeUzavreta(teraz, tol))
                .ToList();
            if (uzavrete.Count == 0)
            {
                lblDodrziavanie.Text = "Dodržiavanie liečby za posledných 30 dní: zatiaľ bez údajov.";
                lblDodrziavanie.ForeColor = Color.DimGray;
                prgDodrziavanie.Value = 0;
            }
            else
            {
                int uzite = uzavrete.Count(z => z.Uzite);
                int percent = (int)Math.Round(uzite * 100.0 / uzavrete.Count);
                string hodnotenie = percent >= 95 ? "výborné"
                                  : percent >= 80 ? "dobré, ale dá sa zlepšiť"
                                  : "treba zlepšiť – poraďte sa s lekárom, ako si užívanie uľahčiť";
                lblDodrziavanie.Text = "Dodržiavanie liečby za posledných 30 dní: " + percent + " % (" + uzite + " z " +
                                       uzavrete.Count + " dávok) – " + hodnotenie;
                lblDodrziavanie.ForeColor = percent >= 95 ? Color.FromArgb(46, 125, 50)
                                          : (percent >= 80 ? Color.FromArgb(230, 81, 0) : Color.FromArgb(198, 40, 40));
                prgDodrziavanie.Value = Obmedz(percent, 0, 100);
            }
            pnlGraf.Invalidate();
        }

        private void monthCalendar_DateChanged(object sender, DateRangeEventArgs e)
        {
            ZobrazDen(e.Start.Date);
        }

        // Vypíše všetky dávky vybraného dňa a ich stav.
        private void ZobrazDen(DateTime den)
        {
            DateTime teraz = DateTime.Now;
            lblDen.Text = den.ToString("dddd d. MMMM yyyy", Sk) + ":";
            lstDen.BeginUpdate();
            lstDen.Items.Clear();
            foreach (ZaznamDavky z in data.Zaznamy.Where(x => x.Planovane.Date == den).OrderBy(x => x.Planovane).ThenBy(x => x.NazovLieku))
            {
                string stav = z.Uzite ? "užité o " + z.CasUzitia.ToString("HH:mm")
                            : z.JeVynechana(teraz, data.ToleranciaMin) ? "VYNECHANÉ"
                            : "čaká";
                lstDen.Items.Add(z.Planovane.ToString("HH:mm") + "   " + z.NazovLieku + "  (" + z.Tablety.ToString("0.##") + " tbl) – " + stav);
            }
            if (lstDen.Items.Count == 0)
            {
                lstDen.Items.Add("Pre tento deň nie sú žiadne záznamy.");
            }
            lstDen.EndUpdate();
        }

        // Stavový riadok dole v okne.
        private void ObnovStatus()
        {
            int upozornenia = DatabazaLiekov.Skontroluj(data.Lieky).Count;
            tsslLieky.Text = "Liekov: " + data.Lieky.Count + (upozornenia > 0 ? "  |  upozornenia: " + upozornenia : "");
            tsslLieky.ForeColor = upozornenia > 0 ? Color.FromArgb(198, 40, 40) : SystemColors.ControlText;

            List<Liek> dochadza = LiekySMalouZasobou();
            tsslZasoby.Text = dochadza.Count == 0 ? "Zásoby v poriadku" : "Dochádza: " + string.Join(", ", dochadza.Select(l => l.Nazov));
            tsslZasoby.ForeColor = dochadza.Count == 0 ? SystemColors.ControlText : Color.FromArgb(191, 54, 12);
        }

        private void Sprava(string text)
        {
            tsslSprava.Text = DateTime.Now.ToString("HH:mm") + "  " + text;
        }

        // ------------------------------------------------------------------
        //  Karta „Dnes“ – označenie užitia lieku
        // ------------------------------------------------------------------

        private void lvDnes_ItemChecked(object sender, ItemCheckedEventArgs e)
        {
            if (plnimDnes)
            {
                return;   // zoznam plní kód, nie používateľ
            }

            ZaznamDavky z = data.Zaznamy.FirstOrDefault(x => x.Id == (Guid)e.Item.Tag);
            if (z == null || e.Item.Checked == z.Uzite)
            {
                return;
            }
            Liek liek = NajdiLiek(z.LiekId);
            DateTime teraz = DateTime.Now;

            if (e.Item.Checked)
            {
                // Ochrana pred omylom: dávka, ktorá je až o niekoľko hodín.
                if (z.Planovane > teraz.AddHours(2))
                {
                    DialogResult r = MessageBox.Show(
                        "Dávka lieku " + z.NazovLieku + " je naplánovaná až na " + z.Planovane.ToString("HH:mm") + ".\n" +
                        "Naozaj ste ju užili už teraz?", "Skontrolujte čas", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes)
                    {
                        VratZaskrtnutie(e.Item, false);
                        return;
                    }
                }
                z.Uzite = true;
                z.CasUzitia = teraz;
                if (liek != null)
                {
                    liek.Zasoba = Math.Max(0, liek.Zasoba - z.Tablety);
                }
                Sprava("Zaznamenané: " + z.NazovLieku + " užitý o " + teraz.ToString("HH:mm") + ".");
            }
            else
            {
                DialogResult r = MessageBox.Show(
                    "Zrušiť záznam, že ste " + z.NazovLieku + " užili o " + z.CasUzitia.ToString("HH:mm") + "?",
                    "Oprava záznamu", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                {
                    VratZaskrtnutie(e.Item, true);
                    return;
                }
                z.Uzite = false;
                if (liek != null)
                {
                    liek.Zasoba += z.Tablety;   // tabletky vrátime do zásoby
                }
                Sprava("Záznam o užití lieku " + z.NazovLieku + " bol zrušený.");
            }

            Uloz();
            // Ostatné zobrazenia obnovíme až po skončení tejto udalosti (bezpečnejšie pre ListView).
            BeginInvoke(new MethodInvoker(PoZmeneDavky));
        }

        private void VratZaskrtnutie(ListViewItem riadok, bool hodnota)
        {
            plnimDnes = true;
            riadok.Checked = hodnota;
            plnimDnes = false;
        }

        private void PoZmeneDavky()
        {
            AktualizujStavyDnes();
            ObnovLieky();
            ObnovHistoriu();
            ObnovStatus();
            SkontrolujZasoby(false);
        }

        // ------------------------------------------------------------------
        //  Karta „Moje lieky“ – formulár
        // ------------------------------------------------------------------

        // Spoločná udalosť pre viac vstupov: po zmene zmizne chybové označenie.
        private void VstupZmeneny(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c != null)
            {
                errorProvider.SetError(c, "");
            }
        }

        // Pri písaní názvu sa pokúsime rozpoznať účinnú látku (napr. „Ibalgin“ -> ibuprofén).
        private void txtNazov_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(txtNazov, "");
            if (menimProgramovo || !latkaAutomaticky)
            {
                return;
            }
            string latka = DatabazaLiekov.Rozpoznaj(txtNazov.Text);
            menimProgramovo = true;
            cmbLatka.Text = latka ?? "";
            menimProgramovo = false;
            if (latka != null)
            {
                Sprava("Rozpoznaná účinná látka: " + latka + " (ak nesedí, zmeňte ju).");
            }
        }

        // Ak používateľ látku zmení ručne, prestaneme ju automaticky prepisovať.
        private void cmbLatka_TextChanged(object sender, EventArgs e)
        {
            errorProvider.SetError(cmbLatka, "");
            if (!menimProgramovo)
            {
                latkaAutomaticky = cmbLatka.Text.Trim().Length == 0;
            }
        }

        private void btnPridatCas_Click(object sender, EventArgs e)
        {
            int minuty = dtpCas.Value.Hour * 60 + dtpCas.Value.Minute;
            if (pracovneCasy.Contains(minuty))
            {
                errorProvider.SetError(lstCasy, "Čas " + Liek.CasNaText(minuty) + " už je pridaný.");
                return;
            }
            if (pracovneCasy.Count >= 12)
            {
                errorProvider.SetError(lstCasy, "Liek môže mať najviac 12 časov za deň.");
                return;
            }
            pracovneCasy.Add(minuty);
            pracovneCasy.Sort();
            ObnovCasy();
            errorProvider.SetError(lstCasy, "");
        }

        private void btnOdobratCas_Click(object sender, EventArgs e)
        {
            if (lstCasy.SelectedIndex < 0)
            {
                errorProvider.SetError(lstCasy, pracovneCasy.Count == 0
                    ? "Zoznam časov je prázdny."
                    : "Najprv kliknite na čas, ktorý chcete odobrať.");
                return;
            }
            pracovneCasy.RemoveAt(lstCasy.SelectedIndex);
            ObnovCasy();
            errorProvider.SetError(lstCasy, "");
        }

        private void ObnovCasy()
        {
            lstCasy.Items.Clear();
            foreach (int c in pracovneCasy)
            {
                lstCasy.Items.Add(Liek.CasNaText(c));
            }
        }

        private void clbDni_ItemCheck(object sender, ItemCheckEventArgs e)
        {
            errorProvider.SetError(clbDni, "");
        }

        // Výber farby tabletky – pomáha rozoznať lieky (najmä starším ľuďom).
        private void btnFarba_Click(object sender, EventArgs e)
        {
            colorDialog.Color = zvolenaFarba;
            if (colorDialog.ShowDialog(this) == DialogResult.OK)
            {
                zvolenaFarba = colorDialog.Color;
                picFarba.BackColor = zvolenaFarba;
            }
        }

        // Skontroluje vstupy formulára. Chybné polia označí cez ErrorProvider. Vráti true, ak je všetko v poriadku.
        private bool OverVstupy()
        {
            errorProvider.Clear();
            bool ok = true;

            string nazov = txtNazov.Text.Trim();
            if (nazov.Length == 0)
            {
                errorProvider.SetError(txtNazov, "Zadajte názov lieku.");
                ok = false;
            }
            else if (nazov.Length < 2)
            {
                errorProvider.SetError(txtNazov, "Názov je príliš krátky (aspoň 2 znaky).");
                ok = false;
            }
            else if (!nazov.Any(char.IsLetter))
            {
                errorProvider.SetError(txtNazov, "Názov musí obsahovať aspoň jedno písmeno.");
                ok = false;
            }

            string latka = cmbLatka.Text.Trim();
            if (latka.Length > 0 && !latka.Any(char.IsLetter))
            {
                errorProvider.SetError(cmbLatka, "Účinná látka musí obsahovať písmená.");
                ok = false;
            }

            if (numTablety.Value <= 0)
            {
                errorProvider.SetError(numTablety, "Počet tabliet na dávku musí byť väčší ako 0.");
                ok = false;
            }
            else if (numTablety.Value * 4 != Math.Floor(numTablety.Value * 4))
            {
                errorProvider.SetError(numTablety, "Tabletu možno deliť najviac na štvrtiny (napr. 0,5 alebo 0,25).");
                ok = false;
            }

            if (pracovneCasy.Count == 0)
            {
                errorProvider.SetError(lstCasy, "Pridajte aspoň jeden čas (nastavte ho a kliknite na „Pridať čas“).");
                ok = false;
            }

            if (clbDni.CheckedIndices.Count == 0)
            {
                errorProvider.SetError(clbDni, "Vyberte aspoň jeden deň.");
                ok = false;
            }

            if (!ok)
            {
                Sprava("Opravte, prosím, polia označené červeným výkričníkom.");
                SystemSounds.Beep.Play();
            }
            return ok;
        }

        // Tlačidlo „Pridať liek“ / „Uložiť zmeny“.
        private void btnUlozitLiek_Click(object sender, EventArgs e)
        {
            if (!OverVstupy())
            {
                return;
            }

            // Viac medzier za sebou nahradíme jednou.
            string nazov = string.Join(" ", txtNazov.Text.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries));

            // Ak látka zodpovedá známej látke (aj bez diakritiky), použijeme jej presný názov.
            string latka = cmbLatka.Text.Trim();
            string znama = DatabazaLiekov.Latky.FirstOrDefault(l => TextPomocnik.Normalizuj(l) == TextPomocnik.Normalizuj(latka));
            if (znama != null)
            {
                latka = znama;
            }

            if (latka.Length == 0)
            {
                DialogResult r = MessageBox.Show(
                    "Neuviedli ste účinnú látku, preto aplikácia nemôže kontrolovať interakcie tohto lieku.\n" +
                    "Účinnú látku nájdete na krabičke alebo v príbalovom letáku.\n\nUložiť liek aj tak?",
                    "Chýba účinná látka", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (r != DialogResult.Yes)
                {
                    cmbLatka.Focus();
                    return;
                }
            }

            Liek liek;
            if (upravovaneId == null)
            {
                if (data.Lieky.Any(l => TextPomocnik.Normalizuj(l.Nazov) == TextPomocnik.Normalizuj(nazov)))
                {
                    DialogResult r = MessageBox.Show("Liek s názvom „" + nazov + "“ už v zozname máte.\nPridať ho aj tak?",
                        "Liek už existuje", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes)
                    {
                        return;
                    }
                }
                liek = new Liek { PlatneOd = DateTime.Now };
                PrenesZFormulara(liek, nazov, latka);
                data.Lieky.Add(liek);
            }
            else
            {
                liek = NajdiLiek(upravovaneId.Value);
                if (liek == null)
                {
                    MessageBox.Show("Upravovaný liek už v zozname nie je.", "Úprava", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    VycistiFormular();
                    return;
                }
                // Ak sa zmenil rozpis (časy alebo dni), nový rozpis platí až od tejto chvíle.
                bool zmenaRozpisu = !liek.Casy.OrderBy(c => c).SequenceEqual(pracovneCasy) ||
                                    !liek.Dni.OrderBy(d => d).SequenceEqual(VybraneDni().OrderBy(d => d));
                PrenesZFormulara(liek, nazov, latka);
                if (zmenaRozpisu)
                {
                    liek.PlatneOd = DateTime.Now;
                }
            }

            ZabezpecDnesneZaznamy();
            Uloz();
            bool novy = upravovaneId == null;
            VycistiFormular();
            ObnovVsetko();
            Sprava(novy ? "Liek „" + liek.Nazov + "“ bol pridaný." : "Zmeny lieku „" + liek.Nazov + "“ boli uložené.");

            // Závažné riziká, ktoré sa týkajú tohto lieku, ukážeme hneď v samostatnom okne.
            List<Upozornenie> vazne = DatabazaLiekov.Skontroluj(data.Lieky)
                .Where(u => u.Zavaznost == Zavaznost.Vysoka && u.Lieky.Contains(liek))
                .ToList();
            if (vazne.Count > 0)
            {
                MessageBox.Show(
                    "POZOR – možné vážne riziko:\n\n" +
                    string.Join("\n\n", vazne.Select(u => u.Nadpis + ":\n" + u.Text)) +
                    "\n\nPred užitím sa poraďte s lekárom alebo lekárnikom. Liek nevysadzujte sami.",
                    "Kontrola interakcií", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private List<DayOfWeek> VybraneDni()
        {
            List<DayOfWeek> dni = new List<DayOfWeek>();
            foreach (int i in clbDni.CheckedIndices)
            {
                dni.Add(IndexNaDen(i));
            }
            return dni;
        }

        // Riadok v CheckedListBoxe (0 = pondelok) -> DayOfWeek (kde 0 = nedeľa) a späť.
        private static DayOfWeek IndexNaDen(int index)
        {
            return (DayOfWeek)((index + 1) % 7);
        }

        private static int DenNaIndex(DayOfWeek den)
        {
            return ((int)den + 6) % 7;
        }

        // Skopíruje hodnoty z formulára do lieku.
        private void PrenesZFormulara(Liek liek, string nazov, string latka)
        {
            liek.Nazov = nazov;
            liek.Latka = latka;
            liek.SilaMg = numSila.Value;
            liek.TabletNaDavku = numTablety.Value;
            liek.Casy = new List<int>(pracovneCasy);
            liek.Dni = VybraneDni();
            liek.Jedlo = rbNalacno.Checked ? PokynJedlo.Nalacno
                       : rbPredJedlom.Checked ? PokynJedlo.PredJedlom
                       : rbSJedlom.Checked ? PokynJedlo.SJedlom
                       : PokynJedlo.Kedykolvek;
            liek.Zasoba = numZasoba.Value;
            liek.Farba = zvolenaFarba;
        }

        // Vráti formulár do pôvodného stavu (pridávanie nového lieku).
        private void VycistiFormular()
        {
            menimProgramovo = true;
            upravovaneId = null;
            txtNazov.Text = "";
            cmbLatka.Text = "";
            numSila.Value = 0;
            numTablety.Value = 1;
            dtpCas.Value = DateTime.Today.AddHours(8);
            pracovneCasy.Clear();
            ObnovCasy();
            for (int i = 0; i < clbDni.Items.Count; i++)
            {
                clbDni.SetItemChecked(i, true);   // väčšina liekov sa užíva každý deň
            }
            rbKedykolvek.Checked = true;
            numZasoba.Value = 0;
            zvolenaFarba = Color.White;
            picFarba.BackColor = zvolenaFarba;
            kartaLiek.Nadpis = "Pridať liek";
            btnUlozitLiek.Text = "Pridať liek";
            btnZrusit.Visible = false;
            latkaAutomaticky = true;
            menimProgramovo = false;
            errorProvider.Clear();
        }

        private void btnZrusit_Click(object sender, EventArgs e)
        {
            VycistiFormular();
            Sprava("Úprava bola zrušená.");
        }

        private Liek VybranyLiek()
        {
            if (lvLieky.SelectedItems.Count != 1)
            {
                return null;
            }
            return NajdiLiek((Guid)lvLieky.SelectedItems[0].Tag);
        }

        // Načíta vybraný liek do formulára na úpravu.
        private void btnUpravit_Click(object sender, EventArgs e)
        {
            Liek liek = VybranyLiek();
            if (liek == null)
            {
                MessageBox.Show("Najprv vyberte liek v zozname.", "Úprava", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            menimProgramovo = true;
            upravovaneId = liek.Id;
            txtNazov.Text = liek.Nazov;
            cmbLatka.Text = liek.Latka;
            numSila.Value = Obmedz(liek.SilaMg, numSila.Minimum, numSila.Maximum);
            numTablety.Value = Obmedz(liek.TabletNaDavku, numTablety.Minimum, numTablety.Maximum);
            pracovneCasy.Clear();
            pracovneCasy.AddRange(liek.Casy.OrderBy(c => c));
            ObnovCasy();
            for (int i = 0; i < clbDni.Items.Count; i++)
            {
                clbDni.SetItemChecked(i, liek.UzivaVDen(IndexNaDen(i)));
            }
            rbKedykolvek.Checked = liek.Jedlo == PokynJedlo.Kedykolvek;
            rbNalacno.Checked = liek.Jedlo == PokynJedlo.Nalacno;
            rbPredJedlom.Checked = liek.Jedlo == PokynJedlo.PredJedlom;
            rbSJedlom.Checked = liek.Jedlo == PokynJedlo.SJedlom;
            numZasoba.Value = Obmedz(liek.Zasoba, numZasoba.Minimum, numZasoba.Maximum);
            zvolenaFarba = liek.Farba;
            picFarba.BackColor = zvolenaFarba;
            kartaLiek.Nadpis = "Upraviť liek";
            btnUlozitLiek.Text = "Uložiť zmeny";
            btnZrusit.Visible = true;
            latkaAutomaticky = liek.Latka.Length == 0;
            menimProgramovo = false;
            errorProvider.Clear();
            txtNazov.Focus();
            Sprava("Upravujete „" + liek.Nazov + "“. Po úprave kliknite na „Uložiť zmeny“.");
        }

        private void btnOdstranit_Click(object sender, EventArgs e)
        {
            Liek liek = VybranyLiek();
            if (liek == null)
            {
                MessageBox.Show("Najprv vyberte liek v zozname.", "Odstránenie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            DialogResult odpoved = MessageBox.Show(
                "Odstrániť liek „" + liek.Nazov + "“ zo zoznamu?\n" +
                "Užité dávky zostanú v histórii. Liek môžete kedykoľvek pridať znova.",
                "Odstrániť liek", MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            if (odpoved != DialogResult.Yes)
            {
                return;
            }

            data.Lieky.Remove(liek);
            if (upravovaneId == liek.Id)
            {
                VycistiFormular();
            }
            ZabezpecDnesneZaznamy();   // zmaže dnešné neužité dávky tohto lieku
            Uloz();
            ObnovVsetko();
            Sprava("Liek „" + liek.Nazov + "“ bol odstránený.");
        }

        private void lvLieky_SelectedIndexChanged(object sender, EventArgs e)
        {
            ObnovTlacidla();
        }

        private void lvLieky_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && lvLieky.SelectedItems.Count == 1)
            {
                btnOdstranit_Click(sender, e);
                e.Handled = true;
            }
        }

        // ------------------------------------------------------------------
        //  Karta „Pacient a nastavenia“
        // ------------------------------------------------------------------

        private void ZobrazPacienta()
        {
            txtMeno.Text = data.Pacient.Meno;
            txtAlergie.Text = data.Pacient.Alergie;
            txtKontakt.Text = data.Pacient.Kontakt;
        }

        private void btnUlozitPacienta_Click(object sender, EventArgs e)
        {
            string meno = txtMeno.Text.Trim();
            if (meno.Length > 0 && !meno.Any(char.IsLetter))
            {
                errorProvider.SetError(txtMeno, "Meno musí obsahovať písmená.");
                return;
            }
            errorProvider.SetError(txtMeno, "");
            data.Pacient.Meno = meno;
            data.Pacient.Alergie = txtAlergie.Text.Trim();
            data.Pacient.Kontakt = txtKontakt.Text.Trim();
            Uloz();
            AktualizujDnesSuhrn();
            Sprava("Údaje pacienta boli uložené.");
        }

        private void chkZvuk_CheckedChanged(object sender, EventArgs e)
        {
            if (nacitavam || data == null)
            {
                return;
            }
            data.Zvuk = chkZvuk.Checked;
            Uloz();
        }

        private void numTolerancia_ValueChanged(object sender, EventArgs e)
        {
            if (nacitavam || data == null)
            {
                return;
            }
            data.ToleranciaMin = (int)numTolerancia.Value;
            Uloz();
            ObnovVsetko();   // zmení sa, ktoré dávky sú vynechané
        }

        // ------------------------------------------------------------------
        //  Tlač karty liekov
        // ------------------------------------------------------------------

        private void btnTlac_Click(object sender, EventArgs e)
        {
            if (data.Lieky.Count == 0)
            {
                MessageBox.Show("Nemáte zadané žiadne lieky, karta by bola prázdna.", "Tlač",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            try
            {
                printPreviewDialog.WindowState = FormWindowState.Maximized;
                printPreviewDialog.ShowDialog(this);
            }
            catch (InvalidPrinterException)
            {
                MessageBox.Show("V počítači nie je nainštalovaná žiadna tlačiareň, preto sa náhľad nedá zobraziť.\n" +
                                "Tip: vo Windows môžete pridať tlačiareň „Microsoft Print to PDF“.",
                    "Tlač", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Tlač sa nepodarila:\n" + ex.Message, "Tlač", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Pred tlačou si pripravíme údaje a začneme od prvej strany.
        private void printDocument_BeginPrint(object sender, PrintEventArgs e)
        {
            tlacLieky = data.Lieky.OrderBy(l => l.Casy.Count > 0 ? l.Casy.Min() : 0).ThenBy(l => l.Nazov).ToList();
            tlacUpozornenia = DatabazaLiekov.Skontroluj(data.Lieky);
            tlacIndexLieku = 0;
            tlacIndexUpozornenia = 0;
            tlacStrana = 0;
        }

        // Vykreslí jednu stranu karty. Ak sa všetko nezmestí, nastaví HasMorePages a pokračuje na ďalšej strane.
        private void printDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle okraj = e.MarginBounds;
            float y = okraj.Top;
            tlacStrana++;

            using (Font fNadpis = new Font("Segoe UI", 18f, FontStyle.Bold))
            using (Font fTucne = new Font("Segoe UI", 10f, FontStyle.Bold))
            using (Font fText = new Font("Segoe UI", 10f))
            using (Font fMaly = new Font("Segoe UI", 8f))
            using (Brush tyrkys = new SolidBrush(Color.FromArgb(0, 105, 92)))
            {
                // Hlavička – na prvej strane celá, na ďalších len krátka.
                if (tlacStrana == 1)
                {
                    g.DrawString("KARTA LIEKOV", fNadpis, tyrkys, okraj.Left, y);
                    y += fNadpis.GetHeight(g) + 6;
                    y = TlacOdsek(g, "Pacient: " + (data.Pacient.Meno.Length > 0 ? data.Pacient.Meno : "neuvedený"), fTucne, okraj, y);
                    y = TlacOdsek(g, "Alergie: " + (data.Pacient.Alergie.Length > 0 ? data.Pacient.Alergie : "neuvedené"), fText, okraj, y);
                    y = TlacOdsek(g, "Kontakt v núdzi: " + (data.Pacient.Kontakt.Length > 0 ? data.Pacient.Kontakt : "neuvedený"), fText, okraj, y);
                    y = TlacOdsek(g, "Vytlačené: " + DateTime.Now.ToString("d. M. yyyy HH:mm"), fMaly, okraj, y);
                    y += 10;
                }
                else
                {
                    g.DrawString("Karta liekov – pokračovanie", fTucne, tyrkys, okraj.Left, y);
                    y += fTucne.GetHeight(g) + 10;
                }

                // Tabuľka liekov.
                string[] hlavicka = { "Liek", "Účinná látka", "Dávka", "Časy", "Dni", "Ako užiť" };
                float[] podiely = { 0.22f, 0.20f, 0.15f, 0.16f, 0.12f, 0.15f };
                if (tlacIndexLieku < tlacLieky.Count)
                {
                    y = TlacRiadok(g, hlavicka, podiely, fTucne, okraj, y, true);
                    while (tlacIndexLieku < tlacLieky.Count)
                    {
                        Liek l = tlacLieky[tlacIndexLieku];
                        string[] bunky = { l.Nazov, l.Latka.Length > 0 ? l.Latka : "–", l.DavkaText(), l.CasyText(), l.DniText(), l.PokynText() };
                        if (y + VyskaRiadku(g, bunky, podiely, fText, okraj) > okraj.Bottom - 30)
                        {
                            TlacPata(g, fMaly, okraj);
                            e.HasMorePages = true;
                            return;
                        }
                        y = TlacRiadok(g, bunky, podiely, fText, okraj, y, false);
                        tlacIndexLieku++;
                    }
                    y += 16;
                }

                // Upozornenia na interakcie.
                if (tlacIndexUpozornenia < tlacUpozornenia.Count)
                {
                    if (y + 60 > okraj.Bottom - 30)
                    {
                        TlacPata(g, fMaly, okraj);
                        e.HasMorePages = true;
                        return;
                    }
                    g.DrawString("Upozornenia (orientačná kontrola):", fTucne, Brushes.Black, okraj.Left, y);
                    y += fTucne.GetHeight(g) + 4;
                    while (tlacIndexUpozornenia < tlacUpozornenia.Count)
                    {
                        Upozornenie u = tlacUpozornenia[tlacIndexUpozornenia];
                        string text = "• [" + u.ZavaznostText() + "] " + u.Nadpis + ": " + u.Text;
                        float vyska = g.MeasureString(text, fText, okraj.Width).Height;
                        if (y + vyska > okraj.Bottom - 30)
                        {
                            TlacPata(g, fMaly, okraj);
                            e.HasMorePages = true;
                            return;
                        }
                        y = TlacOdsek(g, text, fText, okraj, y);
                        tlacIndexUpozornenia++;
                    }
                }

                TlacPata(g, fMaly, okraj);
                e.HasMorePages = false;
            }
        }

        // Vytlačí text zalomený na šírku strany a vráti novú pozíciu y.
        private static float TlacOdsek(Graphics g, string text, Font pismo, Rectangle okraj, float y)
        {
            SizeF velkost = g.MeasureString(text, pismo, okraj.Width);
            g.DrawString(text, pismo, Brushes.Black, new RectangleF(okraj.Left, y, okraj.Width, velkost.Height + 2));
            return y + velkost.Height + 3;
        }

        // Výška riadku tabuľky = výška najvyššej bunky (text sa v bunke zalamuje).
        private static float VyskaRiadku(Graphics g, string[] bunky, float[] podiely, Font pismo, Rectangle okraj)
        {
            float max = pismo.GetHeight(g);
            for (int i = 0; i < bunky.Length; i++)
            {
                int sirka = (int)(okraj.Width * podiely[i]) - 6;
                max = Math.Max(max, g.MeasureString(bunky[i], pismo, sirka).Height);
            }
            return max + 8;
        }

        // Vytlačí jeden riadok tabuľky s orámovaním a vráti novú pozíciu y.
        private static float TlacRiadok(Graphics g, string[] bunky, float[] podiely, Font pismo, Rectangle okraj, float y, bool hlavicka)
        {
            float vyska = VyskaRiadku(g, bunky, podiely, pismo, okraj);
            float x = okraj.Left;
            for (int i = 0; i < bunky.Length; i++)
            {
                float sirka = okraj.Width * podiely[i];
                RectangleF bunka = new RectangleF(x, y, sirka, vyska);
                if (hlavicka)
                {
                    g.FillRectangle(Brushes.Gainsboro, bunka);
                }
                g.DrawRectangle(Pens.Gray, x, y, sirka, vyska);
                g.DrawString(bunky[i], pismo, Brushes.Black, new RectangleF(x + 3, y + 4, sirka - 6, vyska - 4));
                x += sirka;
            }
            return y + vyska;
        }

        private void TlacPata(Graphics g, Font pismo, Rectangle okraj)
        {
            string pata = "Vytvorené aplikáciou LiekoStráž – orientačný prehľad, nenahrádza lekársku dokumentáciu.   Strana " + tlacStrana;
            g.DrawString(pata, pismo, Brushes.Gray, okraj.Left, okraj.Bottom - pismo.GetHeight(g));
        }

        // ------------------------------------------------------------------
        //  Graf dodržiavania liečby
        // ------------------------------------------------------------------

        // Stĺpcový graf za posledných 14 dní, kreslený pomocou GDI+.
        private void pnlGraf_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.Clear(Color.White);
            if (data == null)
            {
                return;
            }

            Font pismo = pnlGraf.Font;
            // Pod grafom necháme miesto na dva riadky popisu (dátum a deň v týždni).
            int popisVyska = (int)(pismo.GetHeight() * 2) + 10;
            Rectangle oblast = new Rectangle(55, 20, pnlGraf.ClientSize.Width - 75, pnlGraf.ClientSize.Height - 30 - popisVyska);
            if (oblast.Width < 140 || oblast.Height < 60)
            {
                return;   // okno je príliš malé na kreslenie
            }

            // Vodorovné čiary – pri nízkom grafe len 0 %, 50 %, 100 %, inak po 25 %.
            int krokov = oblast.Height >= 140 ? 4 : 2;
            using (Pen ciara = new Pen(Color.FromArgb(230, 230, 230)))
            {
                for (int i = 0; i <= krokov; i++)
                {
                    int yc = oblast.Bottom - oblast.Height * i / krokov;
                    g.DrawLine(ciara, oblast.Left, yc, oblast.Right, yc);
                    TextRenderer.DrawText(g, (i * 100 / krokov) + " %", pismo, new Rectangle(0, yc - 9, oblast.Left - 6, 18),
                        Color.DimGray, TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
                }
            }

            DateTime teraz = DateTime.Now;
            float sirkaDna = oblast.Width / 14f;
            for (int i = 0; i < 14; i++)
            {
                DateTime den = DateTime.Today.AddDays(i - 13);
                List<ZaznamDavky> uzavrete = data.Zaznamy
                    .Where(z => z.Planovane.Date == den && z.JeUzavreta(teraz, data.ToleranciaMin))
                    .ToList();
                float x = oblast.Left + sirkaDna * i;
                Rectangle popis = new Rectangle((int)x, oblast.Bottom + 4, (int)sirkaDna, popisVyska);
                TextRenderer.DrawText(g, den.ToString("d.M.") + "\n" + Liek.SkratkaDna(den.DayOfWeek), pismo, popis,
                    den == DateTime.Today ? Color.FromArgb(0, 105, 92) : Color.Black, TextFormatFlags.HorizontalCenter);

                if (uzavrete.Count == 0)
                {
                    TextRenderer.DrawText(g, "–", pismo, new Rectangle((int)x, oblast.Bottom - 22, (int)sirkaDna, 18),
                        Color.Silver, TextFormatFlags.HorizontalCenter);
                    continue;
                }

                double podiel = uzavrete.Count(z => z.Uzite) / (double)uzavrete.Count;
                float vyska = (float)(podiel * oblast.Height);
                Color farba = podiel >= 0.95 ? Color.FromArgb(76, 175, 80)
                            : (podiel >= 0.8 ? Color.FromArgb(255, 167, 38) : Color.FromArgb(229, 57, 53));
                using (SolidBrush stetec = new SolidBrush(farba))
                {
                    g.FillRectangle(stetec, x + sirkaDna * 0.2f, oblast.Bottom - vyska, sirkaDna * 0.6f, vyska);
                }
            }
            g.DrawLine(Pens.Gray, oblast.Left, oblast.Bottom, oblast.Right, oblast.Bottom);
        }

        // Panel sa pri zmene veľkosti sám neprekreslí, preto mu o to povieme.
        private void pnlGraf_Resize(object sender, EventArgs e)
        {
            pnlGraf.Invalidate();
        }

        // ------------------------------------------------------------------
        //  Menu
        // ------------------------------------------------------------------

        private void mnuUkazkove_Click(object sender, EventArgs e)
        {
            DialogResult odpoved = MessageBox.Show(
                "Pridať ukážkové lieky a históriu za posledné 2 týždne?\nVaše existujúce údaje zostanú zachované.",
                "Ukážkové dáta", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (odpoved == DialogResult.Yes)
            {
                PridajUkazkoveData();
                ZabezpecDnesneZaznamy();
                Uloz();
                ObnovVsetko();
                Sprava("Ukážkové dáta boli pridané.");
            }
        }

        private void mnuKoniec_Click(object sender, EventArgs e)
        {
            ukoncit = true;
            Close();
        }

        private void mnuOAplikacii_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "LiekoStráž 1.0 – strážca liekov\n\n" +
                "Problém: zabudnuté alebo zamenené lieky a nebezpečné kombinácie liekov sú častou príčinou " +
                "zhoršenia zdravia, najmä u starších ľudí, ktorí užívajú veľa liekov naraz.\n\n" +
                "Riešenie: aplikácia pripomína dávky v lište pri hodinách, vedie denný plán, kontroluje vybrané " +
                "známe interakcie a duplicitné látky, stráži zásoby a vytlačí kartu liekov pre lekára či záchranárov.\n\n" +
                "Kontrola interakcií je orientačná a nenahrádza lekára ani lekárnika.\n\n" +
                "Dáta sú uložené v:\n" + UlozisteDat.Cesta,
                "O aplikácii", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // ------------------------------------------------------------------
        //  Pomocné metódy
        // ------------------------------------------------------------------

        private void Uloz()
        {
            string chyba = UlozisteDat.Uloz(data);
            if (chyba != null)
            {
                MessageBox.Show("Dáta sa nepodarilo uložiť:\n" + chyba, "Chyba ukladania",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private static int Obmedz(int hodnota, int min, int max)
        {
            return Math.Max(min, Math.Min(max, hodnota));
        }

        private static decimal Obmedz(decimal hodnota, decimal min, decimal max)
        {
            return Math.Max(min, Math.Min(max, hodnota));
        }

        // Ukážkové dáta: šesť liekov (s tromi upozorneniami a jedným dochádzajúcim liekom)
        // a história za posledných 14 dní.
        private void PridajUkazkoveData()
        {
            DateTime platneOd = DateTime.Today.AddDays(-20);
            List<DayOfWeek> kazdyDen = Enum.GetValues(typeof(DayOfWeek)).Cast<DayOfWeek>().ToList();

            Func<string, string, decimal, decimal, int[], PokynJedlo, decimal, Color, Liek> novy =
                (nazov, latka, sila, tablety, casy, jedlo, zasoba, farba) => new Liek
                {
                    Nazov = nazov, Latka = latka, SilaMg = sila, TabletNaDavku = tablety,
                    Casy = casy.ToList(), Dni = new List<DayOfWeek>(kazdyDen), Jedlo = jedlo,
                    Zasoba = zasoba, Farba = farba, PlatneOd = platneOd
                };

            List<Liek> ukazkove = new List<Liek>
            {
                novy("Euthyrox 50", "levotyroxín", 0, 1, new[] { 6 * 60 + 30 }, PokynJedlo.Nalacno, 45, Color.White),
                novy("Prestarium 5 mg", "perindopril", 5, 1, new[] { 8 * 60 }, PokynJedlo.Kedykolvek, 4, Color.FromArgb(200, 230, 201)),
                novy("Zoloft 50", "sertralín", 50, 1, new[] { 8 * 60 }, PokynJedlo.SJedlom, 28, Color.FromArgb(187, 222, 251)),
                novy("Anopyrin 100 mg", "kyselina acetylsalicylová", 100, 1, new[] { 12 * 60 }, PokynJedlo.SJedlom, 60, Color.FromArgb(255, 249, 196)),
                novy("Ibalgin 400", "ibuprofén", 400, 1, new[] { 8 * 60, 20 * 60 }, PokynJedlo.SJedlom, 20, Color.FromArgb(248, 187, 208)),
                novy("Calcium 500", "vápnik", 500, 1, new[] { 20 * 60 }, PokynJedlo.SJedlom, 30, Color.FromArgb(245, 245, 245)),
            };
            data.Lieky.AddRange(ukazkove);

            if (data.Pacient.Meno.Length == 0)
            {
                data.Pacient.Meno = "Mária";
                data.Pacient.Alergie = "penicilín";
                data.Pacient.Kontakt = "obvodná lekárka MUDr. Ukážková, dcéra Jana";
                ZobrazPacienta();
            }

            // História – pevné „semienko“ náhodných čísel, aby ukážka vyzerala vždy rovnako.
            Random nahoda = new Random(11);
            for (int d = 14; d >= 1; d--)
            {
                DateTime den = DateTime.Today.AddDays(-d);
                foreach (Liek l in ukazkove)
                {
                    foreach (int cas in l.Casy)
                    {
                        DateTime planovane = den.AddMinutes(cas);
                        bool uzite = nahoda.NextDouble() < 0.9;
                        data.Zaznamy.Add(new ZaznamDavky
                        {
                            LiekId = l.Id, NazovLieku = l.Nazov, Tablety = l.TabletNaDavku, Planovane = planovane,
                            Uzite = uzite, CasUzitia = uzite ? planovane.AddMinutes(nahoda.Next(0, 25)) : DateTime.MinValue
                        });
                    }
                }
            }

            // Dnešné dávky, ktorých čas už dávnejšie prešiel, označíme ako užité (aby ukážka pôsobila prirodzene).
            ZabezpecDnesneZaznamy();
            foreach (ZaznamDavky z in data.Zaznamy.Where(z => z.Planovane.Date == DateTime.Today && z.Planovane < DateTime.Now.AddMinutes(-30)))
            {
                z.Uzite = true;
                z.CasUzitia = z.Planovane.AddMinutes(5);
            }
        }

        // Nakreslí malú kapsulu zadanej farby – ikona lieku v zozname.
        private static Bitmap VytvorObrazokTabletky(Color farba)
        {
            Bitmap bmp = new Bitmap(28, 28);
            using (Graphics g = Graphics.FromImage(bmp))
            using (GraphicsPath kapsula = new GraphicsPath())
            using (SolidBrush vypln = new SolidBrush(farba))
            using (Pen obrys = new Pen(Color.FromArgb(120, 144, 156), 1.2f))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                kapsula.AddArc(3, 8, 12, 12, 90, 180);
                kapsula.AddArc(13, 8, 12, 12, 270, 180);
                kapsula.CloseFigure();
                g.FillPath(vypln, kapsula);
                g.DrawPath(obrys, kapsula);
                g.DrawLine(obrys, 14, 8, 14, 20);   // deliaca ryha tabletky
            }
            return bmp;
        }

        // Nakreslí logo: tyrkysový kruh s bielou kapsulou (zadaná veľkosť v pixeloch).
        private static Bitmap VytvorLogo(int velkost)
        {
            Bitmap bmp = new Bitmap(velkost, velkost);
            float k = velkost / 32f;   // logo je navrhnuté pre 32 × 32 a zväčšuje sa
            using (Graphics g = Graphics.FromImage(bmp))
            using (SolidBrush tyrkys = new SolidBrush(Vzhlad.Primarna))
            using (SolidBrush mata = new SolidBrush(Vzhlad.Mata))
            using (GraphicsPath kapsula = new GraphicsPath())
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);
                g.FillEllipse(tyrkys, 1 * k, 1 * k, 30 * k, 30 * k);
                kapsula.AddArc(6 * k, 11 * k, 10 * k, 10 * k, 90, 180);
                kapsula.AddArc(16 * k, 11 * k, 10 * k, 10 * k, 270, 180);
                kapsula.CloseFigure();
                g.FillPath(Brushes.White, kapsula);
                g.FillRectangle(mata, 16 * k, 11 * k, 5 * k, 10 * k);   // druhá polovica kapsuly mätová
                g.FillPie(mata, 16 * k, 11 * k, 10 * k, 10 * k, 270, 180);
            }
            return bmp;
        }

        // Ikona aplikácie (v záhlaví okna a v lište pri hodinách).
        private static Icon VytvorIkonu()
        {
            using (Bitmap bmp = VytvorLogo(32))
            {
                // GetHicon vytvorí Windows ikonu; skopírujeme ju a pôvodný handle uvoľníme, aby neunikala pamäť.
                IntPtr handle = bmp.GetHicon();
                try
                {
                    using (Icon docasna = Icon.FromHandle(handle))
                    {
                        return (Icon)docasna.Clone();
                    }
                }
                finally
                {
                    DestroyIcon(handle);
                }
            }
        }

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyIcon(IntPtr hIcon);
    }
}
