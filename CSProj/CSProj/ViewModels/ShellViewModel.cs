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
            
            this.Menu.Add(new MenuItem()
            {
                Icon = new PackIconFontAwesome() { Kind = PackIconFontAwesomeKind.BugSolid },
                Label = "Test",
                NavigationType = typeof(TestPage),
                NavigationDestination = new Uri("Views/TestPage.xaml", UriKind.RelativeOrAbsolute)
            });
            
        }
    }
}