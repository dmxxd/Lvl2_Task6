using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Lvl2_Task6
{
    public partial class Form1 : Form
    {
        int[] numbers = new int[10];
        int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (currentIndex < 10) // проверка лимита
            {
                if (int.TryParse(txtInput.Text, out int value))
                {
                    numbers[currentIndex] = value;
                    listBoxNumbers.Items.Add($"Элемент {currentIndex + 1}: {value}");
                    currentIndex++;
                    txtInput.Clear();
                    txtInput.Focus();

                    if (currentIndex == 10) // если ввели 10 чисел
                    {
                        btnAdd.Enabled = false;
                        txtInput.Enabled = false;
                        btnCount.Enabled = true;
                        lblStatus.Text = "Введены все 10 чисел. Можно подсчитать дубликаты.";
                    }
                }
                else
                {
                    MessageBox.Show("Введите корректное целое число!", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCount_Click(object sender, EventArgs e)
        {
            CountDuplicates();
        }

        private void CountDuplicates()
        {
            listBoxResult.Items.Clear();
            bool[] counted = new bool[10]; // массив для отметки уже подсчитанных чисел

            for (int i = 0; i < numbers.Length; i++) // проходим по элементам
            {
                if (!counted[i]) // если не подсчитан
                {
                    int count = 1; 
                    // ищем такие же элементы правее
                    for (int j = i + 1; j < numbers.Length; j++)
                    {
                        if (numbers[i] == numbers[j]) // если нашли совпадение
                        {
                            count++;
                            counted[j] = true;
                        }
                    }

                    string result = $"Число {numbers[i]} встречается {count} раз(а)";
                    listBoxResult.Items.Add(result);
                    counted[i] = true; // отмечаем подсчитанный элемент
                }
            }
        }

        private void btnGenerateRandom_Click(object sender, EventArgs e)
        {
            Random random = new Random();
            numbers = new int[10];
            currentIndex = 10;
            listBoxNumbers.Items.Clear();

            // заполняем числами от 1 до 10
            for (int i = 0; i < 10; i++)
            {
                numbers[i] = random.Next(1, 11); 
                listBoxNumbers.Items.Add($"Элемент {i + 1}: {numbers[i]}");
            }

            btnAdd.Enabled = false;
            txtInput.Enabled = false;
            btnCount.Enabled = true;
            btnReset.Enabled = true;
            lblStatus.Text = "Сгенерирован случайный массив. Можно подсчитать дубликаты.";
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            numbers = new int[10];
            currentIndex = 0;
            listBoxNumbers.Items.Clear();
            listBoxResult.Items.Clear();
            txtInput.Clear();
            txtInput.Enabled = true;
            btnAdd.Enabled = true;
            btnCount.Enabled = false;
            lblStatus.Text = "Введите 10 чисел (1-10):";
            txtInput.Focus();
        }
    }
}
