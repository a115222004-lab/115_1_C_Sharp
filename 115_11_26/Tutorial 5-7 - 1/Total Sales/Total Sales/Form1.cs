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
using System.Linq.Expressions;

namespace Total_Sales
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void calculateButton_Click(object sender, EventArgs e)
        {
            using (StreamReader reader = new StreamReader("SalesData.txt"))
            {
                InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("zh-TW"));

            decimal totalSales = 0m;

            while (!reader.EndOfStream)
            {
                string line = reader.ReadLine();
                if (decimal.TryParse(line, out decimal sales))
                {
                    totalSales += sales;
                }
            }   
         InputLanguage.CurrentInputLanguage = InputLanguage.FromCulture(new System.Globalization.CultureInfo("en-US"));

            totalLabel.Text = totalSales.ToString("C");
            {
                    openFileDialog1.Filter = "Text files (*.txt)|*.txt|All files (*.*)|*.*";
                    if (openFileDialog1.ShowDialog() == DialogResult.OK)
                    {
                        string filePath = openFileDialog1.FileName;
                        using (StreamReader reader2 = new StreamReader(filePath))
                        {
                            decimal totalSales2 = 0m;
                            while (!reader2.EndOfStream)
                            {
                                string line = reader2.ReadLine();
                                if (decimal.TryParse(line, out decimal sales))
                                {
                                    totalSales2 += sales;
                                }
                            }
                            totalLabel.Text = totalSales2.ToString("C");
                        }
                    }
                }// 計算按鈕點擊事件處理
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // 關閉表單
            this.Close();
        }

        private void totalLabel_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string filePath = openFileDialog.FileName;
                    using (StreamReader reader = new StreamReader(filePath))
                    {
                        decimal totalSales = 0m;
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (decimal.TryParse(line, out decimal sales))
                            {
                                totalSales += sales;
                            }
                        }
                        totalLabel.Text = totalSales.ToString("C");
                    }
                }
            }
        }
    }
}
