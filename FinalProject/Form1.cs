using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace FinalProject
{
    public partial class Form1 : Form
    {
        string username = "Admin";
        string pass = "Admin";
        string use ;
        string passw ;
        bool con = false;
        private void buttonLogin_Click(object sender, EventArgs e)
        {

            use = textBox1.Text;
            pass = textBox2.Text;
            if (passw == pass)
            {
                con = true;
            }
            else
            {
                con = false;
            }
            if (use == username)
            {
                con = true;
            }
            else
            {
                con = false;
            }
            if (con == true)
            {
                Dashboard dash = new Dashboard();
                dash.ShowDialog();
            }
            else
            {
                MessageBox.Show("Invalid username and pass!");
            }
        }
        public Form1()
        {
            InitializeComponent();
        }
       
        private void button2_Click(object sender, EventArgs e)
        {
           Form1 form = new Form1();
            form.Close();
            Application.Exit();
        }

       
    }
}
