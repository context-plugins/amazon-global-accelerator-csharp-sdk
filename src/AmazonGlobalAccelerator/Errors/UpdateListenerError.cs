using System;
using System.Diagnostics.CodeAnalysis;
using System.Threading.Tasks;
using AmazonGlobalAccelerator.Core.ErrorResponse;
using AmazonGlobalAccelerator.Core.Models;

namespace AmazonGlobalAccelerator.Errors;

public sealed class UpdateListenerError : ApiError
{
    private readonly Optional<RawError> _noContentValue;

    private UpdateListenerError(Optional<RawError> noContentValue, Optional<RawError> fallback) : base(fallback)
    {
        _noContentValue = noContentValue;
    }

    private static UpdateListenerError AsNoContent(RawError value) => new(Optional<RawError>.Some(value), default);

    private static UpdateListenerError AsFallback(RawError value) => new(default, Optional<RawError>.Some(value));

    public bool TryGetNoContent([NotNullWhen(true)] out RawError? value) => _noContentValue.TryGetValue(out value);

    public TResult Match<TResult>(Func<RawError, TResult> onNoContent, Func<RawError, TResult> otherwise) =>
        this switch
        {
            _ when TryGetNoContent(out var noContentValue) => onNoContent(noContentValue),
            _ when TryGetRawError(out var fallback) => otherwise(fallback),
            _ => throw new InvalidOperationException($"{nameof(UpdateListenerError)} holds no value.")
        };

    public void Match(Action<RawError> onNoContent, Action<RawError> otherwise)
    {
        if (TryGetNoContent(out var noContentValue)) onNoContent(noContentValue);
        else if (TryGetRawError(out var fallback)) otherwise(fallback);
        else throw new InvalidOperationException($"{nameof(UpdateListenerError)} holds no value.");
    }

    private static Task<UpdateListenerError> Create(FailedResponse response) =>
        response.StatusCode switch
        {
            400 or 403 or 404 or 500 => response.RawBody().As(AsNoContent),
            _ => response.RawBody().As(AsFallback)
        };

    internal static ApiErrorResponse<UpdateListenerError> Response { get; } = new(Create);
}
