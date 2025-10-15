using CSProj.Class_Library.Accounts;
using CSProj.Class_Library.Accounts.Statistics;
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
    /// Interaction logic for AccountPage.xaml
    /// </summary>
    public partial class AccountPage : Page
    {
        JSONCommands JSONCommands = new JSONCommands();

        MainWindow main = (MainWindow)Application.Current.MainWindow;

        public AccountPage()
        {
            InitializeComponent();
        }

        //LogOut Button Function
        private void LogOutClick(object sender, RoutedEventArgs e)
        {
            //need to do this to access the correct variables.
            main.LogOut();
        }

        private void Increment(object sender, RoutedEventArgs e)
        {
            main.increment();
        }

    }
}
