using System.Reflection.Emit;
using System.Windows.Forms;

namespace FinalCalandar
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        //While everything is unnamed, this is intentional as there are so many different checkboxes it would take forever to rename them all
        //and as such, I find it more organized to keep them unnamed, especially with the 28 daily checkboxes
        private void button1_Click_1(object sender, EventArgs e)
        {
            //Setting up the numeric inputs and converting them to values

            decimal hourlyWage = numericUpDown1.Value;   // hourly wage
            decimal workHoursPerDay = numericUpDown2.Value; // hours worked per day
            decimal monthlyExpenses = numericUpDown3.Value; // monthly expenses

            //Using a set of commands to see how many of the 28 first checboxes are set to true, the naming of these checkboxes was crucial
            //as a side note, I struggled quite a bit with this part of the coding as it was something I never really did before, this ate up a lot of time
            int daysWorked = 0;
            for (int i = 1; i <= 28; i++)
            {
                Control[] foundControls = this.Controls.Find("checkBox" + i, true);
                if (foundControls.Length > 0 && foundControls[0] is CheckBox cb && cb.Checked)
                {
                    daysWorked++;
                }
            }

            //Calculate all the values
            decimal monthlyIncome = hourlyWage * workHoursPerDay * daysWorked;

            //Calculate the final balance
            decimal monthlyBalance = monthlyIncome - monthlyExpenses;

            //Set the labels up
            label6.Text = monthlyIncome.ToString("C");
            label8.Text = monthlyBalance.ToString("C");
        }

        
    }
}




