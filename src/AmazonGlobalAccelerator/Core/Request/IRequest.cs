using System.Net.Http;

namespace AmazonGlobalAccelerator.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
