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
        private int clickCount = 0;
        
        public MainForm()
        {
            InitializeComponent();
            this.button1.Click += new EventHandler(this.button1_Click);
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            clickCount++;
            button1.Text = $"Klicks: {clickCount}";
        }
    }
}
