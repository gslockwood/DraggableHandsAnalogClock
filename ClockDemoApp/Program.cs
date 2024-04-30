using System;
using System.Windows.Forms;

namespace ClockDemoApp
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault( false );

            DraggableHandsAnalogClock.AnalogClockForm form = new DraggableHandsAnalogClock.AnalogClockForm( "DraggableHandsAnalogClock" );
            //var form = new DraggableHandsAnalogClock.AnalogClockForm( "DraggableHandsAnalogClock" );
            form.UseTimer = false;
            form.ShowDigitalReadout = true;
            form.UseSecondHand = false;

            form.StartPosition = FormStartPosition.CenterScreen;
            form.Image = ClockDemoApp.Properties.Resources.clock;
            form.Time = DateTime.Now.AddDays( -1 ).AddHours( -5 );

            form.Time = DateTime.Now.Date.AddHours( 23 ).AddMinutes( 55 );

            Application.Run( form );
            //
        }
    }
}
