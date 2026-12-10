using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Cards
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            // 初始化表單元件。
            InitializeComponent();
        }

        private void showCardButton_Click(object sender, EventArgs e)
        {
            if (cardListBox.SelectedItem != null)
            {
                // 根據所選的撲克牌顯示對應的圖片。
                string selectedCard = cardListBox.SelectedItem.ToString();
                switch (selectedCard)
                {
                    case "黑桃 A":
                        aceSpadesPictureBox.Visible = true;
                        tenHeartsPictureBox.Visible = false;
                        kingClubsPictureBox.Visible = false;
                        break;
                    case "紅心 10":
                        aceSpadesPictureBox.Visible = false;
                        tenHeartsPictureBox.Visible = true;
                        kingClubsPictureBox.Visible = false;
                        break;
                    case "梅花 K":
                        aceSpadesPictureBox.Visible = false;
                        tenHeartsPictureBox.Visible = false;
                        kingClubsPictureBox.Visible = true;
                        break;
                }
            }
            else
            {
                // 如果沒有選擇撲克牌，顯示提示訊息。
                MessageBox.Show("請先選擇一張撲克牌。", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void aceSpadesPictureBox_Click(object sender, EventArgs e)
        {
            ShowCardInfo("黑桃 A", "這是一張黑桃 A。");
        }

        private void ShowCardInfo(string cardName, string description)
        {
            MessageBox.Show(description, cardName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void tenHeartsPictureBox_Click(object sender, EventArgs e)
        {
            ShowCardInfo("紅心 10", "這是一張紅心 10。");
        }

        private void kingClubsPictureBox_Click(object sender, EventArgs e)
        {
            ShowCardInfo("梅花 K", "這是一張梅花 K。");
        }
    }
}
