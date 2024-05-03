using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DemoProject
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        public int counter = 0;

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }

        private void btnCounter_Click(object sender, EventArgs e)
        {
            counter++;
            label_counter.Text = counter.ToString();
        }

        private void btnColourChange_Click(object sender, EventArgs e)
        {
            btnColourChange.BackColor = Color.Aqua;
        }

        private void btnCloseApplication_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
