using System;
using System.Drawing;
using System.Windows.Forms;

namespace GFSBasicForm
{
    public partial class BasicForm : Form
    {
        public BasicForm()
        {
            InitializeComponent();
        }

        public BasicForm( string text )
        {
            InitializeComponent();

            this.Text = text;
            //
        }

        public new string Text { set { base.Text = value; } }
        public Bitmap Image { set { pictureBox.Image = value; } }
        public new Icon Icon { set { base.Icon = value; } }

        protected void buttonClose_Click( object sender, EventArgs e )
        {
            this.Close();
        }
        /*
        internal void SetPictureBoxImage( Bitmap bitmap )
        {
            pictureBox.Image = bitmap;
        }
        internal void SetIcon( Icon icon )
        {
            Icon = icon;
        }

        internal void SetTitle( string text )
        {
            Text = text;
        }
        */

    }

}
