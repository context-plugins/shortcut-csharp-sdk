using ShortcutSoftware.Core;
using ShortcutSoftware.Core.Authentication;
using ShortcutSoftware.Core.Authentication.ApiKey;

namespace ShortcutSoftware;

internal sealed class AuthSchemes
{
    public IAuthScheme ApiToken { get; }

    public AuthSchemes(ShortcutSoftwareClientOptions options)
    {
        ApiToken =
            ApiKeyHeaderScheme.Create(
                "ApiToken",
                "Shortcut-Token",
                options.ApiTokenProvider,
                options.ApiToken ?? EnvironmentVariables.Get("SHORTCUT_SOFTWARE_API_TOKEN"));
    }
}
