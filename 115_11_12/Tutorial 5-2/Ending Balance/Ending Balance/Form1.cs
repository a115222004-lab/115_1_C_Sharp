using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ending_Balance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
     
        private void calculateButton_Click(object sender, EventArgs e)
        {
            if(decimal.TryParse(startingBalTextBox.Text, out decimal startingBalance) &&
                int.TryParse(monthsTextBox.Text, out int months))
            {
                // Calculate the ending balance.
                decimal endingBalance = startingBalance;
                detailListBox.Items.Clear();
                for (int month = 1; month <= months; month++)
                {
                    endingBalance += endingBalance * 0.005m; // 0.5% interest
                    detailListBox.Items.Add($"Month {month}: {endingBalance:C}");
                }
                // Display the ending balance.
                endingBalanceLabel.Text = endingBalance.ToString("C");
            }
            else
            {
                MessageBox.Show("Please enter valid numeric values for starting balance and months.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        DataTableClearEventArgs DataTableClearEventArgs;
        private void clearButton_Click(object sender, EventArgs e)
        {
            // Clear the TextBoxes, the endingBalanceLabel control,
            // and the ListBox.
            startingBalTextBox.Text = "";
            monthsTextBox.Text = "";
            endingBalanceLabel.Text = "";
            detailListBox.Items.Clear();

            // Reset the focus.
            startingBalTextBox.Focus();
        }

        private void exitButton_Click(object sender, EventArgs e)
        {
            // Close the form.
            this.Close();
        }

        private void monthsTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!int.TryParse(monthsTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid integer for months.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                monthsTextBox.Text = "";
                monthsTextBox.Focus();
            }   
        }

        private void startingBalTextBox_TextChanged(object sender, EventArgs e)
        {
            if (!decimal.TryParse(startingBalTextBox.Text, out _))
            {
                MessageBox.Show("Please enter a valid decimal number for starting balance.", "Input Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                startingBalTextBox.Text = "";
                startingBalTextBox.Focus();
            }   
        }
    }
}
