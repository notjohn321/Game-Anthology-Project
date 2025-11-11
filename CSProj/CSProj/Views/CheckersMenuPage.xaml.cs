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
        public CheckersMenuPage()
        {
            InitializeComponent();
            Piece1.setIcon("C:\\Users\\lubis\\Documents\\GitHub\\CSProject\\CSProj\\CSProj\\Images\\iconTest.png");
            Checker.setIcon("C:\\Users\\lubis\\Documents\\GitHub\\CSProject\\CSProj\\CSProj\\Images\\iconTest2.png");
        }
    }
}
