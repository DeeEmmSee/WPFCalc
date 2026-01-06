using System;
using System.Text;
using System.Transactions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using WPFCalc.UserControls;

namespace WPFCalc
{
    public enum Operator
    {
        UNKNOWN = -1,
        PLUS = 0,
        MINUS = 1,
        MULTIPLY = 2,
        DIVIDE = 3
    }

    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        double previousNumber;
        double resultNumber;

        string displayNumber;
        Operator nextOperator;
        bool evaluated = false;

        bool HasDecimal
        {
            get
            {
                return displayNumber.Contains('.');
            }
        }

        public MainWindow()
        {
            InitializeComponent();

            previousNumber = 0;
            resultNumber = 0;

            displayNumber = "";
            nextOperator = Operator.UNKNOWN;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var window = Window.GetWindow(this);
            window.KeyDown += KeyPressed;
        }

        private void KeyPressed(object sender, KeyEventArgs e)
        {
            switch (e.Key)
            {
                case Key.D0:
                    AddNumber("0");
                    break;
                case Key.D1:
                    AddNumber("1");
                    break;
                case Key.D2:
                    AddNumber("2");
                    break;
                case Key.D3:
                    AddNumber("3");
                    break;
                case Key.D4:
                    AddNumber("4");
                    break;
                case Key.D5:
                    AddNumber("5");
                    break;
                case Key.D6:
                    AddNumber("6");
                    break;
                case Key.D7:
                    AddNumber("7");
                    break;
                case Key.D8:
                    AddNumber("8");
                    break;
                case Key.D9:
                    AddNumber("9");
                    break;
                default:
                    break;
            }
        }

        //private void btnChange_Click(object sender, RoutedEventArgs e)
        //{
        //    int num = Convert.ToInt32(txtTestNumber.Text);
        //    Number1.SetNumber(num);
        //}

        private void btnClearEntry_Click(object sender, RoutedEventArgs e)
        {
            displayNumber = "";
            UpdateDisplay();
        }

        private void btnClear_Click(object sender, RoutedEventArgs e)
        {
            resultNumber = 0;
            previousNumber = 0;
            displayNumber = "";
            nextOperator = Operator.UNKNOWN;
            UpdateDisplay();
            UpdateEquationBar("");
        }

        private void btnAddOperator_Click(object sender, RoutedEventArgs e)
        {
            double num = double.Parse(displayNumber);
            UpdateEquationBar(num.ToString());

            if (evaluated)
            {
                evaluated = false;
                displayNumber = "";
                nextOperator = Operator.UNKNOWN;
            }

            string? op = (sender as Button).CommandParameter.ToString();
            Operator newOp = Operator.UNKNOWN;

            if (!string.IsNullOrEmpty(op))
                newOp = (Operator)Enum.Parse(typeof(Operator), op);

            if (nextOperator != Operator.UNKNOWN)
            {
                Calculate(num);
            }
            else
            {
                previousNumber = num;
                displayNumber = "";
                UpdateDisplay();

                switch (newOp)
                {
                    case Operator.PLUS:
                        UpdateEquationBar(" + ");
                        break;
                    case Operator.MINUS:
                        UpdateEquationBar(" - ");
                        break;
                    case Operator.MULTIPLY:
                        UpdateEquationBar(" × ");
                        break;
                    case Operator.DIVIDE:
                        UpdateEquationBar(" ÷ ");
                        break;
                }

            }

            nextOperator = newOp;

        }

        private void btnAddNumber_Click(object sender, RoutedEventArgs e)
        {
            string? num = (sender as Button).CommandParameter.ToString();

            if (num == "." && HasDecimal)
                return;

            if (!string.IsNullOrEmpty(num))
                AddNumber(num);
        }

        private void AddNumber(string num)
        {
            displayNumber += num;
            UpdateDisplay();
        }

        private void btnCalculate_Click(object sender, RoutedEventArgs e)
        {
            double num = double.Parse(displayNumber);

            UpdateEquationBar(num.ToString());
            Calculate(num);

            if (!evaluated)
                previousNumber = num;

            evaluated = true;
        }

        private void Calculate(double curNum)
        {
            if (previousNumber != 0)
            {
                switch (nextOperator)
                {
                    case Operator.PLUS:
                        resultNumber = curNum + previousNumber;
                        break;
                    case Operator.MINUS:
                        if (evaluated)
                            resultNumber = curNum - previousNumber; 
                        else
                            resultNumber = previousNumber - curNum;
                        break;
                    case Operator.MULTIPLY:
                        resultNumber = curNum * previousNumber;
                        break;
                    case Operator.DIVIDE:
                        if (evaluated)
                            resultNumber = curNum / previousNumber;
                        else
                            resultNumber = previousNumber / curNum; 
                        break;
                }
                
                // If more than 11 chars
                displayNumber = resultNumber.ToString();
                
                
            }
            else
            {
                previousNumber = curNum;
                displayNumber = "";
            }

            if (displayNumber.Length > 11)
            {
                ((NumberDisplay)this.FindName("Number11")).ResetNumber();
                ((NumberDisplay)this.FindName("Number10")).ResetNumber();
                ((NumberDisplay)this.FindName("Number9")).ResetNumber();
                ((NumberDisplay)this.FindName("Number8")).ResetNumber();
                ((NumberDisplay)this.FindName("Number7")).ResetNumber();
                ((NumberDisplay)this.FindName("Number6")).ResetNumber();
                ((NumberDisplay)this.FindName("Number5")).ResetNumber();
                ((NumberDisplay)this.FindName("Number4")).ResetNumber();
                ((NumberDisplay)this.FindName("Number3")).SetChar('E');
                ((NumberDisplay)this.FindName("Number2")).SetChar('R');
                ((NumberDisplay)this.FindName("Number1")).SetChar('R');
            }
            else
                UpdateDisplay();
        }

        private void UpdateDisplay()
        {
            if (displayNumber.Length == 0)
            {
                for (int i = 1; i <= 11; i++)
                {
                    var nd = (NumberDisplay)this.FindName("Number" + i);
                    if (nd != null)
                        nd.ResetNumber();
                }
            }
            else
            {
                int numIdx = 1;

                for (int i = displayNumber.Length - 1; i >= 0; i--)
                {
                    var nd = (NumberDisplay)this.FindName("Number" + numIdx);
                    if (nd != null)
                    {
                        if (displayNumber[i] == '.')
                            nd.SetNumber(displayNumber[--i], true);
                        else
                            nd.SetNumber(displayNumber[i], false);
                    }
                    numIdx++;
                }
            }
        }

        private void UpdateEquationBar(string text)
        {
            if (evaluated)
                txtEquation.Text = text;
            else
                txtEquation.Text += text;
        }
    }
}