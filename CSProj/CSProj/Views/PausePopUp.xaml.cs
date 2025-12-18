using System;
using CSProj.Class_Library.Accounts;
using MahApps.Metro.Controls;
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
using System.Windows.Shapes;
using CSProj.Class_Library.Game.UserControls;

namespace CSProj.Views
{
    /// <summary>
    /// Interaction logic for PausePopUp.xaml
    /// </summary>
    public partial class PausePopUp : MetroWindow
    {
        public MainWindow main = (MainWindow)Application.Current.MainWindow;
        public PausePopUp()
        {
            InitializeComponent();

            this.KeyDown += PausePopUp_KeyDown;

        }

        private void PausePopUp_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.P)
            {
                main.gameController.currentTimer.StartTimer();

                this.Close();
            }
        }
    }
}
