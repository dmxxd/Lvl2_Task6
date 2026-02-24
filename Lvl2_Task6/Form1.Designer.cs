using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lvl2_Task6
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private TextBox txtInput;
        private Button btnAdd;
        private Button btnCount;
        private Button btnReset;
        private Button btnGenerateRandom;
        private ListBox listBoxNumbers;
        private ListBox listBoxResult;
        private Label lblStatus;
        private Label label1;
        private Label label2;
        private Label label3;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtInput = new TextBox();
            this.btnAdd = new Button();
            this.btnCount = new Button();
            this.btnReset = new Button();
            this.btnGenerateRandom = new Button();
            this.listBoxNumbers = new ListBox();
            this.listBoxResult = new ListBox();
            this.lblStatus = new Label();
            this.label1 = new Label();
            this.label2 = new Label();
            this.label3 = new Label();
            this.SuspendLayout();

            this.label1.AutoSize = true;
            this.label1.Font = new Font("Microsoft Sans Serif", 10F, FontStyle.Bold);
            this.label1.Location = new Point(12, 9);
            this.label1.Name = "label1";
            this.label1.Size = new Size(212, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Задача 6: Подсчет дубликатов";

            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new Point(12, 40);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new Size(131, 13);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Введите 10 чисел (1-10):";

            this.txtInput.Location = new Point(15, 60);
            this.txtInput.Name = "txtInput";
            this.txtInput.Size = new Size(150, 20);
            this.txtInput.TabIndex = 2;

            this.btnAdd.Location = new Point(180, 58);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new Size(75, 23);
            this.btnAdd.TabIndex = 3;
            this.btnAdd.Text = "Добавить";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new EventHandler(this.btnAdd_Click);

            this.btnGenerateRandom.Location = new Point(270, 58);
            this.btnGenerateRandom.Name = "btnGenerateRandom";
            this.btnGenerateRandom.Size = new Size(120, 23);
            this.btnGenerateRandom.TabIndex = 4;
            this.btnGenerateRandom.Text = "Случайные числа";
            this.btnGenerateRandom.UseVisualStyleBackColor = true;
            this.btnGenerateRandom.Click += new EventHandler(this.btnGenerateRandom_Click);

            this.label2.AutoSize = true;
            this.label2.Location = new Point(15, 90);
            this.label2.Name = "label2";
            this.label2.Size = new Size(96, 13);
            this.label2.TabIndex = 5;
            this.label2.Text = "Введенные числа:";

            this.listBoxNumbers.FormattingEnabled = true;
            this.listBoxNumbers.Location = new Point(15, 110);
            this.listBoxNumbers.Name = "listBoxNumbers";
            this.listBoxNumbers.Size = new Size(200, 160);
            this.listBoxNumbers.TabIndex = 6;

            this.label3.AutoSize = true;
            this.label3.Location = new Point(230, 90);
            this.label3.Name = "label3";
            this.label3.Size = new Size(114, 13);
            this.label3.TabIndex = 7;
            this.label3.Text = "Статистика вхождений:";

            this.listBoxResult.FormattingEnabled = true;
            this.listBoxResult.Location = new Point(230, 110);
            this.listBoxResult.Name = "listBoxResult";
            this.listBoxResult.Size = new Size(220, 160);
            this.listBoxResult.TabIndex = 8;

            this.btnCount.Enabled = false;
            this.btnCount.Location = new Point(15, 280);
            this.btnCount.Name = "btnCount";
            this.btnCount.Size = new Size(150, 30);
            this.btnCount.TabIndex = 9;
            this.btnCount.Text = "Подсчитать дубликаты";
            this.btnCount.UseVisualStyleBackColor = true;
            this.btnCount.Click += new EventHandler(this.btnCount_Click);

            this.btnReset.Enabled = false;
            this.btnReset.Location = new Point(180, 280);
            this.btnReset.Name = "btnReset";
            this.btnReset.Size = new Size(100, 30);
            this.btnReset.TabIndex = 10;
            this.btnReset.Text = "Сброс";
            this.btnReset.UseVisualStyleBackColor = true;
            this.btnReset.Click += new EventHandler(this.btnReset_Click);

            this.AutoScaleDimensions = new SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(474, 341);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.btnCount);
            this.Controls.Add(this.listBoxResult);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.listBoxNumbers);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.btnGenerateRandom);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.label1);
            this.Name = "Form1";
            this.Text = "Подсчет дубликатов";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}

