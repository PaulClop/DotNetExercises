using System.Globalization;

namespace NewYear
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            UpdateCountdown();  
            timer1.Start();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            UpdateCountdown();
        }

        private void UpdateCountdown()
        {
            DateTime today = DateTime.Today;

            DateTime newYear = new DateTime(today.Year + 1, 1, 1);

            int daysLeft = (newYear - today).Days;

            lblToday.Text = "Today: " + today.ToString("dddd, d MMMM yyyy", CultureInfo.InvariantCulture);
            lblDays.Text = daysLeft.ToString();
            lblCaption.Text = (daysLeft == 1 ? "day" : "days") + " until New Year " + newYear.Year;

            TimeSpan exact = newYear - DateTime.Now;
            lblExact.Text = $"Exact: {exact.Days}d {exact.Hours:00}h {exact.Minutes:00}m {exact.Seconds:00}s";
        }
    }
}
