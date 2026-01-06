using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices.Marshalling;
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

namespace WPFCalc.UserControls
{
    /// <summary>
    /// Interaction logic for NumberDisplay.xaml
    /// </summary>
    public partial class NumberDisplay : UserControl
    {
        public NumberDisplay()
        {
            InitializeComponent();
            ResetNumber();
        }

        public void ResetNumber()
        {
            a.Visibility = Visibility.Hidden;
            b.Visibility = Visibility.Hidden;
            c.Visibility = Visibility.Hidden;
            d.Visibility = Visibility.Hidden;
            e.Visibility = Visibility.Hidden;
            f.Visibility = Visibility.Hidden;
            g.Visibility = Visibility.Hidden;
            decimalPlace.Visibility = Visibility.Hidden;
        }

        public void SetNumber(char num, bool decimalNext)
        {
            decimalPlace.Visibility = decimalNext ? Visibility.Visible : Visibility.Hidden;

            switch (num)
            {
                case '0':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Hidden;
                    break;
                case '1':
                    a.Visibility = Visibility.Hidden;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Hidden;
                    g.Visibility = Visibility.Hidden;
                    break;
                case '2':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Hidden;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Hidden;
                    g.Visibility = Visibility.Visible;
                    break;
                case '3':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Hidden;
                    g.Visibility = Visibility.Visible;
                    break;
                case '4':
                    a.Visibility = Visibility.Hidden;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case '5':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Hidden;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case '6':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Hidden;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case '7':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Hidden;
                    g.Visibility = Visibility.Hidden;
                    break;
                case '8':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case '9':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case '-':
                    a.Visibility = Visibility.Hidden;
                    b.Visibility = Visibility.Hidden;
                    c.Visibility = Visibility.Hidden;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Hidden;
                    f.Visibility = Visibility.Hidden;
                    g.Visibility = Visibility.Visible;
                    break;
            }
        }

        public void SetChar(char ch)
        {
            switch (ch)
            {
                case 'E':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Hidden;
                    c.Visibility = Visibility.Hidden;
                    d.Visibility = Visibility.Visible;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
                case 'R':
                    a.Visibility = Visibility.Visible;
                    b.Visibility = Visibility.Visible;
                    c.Visibility = Visibility.Visible;
                    d.Visibility = Visibility.Hidden;
                    e.Visibility = Visibility.Visible;
                    f.Visibility = Visibility.Visible;
                    g.Visibility = Visibility.Visible;
                    break;
            }
        }
    }
}
