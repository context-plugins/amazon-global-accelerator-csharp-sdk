using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// Describes the deployment status of the accelerator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Deployed = new("DEPLOYED");

    public static readonly Status InProgress = new("IN_PROGRESS");

    public TResult Match<TResult>(Func<TResult> onDeployed,
        Func<TResult> onInProgress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Deployed => onDeployed(),
            _ when this == InProgress => onInProgress(),
            _ => otherwise(Value)
        };

    public void Match(Action onDeployed, Action onInProgress, Action<string> otherwise)
    {
        if (this == Deployed) onDeployed();
        else if (this == InProgress) onInProgress();
        else otherwise(Value);
    }
}
