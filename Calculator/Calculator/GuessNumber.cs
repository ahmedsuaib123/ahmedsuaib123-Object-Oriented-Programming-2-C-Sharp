using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Calculator
{
    public partial class GuessNumber : Form
    {
        private int secret;               
        private int attempts;             
        private Random rng = new Random(); 

        public GuessNumber()
        {
            InitializeComponent();
            StartNewGame();
        }

        private void StartNewGame()
        {
            secret = rng.Next(1, 11); 
            attempts = 0;
            button1.Enabled = true;
            textBox1.Clear();
            textBox1.Focus();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out int userGuess))
            {
                MessageBox.Show("Please Enter a valid number");
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            if (userGuess < 1 || userGuess > 10)
            {
               
                textBox1.Clear();
                textBox1.Focus();
                return;
            }

            attempts++;

            if (userGuess == secret)
            {
                MessageBox.Show( "Correct! The number was {secret}. Attempts: {attempts}");
                EndGamePrompt();
            }
            else if (userGuess > secret)
            {
                MessageBox.Show("Less Than! Try again.");
            }
            else
            {
                MessageBox.Show("Greater Than! Try again.");
            }

            if (attempts == 3 && userGuess != secret)
            {
                MessageBox.Show("Out of attempts");
                EndGamePrompt();
            }

            textBox1.Clear();
            textBox1.Focus();
        }

        private void EndGamePrompt()
        {
            button1.Enabled = false;

            DialogResult result = MessageBox.Show(
                "Do you want to play again?",
                "Game Over",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                StartNewGame();
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            StartNewGame();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}

