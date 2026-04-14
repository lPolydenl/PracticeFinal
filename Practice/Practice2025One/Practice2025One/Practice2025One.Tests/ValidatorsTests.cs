using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Practice2025One.Class;

namespace Practice2025One.Tests
{
    /// <summary>
    /// Unit тесты для класса Validators
    /// </summary>
    [TestClass]
    public class ValidatorsTests
    {
        #region Тесты валидации Email

        /// <summary>
        /// Тест 1: Валидация корректного email адреса
        /// </summary>
        [TestMethod]
        public void ValidateEmail_ValidEmail_ReturnsTrue()
        {
            // Arrange
            string validEmail = "test@example.com";

            // Act
            bool result = Validators.ValidateEmail(validEmail);

            // Assert
            Assert.IsTrue(result, "Корректный email должен быть валидным");
        }

        /// <summary>
        /// Тест 2: Валидация некорректного email адреса (без @)
        /// </summary>
        [TestMethod]
        public void ValidateEmail_InvalidEmail_ReturnsFalse()
        {
            // Arrange
            string invalidEmail = "invalid-email";

            // Act
            bool result = Validators.ValidateEmail(invalidEmail);

            // Assert
            Assert.IsFalse(result, "Некорректный email должен быть невалидным");
        }

        /// <summary>
        /// Тест 3: Валидация пустого email адреса
        /// </summary>
        [TestMethod]
        public void ValidateEmail_EmptyEmail_ReturnsFalse()
        {
            // Arrange
            string emptyEmail = "";

            // Act
            bool result = Validators.ValidateEmail(emptyEmail);

            // Assert
            Assert.IsFalse(result, "Пустой email должен быть невалидным");
        }

        /// <summary>
        /// Тест 4: Валидация null email адреса
        /// </summary>
        [TestMethod]
        public void ValidateEmail_NullEmail_ReturnsFalse()
        {
            // Arrange
            string nullEmail = null;

            // Act
            bool result = Validators.ValidateEmail(nullEmail);

            // Assert
            Assert.IsFalse(result, "Null email должен быть невалидным");
        }

        #endregion

        #region Тесты валидации телефона

        /// <summary>
        /// Тест 5: Валидация корректного телефона
        /// </summary>
        [TestMethod]
        public void ValidatePhone_ValidPhone_ReturnsTrue()
        {
            // Arrange
            string validPhone = "+7 (999) 123-45-67";

            // Act
            bool result = Validators.ValidatePhone(validPhone);

            // Assert
            Assert.IsTrue(result, "Корректный телефон должен быть валидным");
        }

        /// <summary>
        /// Тест 6: Валидация телефона с недостаточным количеством цифр
        /// </summary>
        [TestMethod]
        public void ValidatePhone_ShortPhone_ReturnsFalse()
        {
            // Arrange
            string shortPhone = "12345";

            // Act
            bool result = Validators.ValidatePhone(shortPhone);

            // Assert
            Assert.IsFalse(result, "Телефон с менее чем 10 цифрами должен быть невалидным");
        }

        #endregion

        #region Тесты валидации пароля

        /// <summary>
        /// Тест 7: Валидация корректного пароля (6+ символов)
        /// </summary>
        [TestMethod]
        public void ValidatePassword_ValidPassword_ReturnsTrue()
        {
            // Arrange
            string validPassword = "password123";

            // Act
            bool result = Validators.ValidatePassword(validPassword);

            // Assert
            Assert.IsTrue(result, "Пароль из 6+ символов должен быть валидным");
        }

        /// <summary>
        /// Тест 8: Валидация короткого пароля (менее 6 символов)
        /// </summary>
        [TestMethod]
        public void ValidatePassword_ShortPassword_ReturnsFalse()
        {
            // Arrange
            string shortPassword = "12345";

            // Act
            bool result = Validators.ValidatePassword(shortPassword);

            // Assert
            Assert.IsFalse(result, "Пароль менее 6 символов должен быть невалидным");
        }

        #endregion
    }
}

