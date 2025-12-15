using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            // Инициализация ListBox с функциями
            listBox1.Items.Add("sin");
            listBox1.Items.Add("cos");
            listBox1.Items.Add("tg");
            listBox1.SelectedIndex = 0;

            // Подписка на события изменения
            textBox1.TextChanged += UpdateResult;
            listBox1.SelectedIndexChanged += UpdateResult;
        }


        private void UpdateResult(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBox1.Text))
            {
                textBox3.Text = "0";
                return;
            }

            if (!double.TryParse(textBox1.Text, out double inputValue))
            {
                textBox3.Text = "Ошибка ввода";
                return;
            }

            string selectedFunction = listBox1.SelectedItem.ToString();
            double result = 0;

            switch (selectedFunction)
            {
                case "sin":
                    result = Math.Sin(inputValue);
                    break;
                case "cos":
                    result = Math.Cos(inputValue);
                    break;
                case "tg":
                    result = Math.Tan(inputValue);
                    break;
            }

            textBox3.Text = result.ToString();
        }
    }
}
