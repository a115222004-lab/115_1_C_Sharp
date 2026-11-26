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

namespace South_America
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void getCountriesButton_Click(object sender, EventArgs e)
        {
            StreamReader reader = new StreamReader("countries.txt");// 這裡是取得國家按鈕的點擊事件處理程式。

            string inputfile = reader.ReadToEnd(); // 讀取整個檔案內容。

            while (!reader.EndOfStream) // 當檔案還有內容時，繼續讀取。
            {
                string line = reader.ReadLine(); // 讀取一行。
                countriesListBox.Items.Add(line); // 將該行加入到 ListBox 中。
            }
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單。
            this.Close();
        }

        private void countriesListBox_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
