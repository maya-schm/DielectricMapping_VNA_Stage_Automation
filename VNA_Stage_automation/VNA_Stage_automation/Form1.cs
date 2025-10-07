using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialsMeasLib;


namespace _2022_N1500A_004
{
    public partial class Form1 : Form
    {
        MaterialsMeasLib.CoaxialProbe material = new MaterialsMeasLib.CoaxialProbe();
        public Form1()
        {

        MessageBox.Show("In Form1");
            InitializeComponent();
        }
       
        private void btnLoadN1500A_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Launching N1500A");
            material.Init();

        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {

        }
    }
    }

