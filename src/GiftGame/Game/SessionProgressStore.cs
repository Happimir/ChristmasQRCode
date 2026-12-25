using Microsoft.JSInterop;

namespace GiftGame.Game;

public sealed class SessionProgressStore(IJSRuntime js) : IProgressStore
{
    public async ValueTask<StoredProgress> ReadAsync()
    {
        try
        {
            var value = await js.InvokeAsync<string?>("giftProgress.read");
            return new StoredProgress(true, value);
        }
        catch (JSException)
        {
            return new StoredProgress(false, null);
        }
    }

    public async ValueTask<bool> WriteAsync(string value)
    {
        try
        {
            await js.InvokeVoidAsync("giftProgress.write", value);
            return true;
        }
        catch (JSException)
        {
            return false;
        }
    }
}
