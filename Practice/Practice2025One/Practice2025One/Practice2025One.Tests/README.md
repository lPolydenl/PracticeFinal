# Unit тесты для системы Hotel-Motel

## Структура проекта

Проект содержит unit тесты для основных классов приложения:

- **ValidatorsTests.cs** - тесты для класса валидации данных
- **UserManagerTests.cs** - тесты для класса управления пользователями
- **CurrentUserTests.cs** - тесты для класса текущего пользователя

## Как запустить тесты

### В Visual Studio:

1. Откройте проект решения (`Practice2025One.sln`)
2. В меню выберите: `Test` → `Run All Tests` (или нажмите `Ctrl+R, A`)
3. Откройте окно Test Explorer: `Test` → `Test Explorer`
4. Нажмите "Run All" для запуска всех тестов

### Через командную строку:

```bash
# Найти vstest.console.exe (обычно в Program Files или Program Files (x86))
# Пример пути:
# "C:\Program Files (x86)\Microsoft Visual Studio\2019\Community\Common7\IDE\CommonExtensions\Microsoft\TestWindow\vstest.console.exe"

vstest.console.exe Practice2025One.Tests\bin\Debug\Practice2025One.Tests.dll
```

## Результаты тестов

После запуска все тесты должны пройти успешно (зеленые галочки).

## Описание тестов

### ValidatorsTests (4 теста)

1. **ValidateEmail_ValidEmail_ReturnsTrue** - проверка валидации корректного email
2. **ValidateEmail_InvalidEmail_ReturnsFalse** - проверка валидации некорректного email
3. **ValidatePhone_ValidPhone_ReturnsTrue** - проверка валидации корректного телефона
4. **ValidatePassword_ValidPassword_ReturnsTrue** - проверка валидации корректного пароля

### UserManagerTests (4 теста)

1. **HashPassword_ValidPassword_ReturnsNonEmptyString** - проверка что хеш не пустой
2. **HashPassword_SamePassword_ReturnsSameHash** - проверка детерминированности хеша
3. **HashPassword_DifferentPasswords_ReturnsDifferentHashes** - проверка что разные пароли дают разные хеши
4. **HashPassword_ValidPassword_ReturnsCorrectLength** - проверка длины MD5 хеша (32 символа)

### CurrentUserTests (5 тестов)

1. **IsGuest_UserIsNull_ReturnsTrue** - проверка метода IsGuest
2. **IsUser_UserRole_ReturnsTrue** - проверка метода IsUser
3. **IsManager_ManagerRole_ReturnsTrue** - проверка метода IsManager
4. **IsAdmin_AdminRole_ReturnsTrue** - проверка метода IsAdmin
5. **Logout_ClearsUserAndRole** - проверка метода Logout

**Всего: 13 тестов** (выбираем 5 основных для отчета)

## Примечания

- Тесты используют MSTest Framework (.NET Framework 4.8)
- Для успешного запуска тестов необходимо, чтобы основной проект `Practice2025One` был собран
- Тесты для CurrentUser требуют очистки после выполнения (Cleanup в методах)

