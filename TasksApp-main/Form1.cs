using System;
using System.Windows.Forms;

namespace TasksApp
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        double CalculateDiscount(double sum)
        {
            if (sum < 1000)
                return sum;
            else if (sum <= 5000)
                return sum * 0.95;
            else
                return sum * 0.90;
        }

        private void btnDiscount_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtSum.Text, out double sum))
            {
                double result = CalculateDiscount(sum);
                lblDiscountResult.Text = $"Итог: {result:F2} руб.";
            }
            else
            {
                MessageBox.Show("Введите корректную сумму");
            }
        }

        bool CheckPasswordLength(string password)
        {
            return password.Length >= 8;
        }

        bool CheckPasswordDigits(string password)
        {
            foreach (char c in password)
                if (char.IsDigit(c))
                    return true;

            return false;
        }

        string ShowPasswordStrength(string password)
        {
            bool length = CheckPasswordLength(password);
            bool digits = CheckPasswordDigits(password);

            if (length && digits)
                return "Надёжный";
            else if (length || digits)
                return "Средний";
            else
                return "Слабый";
        }

        private void btnCheckPassword_Click(object sender, EventArgs e)
        {
            lblPasswordResult.Text =
                "Надёжность: " + ShowPasswordStrength(txtPassword.Text);
        }

        double CelsiusToFahrenheit(double c)
        {
            return c * 9 / 5 + 32;
        }

        double FahrenheitToCelsius(double f)
        {
            return (f - 32) * 5 / 9;
        }

        private void btnCtoF_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtTemp.Text, out double t))
                lblTempResult.Text = $"{CelsiusToFahrenheit(t):F2} °F";
        }

        private void btnFtoC_Click(object sender, EventArgs e)
        {
            if (double.TryParse(txtTemp.Text, out double t))
                lblTempResult.Text = $"{FahrenheitToCelsius(t):F2} °C";
        }
    }
}