using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Timers;

namespace Pool_Project
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private int CurrentTime = 0;

        private void Form1_Load(object sender, EventArgs e)
        {
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
           
            timer1.Start();
           



        }

        private void timer1_Tick(object sender, EventArgs e)
        {
           

            TimeSpan time = TimeSpan.FromMilliseconds(timer1.Interval);

            time = time.Add(TimeSpan.FromSeconds(CurrentTime));

            ++CurrentTime;

            label1.Text = time.ToString("hh\\:mm\\:ss");

           
           
           

        }

        private void button2_Click(object sender, EventArgs e)
        {
            timer1.Stop();
            MessageBox.Show("Round Ended :-) in" + CurrentTime.ToString() + "In Time " + label1.Text);

          

            CurrentTime = 0;
            label1.Text = "00:00:00";
        }

        private void ctrlPool1_OnTableCompleted(object sender, ctrlPool.TableCompletedEventArgs e)
        {
            MessageBox.Show($"Time Consumed {e.TimeText} , Total Seconds = {e.TimeInSeconds} , HourlyRate = {e.RatePerHour} ," +
                $"Total Fess =  {e.TotalFees} " );
                
               
        }
    }
}
