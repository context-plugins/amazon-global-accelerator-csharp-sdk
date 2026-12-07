using AmazonGlobalAccelerator.Core;
using AmazonGlobalAccelerator.Core.Authentication;
using AmazonGlobalAccelerator.Core.Authentication.ApiKey;

namespace AmazonGlobalAccelerator;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }

    public AuthSchemes(AmazonGlobalAcceleratorClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_GLOBAL_ACCELERATOR_SIGV4"));
    }
}
