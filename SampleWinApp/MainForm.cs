using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SampleWinApp
{
    public partial class MainForm : Form
    {
        // Store initial sizes and positions
        private Size originalFormSize;
        private Rectangle originalPictureBoxRect;
        private Rectangle originalButtonRect1;
        private Rectangle originalButtonRect2;
        private Rectangle originalLabelRect2;

        public MainForm()
        {
            InitializeComponent();

            this.Resize += MainForm_Resize;
            // Ensuring the PictureBox is centered when the form loads
            //CenterPictureBox();


            originalFormSize = this.ClientSize;
            originalPictureBoxRect = new Rectangle(pictureBox1.Location, pictureBox1.Size);
            originalButtonRect1 = new Rectangle(button1.Location, button1.Size);
            originalButtonRect2 = new Rectangle(button2.Location, button2.Size);
            originalLabelRect2 = new Rectangle(label1.Location, label1.Size);

        }

        // Centering the PictureBox in the MainForm
        //private void CenterPictureBox()
        //{
        //    pictureBox1.Left = (this.ClientSize.Width - pictureBox1.Width) / 2;
        //    pictureBox1.Top = (this.ClientSize.Height - pictureBox1.Height) / 2;
        //}

        private void ResizeControl(Control control, Rectangle originalRect)
        {
            float xRatio = (float)this.ClientSize.Width / originalFormSize.Width;
            float yRatio = (float)this.ClientSize.Height / originalFormSize.Height;

            int newX = (int)(originalRect.X * xRatio);
            int newY = (int)(originalRect.Y * yRatio);
            int newWidth = (int)(originalRect.Width * xRatio);
            int newHeight = (int)(originalRect.Height * yRatio);

            control.Bounds = new Rectangle(newX, newY, newWidth, newHeight);
        }

        private void MainForm_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            // Center the PictureBox when the form is resized
            //CenterPictureBox();


            ResizeControl(pictureBox1, originalPictureBoxRect);
            ResizeControl(button1, originalButtonRect1);
            ResizeControl(button2, originalButtonRect2);
            ResizeControl(label1, originalLabelRect2);

        }
    }
}
