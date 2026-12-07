using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// Indicates whether or not a port mapping destination can receive traffic. The value is either ALLOW, if traffic is allowed to the destination, or DENY, if traffic is not allowed to the destination.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<DestinationTrafficState>))]
public sealed class DestinationTrafficState : OpenStringEnum<DestinationTrafficState>
{
    private DestinationTrafficState(string value) : base(value)
    {
    }

    public static readonly DestinationTrafficState Allow = new("ALLOW");

    public static readonly DestinationTrafficState Deny = new("DENY");

    public TResult Match<TResult>(Func<TResult> onAllow, Func<TResult> onDeny, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Allow => onAllow(),
            _ when this == Deny => onDeny(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllow, Action onDeny, Action<string> otherwise)
    {
        if (this == Allow) onAllow();
        else if (this == Deny) onDeny();
        else otherwise(Value);
    }
}
