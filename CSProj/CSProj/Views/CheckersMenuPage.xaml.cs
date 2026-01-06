using CSProj.Navigation;
using CSProj.ViewModels;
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

namespace CSProj.Views
{
    /// <summary>
    /// Interaction logic for CheckersMenuPage.xaml
    /// </summary>
    public partial class CheckersMenuPage : Page
    {
        public MainWindow main = (MainWindow)Application.Current.MainWindow;

        public CheckersMenuPage()
        {
            InitializeComponent();

        }

        //Open Local Player Grid to sign in
        public void PlayLocalBTN(object sender, RoutedEventArgs e)
        {
            LocalPlayGrid.Visibility = Visibility.Visible;

        }

        //submitted account details and pressed send
        public void PlayWithAccount(object sender, RoutedEventArgs e)
        {
            //validate account
            //if account found, add that account to gamecontroller and then move on
            //otherwise throw error

            //main.gameController.setGameInProgress(true);
            //main.navigationServiceEx.Navigate(new Uri("Views/CheckersPage.xaml", UriKind.RelativeOrAbsolute));
        }
    }
}
