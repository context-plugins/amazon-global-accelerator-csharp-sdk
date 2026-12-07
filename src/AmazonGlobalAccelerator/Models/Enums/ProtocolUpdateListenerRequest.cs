using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The updated protocol for the connections from clients to the accelerator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolUpdateListenerRequest>))]
public sealed class ProtocolUpdateListenerRequest : OpenStringEnum<ProtocolUpdateListenerRequest>
{
    private ProtocolUpdateListenerRequest(string value) : base(value)
    {
    }

    public static readonly ProtocolUpdateListenerRequest Tcp = new("TCP");

    public static readonly ProtocolUpdateListenerRequest Udp = new("UDP");

    public TResult Match<TResult>(Func<TResult> onTcp, Func<TResult> onUdp, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Tcp => onTcp(),
            _ when this == Udp => onUdp(),
            _ => otherwise(Value)
        };

    public void Match(Action onTcp, Action onUdp, Action<string> otherwise)
    {
        if (this == Tcp) onTcp();
        else if (this == Udp) onUdp();
        else otherwise(Value);
    }
}
