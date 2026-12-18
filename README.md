# LiekoStráž – strážca liekov

**Problém:** veľa ľudí, najmä starších, užíva naraz päť a viac liekov. Ľahko zabudnú dávku, užijú ju dvakrát alebo zamenia lieky. Nebezpečná je aj kombinácia liekov, ktoré sa navzájom ovplyvňujú, napríklad dva lieky s rovnakou účinnou látkou pod rôznymi obchodnými názvami. Takéto chyby sú častou príčinou zhoršenia zdravia aj hospitalizácií.

**Riešenie:** aplikácia vo Windows Forms, ktorá
- vedie **denný plán liekov** (karta „Dnes“) s veľkým písmom; užitý liek stačí zaškrtnúť,
- **pripomína dávky** bublinou a zvukom v lište pri hodinách, aj keď je okno minimalizované, a pripomienku opakuje každých 15 minút,
- **kontroluje interakcie** a **duplicitné účinné látky** (napr. Ibalgin + Nurofen = 2× ibuprofén) a **prekročenie denného maxima** (paracetamol, ibuprofén),
- z obchodného názvu (napr. „Ibalgin 400“) **sama rozpozná účinnú látku**,
- **stráži zásoby**: odpočítava tabletky a upozorní, keď liek vystačí na menej ako 7 dní,
- ukazuje **históriu a dodržiavanie liečby** (kalendár, percentá, graf za 14 dní),
- vytlačí **kartu liekov** s alergiami a kontaktom v núdzi pre lekára alebo záchranárov.

> Kontrola interakcií pokrýva len vybrané, všeobecne známe kombinácie a nenahrádza lekára ani lekárnika.

## Ako spustiť
Otvorte `LiekoStraz.sln` vo Visual Studiu 2022 a stlačte **F5** (projekt používa .NET Framework 4.8).
Pri prvom spustení vám aplikácia ponúkne ukážkové dáta.

## Použité komponenty
| Komponent | Využitie |
|---|---|
| Label, TextBox, Button, GroupBox, RadioButton, CheckBox | formulár lieku a nastavenia |
| NumericUpDown | sila lieku, počet tabliet, zásoba, tolerancia |
| ComboBox (s automatickým dopĺňaním) | výber účinnej látky |
| DateTimePicker (iba čas) | čas užívania |
| ListBox | časy lieku, dávky vybraného dňa |
| **CheckedListBox** | dni v týždni |
| **ListView** (so zaškrtávacími políčkami) | denný plán; zoznam liekov s ikonami |
| **ImageList** | farebné ikony tabletiek v zozname liekov |
| **ColorDialog** + **PictureBox** | výber a náhľad farby tabletky |
| **TabControl** | 4 karty |
| **RichTextBox** | farebný výpis upozornení na interakcie |
| **MonthCalendar** | história – tučne dni s vynechanou dávkou |
| **ProgressBar** | dnešný postup, dodržiavanie liečby |
| Panel + GDI+ | vlastný graf dodržiavania za 14 dní |
| **NotifyIcon** + **Timer** | pripomienky v lište, beh na pozadí |
| **ErrorProvider**, **ToolTip** | označenie chybných vstupov, nápovedy |
| **PrintDocument** + **PrintPreviewDialog** | tlač karty liekov (viacstranová) |
| **MenuStrip**, **StatusStrip** | menu, stavový riadok (s vlastnými farbami) |
| **Karta** – vlastný ovládací prvok (`Karta.cs`) | biele karty so zaoblenými rohmi a nadpisom namiesto GroupBoxu |
| Panel (bočné menu) + Button | moderná navigácia medzi kartami s ikonami; krúžok s dnešným postupom |

Farby celej aplikácie sú na jednom mieste v súbore `Vzhlad.cs`.

## Ošetrenie vstupov
prázdny / krátky názov, názov bez písmen, chýbajúca účinná látka (upozornenie), počet tabliet 0 alebo deliteľný horšie ako na štvrtiny, žiadny čas užívania, duplicitný čas, viac ako 12 časov, žiadny deň, duplicitný liek, označenie dávky, ktorá je až o viac ako 2 hodiny (otázka), zrušenie záznamu o užití (otázka), odstránenie lieku (otázka), meno pacienta bez písmen, chýbajúca tlačiareň, poškodený súbor s dátami (záloha a pokračovanie), chyby pri ukladaní.

## Štruktúra projektu
- `Program.cs` – spustenie aplikácie
- `Form1.cs` – logika hlavného okna
- `Form1.Designer.cs` – rozloženie okna (otvoriteľné v návrhári)
- `Models/` – Liek, ZaznamDavky, UlozeneData (+ Pacient)
- `Services/` – databáza liekov a interakcií, ukladanie do XML, pomocné textové funkcie
