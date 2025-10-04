using System;
using System.Windows;
using MahApps.Metro.Controls;

namespace CSProj.ViewModels
{
    //This class defines all the properties and functions of a menu item in the hamburger menu
    public class MenuItem : HamburgerMenuIconItem
    {
        
        public static readonly DependencyProperty NavigationDestinationProperty
            = DependencyProperty.Register(
                nameof(NavigationDestination),
                typeof(Uri),
                typeof(MenuItem),
                new PropertyMetadata(default(Uri)));
    
        //below are the constructors and setters for this class, which defines the destination page and type of navigation for each menu item.

        public Uri NavigationDestination
        {
            get => (Uri)this.GetValue(NavigationDestinationProperty);
            set => this.SetValue(NavigationDestinationProperty, value);
        }

        public Type NavigationType
        {
            get => (Type)this.GetValue(NavigationTypeProperty);
            set => this.SetValue(NavigationTypeProperty, value);
        }

        public static readonly DependencyProperty NavigationTypeProperty
            = DependencyProperty.Register(
                nameof(NavigationType),
                typeof(Type),
                typeof(MenuItem),
                new PropertyMetadata(default(Type)));

        public bool IsNavigation => this.NavigationDestination != null;
    }
}