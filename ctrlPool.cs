using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Schema;

namespace Pool_Project
{
    public partial class ctrlPool : UserControl
    {
        public class TableCompletedEventArgs : EventArgs
        {
            public string TimeText { get; }

            public int TimeInSeconds { get; }

            public float RatePerHour { get; }

            public float TotalFees { get; }

            public TableCompletedEventArgs(string timeText, int timeInSeconds, float ratePerHour, float totalFees)
            {
                TimeText = timeText;
                TimeInSeconds = timeInSeconds;
                RatePerHour = ratePerHour;
                TotalFees = totalFees;
            }   
        }

        public event EventHandler<TableCompletedEventArgs> OnTableCompleted;

        protected virtual void RaiseOnTableComplete(TableCompletedEventArgs e)
        {
            OnTableCompleted?.Invoke(this, e);
        }

        public void RaiseOnTableComplete(string TimeText , int TimeInSeconds , float RatePerHour ,  float TotalFees)
        {
            RaiseOnTableComplete(new TableCompletedEventArgs(TimeText, TimeInSeconds, RatePerHour, TotalFees));
        }

        private int _Seconds = 0;

        private float _RatePerHour = 10.0f;

        private string _PlayerName = "Player";

        public float RatePerHour
        {
            get
            {
                return _RatePerHour;
            }

            set
            {
                _RatePerHour = value;

            }
        }

        public string PlayerName
        {
            set
            {
                _PlayerName = value;
                lblTitle.Text = value;
            }

            get
            {
                return _PlayerName;
            }
        }

        public ctrlPool()
        {
            InitializeComponent();
        }

        private void ctrlPool_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            RoundTime.Start();

        }

        private void RoundTime_Tick(object sender, EventArgs e)
        {
            TimeSpan time = TimeSpan.FromMilliseconds(RoundTime.Interval);

            time = time.Add(TimeSpan.FromSeconds(_Seconds));
            ++_Seconds;

            lblTimer.Text = time.ToString("hh\\:mm\\:ss");
        }

        private float GetTotlaFees()
        {
            float RateSeconsPerHour = RatePerHour / 3600;

            float TotalFees = RateSeconsPerHour / _Seconds;

            return TotalFees;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            RoundTime.Stop();

            RaiseOnTableComplete(lblTimer.Text, _Seconds, RatePerHour, GetTotlaFees());

            _Seconds = 0;

            lblTimer.Text = "00:00:00";



        }
    }
}
