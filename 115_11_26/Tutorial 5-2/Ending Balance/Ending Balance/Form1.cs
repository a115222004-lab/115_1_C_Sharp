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
            // Declare local variables.
            decimal startingBalance; // To hold the user's starting balance.
            decimal monthlyInterest; // To hold the user's monthly interest rate.
            int months; // To hold the number of months.

            // Validate the input and display an error message if any input
            // is invalid.
            if (!Validation.ValidateDecimal(startingBalTextBox.Text, out startingBalance))
            {
                MessageBox.Show("請輸入有效的初始餘額數值。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                startingBalTextBox.Focus();
                startingBalTextBox.SelectAll();
                return;
            }

            if (!Validation.ValidateInteger(monthsTextBox.Text, out months))
            {
                MessageBox.Show("請輸入有效的月份整數。", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error);
                monthsTextBox.Focus();
                monthsTextBox.SelectAll();
                return;
            }

            // Clear any existing items in the ListBox control.
            detailListBox.Items.Clear();

            // Calculate the ending balance for each month and display the
            // result in the ListBox.
            decimal endingBalance = startingBalance;
            for (int month = 1; month <= months; month++)
            {
                // Calculate the interest for this month.
                decimal interest = endingBalance * monthlyInterest;

                // Update the ending balance.
                endingBalance += interest;

                // Display the month and the ending balance in the ListBox.
                detailListBox.Items.Add($"第 {month} 個月：{endingBalance:C}");
            }

            // Display the ending balance in the label control.
            endingBalanceLabel.Text = endingBalance.ToString("C");
        }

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

        private void startingBalTextBox_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
