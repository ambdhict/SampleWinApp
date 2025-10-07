using BusinessLogic.Interface;
using BusinessLogic.Repository;

namespace SampleWinApp
{
    public partial class Form1 : Form
    {
        private readonly Repository _repo;

        public Form1(Repository repo)
        {
            InitializeComponent();

            _repo = repo;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 frm2 = new Form2(_repo);
            frm2.Show();
        }
    }
}
