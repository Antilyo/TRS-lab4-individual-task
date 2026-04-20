using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.MemoryMappedFiles;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TRS_lab4_individual_task
{
    public partial class Form1 : Form
    {
        private MemoryMappedFile mmf;

        public Form1()
        {
            InitializeComponent();

            // створюємо непостійний зіставлений в пам'яті файл
            mmf = MemoryMappedFile.CreateNew("stringAnalysis", 2048);

            string path = @"C:\Users\User\source\repos\TRS lab4 individual task 2\TRS lab4 individual task 2\bin\Debug\TRS lab4 individual task 2.exe";
            try
            {
                Process.Start(path);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Не вдалося запустити другу програму: {ex.Message}");
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string inputText = textBox1.Text;

            using (MemoryMappedViewStream stream = mmf.CreateViewStream())
            {
                BinaryWriter writer = new BinaryWriter(stream);
                writer.Write(inputText);
            }
            MessageBox.Show("Рядок відправлено в пам'ять!", "Успіх");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            mmf?.Dispose();
            base.OnFormClosed(e);
        }
    }
}
