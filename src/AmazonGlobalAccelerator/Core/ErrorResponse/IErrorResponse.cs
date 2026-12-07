using System.Threading;
using System.Threading.Tasks;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
