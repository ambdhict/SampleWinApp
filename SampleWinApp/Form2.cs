using BusinessLogic.Repository;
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
    public partial class Form2 : Form
    {
        private readonly Repository _repo;
        public Form2(Repository repo)
        {
            InitializeComponent();

            _repo = repo;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //var fname = _repo.GetCustomerName(Guid.Parse("b4865770-32fc-4f06-954e-14861adc9b80"));

            //MessageBox.Show(fname);


        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
}
