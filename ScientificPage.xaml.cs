using System;
using Microsoft.Maui.Controls;

namespace Calculator
{
    public partial class ScientificPage : ContentPage
    {
        private string _currentInput = "";
        private string _operation = "";
        private string _scientificOperation = "";
        private double _firstNumber = 0;
        private bool _isNewEntry = true;

        public ScientificPage()
        {
            InitializeComponent();
        }

        private void OnNumberClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (_isNewEntry)
                {
                    lblValue.Text = "";
                    _isNewEntry = false;
                }

                if (button.Text == "," && lblValue.Text.Contains(","))
                    return;

                lblValue.Text += button.Text;
            }
        }

        private void OnOperatorClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (double.TryParse(lblValue.Text, out _firstNumber))
                {
                    _operation = button.Text;
                    _currentInput = "";
                    _isNewEntry = true;
                    lblHistory.Text = $"{_firstNumber} {_operation}";
                }
            }
        }

        private void OnScientificClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (double.TryParse(lblValue.Text, out _firstNumber))
                {
                    _scientificOperation = button.Text;
                    lblHistory.Text = $"{_scientificOperation}({_firstNumber})";
                    _isNewEntry = true;
                }
            }
        }

        private void OnEqualClicked(object sender, EventArgs e)
        {
            double result = 0;
            bool isUndefined = false;

            if (!string.IsNullOrEmpty(_scientificOperation))
            {
                switch (_scientificOperation)
                {
                    case "π":
                        result = Math.PI;
                        break;
                    case "e":
                        result = Math.E;
                        break;
                    case "x²":
                        result = Math.Pow(_firstNumber, 2);
                        break;
                    case "1/x":
                        result = _firstNumber != 0 ? 1 / _firstNumber : double.NaN;
                        break;
                    case "|x|":
                        result = Math.Abs(_firstNumber);
                        break;
                    case "exp":
                        result = Math.Exp(_firstNumber);
                        break;
                    case "²√x":
                        result = Math.Sqrt(_firstNumber);
                        break;
                    case "n!":
                        result = Factorial(_firstNumber);
                        break;
                    case "log":
                        result = Math.Log10(_firstNumber);
                        break;
                    case "ln":
                        result = Math.Log(_firstNumber);
                        break;
                    case "10^x":
                        result = Math.Pow(10, _firstNumber);
                        break;
                }

                lblHistory.Text += " =";
                lblValue.Text = double.IsNaN(result) ? "Tanımsız" : result.ToString();
                _scientificOperation = "";
            }
            else
            {
                if (double.TryParse(lblValue.Text, out double secondNumber))
                {
                    switch (_operation)
                    {
                        case "+": result = _firstNumber + secondNumber; break;
                        case "-": result = _firstNumber - secondNumber; break;
                        case "*": result = _firstNumber * secondNumber; break;
                        case "÷":
                            if (secondNumber == 0) isUndefined = true;
                            else result = _firstNumber / secondNumber;
                            break;
                        case "x^y": result = Math.Pow(_firstNumber, secondNumber); break;
                        case "mod":
                            if (secondNumber == 0) isUndefined = true;
                            else result = _firstNumber % secondNumber;
                            break;
                    }

                    lblHistory.Text = $"{_firstNumber} {_operation} {secondNumber} =";
                    lblValue.Text = isUndefined ? "Tanımsız" : result.ToString();
                }
            }

            _isNewEntry = true;
        }

        private void OnClearClicked(object sender, EventArgs e)
        {
            if (sender is Button button)
            {
                if (button.Text == "C")
                {
                    lblValue.Text = "0";
                    lblHistory.Text = "0";
                    _currentInput = "";
                    _firstNumber = 0;
                    _operation = "";
                    _scientificOperation = "";
                    _isNewEntry = true;
                }
                else if (button.Text == "CE")
                {
                    lblValue.Text = "0";
                    _isNewEntry = true;
                }
                else if (button.Text == "⌫" && lblValue.Text.Length > 0)
                {
                    lblValue.Text = lblValue.Text.Substring(0, lblValue.Text.Length - 1);
                    if (string.IsNullOrEmpty(lblValue.Text))
                        lblValue.Text = "0";
                }
            }
        }

        private void OnSecondFunctionClicked(object sender, EventArgs e)
        {
            DisplayAlert("Info", "İkinci fonksiyon seti etkinleştirildi!", "Tamam");
        }

        private double Factorial(double num)
        {
            if (num < 0) return double.NaN;
            if (num == 0 || num == 1) return 1;
            double fact = 1;
            for (int i = 2; i <= num; i++)
                fact *= i;
            return fact;
        }
    }
}
