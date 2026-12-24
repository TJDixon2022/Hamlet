namespace Hamlet.RadioEngine.Capture;

/// <summary>What an address says to somebody with no login (work instruction 608, HM-DEC-314).</summary>
public enum LibraryAnswer
{
    /// <summary>It said to sign in first, so it is not public.</summary>
    Private,

    /// <summary>It answered: anybody can read it.</summary>
    Public,

    /// <summary>Nothing that settles it, so nothing may be sent.</summary>
    NoAnswer,
}

/// <summary>
/// **A PUBLIC LIBRARY GETS NOTHING** (work instruction 608, HM-DEC-314). The address is asked, with no login at all, the question git itself would ask first.
/// Only a plain "sign in first" counts as private: a server that is down, or a hotel's sign-in page, says nothing about who can read it.
/// </summary>
public static class LibraryGate
{
    private static readonly TimeSpan Limit = TimeSpan.FromSeconds(30);

    /// <summary>The address as git takes it, or null where it cannot be used: https, a path, and no name, key or question in it.</summary>
    /// <param name="typed">What he pasted.</param>
    /// <returns>The address, or null.</returns>
    public static string? Usable(string typed)
    {
        ArgumentNullException.ThrowIfNull(typed);

        var address = typed.Trim().TrimEnd('/');

        return Uri.TryCreate(address, UriKind.Absolute, out var uri) && uri.Scheme == Uri.UriSchemeHttps
            && uri.UserInfo.Length == 0 && uri.Query.Length == 0 && uri.Fragment.Length == 0 && uri.AbsolutePath.Length > 1 ? address : null;
    }

    /// <summary>Ask an address, with no login, whether it answers.</summary>
    /// <param name="address">The address.</param>
    /// <param name="closing">Hamlet is closing.</param>
    /// <returns>What it said.</returns>
    public static LibraryAnswer Ask(string address, CancellationToken closing)
    {
        try
        {
            // A client of its own each time: no cookie, no login and nothing kept from the last.
            using var handler = new SocketsHttpHandler { UseCookies = false, Credentials = null };
            using var client = new HttpClient(handler) { Timeout = Limit };
            using var question = new HttpRequestMessage(HttpMethod.Get, address + "/info/refs?service=git-upload-pack");

            question.Headers.UserAgent.ParseAdd("git/2 (Hamlet)");

            using var said = client.Send(question, HttpCompletionOption.ResponseHeadersRead, closing);

            return said.StatusCode == System.Net.HttpStatusCode.Unauthorized ? LibraryAnswer.Private
                : said.IsSuccessStatusCode && said.Content.Headers.ContentType?.MediaType?.Contains("git", StringComparison.Ordinal) == true ? LibraryAnswer.Public
                : LibraryAnswer.NoAnswer;
        }
        catch (Exception error) when (error is HttpRequestException or TaskCanceledException && !closing.IsCancellationRequested)
        {
            return LibraryAnswer.NoAnswer;
        }
    }
}
