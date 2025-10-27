using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ClickerGame
{
    public partial class Form1 : Form
    {
        private int clickCount = 0;
        private int timeLeft = 10;
        private bool isGameActive = false;

        public Form1()
        {
            InitializeComponent();
            UpdateDisplay();
            buttonReset.Enabled = true;
            buttonClick.Enabled = false; 
        }
        private void StartGame()
        {
            clickCount = 0;
            timeLeft = 10;
            isGameActive = true;
            UpdateDisplay();
            buttonClick.Enabled = true;
            gameTimer.Start();
        }
        private void ResetGame()
        {
            gameTimer.Stop();
            isGameActive = false;
            timeLeft = 10;
            clickCount = 0;
            UpdateDisplay();
            buttonClick.Enabled = false;
            buttonReset.Enabled = true;
        }
        private void UpdateDisplay()
        {
            labelTimer.Text = $"Время: {timeLeft}";
            labelClicks.Text = $"Нажатий: {clickCount}";
        }
        private void buttonReset_Click(object sender, EventArgs e)
        {
            StartGame();
        }
        private void buttonClick_Click(object sender, EventArgs e)
        {
            if (!isGameActive) return;
            clickCount++;
            UpdateDisplay();
        }
        private void gameTimer_Tick(object sender, EventArgs e)
        {
            if (!isGameActive) return;
            timeLeft--;
            UpdateDisplay();
            if (timeLeft <= 0)
            {
                EndGame();
            }
        }
        private void EndGame()
        {
            gameTimer.Stop();
            isGameActive = false;
            buttonClick.Enabled = false;
            string message = $"Время вышло!\nВаш результат: {clickCount} нажатий";
            MessageBox.Show(message, "Игра окончена");
            buttonReset.Enabled = true;
        }
    }
}
