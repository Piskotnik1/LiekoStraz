using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LiekoStraz
{
    // Farby a pomocné funkcie pre jednotný moderný vzhľad celej aplikácie.
    // Všetky farby sú na jednom mieste – ak ich tu zmeníte, zmení sa celá aplikácia.
    public static class Vzhlad
    {
        public static readonly Color Pozadie = Color.FromArgb(238, 243, 242);        // svetlé pozadie okna
        public static readonly Color Karta = Color.White;                             // pozadie kariet
        public static readonly Color Ramik = Color.FromArgb(218, 227, 225);           // jemný okraj kariet
        public static readonly Color Primarna = Color.FromArgb(0, 121, 107);          // tyrkysová
        public static readonly Color PrimarnaSvetla = Color.FromArgb(0, 137, 123);    // pri prejdení myšou
        public static readonly Color PrimarnaTmava = Color.FromArgb(0, 71, 63);       // bočný panel
        public static readonly Color BocnyHover = Color.FromArgb(0, 95, 84);          // položka menu pod myšou
        public static readonly Color Mata = Color.FromArgb(77, 208, 181);             // zvýraznenie
        public static readonly Color Text = Color.FromArgb(38, 50, 56);               // hlavný text
        public static readonly Color TextSlaby = Color.FromArgb(96, 125, 139);        // popisky
        public static readonly Color Cervena = Color.FromArgb(198, 40, 40);
        public static readonly Color Oranzova = Color.FromArgb(230, 81, 0);
        public static readonly Color Zelena = Color.FromArgb(46, 125, 50);

        // Farby riadkov podľa stavu dávky (jemné pastelové odtiene).
        public static readonly Color RiadokUzite = Color.FromArgb(232, 245, 233);
        public static readonly Color RiadokVynechane = Color.FromArgb(255, 235, 238);
        public static readonly Color RiadokTeraz = Color.FromArgb(255, 243, 224);
        public static readonly Color RiadokMalaZasoba = Color.FromArgb(255, 248, 225);

        // Vytvorí obdĺžnik so zaoblenými rohmi (na kreslenie kariet a grafov).
        public static GraphicsPath ZaoblenyObdlznik(RectangleF r, float polomer)
        {
            GraphicsPath cesta = new GraphicsPath();
            float d = polomer * 2;
            if (d > r.Width) d = r.Width;
            if (d > r.Height) d = r.Height;
            if (d <= 0)
            {
                cesta.AddRectangle(r);
                return cesta;
            }
            cesta.AddArc(r.Left, r.Top, d, d, 180, 90);
            cesta.AddArc(r.Right - d, r.Top, d, d, 270, 90);
            cesta.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            cesta.AddArc(r.Left, r.Bottom - d, d, d, 90, 90);
            cesta.CloseFigure();
            return cesta;
        }
    }

    // Farby horného menu a stavového riadku (namiesto staromódnych šedých prechodov).
    public class FarbyMenu : ProfessionalColorTable
    {
        public override Color MenuStripGradientBegin { get { return Color.White; } }
        public override Color MenuStripGradientEnd { get { return Color.White; } }
        public override Color MenuItemSelected { get { return Color.FromArgb(224, 242, 241); } }
        public override Color MenuItemBorder { get { return Color.FromArgb(178, 223, 219); } }
        public override Color MenuItemSelectedGradientBegin { get { return Color.FromArgb(224, 242, 241); } }
        public override Color MenuItemSelectedGradientEnd { get { return Color.FromArgb(224, 242, 241); } }
        public override Color MenuItemPressedGradientBegin { get { return Color.FromArgb(178, 223, 219); } }
        public override Color MenuItemPressedGradientEnd { get { return Color.FromArgb(178, 223, 219); } }
        public override Color ToolStripDropDownBackground { get { return Color.White; } }
        public override Color ImageMarginGradientBegin { get { return Color.White; } }
        public override Color ImageMarginGradientMiddle { get { return Color.White; } }
        public override Color ImageMarginGradientEnd { get { return Color.White; } }
        public override Color MenuBorder { get { return Color.FromArgb(218, 227, 225); } }
        public override Color SeparatorDark { get { return Color.FromArgb(218, 227, 225); } }
        public override Color StatusStripGradientBegin { get { return Color.White; } }
        public override Color StatusStripGradientEnd { get { return Color.White; } }
    }
}
