using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Eventing.Reader;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Register
{
    public partial class Register : Form
    {
        
        
        Dictionary<CheckBox , int> earn = new Dictionary< CheckBox, int>();
        double bairitu = 1.2;
        Boolean flag = false;

        public CheckBox daikonCheckBox { get; private set; }

        public Register()
        {
            InitializeComponent();
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Register_Load(object sender, EventArgs e)
        {
            earn.Add(daikon, int.Parse(daikon_p.Text));
            earn.Add(tsumire,int.Parse(tsumire_p.Text));
            earn.Add(hanpen, int.Parse(hanpen_p.Text));
            earn.Add(ganmo, int.Parse(ganmo_p.Text));
        }

        private void daikon_Click(object sender, EventArgs e)
        {

        }

        private void daikon_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void price_Click(object sender, EventArgs e)
        {

        }

        private void tsumire_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void hanpen_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void ganmo_CheckedChanged(object sender, EventArgs e)
        {

        }
        private void CheckedChanged(object sender, EventArgs e)
        {
            int sum = 0;
            foreach (KeyValuePair<CheckBox, int> item in earn)
            {
                if (item.Key.Checked)
                {
                    sum += item.Value;
                }
            }
            if (Tax.Checked)
            {
                sum = (int)((double)sum * bairitu);
            }

            price.Text = sum.ToString();
        }

        private void pay_Click(object sender, EventArgs e)
        {
            daikon.Checked = false;
            tsumire.Checked = false;
            hanpen.Checked = false;
            ganmo.Checked = false;
            noTax.Checked = true;
            tsuyu.Checked = false;
            label1.BackColor = Color.White;
            price.Text = "0";
            label3.Text = "ありがとうございました！";
            Timer timer = new Timer();
            timer.Interval = 3000;
            timer.Tick += (s, args) =>
            {
                label3.Text = "";
                timer.Stop(); // タイマー停止
            };
            timer.Start();
        }

        private void tsuyu_CheckedChanged(object sender, EventArgs e)
        {
            if (tsuyu.Checked)
            {
                label1.BackColor = Color.LimeGreen;
            }
            else
            {
                label1.BackColor = Color.White;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
