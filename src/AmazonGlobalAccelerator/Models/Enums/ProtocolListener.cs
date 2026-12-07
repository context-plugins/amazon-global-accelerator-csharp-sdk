using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The protocol for the connections from clients to the accelerator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolListener>))]
public sealed class ProtocolListener : OpenStringEnum<ProtocolListener>
{
    private ProtocolListener(string value) : base(value)
    {
    }

    public static readonly ProtocolListener Tcp = new("TCP");

    public static readonly ProtocolListener Udp = new("UDP");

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
