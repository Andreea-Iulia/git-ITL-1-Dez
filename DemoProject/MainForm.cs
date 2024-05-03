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
        private Random random = new Random();
        
        public MainForm()
        {
            InitializeComponent();
            this.countButton.Click += new EventHandler(this.countButton_Click);
            this.colorChangeButton.Click += new EventHandler(this.colorChangeButton_Click);
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }

        private void countButton_Click(object sender, EventArgs e)
        {
            clickCount++;
            countButton.Text = $"Clicks: {clickCount}";
        }

        private void colorChangeButton_Click(object sender, EventArgs e)
        {
            int r = random.Next(255);
            int g = random.Next(255);
            int b = random.Next(255);
            colorChangeButton.BackColor = Color.FromArgb(r, g, b);
        }

        private void countButton_Click_1(object sender, EventArgs e)
        {

        }

        private void btnCloseApplication_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
