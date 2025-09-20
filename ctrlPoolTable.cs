using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PoolClubProject
{
    public partial class ctrlPoolTable : UserControl
    {
        private int second;
        private int minute;
        private int hour;

        public event EventHandler<PooTableEvent> TableFree;

        public ctrlPoolTable()
        {
            InitializeComponent();
        }

        private void Counter_Tick(object sender, EventArgs e)
        {
            second++;

            if (second >= 60)
            {
                second = 0;
                minute++;
            }

            if (minute > 60)
            {
                minute = 0;
                hour++;
            }

            // Format time as HH:mm:ss (24-hour format)
            TimeSpent.Text = $"{hour:D2}:{minute:D2}:{second:D2}";
        }

        private void StartBTN_Click_1(object sender, EventArgs e)
        {
            if (StartBTN.Text == "Start") { StartBTN.Text = "Stop"; Counter.Start(); }
            else if (StartBTN.Text == "Stop") { StartBTN.Text = "Continue"; Counter.Stop(); }
            else if (StartBTN.Text == "Continue") { StartBTN.Text = "Stop"; Counter.Start(); }
        }

        private void EndBTN_Click_1(object sender, EventArgs e)
        {
            Counter.Stop();
            int totalSeconds = (hour * 3600) + (minute * 60) + second;
            int rate = 10;
            int totalFee = totalSeconds * rate;

            OnTableFree(new PooTableEvent($"{hour}:{minute}:{second}", $"{totalSeconds}",
                rate, totalFee));

            TimeSpent.Text = "00:00:00";
            StartBTN.Text = "Start";

            second = 0;
            minute = 0;
            hour = 0;
        }

        protected virtual void OnTableFree(PooTableEvent e)
        {
            TableFree?.Invoke(this, e);
        }
    }

    public class PooTableEvent : EventArgs
    {
        public string totalTimeSpent { get;}
        public string totalSeconds { get;}
        public int hourlyRate { get;}
        public int totalFee { get; }

        public PooTableEvent(string timeSpent, string seconds, int rate, int fee)
        {
            this.totalTimeSpent = timeSpent;
            this.totalSeconds = seconds;
            this.hourlyRate = rate;
            this.totalFee = fee;
        }
    }
}