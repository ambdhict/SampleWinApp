using BusinessLogic.Interface;
using BusinessLogic.Repository;
using System.Windows.Forms;

namespace SampleWinApp
{
    public partial class Form1 : Form
    {
        private readonly Repository _repo; 
        private Dictionary<Control, Rectangle> _originalControlBounds = new Dictionary<Control, Rectangle>();
        private Dictionary<Control, float> _originalFontSizes = new Dictionary<Control, float>();
        private Size _originalFormSize;

        public Form1(Repository repo)
        {
            InitializeComponent();

            _originalFormSize = this.ClientSize;

            _originalControlBounds[label1] = label1.Bounds;
            _originalFontSizes[label1] = label1.Font.Size;

            // Also add other controls like pictureBox1, button, etc.
            _originalControlBounds[pictureBox1] = pictureBox1.Bounds;
            _originalControlBounds[button1] = button1.Bounds;
            _originalFontSizes[button1] = button1.Font.Size;
            _originalControlBounds[button2] = button2.Bounds;
            _originalFontSizes[button2] = button2.Font.Size;

            this.Resize += Form1_Resize;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2(_repo);
            frm2.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //MainForm frm2 = new MainForm();
            //frm2.Show();

            button2.Enabled = false;
            using (var dialog = new MainForm())
            {
                dialog.ShowDialog();
            }
            button2.Enabled = true;
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            float xScale = (float)this.ClientSize.Width / _originalFormSize.Width;
            float yScale = (float)this.ClientSize.Height / _originalFormSize.Height;

            foreach (var item in _originalControlBounds)
            {
                Control ctrl = item.Key;
                Rectangle original = item.Value;

                int newX = (int)(original.X * xScale);
                int newY = (int)(original.Y * yScale);
                int newWidth = (int)(original.Width * xScale);
                int newHeight = (int)(original.Height * yScale);

                ctrl.Bounds = new Rectangle(newX, newY, newWidth, newHeight);

                // Resize font
                if (_originalFontSizes.ContainsKey(ctrl))
                {
                    float originalFontSize = _originalFontSizes[ctrl];
                    // Use average scale for font
                    float scale = (xScale + yScale) / 2;
                    ctrl.Font = new Font(ctrl.Font.FontFamily, originalFontSize * scale, ctrl.Font.Style);
                }

                // Optional: maintain aspect ratio for PictureBox
                if (ctrl == pictureBox1)
                {
                    float desiredAspect = (float)original.Width / original.Height;
                    float actualAspect = (float)newWidth / newHeight;

                    if (Math.Abs(desiredAspect - actualAspect) > 0.01f)
                    {
                        if (actualAspect > desiredAspect)
                        {
                            newWidth = (int)(newHeight * desiredAspect);
                        }
                        else
                        {
                            newHeight = (int)(newWidth / desiredAspect);
                        }

                        ctrl.Bounds = new Rectangle(
                            newX + (newWidth < original.Width ? (original.Width - newWidth) / 2 : 0),
                            newY + (newHeight < original.Height ? (original.Height - newHeight) / 2 : 0),
                            newWidth,
                            newHeight
                        );
                    }
                }
            }
        }
    }
}
