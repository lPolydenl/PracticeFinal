using Microsoft.VisualStudio.TestTools.UnitTesting;
using Practice2025One.Class;

namespace Practice2025One.Tests
{
    /// <summary>
    /// Unit тесты для класса UserManager
    /// </summary>
    [TestClass]
    public class UserManagerTests
    {
        #region Тесты хеширования пароля

        /// <summary>
        /// Тест 1: Хеширование пароля возвращает непустую строку
        /// </summary>
        [TestMethod]
        public void HashPassword_ValidPassword_ReturnsNonEmptyString()
        {
            // Arrange
            string password = "testpassword123";

            // Act
            string hash = UserManager.HashPassword(password);

            // Assert
            Assert.IsNotNull(hash, "Хеш пароля не должен быть null");
            Assert.IsFalse(string.IsNullOrEmpty(hash), "Хеш пароля не должен быть пустым");
        }

        /// <summary>
        /// Тест 2: Хеширование одного и того же пароля дает одинаковый результат
        /// </summary>
        [TestMethod]
        public void HashPassword_SamePassword_ReturnsSameHash()
        {
            // Arrange
            string password = "testpassword123";

            // Act
            string hash1 = UserManager.HashPassword(password);
            string hash2 = UserManager.HashPassword(password);

            // Assert
            Assert.AreEqual(hash1, hash2, "Одинаковые пароли должны давать одинаковый хеш");
        }

        /// <summary>
        /// Тест 3: Хеширование разных паролей дает разные результаты
        /// </summary>
        [TestMethod]
        public void HashPassword_DifferentPasswords_ReturnsDifferentHashes()
        {
            // Arrange
            string password1 = "password1";
            string password2 = "password2";

            // Act
            string hash1 = UserManager.HashPassword(password1);
            string hash2 = UserManager.HashPassword(password2);

            // Assert
            Assert.AreNotEqual(hash1, hash2, "Разные пароли должны давать разные хеши");
        }

        /// <summary>
        /// Тест 4: Хеш пароля имеет правильную длину (MD5 дает 32 символа в hex)
        /// </summary>
        [TestMethod]
        public void HashPassword_ValidPassword_ReturnsCorrectLength()
        {
            // Arrange
            string password = "testpassword123";

            // Act
            string hash = UserManager.HashPassword(password);

            // Assert
            Assert.AreEqual(32, hash.Length, "MD5 хеш должен иметь длину 32 символа (hex)");
        }

        #endregion
    }
}

