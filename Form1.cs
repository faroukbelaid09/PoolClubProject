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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void ctrlPoolTable1_TableFree(object sender, PooTableEvent e)
        {
            MessageBox.Show($"Time Consumed: {e.totalTimeSpent} Total Second: {e.totalSeconds} " +
                $"Hourly Rate: {e.hourlyRate} Total Fee: {e.totalFee}","Game Ended!",MessageBoxButtons.OK);
        }

        private void ctrlPoolTable2_TableFree(object sender, PooTableEvent e)
        {
            MessageBox.Show($"Time Consumed: {e.totalTimeSpent} Total Second: {e.totalSeconds} " +
                            $"Hourly Rate: {e.hourlyRate} Total Fee: {e.totalFee}", "Game Ended!", MessageBoxButtons.OK);
        }

        private void ctrlPoolTable3_TableFree(object sender, PooTableEvent e)
        {
            MessageBox.Show($"Time Consumed: {e.totalTimeSpent} Total Second: {e.totalSeconds} " +
                            $"Hourly Rate: {e.hourlyRate} Total Fee: {e.totalFee}", "Game Ended!", MessageBoxButtons.OK);
        }

        private void ctrlPoolTable4_TableFree(object sender, PooTableEvent e)
        {
            MessageBox.Show($"Time Consumed: {e.totalTimeSpent} Total Second: {e.totalSeconds} " +
                            $"Hourly Rate: {e.hourlyRate} Total Fee: {e.totalFee}", "Game Ended!", MessageBoxButtons.OK);
        }
    }
}