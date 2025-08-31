    using System;
    using System.Windows.Forms;

    namespace LastHT
    {
        public partial class Form1 : Form
        {
            private MyArray arr;

            public Form1()
            {
                InitializeComponent();
                int[] numbers = new int[] { 1, 2, 3, 4, 5, 8, 11, 14 };
                arr = new MyArray(numbers);
            }

            private void buttonLess_Click(object sender, EventArgs e)
            {
                int value;
                if (int.TryParse(textBoxValue.Text, out value))
                    labelResult.Text = "Less: " + arr.Less(value);
                else
                    MessageBox.Show("Enter an integer.");
            }

            private void buttonGreater_Click(object sender, EventArgs e)
            {
                int value;
                if (int.TryParse(textBoxValue.Text, out value))
                    labelResult.Text = "Greater: " + arr.Greater(value);
                else
                    MessageBox.Show("Enter an integer.");
            }

            private void buttonEven_Click(object sender, EventArgs e)
            {
                arr.ShowEven();
            }

            private void buttonOdd_Click(object sender, EventArgs e)
            {
                arr.ShowOdd();
            }
        }
    }
