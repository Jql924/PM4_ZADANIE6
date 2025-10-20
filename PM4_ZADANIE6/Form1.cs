using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;

namespace ShopApp
{
    public partial class Form1 : Form
    {
        private decimal totalAmount = 0m;
        private Dictionary<string, decimal> products;

        public Form1()
        {
            InitializeComponent();
            InitProducts();
        }

        private void InitProducts()
        {
            // Список товаров и цен
            products = new Dictionary<string, decimal>()
            {
                { "Хлеб", 150 },
                { "Молоко", 300 },
                { "Сок", 450 },
                { "Яйца", 700 },
                { "Сыр", 1200 }
            };

            // Добавляем товары в список
            foreach (var item in products)
            {
                listBoxProducts.Items.Add($"{item.Key} - {item.Value:C}");
            }
        }

        private void listBoxProducts_DoubleClick(object sender, EventArgs e)
        {
            if (listBoxProducts.SelectedItem == null) return;

            string selected = listBoxProducts.SelectedItem.ToString();
            listBoxCart.Items.Add(selected);

            // Получаем цену из строки
            decimal price = ExtractPrice(selected);
            totalAmount += price;
            UpdateTotal();
        }

        private void buttonRemove_Click(object sender, EventArgs e)
        {
            if (listBoxCart.SelectedItem == null) return;

            string selected = listBoxCart.SelectedItem.ToString();
            decimal price = ExtractPrice(selected);

            listBoxCart.Items.Remove(selected);
            totalAmount -= price;
            if (totalAmount < 0) totalAmount = 0;
            UpdateTotal();
        }

        private decimal ExtractPrice(string text)
        {
            int dashIndex = text.LastIndexOf('-');
            if (dashIndex == -1) return 0;

            string pricePart = text.Substring(dashIndex + 1).Trim();
            decimal.TryParse(pricePart, NumberStyles.Currency, CultureInfo.CurrentCulture, out decimal price);
            return price;
        }

        private void UpdateTotal()
        {
            labelTotal.Text = $"Общая сумма: {totalAmount:C}";
        }

        private void buttonCheckout_Click(object sender, EventArgs e)
        {
            if (listBoxCart.Items.Count == 0)
            {
                MessageBox.Show("Корзина пуста!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Спасибо за покупку! Сумма: {totalAmount:C}",
                "Покупка", MessageBoxButtons.OK, MessageBoxIcon.Information);

            listBoxCart.Items.Clear();
            totalAmount = 0m;
            UpdateTotal();
        }
    }
}
