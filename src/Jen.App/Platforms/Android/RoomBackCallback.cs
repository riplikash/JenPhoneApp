using AndroidX.Activity;

namespace Jen.App;

// Only intercept system Back while a room is active. At the hall Android owns Back.
internal sealed class RoomBackCallback(Action onBack) : OnBackPressedCallback(false)
{
    public void Attach()
    {
        var activity = (MainActivity)Platform.CurrentActivity!;
        activity.OnBackPressedDispatcher.AddCallback(activity, this);
    }

    public override void HandleOnBackPressed() => onBack();
}
