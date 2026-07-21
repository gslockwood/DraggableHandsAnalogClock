using System;

namespace DraggableHandsAnalogClock
{
    public partial class AnalogClockForm : GFSBasicForm.BasicForm
    {
        public DateTime Time
        {
            get { return this.analogClock.Time; }
            set { this.analogClock.Time = value; }
        }

        public bool UseTimer { get { return analogClock.UseTimer; } set { analogClock.UseTimer = value; } }
        public bool UseSecondHand { get { return analogClock.UseSecondHand; } set { analogClock.UseSecondHand = value; } }
        public bool ShowDigitalReadout { get { return analogClock.ShowDigitalReadout; } set { analogClock.ShowDigitalReadout = value; } }


        private DraggableHandsAnalogClock.AnalogClock analogClock;
        public AnalogClockForm() : base()
        {
            InitializeComponent();
        }

        public AnalogClockForm(string text) : base(text)
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            analogClock.Reset(DateTime.Now.Date.AddHours(23).AddMinutes(55));
            //analogClock.Time = DateTime.Now.Date.AddHours( 23 ).AddMinutes( 55 );
        }

        private void ButtonSnap_Click(object sender, EventArgs e)
        {
            this.Time = RoundToNearest15Minutes(this.Time);
        }

        private static DateTime RoundToNearest15Minutes(DateTime dt)
        {
            int minutes = (int)Math.Round(dt.Minute / 15.0) * 15;
            DateTime result = dt.Date.AddHours(dt.Hour).AddMinutes(minutes);
            return result.AddTicks(-( result.Ticks % TimeSpan.TicksPerSecond )); // strip sub-second remainder if any
        }


        private void InitializeComponent()
        {
            this.analogClock = new DraggableHandsAnalogClock.AnalogClock();
            this.buttonSnap = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add(this.buttonSnap);
            this.panelMain.Controls.Add(this.analogClock);
            this.panelMain.Controls.SetChildIndex(this.analogClock, 0);
            this.panelMain.Controls.SetChildIndex(this.buttonSnap, 0);
            // 
            // analogClock
            // 
            this.analogClock.Draw1MinuteTicks = true;
            this.analogClock.Draw5MinuteTicks = true;
            this.analogClock.HourHandColor = System.Drawing.Color.Navy;
            this.analogClock.Location = new System.Drawing.Point(146, 11);
            this.analogClock.MinuteHandColor = System.Drawing.Color.DeepSkyBlue;
            this.analogClock.Name = "analogClock";
            this.analogClock.SecondHandColor = System.Drawing.Color.Red;
            this.analogClock.ShowDigitalReadout = true;
            this.analogClock.Size = new System.Drawing.Size(253, 253);
            this.analogClock.TabIndex = 2;
            this.analogClock.TicksColor = System.Drawing.Color.Black;
            this.analogClock.Time = new System.DateTime(( (long)( 0 ) ));
            this.analogClock.UseSecondHand = false;
            this.analogClock.UseTimer = true;
            // 
            // buttonSnap
            // 
            this.buttonSnap.Location = new System.Drawing.Point(461, 252);
            this.buttonSnap.Name = "buttonSnap";
            this.buttonSnap.Size = new System.Drawing.Size(64, 23);
            this.buttonSnap.TabIndex = 3;
            this.buttonSnap.Text = "Snap";
            this.buttonSnap.UseVisualStyleBackColor = true;
            this.buttonSnap.Click += new System.EventHandler(this.ButtonSnap_Click);
            // 
            // AnalogClockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.ClientSize = new System.Drawing.Size(528, 306);
            this.Name = "AnalogClockForm";
            this.panelMain.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Button buttonSnap;

    }
}
