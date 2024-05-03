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
        int count = 0;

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

        private void button1_Click(object sender, EventArgs e)
        {
            count++;
            label1.Text = Convert.ToString(count);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Random rnd = new Random();
            int farbe = rnd.Next(0, 5);
            switch (farbe) {
                case 1:
                    button2.BackColor = Color.Blue; break;
                case 2:
                    button2.BackColor = Color.White; break;
                case 3:
                    button2.BackColor = Color.Red; break;
                case 4:
                    button2.BackColor = Color.Green; break;
                case 5:
                    button2.BackColor = Color.Yellow; break;
                default:
                    button2.BackColor = Color.WhiteSmoke; break;
            }
        }
    }
}
