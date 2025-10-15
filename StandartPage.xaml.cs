using System;
using Microsoft.Maui.Controls;

namespace Calculator {
    public partial class StandartPage : ContentPage
    {
        public StandartPage()
        {
            InitializeComponent();
            lblValue.Text = "0";
            lblHistory.Text = "";
        } 

        private string _operation = "";
        private double _firstNumber = 0;
        private bool _isNewEntry = true;

        

        private void btnNumber_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (_isNewEntry)
                {
                    lblValue.Text = "";
                    _isNewEntry = false;
                }

                if (btn.Text == "," && lblValue.Text.Contains(",")) return;

                lblValue.Text += btn.Text;
            }
        }

        private void btnOperation_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                if (double.TryParse(lblValue.Text, out _firstNumber))
                {
                    _operation = btn.Text;
                    _isNewEntry = true;
                    lblHistory.Text = $"{_firstNumber} {_operation}";
                }
            }
        }

        private void btnGetResult_Clicked(object sender, EventArgs e)
        {
            if (double.TryParse(lblValue.Text, out double secondNumber))
            {
                double result = 0;
                bool undefined = false;

                switch (_operation)
                {
                    case "+": result = _firstNumber + secondNumber; break;
                    case "-": result = _firstNumber - secondNumber; break;
                    case "*": result = _firstNumber * secondNumber; break;
                    case "÷":
                        if (secondNumber == 0) undefined = true;
                        else result = _firstNumber / secondNumber;
                        break;
                    case "x²": result = Math.Pow(_firstNumber, 2); break;
                    case "²√x": result = Math.Sqrt(_firstNumber); break;
                    case "1/x":
                        if (_firstNumber == 0) undefined = true;
                        else result = 1 / _firstNumber;
                        break;
                    case "%":
                        if (secondNumber == 0) undefined = true;
                        else result = _firstNumber % secondNumber;
                        break;

                }

                lblValue.Text = undefined ? "Tanımsız" : result.ToString();
                lblHistory.Text = $"{_firstNumber} {_operation} {secondNumber} =";
                _isNewEntry = true;
            }
        }

        private void btnCanc_Clicked(object sender, EventArgs e)
        {
            if (sender is Button btn)
            {
                switch (btn.Text)
                {
                    case "C":
                        lblValue.Text = "0";
                        lblHistory.Text = "";
                        _firstNumber = 0;
                        _operation = "";
                        _isNewEntry = true;
                        break;
                    case "CE":
                        lblValue.Text = "0";
                        _isNewEntry = true;
                        break;
                    case "⌫":
                        if (!string.IsNullOrEmpty(lblValue.Text))
                        {
                            lblValue.Text = lblValue.Text.Substring(0, lblValue.Text.Length - 1);
                            if (string.IsNullOrEmpty(lblValue.Text)) lblValue.Text = "0";
                        }
                        break;
                }
            }
        }
    }
}
