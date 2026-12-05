using DTO;
using System.Windows;

namespace CustomerWPF
{
    public partial class AddCustomerWindow : Window
    {
        public AddCustomerWindow()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            CustomerDTO customer = new CustomerDTO
            {
                CustomerId = CustomerData.Customers.Count + 1,
                FirstName = txtFirstName.Text,
                LastName = txtLastName.Text,
                IdNumber = txtIdNumber.Text,
                PhoneNumber = txtPhoneNumber.Text,
                Email = txtEmail.Text,
                LicenseNumber = txtLicenseNumber.Text
            };

            CustomerData.Customers.Add(customer);
            MessageBox.Show("הלקוח נוסף בהצלחה!");

            txtFirstName.Clear();
            txtLastName.Clear();
            txtIdNumber.Clear();
            txtPhoneNumber.Clear();
            txtEmail.Clear();
            txtLicenseNumber.Clear();
        }

        private void btnShowAll_Click(object sender, RoutedEventArgs e)
        {
            MainWindow listWindow = new MainWindow();
            listWindow.Show();
        }
    }
}