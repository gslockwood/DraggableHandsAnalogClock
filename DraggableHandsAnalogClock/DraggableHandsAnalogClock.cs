using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DraggableHandsAnalogClock
{
    /// <summary>
    /// Control name: Analog Clock Control
    /// </summary>
    public class AnalogClock : System.Windows.Forms.UserControl
    {
        public delegate void TimeChangedEventHandler( DateTime dateTime );
        public event TimeChangedEventHandler TimeChanged;

        const float PI = 3.141592654F;

        DateTime dateTime;

        private DateTime time;
        public DateTime Time
        {
            get { return time; }
            set
            {
                //time = value; dateTime = time; SpecialPaint( time ); 
                time = value;
                dateTime = time;

                //repaint
                SpecialPaint( time );
                labelDigitalReadout.Text = time.ToString( "HH:mm" );

                TimeChanged?.Invoke( time );

            }
        }

        float fRadius;
        float fCenterX;
        float fCenterY;
        float fCenterCircleRadius;

        float fHourLength;
        float fMinLength;
        float fSecLength;

        float fHourThickness;
        float fMinThickness;
        float fSecThickness;

        bool bDraw5MinuteTicks = true;
        bool bDraw1MinuteTicks = true;
        float fTicksThickness = 1;

        bool isHitHour;
        bool isHitMinute;
        PolygonF currentHourPolygonF;
        PolygonF currentMinutePolygonF;

        Color hrColor = Color.DarkMagenta;
        Color minColor = Color.Green;
        Color secColor = Color.Red;
        Color circleColor = Color.Red;
        Color ticksColor = Color.Black;

        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Label labelDigitalReadout;
        private System.ComponentModel.IContainer components;

        public bool UseTimer { get; set; }
        public bool UseSecondHand { get; set; }

        public bool showDigitalReadout;
        public bool ShowDigitalReadout
        {
            get { return showDigitalReadout; }
            set { showDigitalReadout = value; labelDigitalReadout.Visible = showDigitalReadout; }
        }

        public AnalogClock()
        {
            dateTime = DateTime.Now;

            // This call is required by the Windows.Forms Form Designer.
            InitializeComponent();

            // TODO: Add any initialization after the InitializeComponent call
            ShowDigitalReadout = true;
        }

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        protected override void Dispose( bool disposing )
        {
            if( disposing )
            {
                if( components != null )
                {
                    components.Dispose();
                }
            }
            base.Dispose( disposing );
        }

        #region Component Designer generated code
        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.timer1 = new System.Windows.Forms.Timer( this.components );
            this.labelDigitalReadout = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // timer1
            // 
            this.timer1.Enabled = true;
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler( this.timer1_Tick );
            // 
            // labelDigitalReadout
            // 
            this.labelDigitalReadout.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.labelDigitalReadout.Font = new System.Drawing.Font( "Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ( (byte)( 0 ) ) );
            this.labelDigitalReadout.Location = new System.Drawing.Point( 0, 124 );
            this.labelDigitalReadout.Name = "labelDigitalReadout";
            this.labelDigitalReadout.Size = new System.Drawing.Size( 150, 26 );
            this.labelDigitalReadout.TabIndex = 3;
            this.labelDigitalReadout.Text = "00:00";
            this.labelDigitalReadout.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // AnalogClock
            // 
            this.Controls.Add( this.labelDigitalReadout );
            this.Name = "AnalogClock";
            this.Load += new System.EventHandler( this.AnalogClock_Load );
            this.Paint += new System.Windows.Forms.PaintEventHandler( this.AnalogClock_Paint );
            this.KeyPress += new System.Windows.Forms.KeyPressEventHandler( this.AnalogClock_KeyPress );
            this.KeyUp += new System.Windows.Forms.KeyEventHandler( this.AnalogClock_KeyUp );
            this.MouseDown += new System.Windows.Forms.MouseEventHandler( this.AnalogClock_MouseDown );
            this.MouseMove += new System.Windows.Forms.MouseEventHandler( this.AnalogClock_MouseMove );
            this.MouseUp += new System.Windows.Forms.MouseEventHandler( this.AnalogClock_MouseUp );
            this.Resize += new System.EventHandler( this.AnalogClock_Resize );
            this.ResumeLayout( false );

        }
        #endregion

        private void AnalogClock_Load( object sender, System.EventArgs e )
        {
            //labelDigitalReadout.Visible = ShowDigitalReadout;

            if( !UseTimer )
                timer1.Enabled = false;
            else
                timer1.Enabled = true;

            //dateTime = DateTime.Now;
            this.AnalogClock_Resize( sender, e );
        }

        private void timer1_Tick( object sender, System.EventArgs e )
        {
            //this.dateTime = DateTime.Now;

            this.dateTime = dateTime.AddSeconds( 1 );
            this.Refresh();
        }

        public void Start()
        {
            if( !UseTimer ) return;

            timer1.Enabled = true;
            this.Refresh();
        }

        public void Stop()
        {
            if( !UseTimer ) return;

            timer1.Enabled = false;
        }

        private void DrawLine( float fThickness, float fLength, Color color, float fRadians, Graphics graphics )
        {
            graphics.DrawLine( new Pen( color, fThickness ),
                fCenterX - (float)( fLength / 9 * System.Math.Sin( fRadians ) ),
                fCenterY + (float)( fLength / 9 * System.Math.Cos( fRadians ) ),
                fCenterX + (float)( fLength * System.Math.Sin( fRadians ) ),
                fCenterY - (float)( fLength * System.Math.Cos( fRadians ) ) );
        }

        private PointF[] DrawPolygon( float fThickness, float fLength, Color color, float fRadians, Graphics graphics )
        {
            PointF A = new PointF( (float)( fCenterX + fThickness * 2 * System.Math.Sin( fRadians + PI / 2 ) ),
                (float)( fCenterY - fThickness * 3 * System.Math.Cos( fRadians + PI / 2 ) ) );
            PointF B = new PointF( (float)( fCenterX + fThickness * 2 * System.Math.Sin( fRadians - PI / 2 ) ),
                (float)( fCenterY - fThickness * 3 * System.Math.Cos( fRadians - PI / 2 ) ) );
            PointF C = new PointF( (float)( fCenterX + fLength * System.Math.Sin( fRadians ) ),
                (float)( fCenterY - fLength * System.Math.Cos( fRadians ) ) );
            PointF D = new PointF( (float)( fCenterX - fThickness * 4 * System.Math.Sin( fRadians ) ),//4
                (float)( fCenterY + fThickness * 4 * System.Math.Cos( fRadians ) ) );
            PointF[] points = { A, D, B, C };

            graphics.FillPolygon( new SolidBrush( color ), points );

            return points;
        }

        public class PolygonF
        {
            private PointF[] points;
            public PolygonF( PointF[] pts )
            {
                this.points = pts;
            }
            public bool Contains( PointF pt )
            {
                int l = points.Length;
                int i2 = l - 1;
                float x = pt.X;
                float y = pt.Y;
                int cnt = 0;
                for( int i1 = 0; i1 < l; i1++ )
                {
                    float x1 = points[i1].X;
                    float y1 = points[i1].Y;
                    float x2 = points[i2].X;
                    float y2 = points[i2].Y;
                    if( ( ( x1 < x ) && ( x2 > x ) ) || ( ( x1 > x ) && ( x2 < x ) ) )
                    {
                        float ycross = ( x - x1 ) * ( y2 - y1 ) / ( x2 - x1 ) + y1;
                        if( ycross < y )
                            cnt++;
                    }
                    i2 = i1;
                }
                return ( ( cnt & 1 ) == 1 );
            }
        }
        private void AnalogClock_Paint( object sender, System.Windows.Forms.PaintEventArgs e )
        {
            if( moving ) return;


            labelDigitalReadout.Text = dateTime.ToString( "HH:mm" );

            e.Graphics.SmoothingMode = SmoothingMode.HighQuality;

            float fRadHr = ( dateTime.Hour % 12 + dateTime.Minute / 60F ) * 30 * PI / 180;
            float fRadMin = ( dateTime.Minute ) * 6 * PI / 180;
            float fRadSec = ( dateTime.Second ) * 6 * PI / 180;
            PointF[] currentHourPoints = DrawPolygon( this.fHourThickness, this.fHourLength, hrColor, fRadHr, e.Graphics );
            PointF[] currentMinutePoints = DrawPolygon( this.fMinThickness, this.fMinLength, minColor, fRadMin, e.Graphics );

            if( UseSecondHand )
                DrawLine( this.fSecThickness, this.fSecLength, secColor, fRadSec, e.Graphics );

            currentHourPolygonF = new PolygonF( currentHourPoints );
            currentMinutePolygonF = new PolygonF( currentMinutePoints );

            for( int i = 0; i < 60; i++ )
            {
                if( this.bDraw5MinuteTicks == true && i % 5 == 0 ) // Draw 5 minute ticks
                {
                    e.Graphics.DrawLine( new Pen( ticksColor, fTicksThickness ),
                        fCenterX + (float)( this.fRadius / 1.50F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.50F * System.Math.Cos( i * 6 * PI / 180 ) ),
                        fCenterX + (float)( this.fRadius / 1.65F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.65F * System.Math.Cos( i * 6 * PI / 180 ) ) );
                }
                else if( this.bDraw1MinuteTicks == true ) // draw 1 minute ticks
                {
                    e.Graphics.DrawLine( new Pen( ticksColor, fTicksThickness ),
                        fCenterX + (float)( this.fRadius / 1.50F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.50F * System.Math.Cos( i * 6 * PI / 180 ) ),
                        fCenterX + (float)( this.fRadius / 1.55F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.55F * System.Math.Cos( i * 6 * PI / 180 ) ) );
                }
            }

            //draw circle at center
            e.Graphics.FillEllipse( new SolidBrush( circleColor ), fCenterX - fCenterCircleRadius / 2, fCenterY - fCenterCircleRadius / 2, fCenterCircleRadius, fCenterCircleRadius );
        }

        private void AnalogClock_Resize( object sender, System.EventArgs e )
        {
            this.Width = this.Height;
            this.fRadius = this.Height / 2;
            this.fCenterX = this.ClientSize.Width / 2;
            this.fCenterY = this.ClientSize.Height / 2;
            this.fHourLength = (float)this.Height / 3 / 1.65F;
            this.fMinLength = (float)this.Height / 3 / 1.20F;
            this.fSecLength = (float)this.Height / 3 / 1.15F;
            this.fHourThickness = (float)this.Height / 100;
            this.fMinThickness = (float)this.Height / 150 + 2;
            this.fSecThickness = (float)this.Height / 200;
            this.fCenterCircleRadius = this.Height / 50;
            this.Refresh();
        }

        public Color HourHandColor
        {
            get { return this.hrColor; }
            set { this.hrColor = value; }
        }

        public Color MinuteHandColor
        {
            get { return this.minColor; }
            set { this.minColor = value; }
        }

        public Color SecondHandColor
        {
            get { return this.secColor; }
            set
            {
                this.secColor = value;
                this.circleColor = value;
            }
        }

        public Color TicksColor
        {
            get { return this.ticksColor; }
            set { this.ticksColor = value; }
        }

        public bool Draw1MinuteTicks
        {
            get { return this.bDraw1MinuteTicks; }
            set { this.bDraw1MinuteTicks = value; }
        }

        public bool Draw5MinuteTicks
        {
            get { return this.bDraw5MinuteTicks; }
            set { this.bDraw5MinuteTicks = value; }
        }


        private void AnalogClock_MouseDown( object sender, System.Windows.Forms.MouseEventArgs e )
        {
            double deltaX = e.X - this.fCenterX;
            double deltaY = e.Y - this.fCenterX;

            double ans = Math.Sqrt( deltaX * deltaX + deltaY * deltaY );
            if( ans > this.fHourLength ) return;

            if( UseTimer )
                timer1.Enabled = false;

            isHitHour = false;
            isHitMinute = false;

            PointF temp = new PointF( e.X, e.Y );
            isHitHour = currentHourPolygonF.Contains( temp );
            isHitMinute = currentMinutePolygonF.Contains( temp );

            moving = true;

        }

        bool moving = false;
        private void AnalogClock_MouseUp( object sender, System.Windows.Forms.MouseEventArgs e )
        {
            moving = false;
            this.Refresh();
            if( UseTimer )
                timer1.Enabled = true;

        }

        private void AnalogClock_MouseMove( object sender, System.Windows.Forms.MouseEventArgs e )
        {
            if( !moving ) return;

            if( ( e.X < 50 ) || ( e.X > this.Width - 50 ) ) return;
            if( ( e.Y < 50 ) || ( e.Y > this.Height - 50 ) ) return;
            if( !isHitHour && !isHitMinute ) return;

            CalulateNew( new Point( e.X, e.Y ) );
            //
        }

        internal void Reset( DateTime time )
        {
            this.Time = time;
            firstTime = true;
        }


        bool firstTime = true;

        private void CalulateNew( Point point )
        {
            int mousePointX = point.X; int mousePointY = point.Y;

            if( isHitHour )
            {
                int xDiff = mousePointX - this.Width / 2;
                int yDiff = this.Height / 2 - mousePointY;

                if( xDiff == 0 )
                    xDiff = 1;
                if( yDiff == 0 )
                    yDiff = 1;

                double radiants = 0;

                radiants = Math.Atan2( (double)xDiff, (double)yDiff );

                double time = radiants * 3.8197 / 2;
                if( xDiff < 0 )
                {
                    double posRads = PI - Math.Abs( radiants );
                    time = 6 + posRads * 3.8197 / 2;
                }


                int hour = (int)time;
                int min = (int)( ( time - (double)hour ) * 60 );

                if( firstTime )
                {
                    firstTime = false;
                    hour = dateTime.Hour;
                }
                else
                {
                    if( hour == 11 && dateTime.Hour == 0 )
                        hour = 23;

                    else if( hour == 1 && dateTime.Hour == 12 )
                        hour = 13;

                    else if( hour == 0 && dateTime.Hour == 23 )
                        hour = 0;

                    else if( hour == 0 && dateTime.Hour >= 11 )
                        hour += 12;

                    else if( hour > 0 )
                    {
                        if( dateTime.Hour < 12 )
                            hour += 0;

                        else
                            if( dateTime.Hour == 12 )
                            hour = 11;
                        else
                            hour += 12;
                    }

                }

                dateTime = dateTime.AddHours( -1 * dateTime.Hour ).AddHours( hour );
                dateTime = dateTime.AddMinutes( -1 * dateTime.Minute ).AddMinutes( min );

                /*
                dateTime = dateTime.AddHours( -1 * dateTime.Hour );
                dateTime = dateTime.AddHours( hour );
                dateTime = dateTime.AddMinutes( -1 * dateTime.Minute );
                dateTime = dateTime.AddMinutes( min );
                */
            }
            else if( isHitMinute )
            {
                int xDiff = mousePointX - this.Width / 2;
                int yDiff = this.Height / 2 - mousePointY;

                if( xDiff == 0 )
                    xDiff = 1;
                if( yDiff == 0 )
                    yDiff = 1;

                double radiants = 0;

                radiants = Math.Atan2( (double)xDiff, (double)yDiff );

                double minutes = radiants * 9.46897962;
                if( xDiff < 0 )
                {
                    double posRads = PI - Math.Abs( radiants );
                    minutes = 30 + posRads * 9.46897962;
                }

                dateTime = dateTime.AddSeconds( -1 * dateTime.Second );
                int hour = dateTime.Hour;
                int min = dateTime.Minute;

                dateTime = dateTime.AddMinutes( -1 * dateTime.Minute );
                dateTime = dateTime.AddMinutes( minutes );
                if( min == 59 && dateTime.Minute == 0 )
                    dateTime = dateTime.AddHours( 1 );
                else if( min == 0 && dateTime.Minute == 59 )
                    dateTime = dateTime.AddHours( -1 );

            }

            Time = dateTime;

            //time = dateTime;
            //TimeChanged?.Invoke( time );

            ////repaint
            //SpecialPaint( dateTime );
            //labelDigitalReadout.Text = dateTime.ToString( "HH:mm" );
            //
        }

        private void SpecialPaint( DateTime dateTime )
        {
            Graphics graphics = this.CreateGraphics();

            //graphics.Clear( this.BackColor );
            RectangleF circleRect = new RectangleF( fCenterX - fSecLength, fCenterY - fSecLength, fSecLength * 2, fSecLength * 2 );
            var path = new GraphicsPath();
            path.AddArc( circleRect, 0, 360 );
            path.CloseFigure();

            graphics.SmoothingMode = SmoothingMode.HighSpeed;

            graphics.FillPath( new SolidBrush( BackColor ), path );

            float fRadHr = ( dateTime.Hour % 12 + dateTime.Minute / 60F ) * 30 * PI / 180;
            float fRadMin = ( dateTime.Minute ) * 6 * PI / 180;
            float fRadSec = ( dateTime.Second ) * 6 * PI / 180;
            PointF[] currentHourPoints = DrawPolygon( this.fHourThickness, this.fHourLength, hrColor, fRadHr, graphics );
            PointF[] currentMinutePoints = DrawPolygon( this.fMinThickness, this.fMinLength, minColor, fRadMin, graphics );

            //DrawLine( this.fSecThickness, this.fSecLength, secColor, fRadSec, graphics );

            currentHourPolygonF = new PolygonF( currentHourPoints );
            currentMinutePolygonF = new PolygonF( currentMinutePoints );

            /*
            for( int i = 0; i < 60; i++ )
            {
                if( this.bDraw5MinuteTicks == true && i % 5 == 0 ) // Draw 5 minute ticks
                {
                    graphics.DrawLine( new Pen( ticksColor, fTicksThickness ),
                        fCenterX + (float)( this.fRadius / 1.50F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.50F * System.Math.Cos( i * 6 * PI / 180 ) ),
                        fCenterX + (float)( this.fRadius / 1.65F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.65F * System.Math.Cos( i * 6 * PI / 180 ) ) );
                }
                else if( this.bDraw1MinuteTicks == true ) // draw 1 minute ticks
                {
                    graphics.DrawLine( new Pen( ticksColor, fTicksThickness ),
                        fCenterX + (float)( this.fRadius / 1.50F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.50F * System.Math.Cos( i * 6 * PI / 180 ) ),
                        fCenterX + (float)( this.fRadius / 1.55F * System.Math.Sin( i * 6 * PI / 180 ) ),
                        fCenterY - (float)( this.fRadius / 1.55F * System.Math.Cos( i * 6 * PI / 180 ) ) );
                }
            }

            //draw circle at center
            graphics.FillEllipse( new SolidBrush( circleColor ), fCenterX - fCenterCircleRadius / 2, fCenterY - fCenterCircleRadius / 2, fCenterCircleRadius, fCenterCircleRadius );
            */

        }

        private void AnalogClock_KeyPress( object sender, System.Windows.Forms.KeyPressEventArgs e )
        {
            //if( e.k == Keys.Left ) 
            //{ }
        }

        private void AnalogClock_KeyUp( object sender, KeyEventArgs e )
        {
            if( e.KeyCode == Keys.Left )
            {
                dateTime = dateTime.AddMinutes( -1 );
                Time = dateTime;
                //SpecialPaint( dateTime );
            }
            else if( e.KeyCode == Keys.Right )
            {
                dateTime = dateTime.AddMinutes( 1 );
                Time = dateTime;
                //SpecialPaint( dateTime );
            }

        }

    }
}
