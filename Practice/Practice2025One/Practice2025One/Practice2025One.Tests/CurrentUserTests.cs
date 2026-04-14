using Microsoft.VisualStudio.TestTools.UnitTesting;
using Practice2025One.Class;
using Practice2025One.AppData;

namespace Practice2025One.Tests
{
    /// <summary>
    /// Unit тесты для класса CurrentUser
    /// </summary>
    [TestClass]
    public class CurrentUserTests
    {
        #region Тесты проверки ролей

        /// <summary>
        /// Тест 1: IsGuest возвращает true, когда User равен null
        /// </summary>
        [TestMethod]
        public void IsGuest_UserIsNull_ReturnsTrue()
        {
            // Arrange
            CurrentUser.User = null;
            CurrentUser.Role = null;

            // Act
            bool result = CurrentUser.IsGuest();

            // Assert
            Assert.IsTrue(result, "Когда User равен null, IsGuest должен возвращать true");
        }

        /// <summary>
        /// Тест 2: IsUser возвращает true для роли "Пользователь"
        /// </summary>
        [TestMethod]
        public void IsUser_UserRole_ReturnsTrue()
        {
            // Arrange
            var role = new Roles { RoleID = 1, RoleName = "Пользователь" };
            CurrentUser.Role = role;

            // Act
            bool result = CurrentUser.IsUser();

            // Assert
            Assert.IsTrue(result, "Для роли 'Пользователь' IsUser должен возвращать true");

            // Cleanup
            CurrentUser.User = null;
            CurrentUser.Role = null;
        }

        /// <summary>
        /// Тест 3: IsManager возвращает true для роли "Менеджер"
        /// </summary>
        [TestMethod]
        public void IsManager_ManagerRole_ReturnsTrue()
        {
            // Arrange
            var role = new Roles { RoleID = 2, RoleName = "Менеджер" };
            CurrentUser.Role = role;

            // Act
            bool result = CurrentUser.IsManager();

            // Assert
            Assert.IsTrue(result, "Для роли 'Менеджер' IsManager должен возвращать true");

            // Cleanup
            CurrentUser.User = null;
            CurrentUser.Role = null;
        }

        /// <summary>
        /// Тест 4: IsAdmin возвращает true для роли "Администратор"
        /// </summary>
        [TestMethod]
        public void IsAdmin_AdminRole_ReturnsTrue()
        {
            // Arrange
            var role = new Roles { RoleID = 3, RoleName = "Администратор" };
            CurrentUser.Role = role;

            // Act
            bool result = CurrentUser.IsAdmin();

            // Assert
            Assert.IsTrue(result, "Для роли 'Администратор' IsAdmin должен возвращать true");

            // Cleanup
            CurrentUser.User = null;
            CurrentUser.Role = null;
        }

        /// <summary>
        /// Тест 5: Logout очищает User и Role
        /// </summary>
        [TestMethod]
        public void Logout_ClearsUserAndRole()
        {
            // Arrange
            var user = new Users { UserID = 1, Email = "test@test.com" };
            var role = new Roles { RoleID = 1, RoleName = "Пользователь" };
            CurrentUser.User = user;
            CurrentUser.Role = role;

            // Act
            CurrentUser.Logout();

            // Assert
            Assert.IsNull(CurrentUser.User, "После Logout User должен быть null");
            Assert.IsNull(CurrentUser.Role, "После Logout Role должен быть null");
        }

        #endregion
    }
}

