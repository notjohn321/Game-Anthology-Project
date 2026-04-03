using CSProj.Mvvm;
using MahApps.Metro.IconPacks;
using CSProj.Views;
using System;
using System.Collections.ObjectModel;
using System.Configuration;

namespace CSProj.ViewModels
{
    public class ShellViewModel : BindableBase
    {
        public ObservableCollection<MenuItem> Menu { get; } = new();
        public ObservableCollection<MenuItem> OptionsMenu { get; } = new();


        public ShellViewModel()
        {
            //This is where you add items to the hamburger menu, this is done by creating and defining new MenuItem classes.

            this.Menu.Add(new MenuItem()             //CHECKERS
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.DiceOneSolid},
                Label = "Checkers",
                NavigationType = typeof(CheckersMenuPage),
                NavigationDestination = new Uri("Views/CheckersMenuPage.xaml", UriKind.RelativeOrAbsolute)
            });
            this.Menu.Add(new MenuItem()             //CONNECT FOUR
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.DiceTwoSolid},
                Label = "Connect Four",
                NavigationType = typeof(ConnectFourMenuPage),
                NavigationDestination = new Uri("Views/ConnectFourMenuPage.xaml", UriKind.RelativeOrAbsolute)
            });
            this.Menu.Add(new MenuItem()             //BATTLESHIPS
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.DiceThreeSolid },
                Label = "Battleships",
                NavigationType = typeof(BattleshipsMenuPage),
                NavigationDestination = new Uri("Views/BattleshipsMenuPage.xaml", UriKind.RelativeOrAbsolute)
            });
            this.OptionsMenu.Add(new MenuItem()     //SETTINGS
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.GearSolid},
                Label = "Account Settings",
                NavigationType = typeof(AccountPage),
                NavigationDestination = new Uri("Views/AccountPage.xaml", UriKind.RelativeOrAbsolute)
            });




        }
    }
}