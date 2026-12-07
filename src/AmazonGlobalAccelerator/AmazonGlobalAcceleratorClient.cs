using System.Net.Http;
using AmazonGlobalAccelerator.Api;
using AmazonGlobalAccelerator.Core;
using AmazonGlobalAccelerator.Core.Configuration;
using AmazonGlobalAccelerator.Core.Logging;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator;

/// <summary>
/// Generated from AWS's published Smithy model for AWS Global Accelerator. 49 operation(s).
/// </summary>
public sealed class AmazonGlobalAcceleratorClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonGlobalAcceleratorClient(HttpClient httpClient, AmazonGlobalAcceleratorClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonGlobalAcceleratorClient/2018-08-08 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2018-08-08"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_GLOBAL_ACCELERATOR_LOG"),
            "AmazonGlobalAcceleratorClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AwsGlobalAccelerator AwsGlobalAccelerator => field ??= new AwsGlobalAccelerator(_rawClient, _server, _auth);

    public CrossAccountAttachment CrossAccountAttachment =>
        field ??= new CrossAccountAttachment(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);
}
