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
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";
        }

        private void btnCloseApplication_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private int clickCount = 0;
        private void btnCounter_Click(object sender, EventArgs e)
        {
            clickCount++;
            lblCounter.Text = "Clicks: " + clickCount;
        }

        private void btnColor_Click(object sender, EventArgs e)
        {
            if (btnColor.BackColor == Color.Orange)

            {
                btnColor.BackColor = Color.LightSkyBlue;
            }

            else

            {  
                btnColor.BackColor = Color.Orange;
            }
        }
    }
}
