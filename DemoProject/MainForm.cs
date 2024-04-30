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
    }
}
