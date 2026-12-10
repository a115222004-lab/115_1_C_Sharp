using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lights
{
    public partial class Form1 : Form
    {

        public Form1()
        {
            // 初始化表單元件。
            InitializeComponent();
        }
        private void switchButton_Click(object sender, EventArgs e)
        {
            // 切換燈泡圖片的顯示狀態。
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void lightOnPictureBox_Click(object sender, EventArgs e)
        {
            if (lightOnPictureBox.Visible)
            {
                lightOnPictureBox.Visible = false;
                lightOffPictureBox.Visible = true;
                lightStateLabel.Text = "燈泡狀態：關";
            }
            else
            {
                lightOnPictureBox.Visible = true;
                lightOffPictureBox.Visible = false;
                lightStateLabel.Text = "燈泡狀態：開";
            }
        }

        private void lightOffPictureBox_Click(object sender, EventArgs e)
        {
            lightOffPictureBox.Visible = false;
            lightOnPictureBox.Visible = true;
            lightStateLabel.Text = "燈泡狀態：開";
        }
    }
}
