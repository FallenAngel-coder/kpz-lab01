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
using Exam.AuthorizeControls;
using Exam.Data;
using Exam.Services;
using StaffManagerModels;

namespace Exam.MenuControls
{
    /// <summary>
    /// Interaction logic for UserAddControl.xaml
    /// </summary>
    public partial class UserAddControl : UserControl
    {
        private readonly RegistrationService _registrationService;

        public UserAddControl()
        {
            InitializeComponent();
            _registrationService = new RegistrationService();
        }

        private async void regControl_OnSignUp(object sender, EventArgs e)
        {
            // Блокуємо UI на час виконання
            Mouse.OverrideCursor = Cursors.Wait;
            regControl.IsEnabled = false;

            try
            {
                // Отримуємо дані з UI
                string login = regControl.Login;
                string fullname = regControl.Fullname;
                string password = regControl.Password;
                string passwordC = regControl.PasswordC;
                string phone = regControl.Phone;
                string email = regControl.Email;

                // Делегуємо реєстрацію сервісу
                var result = await Task.Run(() =>
                    _registrationService.RegisterAsync(login, fullname, password, passwordC, phone, email));

                // Обробляємо результат
                if (result.IsSuccess)
                {
                    MessageBox.Show(
                        "Реєстрація успішна!",
                        "Успіх",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information);
                }
                else if (result.ValidationErrors != null && result.ValidationErrors.Count > 0)
                {
                    // Показуємо помилки валідації на відповідних полях
                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.Login, out var loginErrors))
                        regControl.login.SetValidationErrors(loginErrors);

                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.FullName, out var fullNameErrors))
                        regControl.fullname.SetValidationErrors(fullNameErrors);

                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.Password, out var passwordErrors))
                        regControl.password.SetValidationErrors(passwordErrors);

                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.CPassword, out var cPasswordErrors))
                        regControl.passwordC.SetValidationErrors(cPasswordErrors);

                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.Phone, out var phoneErrors))
                        regControl.phone.SetValidationErrors(phoneErrors);

                    if (result.ValidationErrors.TryGetValue(DataValidators.Fields.Email, out var emailErrors))
                        regControl.email.SetValidationErrors(emailErrors);

                    MessageBox.Show(
                        "Дані не пройшли валідацію (див. підказки для кожного поля)",
                        "Невірні дані",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
                else
                {
                    MessageBox.Show(
                        result.ErrorMessage ?? "Невідома помилка при реєстрації.",
                        "Помилка",
                        MessageBoxButton.OK,
                        MessageBoxImage.Error);
                }
            }
            finally
            {
                // Розблоковуємо UI
                Mouse.OverrideCursor = null;
                regControl.IsEnabled = true;
            }
        }
    }
}