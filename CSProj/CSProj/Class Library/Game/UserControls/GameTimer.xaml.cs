using CSProj.Views;
using System;
using System.Collections.Generic;
using System.Drawing;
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

        public string ConvertToTimeFormat(int secondsInput)
        {
            //convert the int into a date time format MM:SS
            int minutes = secondsInput / 60;
            int seconds = secondsInput % 60;
            string MainTimerString;


            //makes the UI look good by adding trailing or leading 0s
            if (minutes < 10 && seconds >= 10)
            {
                MainTimerString = "0" + minutes + ":" + seconds;
            }
            else if (minutes < 10 && seconds < 10)
            {
                MainTimerString = "0" + minutes + ":0" + seconds;
            }
            else if (minutes >= 10 && seconds < 10)
            {
                MainTimerString = minutes + ":0" + seconds;
            }
            else
            {
                MainTimerString = (minutes + ":" + seconds);
            }

            return MainTimerString;
        }

        private void dispatchTimer_Tick(object sender, EventArgs e)
        {
            //fix the P1Time or P2Time size
            Player1Timer.FontSize = 30;
            Player2Timer.FontSize = 30;
            Player1Timer.Foreground = Brushes.Black;
            Player2Timer.Foreground = Brushes.Black;

            if (P1Time == 0) //if time runs out for P1
            {
                //GameController set win for P1
                RanOut();
                return;
            }else if (P2Time == 0)
            {
                //GameController set win for P2
                RanOut();
                return;
            }


            //increment the time the game lasts for
            CurrentTime++;

            //convert the int into a date time format MM:SS
            int minutes = CurrentTime / 60;
            int seconds = CurrentTime % 60;

            //update the timer's text
            string MainTimerString = ConvertToTimeFormat(CurrentTime);
            MainTimer.Text = MainTimerString;


            //if it's player 1's turn
            if (main.gameController.ReturnIfPlayer1Turn())
            {
                //decrement the time
                P1Time--;

                //update the timer's text
                string P1TimeString = ConvertToTimeFormat(P1Time);
                Player1Timer.Text = P1TimeString;

                //time running out
                if(P1Time < 60)
                {
                    RunningOut(true);
                }

            }
            else //else if it's player 2's turn
            {
                //decrement the time
                P2Time--;

                //update the timer's text
                string P2TimeString = ConvertToTimeFormat(P2Time);
                Player2Timer.Text = P2TimeString;

                //time running out
                if (P2Time < 60)
                {
                    RunningOut(false);
                }
            }


        }


        //methods

        void RunningOut(bool Player1)
        {
            //updates the P1 Text
            if (Player1)
            {
                Player1Timer.FontSize += 10;
                Player1Timer.Foreground = Brushes.Red;
            }
            else //updates the P2 Text
            {
                Player2Timer.FontSize += 10;
                Player2Timer.Foreground = Brushes.Red;
            }
        }

        void RanOut()
        {
            //play ending sound
            
            //figure out which player lost due to time
            if(P1Time == 0)
            {
                WinPopUp winScreenP2 = new WinPopUp(2);
                winScreenP2.ShowDialog();
            }
            else if(P2Time == 0)
            {
                WinPopUp winScreenP1 = new WinPopUp(1);
                winScreenP1.ShowDialog();
            }

            StopTimer();
        }

        public void InitializeTimer(int _p1Time, int _p2Time)
        {
            //set the values as needed
            CurrentTime = 0;
            P1Time = _p1Time;
            P2Time = _p2Time;


            //make the time strings look nice for the User
            string P1TimeString, P2TimeString;

            P1TimeString = ConvertToTimeFormat(P1Time);
            P2TimeString = ConvertToTimeFormat(P2Time);

            //update the timer's text
            Player1Timer.Text = P1TimeString;
            Player2Timer.Text = P2TimeString;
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

        public int getCurrentTime()
        {
            return CurrentTime;
        }



    }
}
