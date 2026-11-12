using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Color_Theme
{
    public partial class Form1 : Form
    {
        const int yellow = 1;
        const int red = 2;
        const int white = 3;
        const int normal = 4;

        private int colorChoice = normal;
        public Form1()
        {
            InitializeComponent();
        }

        private void yellowRadioButton_CheckedChanged(object sender, EventArgs e)
        {
           colorChoice = yellow;
       
        }

        private void redRadioButton_CheckedChanged(object sender, EventArgs e)
        {colorChoice = red;
            colorChoice = red;
        }

        private void whiteRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = white;    
        }

        private void normalRadioButton_CheckedChanged(object sender, EventArgs e)
        {
            colorChoice = normal;
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void confurmbutton_Click(object sender, EventArgs e)
        {
            switch(colorChoice)
            {
                case yellow:
                    this.BackColor = Color.Yellow;
                    break;
                case red:
                    this.BackColor = Color.Red;
                    break;
                case white:
                    this.BackColor = Color.White;
                    break;
                case normal:
                    this.BackColor = SystemColors.Control;
                    break;
            }
        }
    }
}
