using System.Reflection;
using System.Text;
using AlphaAnalyticsWinForms;

internal static class Program
{
    [STAThread]
    private static int Main()
    {
        ApplicationConfiguration.Initialize();

        var tests = new (string Name, Func<TestResult> Run)[]
        {
            ("LoginForm_EmptyCredentials_ShowsValidationMessage", TestLoginValidation),
            ("MainAdminForm_MissingEventType_ShowsValidationMessage", TestAdminValidation),
            ("MainAnalystForm_DefaultState_IsConfigured", TestAnalystDefaultState)
        };

        var results = new List<TestResult>();

        foreach (var test in tests)
        {
            try
            {
                var result = test.Run();
                results.Add(result);
                Console.WriteLine($"{(result.Passed ? "[PASS]" : "[FAIL]")} {result.Name}");

                if (!string.IsNullOrWhiteSpace(result.Details))
                {
                    Console.WriteLine($"       {result.Details}");
                }
            }
            catch (Exception ex)
            {
                results.Add(new TestResult(test.Name, false, ex.ToString()));
                Console.WriteLine($"[FAIL] {test.Name}");
                Console.WriteLine($"       {ex.Message}");
            }
        }

        WriteSummary(results);
        return results.All(x => x.Passed) ? 0 : 1;
    }

    [STAThread]
    private static TestResult TestLoginValidation()
    {
        using var form = new LoginForm();
        var loginBox = GetField<TextBox>(form, "tbLogin");
        var passwordBox = GetField<TextBox>(form, "tbPassword");
        var statusLabel = GetField<Label>(form, "lblStatus");

        loginBox.Text = string.Empty;
        passwordBox.Text = string.Empty;

        InvokePrivate(form, "btnLogin_Click", GetField<Button>(form, "btnLogin"), EventArgs.Empty);

        const string expected = "Введите логин и пароль.";
        return statusLabel.Text == expected
            ? new TestResult("LoginForm_EmptyCredentials_ShowsValidationMessage", true, $"Показано сообщение: \"{statusLabel.Text}\"")
            : new TestResult("LoginForm_EmptyCredentials_ShowsValidationMessage", false, $"Ожидалось: \"{expected}\", фактически: \"{statusLabel.Text}\"");
    }

    [STAThread]
    private static TestResult TestAdminValidation()
    {
        using var form = new MainAdminForm("tester", skipDataLoad: true);
        var channelBox = GetField<ComboBox>(form, "cbChannel");
        var eventTypeBox = GetField<TextBox>(form, "tbEventType");
        var userPseudoIdBox = GetField<TextBox>(form, "tbUserPseudoId");
        var statusLabel = GetField<Label>(form, "lblStatus");

        channelBox.Items.Add(CreateAdminChannelItem(form, 1, "ManualChannel"));
        channelBox.SelectedIndex = 0;
        eventTypeBox.Text = string.Empty;
        userPseudoIdBox.Text = "U-001";

        InvokePrivate(form, "btnSaveEvent_Click", GetField<Button>(form, "btnSaveEvent"), EventArgs.Empty);

        const string expected = "Заполните поле «Тип события».";
        return statusLabel.Text == expected
            ? new TestResult("MainAdminForm_MissingEventType_ShowsValidationMessage", true, $"Показано сообщение: \"{statusLabel.Text}\"")
            : new TestResult("MainAdminForm_MissingEventType_ShowsValidationMessage", false, $"Ожидалось: \"{expected}\", фактически: \"{statusLabel.Text}\"");
    }

    [STAThread]
    private static TestResult TestAnalystDefaultState()
    {
        using var form = new MainAnalystForm("tester", skipDataLoad: true);

        var fromPicker = GetField<DateTimePicker>(form, "dtFrom");
        var toPicker = GetField<DateTimePicker>(form, "dtTo");
        var eventsLabel = GetField<Label>(form, "lblEventsCount");
        var usersLabel = GetField<Label>(form, "lblUsersCount");
        var dauLabel = GetField<Label>(form, "lblAvgDau");

        var today = DateTime.Today;
        var expectedFrom = today.AddDays(-6);

        var passed =
            fromPicker.Value.Date == expectedFrom &&
            toPicker.Value.Date == today &&
            eventsLabel.Text == "0" &&
            usersLabel.Text == "0" &&
            dauLabel.Text == "0";

        var details = new StringBuilder()
            .Append($"from={fromPicker.Value:yyyy-MM-dd}, to={toPicker.Value:yyyy-MM-dd}, ")
            .Append($"events={eventsLabel.Text}, users={usersLabel.Text}, dau={dauLabel.Text}")
            .ToString();

        return new TestResult("MainAnalystForm_DefaultState_IsConfigured", passed, details);
    }

    private static object CreateAdminChannelItem(object form, int id, string name)
    {
        var type = form.GetType().GetNestedType("ChannelItem", BindingFlags.NonPublic);
        if (type is null)
        {
            throw new InvalidOperationException("Не найден вложенный тип ChannelItem.");
        }

        var instance = Activator.CreateInstance(type)
            ?? throw new InvalidOperationException("Не удалось создать ChannelItem.");

        type.GetProperty("Id")?.SetValue(instance, id);
        type.GetProperty("Name")?.SetValue(instance, name);
        return instance;
    }

    private static T GetField<T>(object target, string fieldName) where T : class
    {
        var field = target.GetType().GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic);
        if (field?.GetValue(target) is T value)
        {
            return value;
        }

        throw new InvalidOperationException($"Не удалось получить поле {fieldName} у {target.GetType().Name}.");
    }

    private static void InvokePrivate(object target, string methodName, params object[] args)
    {
        var method = target.GetType().GetMethod(methodName, BindingFlags.Instance | BindingFlags.NonPublic);
        if (method is null)
        {
            throw new InvalidOperationException($"Не найден метод {methodName}.");
        }

        method.Invoke(target, args);
    }

    private static void WriteSummary(IReadOnlyCollection<TestResult> results)
    {
        Console.WriteLine();
        Console.WriteLine("Summary");
        Console.WriteLine("-------");
        Console.WriteLine($"Total: {results.Count}");
        Console.WriteLine($"Passed: {results.Count(x => x.Passed)}");
        Console.WriteLine($"Failed: {results.Count(x => !x.Passed)}");
    }

    private sealed record TestResult(string Name, bool Passed, string Details);
}
