using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Practice_Methods
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            // create Variables 
            string names;
            double programming, Database, Networking;

            //Read Names
            names = txtStudentName.Text.Trim();
            if(names.Any(char.IsDigit))
            {
                MessageBox.Show("You can Accept only letters");
            }
            if(!char.IsUpper(names[0])) 

            //Checking Validation Names 

            if (names == "")
            {
                MessageBox.Show("please Insert The Full Name");

            }

            try
            {
                //reading other input=fata conversation parse

                programming = double.Parse(txtProgramming.Text);
                Database = double.Parse(txtDatabase.Text);
                Networking = double.Parse(txtNetworking.Text);

                //checking Validation Marks
                if (ValidateMarks(programming, Database, Networking))
                {
                    MessageBox.Show("Please -Marks ha udhaxeeyo 0 >100");
                    return;
                }
                double sums=Sum(programming,Database, Networking);
                lblTotal .Text = sums.ToString();
                //calculate average
                double avg = average(sums);
                lblAverage .Text = avg.ToString();
                string grades = Grades(avg);
                lblGrade .Text = grades.ToString();
                string status = ResultStatus(avg);
                lblResult.Text = status;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("Marks waxa lo ogalyahay oo kliya Double");
            }

        }

        //Validation Method== Checking (Marks>0100)
        public bool ValidateMarks(double p, double d, double N)
        {
            //Making decision
            if  (p < 0 || p > 100 ||
                 d < 0 || d > 100 ||
                 N < 0 || N > 100)
                {
                return false;
            }
            {
               return true;
            }
        }

        public double Sum(double p, double d, double N){
            double Sum = p + d + N;
            return Sum;
        }
        public double average(double total)
        {
            double average = total / 3;
            return average;
        }
        //calculate garade\

        public string Grades(double grades)
        {
            if (grades >= 99)
            {
                return "A";
            }
            else if (grades >= 80)
            {
                return "B";
            }
            else if (grades >= 60)
            {
                return "C";
            }

                return "Fail";
        }
        public string ResultStatus(double average)
        {
            if (average >= 50)
            {
                return "PASS";
            }
            else
            {
                return "FAIL";
            }
        }
        private void txtStudentName_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
