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

        public AnalogClockForm( string text ) : base( text )
        {
            InitializeComponent();
        }

        private void button1_Click( object sender, EventArgs e )
        {
            analogClock.Reset( DateTime.Now.Date.AddHours( 23 ).AddMinutes( 55 ) );
            //analogClock.Time = DateTime.Now.Date.AddHours( 23 ).AddMinutes( 55 );
        }


        private void InitializeComponent()
        {
            this.analogClock = new DraggableHandsAnalogClock.AnalogClock();
            this.button1 = new System.Windows.Forms.Button();
            this.panelMain.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelMain
            // 
            this.panelMain.Controls.Add( this.button1 );
            this.panelMain.Controls.Add( this.analogClock );
            this.panelMain.Controls.SetChildIndex( this.analogClock, 0 );
            this.panelMain.Controls.SetChildIndex( this.button1, 0 );
            // 
            // analogClock
            // 
            this.analogClock.Draw1MinuteTicks = true;
            this.analogClock.Draw5MinuteTicks = true;
            this.analogClock.HourHandColor = System.Drawing.Color.Navy;
            this.analogClock.Location = new System.Drawing.Point( 146, 11 );
            this.analogClock.MinuteHandColor = System.Drawing.Color.DeepSkyBlue;
            this.analogClock.Name = "analogClock";
            this.analogClock.SecondHandColor = System.Drawing.Color.Red;
            this.analogClock.ShowDigitalReadout = true;
            this.analogClock.Size = new System.Drawing.Size( 253, 253 );
            this.analogClock.TabIndex = 2;
            this.analogClock.TicksColor = System.Drawing.Color.Black;
            this.analogClock.Time = new System.DateTime( ( (long)( 0 ) ) );
            this.analogClock.UseSecondHand = false;
            this.analogClock.UseTimer = true;
            // 
            // button1
            // 
            this.button1.Location = new System.Drawing.Point( 441, 35 );
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size( 75, 23 );
            this.button1.TabIndex = 3;
            this.button1.Text = "button1";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler( this.button1_Click );
            // 
            // AnalogClockForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF( 6F, 13F );
            this.ClientSize = new System.Drawing.Size( 528, 306 );
            this.Name = "AnalogClockForm";
            this.panelMain.ResumeLayout( false );
            this.ResumeLayout( false );

        }

        private System.Windows.Forms.Button button1;

    }
}
