using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The types of IP addresses included in this IP set.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressFamily>))]
public sealed class IpAddressFamily : OpenStringEnum<IpAddressFamily>
{
    private IpAddressFamily(string value) : base(value)
    {
    }

    public static readonly IpAddressFamily IPv4 = new("IPv4");

    public static readonly IpAddressFamily IPv6 = new("IPv6");

    public TResult Match<TResult>(Func<TResult> onIPv4, Func<TResult> onIPv6, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == IPv4 => onIPv4(),
            _ when this == IPv6 => onIPv6(),
            _ => otherwise(Value)
        };

    public void Match(Action onIPv4, Action onIPv6, Action<string> otherwise)
    {
        if (this == IPv4) onIPv4();
        else if (this == IPv6) onIPv6();
        else otherwise(Value);
    }
}
