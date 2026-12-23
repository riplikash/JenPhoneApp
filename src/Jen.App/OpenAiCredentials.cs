using Android.App;
using Android.Text;
using Android.Views;
using Android.Widget;
using Jen.Assistant;

namespace Jen.App;

internal sealed class OpenAiCredentials
{
    private const string StorageKey = "openai.personal-project-key";
    public const string SetupMessage = "Add your OpenAI API key using OpenAI key on this screen.";

    public async Task<string?> ReadAsync()
    {
        try
        {
            return await SecureStorage.Default.GetAsync(StorageKey);
        }
        catch (Exception)
        {
            throw new StudyReplyException("The saved OpenAI key could not be read. Replace it using OpenAI key.");
        }
    }

    public Task<string?> ConfigureAsync() => MainThread.InvokeOnMainThreadAsync(async () =>
    {
        var activity = Platform.CurrentActivity;
        if (activity is null) return "OpenAI key settings are unavailable. Reopen the app and try again.";

        using var input = new EditText(activity)
        {
            InputType = InputTypes.ClassText | InputTypes.TextVariationPassword,
            Hint = "OpenAI API key"
        };
        input.SetSingleLine(true);
        input.TransformationMethod = Android.Text.Method.PasswordTransformationMethod.Instance;
        if (OperatingSystem.IsAndroidVersionAtLeast(26))
            input.SetAutofillHints(Android.Views.View.AutofillHintPassword);
        var result = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        using var builder = new AlertDialog.Builder(activity);
        builder.SetTitle("OpenAI key");
        builder.SetMessage("Use your password manager to fill your OpenAI project key. Android stores it securely on this device.");
        builder.SetView(input);
        builder.SetPositiveButton("Save key", (_, _) => result.TrySetResult(input.Text?.Trim()));
        builder.SetNegativeButton("Cancel", (_, _) => result.TrySetResult(null));
        using var dialog = builder.Create();
        if (dialog is null) return "OpenAI key settings could not open.";
        dialog.DismissEvent += (_, _) => result.TrySetResult(null);
        dialog.Window?.AddFlags(WindowManagerFlags.Secure);
        dialog.Show();

        var key = await result.Task;
        input.Text = "";
        if (key is null) return null;
        if (key.Length == 0 || key.Any(char.IsWhiteSpace))
            return "Enter the API key as a single line.";
        try
        {
            await SecureStorage.Default.SetAsync(StorageKey, key);
            return "OpenAI key saved on this device.";
        }
        catch (Exception)
        {
            return "Android couldn’t save the OpenAI key. Check device storage and try again.";
        }
    });
}
