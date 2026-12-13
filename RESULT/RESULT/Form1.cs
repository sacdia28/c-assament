using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RESULT
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void btn1_Click(object sender, EventArgs e)
        {

            //create variables,
            string names;

            //reading names
            names = txtname.Text.Trim();

            if (names == "")
            {
                MessageBox.Show("enter name");
                return;
            }
            if (!char.IsUpper(names[0]) ||
                    !names.All(c => char.IsLetter(c) || c == '_'))
            {
                MessageBox.Show("magaca wa inu kabital kabilowda");
            }

                

                try
                {

                    double programing, database, networking;


                    programing = double.Parse(txtprog.Text);
                    networking = double.Parse(txtnetwork.Text);
                    database = double.Parse(txtdata.Text);
                    //checking validation names is empty

                    if (!validatemarks(programing, database, networking))
                    {
                        MessageBox.Show("please marks hau dhexeeyo 0_100");
                        return;
                    }

                    double sums = sum(programing, database, networking);
                    lbltotal.Text = sums.ToString();
                    lblaverage.Text = sums.ToString();

                    double avg = averages(sums);
                    //grades
                    string grade = grades(avg);
                    lblgrade.Text = grade;

                    //reading other input=data parse
                    programing = double.Parse(txtdata.Text);
                    database = double.Parse(txtdata.Text);
                    networking = double.Parse(txtdata.Text);


                }
                catch (Exception ex)
                {
                    MessageBox.Show("ex.message");
                    MessageBox.Show("marks wxa lo ogalyahy double bes");
                }


            }
        


        //creating methods
        //validation mthod=checking(arks>0 <100)
        public bool validatemarks(double p, double d, double n)
        {
            //making decition
            if (p < 0 || p >= 100 || d < 0 || d >= 100 || n < 0 || n >= 100)
            {
                return false;
            }
            return true;
        }
        //create  function sum of marks
        public double sum(double p, double b, double n)
        {
            double sum = p + b + n;
            return sum;
        }

        public double averages(double total)
        {
            double averages = total / 3;
            return averages;
        }
        //calculate the grade
        public string grades(double grades)
        {
            if (grades >= 90)
            {

                return "A";

            }
            else
            if (grades >= 50)

            {
                return "B";

            }

            else
                return "C";
        }
        public String resultstatus(double avg)
        {
            if (avg >= 50)
                return "pass";
            else
                return "fail";
        }
        private void label3_Click(object sender, EventArgs e)
        {
    }
        
    }
}

