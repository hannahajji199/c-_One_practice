using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace student_Result_Calculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btncalculate_Click(object sender, EventArgs e)
        {
            //creating variable
            string names;
            double programming, database, networking;
            //reading names from input 
            names = txtstudentname.Text.Trim();
            //checking validation
            if (names == "")
            {
                MessageBox.Show("please enter a name");
                return;
            }

                        // Check name does not contain digits
            if (names.Any(char.IsDigit))
            {
                MessageBox.Show("Name cannot contain numbers");
                return;
            }

            // Check first letter is uppercase
            if (!char.IsUpper(names[0]))
            {
                MessageBox.Show("First letter must be uppercase");
                return;
            }
          if (names.Length < 12)
{
    MessageBox.Show("fullname can't less 12 letters ");
    return;
}


            try
            {
                //reading the  inputs and Data conversion
                programming = double.Parse(txtprogmarks.Text);

                database = double.Parse(txtdatabasemarks.Text);

                networking = double.Parse(txtnetmarks.Text);

                //checking validation on marks between 0-100
                if (ValidateMarks(programming, database, networking))
                {
                    MessageBox.Show("Please enter 0 to 100 each subj marks");
                    return;
                }

                //sum
                double total = sum(programming, database, networking);
                txttotal.Text = total.ToString();

                //average
                double avg = average(total);
                txtAverage .Text = avg.ToString("f2");

                //grade
                string grd = grade(avg);
                txtgrade.Text = grd;

                //displaying the status of the student
                txtstatus.Text = status(avg);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                MessageBox.Show("waxaa la ogolyahay double kaliya ");
            }

        }
        // methods
        //validation method and checking  if marks less100 and greater 0 
        public bool ValidateMarks(double p, double d, double n)
        {
            //making Decision
            if (p < 0 || p > 100 || d < 0 || d > 100 || n < 0 || n > 100)
            {
                return true;
            }
            return false;

        }
        //creating calculate sum method 
        public double sum(double p, double d, double n)
        {
            return p + d + n;
        }
        //creating calculate average method 
        public double average(double total)
        {
            return total / 3;
        }
        //calculate grade method
        public string grade(double avg)
        {
            if (avg >= 90)
                return "A";
            else if (avg >= 80)
                return "B";
            else if (avg >= 70)
                return "C";
            else if (avg >= 60)
                return "D";
            else
                return "F";
        }

        // calculate status method for to decide where passes or failed
        public string status(double avg)
        {
            if (avg >= 50)
            {
                return "congrats 🤗!! passed";
            }
            else
            {
                return " Failed  work hard next time 👍";
            }
        }
    }
}
