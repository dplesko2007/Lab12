using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TrafficLight
{
    public partial class Form1 : Form
    {
        private enum LightState
        {
            Red,
            Yellow,
            Green
        }
        private LightState currentState = LightState.Green;
        //private int step = 0;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            SwitchToNextState();
            ShowLight();

        }

        private void buttonStart_Click(object sender, EventArgs e)
        {
            //step++;
            //if (step == 1)
            //{
            //    panelRed.BackColor = Color.Red;
            //    panelYellow.BackColor = Color.Gray;
            //    panelGreen.BackColor = Color.Gray;
            //}
            //else if (step == 2)
            //{
            //    panelRed.BackColor = Color.Gray;
            //    panelYellow.BackColor = Color.Yellow;
            //    panelGreen.BackColor = Color.Gray;
            //}
            //else if (step == 3)
            //{
            //    panelRed.BackColor = Color.Gray;
            //    panelYellow.BackColor = Color.Gray;
            //    panelGreen.BackColor = Color.Green;
            //}
            //else
            //{
            //    step = 0;
            //}
            timer1.Interval = 1000;
            timer1.Start();
            
        }

        private void SwitchToNextState()
        {
            switch (currentState)
            {
                case LightState.Red:
                    currentState = LightState.Yellow; break;
                case LightState.Yellow: 
                    currentState = LightState.Green; break;
                case LightState.Green:
                    currentState = LightState.Red; break;
            }
        }

        private void ShowLight()
        {
            panelRed.BackColor = Color.Gray;
            panelYellow.BackColor = Color.Gray;
            panelGreen.BackColor = Color.Gray;
            switch (currentState)
            {
                case LightState.Red:
                    panelRed.BackColor = Color.Red;
                    break;
                case LightState.Yellow:
                    panelYellow.BackColor = Color.Yellow;
                    break;
                case LightState.Green:
                    panelGreen.BackColor = Color.Green;
                    break;
            }
        }
    }
}
