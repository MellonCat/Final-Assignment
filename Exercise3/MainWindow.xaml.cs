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

namespace Exercise3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void CHX_Engine_Checked(object sender, RoutedEventArgs e)
        {
            CHX_Engine.Content = "Engine On";
            CHX_Audio.IsEnabled = true;
            CHX_Wipers.IsEnabled = true;
            CHX_AC.IsEnabled = true;

            CHX_Audio.IsChecked = true;
            CHX_Wipers.IsChecked = true;
            CHX_AC.IsChecked = true;
        }

        private void CHX_Engine_Indeterminate(object sender, RoutedEventArgs e)
        {
            CHX_Engine.Content = "Ignition";

            CHX_Audio.IsEnabled = true;
            CHX_Wipers.IsEnabled = true;
            CHX_AC.IsEnabled = false;

            CHX_Audio.IsChecked = true;
            CHX_Wipers.IsChecked = true;
            CHX_AC.IsChecked = false;
        }

        private void CHX_Engine_Unchecked(object sender, RoutedEventArgs e)
        {
            CHX_Engine.Content = "Engine Off";

            CHX_Audio.IsEnabled = false;
            CHX_Wipers.IsEnabled = false;
            CHX_AC.IsEnabled = false;

            CHX_Audio.IsChecked = false;
            CHX_Wipers.IsChecked = false;
            CHX_AC.IsChecked = false;
        }
    }
}
