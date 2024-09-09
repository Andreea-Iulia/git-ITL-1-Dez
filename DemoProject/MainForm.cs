using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoProject
{
    public partial class MainForm : Form
    {
        private int counterInt;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }

        private void CountBtn_Click(object sender, EventArgs e)
        {
            counterInt++;
            lblCount.Text = $"Count: {counterInt}";
        }

        private void ColourBtn_Click(object sender, EventArgs e)
        {
            ColourBtn.BackColor = Color.BurlyWood;
        }
    }
}
