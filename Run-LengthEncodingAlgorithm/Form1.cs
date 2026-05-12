using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Run_LengthEncodingAlgorithm
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string input = textBox1.Text.Trim();

            if (string.IsNullOrEmpty(input))
            {
                label1.Text = "Поле порожнє!";
                return;
            }

            if (char.IsDigit(input[0]))
            {
                label1.Text = Decompress(input);
            }
            else
            {
                label1.Text = Compress(input);
            }
        }

        private string Compress(string input)
        {
            if (string.IsNullOrEmpty(input)) return "";

            StringBuilder result = new StringBuilder();
            int count = 1;

            for (int i = 0; i < input.Length; i++)
            {
                if (i + 1 < input.Length && input[i] == input[i + 1])
                {
                    count++;
                }
                else
                {
                    result.Append(count).Append(input[i]);
                    count = 1;
                }
            }
            return result.ToString();
        }

        private string Decompress(string input)
        {
            StringBuilder result = new StringBuilder();
            string numberStr = "";

            foreach (char c in input)
            {
                if (char.IsDigit(c))
                {
                    numberStr += c;
                }
                else if (numberStr != "")
                {
                    int count = int.Parse(numberStr);
                    result.Append(new string(c, count));
                    numberStr = "";
                }
            }
            return result.ToString();
        }
    }
 }
