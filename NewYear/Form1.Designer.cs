namespace NewYear
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblToday = new Label();
            lblDays = new Label();
            lblCaption = new Label();
            lblExact = new Label();
            timer1 = new System.Windows.Forms.Timer(components);
            SuspendLayout();
            lblToday.Font = new Font("Segoe UI", 11F);
            lblToday.ForeColor = Color.Gray;
            lblToday.Location = new Point(0, 20);
            lblToday.Name = "lblToday";
            lblToday.Size = new Size(420, 25);
            lblToday.TabIndex = 0;
            lblToday.Text = "Today:";
            lblToday.TextAlign = ContentAlignment.MiddleCenter;
            lblDays.Font = new Font("Segoe UI", 54F, FontStyle.Bold);
            lblDays.ForeColor = Color.FromArgb(0, 120, 215);
            lblDays.Location = new Point(0, 50);
            lblDays.Name = "lblDays";
            lblDays.Size = new Size(420, 100);
            lblDays.TabIndex = 1;
            lblDays.Text = "0";
            lblDays.TextAlign = ContentAlignment.MiddleCenter;
            lblCaption.Font = new Font("Segoe UI", 13F);
            lblCaption.ForeColor = Color.FromArgb(40, 40, 40);
            lblCaption.Location = new Point(0, 150);
            lblCaption.Name = "lblCaption";
            lblCaption.Size = new Size(420, 30);
            lblCaption.TabIndex = 2;
            lblCaption.Text = "days until New Year";
            lblCaption.TextAlign = ContentAlignment.MiddleCenter;
            //
            // lblExact
            //
            lblExact.Font = new Font("Segoe UI", 10F);
            lblExact.ForeColor = Color.Gray;
            lblExact.Location = new Point(0, 200);
            lblExact.Name = "lblExact";
            lblExact.Size = new Size(420, 25);
            lblExact.TabIndex = 3;
            lblExact.Text = "Exact:";
            lblExact.TextAlign = ContentAlignment.MiddleCenter;
            timer1.Interval = 1000;
            timer1.Tick += timer1_Tick;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 250);
            Controls.Add(lblToday);
            Controls.Add(lblDays);
            Controls.Add(lblCaption);
            Controls.Add(lblExact);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "New Year Countdown";
            ResumeLayout(false);
        }

        #endregion

        private Label lblToday;
        private Label lblDays;
        private Label lblCaption;
        private Label lblExact;
        private System.Windows.Forms.Timer timer1;
    }
}
