using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Coin_Toss
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void tossButton_Click(object sender, EventArgs e)
        {
            int side = new Random().Next(2); // 0 表示正面，1 表示反面。  

            if (side == 0)
            {
                headsPictureBox.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                headsPictureBox.Visible = false;
                tailsPictureBox.Visible = true;
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉目前的表單。
            this.Close();
        }

        // 修正：移除重複的 headsPictureBox_Click 方法，並依命名規則調整為符合 C# 標準命名慣例
        private void HeadsPictureBox_Click(object sender, EventArgs e)
        {
            // 處理使用者點選正面圖片的動作。
            int side = new Random().Next(2); // 0 表示正面，1 表示反面。  
            if (side == 0)
            {
                headsPictureBox.Visible = true;
                tailsPictureBox.Visible = false;
            }
            else
            {
                headsPictureBox.Visible = false;
                tailsPictureBox.Visible = true;
            }
        }
    }
}
