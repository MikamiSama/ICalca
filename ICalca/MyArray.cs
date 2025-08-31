using System.Text;
using System.Windows.Forms;

namespace LastHT
{
    class MyArray : ICalc, IOutput2
    {
        private int[] data;

        public MyArray(int[] arr)
        {
            data = arr;
        }

        public int Less(int valueToCompare)
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
                if (data[i] < valueToCompare) count++;
            return count;
        }

        public int Greater(int valueToCompare)
        {
            int count = 0;
            for (int i = 0; i < data.Length; i++)
                if (data[i] > valueToCompare) count++;
            return count;
        }

        public void ShowEven()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
                if (data[i] % 2 == 0) { if (sb.Length > 0) sb.Append(" "); sb.Append(data[i]); }
            MessageBox.Show("Even: " + sb.ToString());
        }

        public void ShowOdd()
        {
            StringBuilder sb = new StringBuilder();
            for (int i = 0; i < data.Length; i++)
                if (data[i] % 2 != 0) { if (sb.Length > 0) sb.Append(" "); sb.Append(data[i]); }
            MessageBox.Show("Odd: " + sb.ToString());
        }
    }
}
