using System;
using System.Threading.Tasks;
using System.Windows;
using StaffManagerModels;
using Exam.Data;

namespace Exam.Services
{
    /// <summary>
    /// Сервіс для реєстрації нових користувачів.
    /// Відокремлює логіку валідації та виклику API від UI.
    /// </summary>
    public class RegistrationService
    {
        /// <summary>
        /// Результат спроби реєстрації.
        /// </summary>
        public class RegistrationResult
        {
            /// <summary>
            /// Чи успішна реєстрація.
            /// </summary>
            public bool IsSuccess { get; set; }

            /// <summary>
            /// Повідомлення про помилку (якщо IsSuccess == false).
            /// </summary>
            public string? ErrorMessage { get; set; }

            /// <summary>
            /// Результати валідації пароля (якщо є помилки).
            /// </summary>
            public System.Collections.Generic.Dictionary<DataValidators.Fields, System.Collections.Generic.List<string>>? ValidationErrors { get; set; }
        }

        /// <summary>
        /// Реєструє нового користувача з попередньою валідацією даних.
        /// </summary>
        /// <param name="login">Логін користувача.</param>
        /// <param name="fullName">Повне ім'я користувача.</param>
        /// <param name="password">Пароль.</param>
        /// <param name="passwordConfirmation">Підтвердження пароля.</param>
        /// <param name="phone">Телефон.</param>
        /// <param name="email">Електронна пошта.</param>
        /// <param name="roleId">ID ролі (за замовчуванням 3 — User).</param>
        /// <returns>Результат реєстрації зі статусом та повідомленнями про помилки.</returns>
        public async Task<RegistrationResult> RegisterAsync(
            string login,
            string fullName,
            string password,
            string passwordConfirmation,
            string phone,
            string email,
            int roleId = 3)
        {
            var result = new RegistrationResult();
            var allValidationErrors = new System.Collections.Generic.Dictionary<DataValidators.Fields, System.Collections.Generic.List<string>>();

            try
            {
                // Створюємо об'єкт Person для валідації
                var person = new Person
                {
                    Login = login,
                    FullName = fullName,
                    Phone = phone,
                    Email = email
                };

                // Валідація даних особи
                var personValidationResult = DataValidators.ValidatePerson(person);

                // Валідація пароля
                var passwordValidationResult = DataValidators.ValidatePassword(password, passwordConfirmation);

                // Збираємо всі помилки валідації
                foreach (var kvp in personValidationResult.Data)
                {
                    if (kvp.Value.Count > 0)
                    {
                        allValidationErrors[kvp.Key] = kvp.Value;
                    }
                }

                foreach (var kvp in passwordValidationResult.Data)
                {
                    if (kvp.Value.Count > 0)
                    {
                        allValidationErrors[kvp.Key] = kvp.Value;
                    }
                }

                // Якщо є помилки валідації — повертаємо їх
                if (!personValidationResult.IsAllOK || !passwordValidationResult.IsAllOK)
                {
                    result.IsSuccess = false;
                    result.ValidationErrors = allValidationErrors;
                    result.ErrorMessage = "Дані не пройшли валідацію.";
                    return result;
                }

                // Виконуємо реєстрацію через контролер БД
                await DBController.Instance.RegisterPersonAsync(person, password, roleId);

                result.IsSuccess = true;
                return result;
            }
            catch (Exception ex)
            {
                //Logger.Instance.ERROR($"Реєстрація не вдалась: {ex.Message}");
                result.IsSuccess = false;
                result.ErrorMessage = $"Помилка при реєстрації: {ex.Message}";
                return result;
            }
        }
    }
}