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
        int buttonCount = 0;
        int colorCount = 1;

        public MainForm()
        {
            InitializeComponent();
        }

        private void btnClickThis_Click(object sender, EventArgs e)
        {
            lblHelloWorld.Text = "Hello World!";

        }

        private void ButtonClickCount_Click(object sender, EventArgs e)
        {
            buttonCount++;

            labelButtonCount.Text = String.Format("Click Count: {0}", buttonCount);

        }

        private void changeColor_Click(object sender, EventArgs e)
        {
            colorCount++;

            if (colorCount % 2 == 0) {
                this.changeColor.BackColor = System.Drawing.Color.Red;
            }
            else
            {
                this.changeColor.BackColor = System.Drawing.Color.Yellow;

            }
        }

        private void btnCloseApplication_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
