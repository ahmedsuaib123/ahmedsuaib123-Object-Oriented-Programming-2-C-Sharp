using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Calculator
{
    public partial class Calculator : Form
    {
        string input = string.Empty;
        string operand1 = string.Empty;
        string operand2 = string.Empty;
        char operation;
        double result = 0.0;

        public Calculator()
        {
            InitializeComponent();

            textBox1.Text = "0";

           
        }

        private void btn_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;

            if (input == "0" && b.Text != ".")
            {
                input = b.Text;
            }
            else
            {
                input += b.Text;
            }
            textBox1.Text = input;
        }

        private void Operator_Click(object sender, EventArgs e)
        {
            Button b = (Button)sender;
            operand1 = input;

            if (b.Text == "x")
            {
                operation = '*';
            }
            else
            {
                operation = b.Text[0];
            }

            input = string.Empty;
            textBox1.Text = "0";
        }

        private void btnEqual_Click(object sender, EventArgs e)
        {
            operand2 = input;
            double num1, num2;
            double.TryParse(operand1, out num1);
            double.TryParse(operand2, out num2);

            switch (operation)
            {
                case '+':
                    result = num1 + num2;
                    break;
                case '-':
                    result = num1 - num2;
                    break;
                case '*':
                    result = num1 * num2;
                    break;
                case '/':
                    if (num2 != 0)
                        result = num1 / num2;
                    else
                        MessageBox.Show("Division by zero not allowed!");
                    break;
            }

            textBox1.Text = result.ToString();
            input = result.ToString();
        }

        private void btnClearAll_Click(object sender, EventArgs e)
        {
            input = string.Empty;
            operand1 = string.Empty;
            operand2 = string.Empty;
            operation = '\0';
            result = 0.0;
            textBox1.Text = "0";
        }

        private void btnClearEntry_Click(object sender, EventArgs e)
        {
            input = string.Empty;
            textBox1.Text = "0";
        }

        private void btnBackspace_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(input))
            {
                input = input.Substring(0, input.Length - 1);
                if (string.IsNullOrEmpty(input))
                {
                    textBox1.Text = "0";
                }
                else
                {
                    textBox1.Text = input;
                }
                    
            }
            else
            {
                textBox1.Text = "0";
            }
        }

        private void button21_Click(object sender, EventArgs e)
        {
            new GuessNumber().Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(input))
            {
                textBox1.Text = "0";
                return;
            }

            double number;
            if (double.TryParse(input, out number))
            {
                double square = number * 2;
                textBox1.Text = square.ToString();
                input = square.ToString(); 
            }
            else
            {
                textBox1.Text = "Invalid input!";
                input = string.Empty;
            }
        }
    }
}
