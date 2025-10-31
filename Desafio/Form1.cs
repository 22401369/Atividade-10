using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Desafio
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalcular_Click(object sender, EventArgs e)
        {
            float num1 = float.Parse(txtnum1.Text);
            float num2 = float.Parse(txtnum2.Text);
            float num3 = float.Parse(txtnum3.Text);
            float num4 = float.Parse(txtnum4.Text);

            if (num1 > num2 && num1 > num3 &&  num1 > num4);

            MessageBox.Show(" a maior nota é: " + num1);
            if (num2 > num1 && num2 > num3 &&  num2 > num4);

            MessageBox.Show(" a maior nota é: " + num2);
            if (num3 > num1 && num3 > num2 &&  num3 > num4);

            MessageBox.Show(" a maior nota é: " + num3);
            if (num4 > num1 && num4 > num3 &&  num4 > num2);

            MessageBox.Show(" a maior nota é: " + num4);
        }
    }
}
