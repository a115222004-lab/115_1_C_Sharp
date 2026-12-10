using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;

namespace Friend_File
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void writeNameButton_Click(object sender, EventArgs e)
        {
            // 取得使用者輸入的朋友姓名。
            OutOfMemoryException ex = new OutOfMemoryException();
            string friendName = nameTextBox.Text;
            // 將朋友姓名寫入檔案。
            using (StreamWriter writer = new StreamWriter("friends.txt", true))
            {
                writer.WriteLine(friendName);
            }
            // 清空文字方塊，準備下一次輸入。
            nameTextBox.Clear();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void promptLabel_Click(object sender, EventArgs e)
        {

        }

        private void nameTextBox_TextChanged(object sender, EventArgs e)
        {

        }

        private void saveFileDialog1_FileOk(object sender, CancelEventArgs e)
        {

        }
    }
}
