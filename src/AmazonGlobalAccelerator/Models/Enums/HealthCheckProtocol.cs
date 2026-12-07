using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The protocol that Global Accelerator uses to check the health of endpoints that are part of this endpoint group. The default value is TCP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthCheckProtocol>))]
public sealed class HealthCheckProtocol : OpenStringEnum<HealthCheckProtocol>
{
    private HealthCheckProtocol(string value) : base(value)
    {
    }

    public static readonly HealthCheckProtocol Tcp = new("TCP");

    public static readonly HealthCheckProtocol Http = new("HTTP");

    public static readonly HealthCheckProtocol Https = new("HTTPS");

    public TResult Match<TResult>(Func<TResult> onTcp,
        Func<TResult> onHttp,
        Func<TResult> onHttps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ when this == Http => onHttp(),
            _ when this == Https => onHttps(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action onHttp, Action onHttps, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else if (this == Http) onHttp();
        else if (this == Https) onHttps();
        else otherwise(Value);
    }
}
