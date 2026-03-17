using System;
using System.Collections.Generic;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Header;

namespace WindowsFormsApp1
{
    // ── ФОРМА ─────────────────────────────────────────────────────
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            textBox3.Multiline = true;
            textBox3.ScrollBars = ScrollBars.Vertical;
            textBox3.Font = new System.Drawing.Font("Courier New", 9f);
        }

        // Зчитати числа з текстбоксу
        private double[] ParseInput(TextBox tb)
        {
            var nums = new List<double>();
            string[] parts = tb.Text.Split(
                new[] { ' ', '\t', '\n', '\r', ';', ',' },
                StringSplitOptions.RemoveEmptyEntries);
            foreach (var p in parts)
                if (double.TryParse(p,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double v))
                    nums.Add(v);
            return nums.ToArray();
        }

        void Print(string s) => textBox3.AppendText(s + "\r\n");
        void Line() => Print("─────────────────────────────────────");
        // ── Кнопка SortArray ──────────────────────────────────────
        private void button1_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            double[] a = ParseInput(textBox1);
            double[] b = ParseInput(textBox2);

            if (a.Length == 0 || b.Length == 0)
            {
                Print("Введіть числа в обидва поля!");
                return;
            }

            SortArray sa = new SortArray(a);
            SortArray sb = new SortArray(b);

            Line();
            Print("  SORTARRAY");
            Line();
            Print($"  A         = {sa.Print()}");
            Print($"  B         = {sb.Print()}");

            // Об'єднання
            MyArray united = sa.Add(sb);
            Print($"  A + B     = {united.Print()}   (об'єднання без повторів)");

            // Сортування
            united.ForEach();
            Print($"  ForEach() = {united.Print()}   (відсортовано)");
            Line();
        }

        // ── Кнопка XorArray ───────────────────────────────────────
        private void button2_Click(object sender, EventArgs e)
        {
            textBox3.Clear();
            double[] a = ParseInput(textBox1);
            double[] b = ParseInput(textBox2);

            if (a.Length == 0 || b.Length == 0)
            {
                Print("Введіть числа в обидва поля!");
                return;
            }

            XorArray xa = new XorArray(a);
            XorArray xb = new XorArray(b);

            Line();
            Print("  XORARRAY");
            Line();
            Print($"  A         = {xa.Print()}");
            Print($"  B         = {xb.Print()}");

            // XOR
            MyArray xored = xa.Add(xb);
            Print($"  A XOR B   = {xored.Print()}   (є тільки в одному масиві)");

            // Корінь
            xored.ForEach();
            Print($"  ForEach() = {xored.Print()}   (√ кожного елемента)");
            Line();
        }

        // ── Кнопка Очистити ───────────────────────────────────────
        private void button3_Click(object sender, EventArgs e)
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
        }
        // ── АБСТРАКТНИЙ БАЗОВИЙ КЛАС ──────────────────────────────────
        abstract class MyArray
        {
            protected double[] _data;

            public MyArray(double[] data)
            {
                _data = new double[data.Length];
                Array.Copy(data, _data, data.Length);
            }

            // Абстрактні методи — кожен похідний клас реалізує по своєму
            public abstract MyArray Add(MyArray other);
            public abstract void ForEach();

            public double[] GetData() => _data;

            public string Print()
            {
                return "{ " + string.Join("; ", _data) + " }";
            }
        }

        // ── ПОХІДНИЙ КЛАС 1: SortArray ────────────────────────────────
        class SortArray : MyArray
        {
            public SortArray(double[] data) : base(data) { }

            // Додавання = об'єднання множин (без повторів)
            public override MyArray Add(MyArray other)
            {
                var set = new List<double>(_data);
                foreach (double x in other.GetData())
                    if (!set.Contains(x))
                        set.Add(x);
                return new SortArray(set.ToArray());
            }

            // Заелементна обробка = сортування
            public override void ForEach()
            {
                Array.Sort(_data);
            }
        }

        // ── ПОХІДНИЙ КЛАС 2: XorArray ─────────────────────────────────
        class XorArray : MyArray
        {
            public XorArray(double[] data) : base(data) { }

            // Додавання = виключаюче АБО (елементи тільки в одному масиві)
            public override MyArray Add(MyArray other)
            {
                var result = new List<double>();
                double[] a = _data;
                double[] b = other.GetData();

                // є в A але немає в B
                foreach (double x in a)
                    if (!System.Linq.Enumerable.Contains(b, x))
                        result.Add(x);

                // є в B але немає в A
                foreach (double x in b)
                    if (!System.Linq.Enumerable.Contains(a, x))
                        result.Add(x);

                return new XorArray(result.ToArray());
            }

            // Заелементна обробка = корінь з кожного елемента
            public override void ForEach()
            {
                for (int i = 0; i < _data.Length; i++)
                {
                    if (_data[i] >= 0)
                        _data[i] = Math.Sqrt(_data[i]);
                    else
                        _data[i] = double.NaN; // від'ємне — корінь неможливий
                }
            }
        }
    }
}
