using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The health status of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthState>))]
public sealed class HealthState : OpenStringEnum<HealthState>
{
    private HealthState(string value) : base(value)
    {
    }

    public static readonly HealthState Initial = new("INITIAL");

    public static readonly HealthState Healthy = new("HEALTHY");

    public static readonly HealthState Unhealthy = new("UNHEALTHY");

    public TResult Match<TResult>(Func<TResult> onInitial,
        Func<TResult> onHealthy,
        Func<TResult> onUnhealthy,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Initial => onInitial(),
            _ when this == Healthy => onHealthy(),
            _ when this == Unhealthy => onUnhealthy(),
            _ => otherwise(Value)
        };

    public void Match(Action onInitial, Action onHealthy, Action onUnhealthy, Action<string> otherwise)
    {
        if (this == Initial) onInitial();
        else if (this == Healthy) onHealthy();
        else if (this == Unhealthy) onUnhealthy();
        else otherwise(Value);
    }
}
