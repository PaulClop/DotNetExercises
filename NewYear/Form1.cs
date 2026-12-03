using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Globalization;

namespace NewYear
{
    public partial class Form1 : Form
    {
        class Spark
        {
            public float X, Y, VX, VY, Life;
        }

        readonly Random rnd = new Random();
        readonly List<Spark> sparks = new List<Spark>();
        readonly List<Point> fuse = new List<Point>();
        Point mouse;
        bool mouseInside;

        Image? background;

        readonly Font fontDate = new Font("Segoe UI", 11F);
        readonly Font fontBig = new Font("Segoe UI", 60F, FontStyle.Bold);
        readonly Font fontCaption = new Font("Segoe UI", 14F);
        readonly Font fontExact = new Font("Segoe UI", 10F);

        string todayText = "", daysText = "", captionText = "", exactText = "";

        public Form1()
        {
            InitializeComponent();

            string path = Path.Combine(AppContext.BaseDirectory, "background.gif");
            if (File.Exists(path))
            {
                background = Image.FromFile(path);
                ImageAnimator.Animate(background, (s, e) => { });
            }

            UpdateCountdown();
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateCountdown();
            MoveFuse();
            Invalidate();
        }

        private void UpdateCountdown()
        {
            DateTime today = DateTime.Today;

            DateTime newYear = new DateTime(today.Year + 1, 1, 1);

            int daysLeft = (newYear - today).Days;

            todayText = "Today: " + today.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture);
            daysText = daysLeft.ToString();
            captionText = (daysLeft == 1 ? "day" : "days") + " until New Year " + newYear.Year;

            TimeSpan exact = newYear - DateTime.Now;
            exactText = $"Exact: {exact.Days}d {exact.Hours:00}h {exact.Minutes:00}m {exact.Seconds:00}s";
        }

        private void MoveFuse()
        {
            mouse = PointToClient(Cursor.Position);
            mouseInside = ClientRectangle.Contains(mouse);

            if (mouseInside)
            {
                fuse.Add(mouse);

                for (int i = 0; i < 4; i++)
                {
                    double angle = rnd.NextDouble() * Math.PI * 2;
                    float speed = 1f + (float)rnd.NextDouble() * 3f;
                    sparks.Add(new Spark
                    {
                        X = mouse.X,
                        Y = mouse.Y,
                        VX = (float)Math.Cos(angle) * speed,
                        VY = (float)Math.Sin(angle) * speed - 1f,
                        Life = 1f
                    });
                }
            }

            if (fuse.Count > 25 || (!mouseInside && fuse.Count > 0))
                fuse.RemoveAt(0);

            for (int i = sparks.Count - 1; i >= 0; i--)
            {
                Spark sp = sparks[i];
                sp.X += sp.VX;
                sp.Y += sp.VY;
                sp.VY += 0.15f;
                sp.Life -= 0.04f;
                if (sp.Life <= 0) sparks.RemoveAt(i);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            float k = ClientSize.Height / 360f;

            if (background != null)
            {
                ImageAnimator.UpdateFrames(background);
                g.DrawImage(background, ClientRectangle);
            }
            else
            {
                g.Clear(Color.White);
            }

            DrawText(g, todayText, fontDate, Color.Gray, 62 * k, 25 * k);
            DrawText(g, daysText, fontBig, Color.FromArgb(0, 120, 215), 90 * k, 120 * k);
            DrawText(g, captionText, fontCaption, Color.FromArgb(40, 40, 40), 208 * k, 30 * k);
            DrawText(g, exactText, fontExact, Color.Gray, 244 * k, 22 * k);

            DrawFuse(g);
        }

        private void DrawText(Graphics g, string text, Font font, Color color, float y, float height)
        {
            using var format = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            using var brush = new SolidBrush(color);
            g.DrawString(text, font, brush, new RectangleF(0, y, ClientSize.Width, height), format);
        }

        private void DrawFuse(Graphics g)
        {
            for (int i = 1; i < fuse.Count; i++)
            {
                float t = i / (float)fuse.Count;
                Color c = Color.FromArgb((int)(255 * t), 255, (int)(80 + 100 * t), 0);
                using var pen = new Pen(c, 3) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawLine(pen, fuse[i - 1], fuse[i]);
            }

            foreach (Spark sp in sparks)
            {
                int alpha = (int)(255 * sp.Life);
                Color c = sp.Life > 0.6f ? Color.FromArgb(alpha, 255, 200, 40)
                        : sp.Life > 0.3f ? Color.FromArgb(alpha, 255, 130, 20)
                        : Color.FromArgb(alpha, 220, 50, 20);
                using var pen = new Pen(c, 2f);
                g.DrawLine(pen, sp.X, sp.Y, sp.X - sp.VX * 2, sp.Y - sp.VY * 2);
            }

            if (mouseInside)
            {
                using var glow = new SolidBrush(Color.FromArgb(90, 255, 140, 0));
                g.FillEllipse(glow, mouse.X - 12, mouse.Y - 12, 24, 24);
                using var core = new SolidBrush(Color.FromArgb(255, 255, 190, 40));
                g.FillEllipse(core, mouse.X - 4, mouse.Y - 4, 8, 8);
            }
        }
    }
}