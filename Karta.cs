using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace LiekoStraz
{
    // Vlastný ovládací prvok: biela „karta“ so zaoblenými rohmi, jemným tieňom a nadpisom.
    // Používa sa namiesto staromódneho GroupBoxu. Po skompilovaní ju nájdete aj v Toolboxe.
    public class Karta : Panel
    {
        private string nadpis = "";
        private Font pismoNadpisu;

        public Karta()
        {
            // Kreslíme sami a cez dvojitý buffer, aby karta neblikala.
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = Vzhlad.Karta;
        }

        // Nadpis karty (zobrazí sa vľavo hore tučne). Prázdny = bez nadpisu.
        [Category("Vzhľad"), Description("Nadpis zobrazený v ľavom hornom rohu karty."), DefaultValue("")]
        public string Nadpis
        {
            get { return nadpis; }
            set
            {
                nadpis = value ?? "";
                Invalidate();
            }
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            if (pismoNadpisu != null)
            {
                pismoNadpisu.Dispose();
                pismoNadpisu = null;   // vytvorí sa znova pri ďalšom kreslení
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            float m = DeviceDpi / 96f;   // mierka pri zväčšenom zobrazení Windows (125 %, 150 %...)

            // Rohy mimo karty vyplníme farbou rodiča, aby zaoblenie vyzeralo čisto.
            g.Clear(Parent != null ? Parent.BackColor : Vzhlad.Pozadie);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            RectangleF obdlznik = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 2.5f * m);
            using (GraphicsPath tien = Vzhlad.ZaoblenyObdlznik(new RectangleF(obdlznik.X, obdlznik.Y + 2 * m, obdlznik.Width, obdlznik.Height), 10 * m))
            using (SolidBrush stetecTiena = new SolidBrush(Color.FromArgb(18, 0, 60, 50)))
            {
                g.FillPath(stetecTiena, tien);
            }
            using (GraphicsPath karta = Vzhlad.ZaoblenyObdlznik(obdlznik, 10 * m))
            using (SolidBrush vypln = new SolidBrush(BackColor))
            using (Pen okraj = new Pen(Vzhlad.Ramik))
            {
                g.FillPath(vypln, karta);
                g.DrawPath(okraj, karta);
            }

            if (nadpis.Length > 0)
            {
                if (pismoNadpisu == null)
                {
                    pismoNadpisu = new Font(Font.FontFamily, Font.Size + 1.5f, FontStyle.Bold);
                }
                TextRenderer.DrawText(g, nadpis, pismoNadpisu, new Point((int)(16 * m), (int)(12 * m)),
                    Vzhlad.PrimarnaTmava, BackColor, TextFormatFlags.NoPadding);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && pismoNadpisu != null)
            {
                pismoNadpisu.Dispose();
                pismoNadpisu = null;
            }
            base.Dispose(disposing);
        }
    }
}
