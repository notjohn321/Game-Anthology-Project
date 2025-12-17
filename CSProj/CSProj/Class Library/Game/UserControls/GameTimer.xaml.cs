using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace CSProj.Class_Library.Game.UserControls
{
    /// <summary>
    /// Interaction logic for GameTimer.xaml
    /// </summary>
    public partial class GameTimer : UserControl
    {
        //attributes
        int P1Time { get; set; }
        int P2Time { get; set; }
        int CurrentTime {  get; set; } //this will measure the total time that the game lasts for

        //how the timer is managed
        System.Windows.Threading.DispatcherTimer dispatchTimer = new System.Windows.Threading.DispatcherTimer();

        //for gameController
        private MainWindow main = (MainWindow)Application.Current.MainWindow;

        //init & necessary methods.
        public GameTimer()
        {
            InitializeComponent();

            dispatchTimer.Tick += new EventHandler(dispatchTimer_Tick);

            //sets the interval between ticks as 1 second.
            dispatchTimer.Interval = new TimeSpan(0, 0, 1);
        }

        private void dispatchTimer_Tick(object sender, EventArgs e)
        {
            //increment the time the game lasts for
            CurrentTime++;

            //convert the int into a date time format MM:SS
            int minutes = CurrentTime / 60;
            int seconds = CurrentTime % 60;
            string MainTimerString;


            //makes the UI look good by adding trailing or leading 0s
            if(minutes < 10 && seconds >= 10)
            {
                MainTimerString = "0" + minutes + ":" + seconds;
            }
            else if(minutes < 10 && seconds < 10)
            {
                MainTimerString = "0" + minutes + ":0" + seconds;
            }
            else if(minutes >= 10 && seconds < 10)
            {
                MainTimerString = minutes + ":0" + seconds;
            }
            else
            {
                MainTimerString = (minutes + ":" + seconds);
            }
            
            
            //update the timer's text
            MainTimer.Text = MainTimerString;

            //if it's player 1's turn
            if (main.gameController.ReturnIfPlayer1Turn())
            {
                //decrement the time
                P1Time--;

                //convert into a date time format MM:SS
                minutes = P1Time / 60;
                seconds = P1Time % 60;
                string P1TimeString = "0" + minutes + ":" + seconds;
                
                //update the timer's text
                Player1Timer.Text = P1TimeString;

            }
            else //else if it's player 2's turn
            {
                //decrement the time
                P2Time--;

                //convert into a date time format MM:SS
                minutes = P2Time / 60;
                seconds = P2Time % 60;
                string P2TimeString = "0" + minutes + ":" + seconds;

                //update the timer's text
                Player2Timer.Text = P2TimeString;
            }
        }


        //methods

        void RunningOut()
        {

        }

        void RanOut()
        {

        }

        public void InitializeTimer()
        {
            //set the values as needed
            CurrentTime = 0;
            P1Time = 300;
            P2Time = 300;

            //temporary : soon will make it different depending on starting times
            Player1Timer.Text = "05:00";
            Player2Timer.Text = "05:00";
            MainTimer.Text = "00:00";

            //start timer
            StartTimer();
        }

        public void StartTimer()
        {
            dispatchTimer.Start();
        }

        public void StopTimer()
        {
            dispatchTimer.Stop();
        }

        //getters and setters

        public float getCurrentTime()
        {
            return CurrentTime;
        }



    }
}
