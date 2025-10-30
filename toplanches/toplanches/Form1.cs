using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace toplanches
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void titulotoplanches_Click(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown6_ValueChanged(object sender, EventArgs e)
        {

        }

        private void tabela_Enter(object sender, EventArgs e)
        {

        }

        private void Movimentação_Enter(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void textBox22_TextChanged(object sender, EventArgs e)
        {

        }

        private void hamburguer_CheckedChanged(object sender, EventArgs e)
        {
            if (hamburguer.Checked == true)
            { 
                numericham.Enabled = true;
                textBox20.Enabled = true;
            }
            else
            {
                numericham.Enabled =false;
                textBox20.Enabled =false;
                numericham.Value = 0;
                textBox20.Text = "0,00";
            }
      
        }

        private void ovo_CheckedChanged(object sender, EventArgs e)
        {

            if (ovo.Checked == true)
            {
                numericovo.Enabled = true;
                textBox18.Enabled = true;
            }
            else
            {
                numericovo.Enabled = false;
                textBox18.Enabled = false;
                numericovo.Value = 0;
                textBox18.Text = "0,00";
            }

        }

        private void presunto_CheckedChanged(object sender, EventArgs e)
        {

            if (presunto.Checked == true)
            {
                numericpre.Enabled = true;
                textBox19.Enabled = true;
            }
            else
            {
                numericpre.Enabled = false;
                textBox19.Enabled = false;
                numericpre.Value = 0;
                textBox19.Text = "0,00";
            }

        }

        private void Mussarela_CheckedChanged(object sender, EventArgs e)
        {

            if (Mussarela.Checked == true)
            {
                numericmuss.Enabled = true;
                textBox17.Enabled = true;
            }
            else
            {
                numericmuss.Enabled = false;
                textBox17.Enabled = false;
                numericmuss.Value = 0;
                textBox17.Text = "0,00";
            }

        }

        private void bacon_CheckedChanged(object sender, EventArgs e)
        {

            if (bacon.Checked == true)
            {
                numericba.Enabled = true;
                textBox16.Enabled = true;
            }
            else
            {
                numericba.Enabled = false;
                textBox16.Enabled = false;
                numericba.Value = 0;
                textBox16.Text = "0,00";
            }

        }

        private void frango_CheckedChanged(object sender, EventArgs e)
        {

            if (frango.Checked == true)
            {
                numericfra.Enabled = true;
                textBox15.Enabled = true;
            }
            else
            {
                numericfra.Enabled = false;
                textBox15.Enabled = false;
                numericfra.Value = 0;
                textBox15.Text = "0,00";
            }

        }

        private void alface_CheckedChanged(object sender, EventArgs e)
        {

            if (alface.Checked == true)
            {
                numericalf.Enabled = true;
                textBox14.Enabled = true;
            }
            else
            {
                numericalf.Enabled = false;
                textBox14.Enabled = false;
                numericalf.Value = 0;
                textBox14.Text = "0,00";
            }

        }

        private void tomate_CheckedChanged(object sender, EventArgs e)
        {

            if (tomate.Checked == true)
            {
                numerictom.Enabled = true;
                textBox13.Enabled = true;
            }
            else
            {
                numerictom.Enabled = false;
                textBox13.Enabled = false;
                numerictom.Value = 0;
                textBox13.Text = "0,00";
            }

        }

        private void milhoverde_CheckedChanged(object sender, EventArgs e)
        {

            if (milhoverde.Checked == true)
            {
                numericmil.Enabled = true;
                textBox12.Enabled = true;
            }
            else
            {
                numericmil.Enabled = false;
                textBox12.Enabled = false;
                numericmil.Value = 0;
                textBox12.Text = "0,00";
            }

        }

        private void ervilha_CheckedChanged(object sender, EventArgs e)
        {

            if (ervilha.Checked == true)
            {
                numericerv.Enabled = true;
                textBox11.Enabled = true;
            }
            else
            {
                numericerv.Enabled = false;
                textBox11.Enabled = false;
                numericerv.Value = 0;
                textBox11.Text = "0,00";
            }

        }
    }
}
