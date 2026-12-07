using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The protocol that Global Accelerator uses to perform health checks on endpoints that are part of this endpoint group. The default value is TCP.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<HealthCheckProtocolEndpointGroup>))]
public sealed class HealthCheckProtocolEndpointGroup : OpenStringEnum<HealthCheckProtocolEndpointGroup>
{
    private HealthCheckProtocolEndpointGroup(string value) : base(value)
    {
    }

    public static readonly HealthCheckProtocolEndpointGroup Tcp = new("TCP");

    public static readonly HealthCheckProtocolEndpointGroup Http = new("HTTP");

    public static readonly HealthCheckProtocolEndpointGroup Https = new("HTTPS");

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
