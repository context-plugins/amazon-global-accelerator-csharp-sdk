using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The protocol for connections from clients to your accelerator.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ProtocolCreateListenerRequest>))]
public sealed class ProtocolCreateListenerRequest : OpenStringEnum<ProtocolCreateListenerRequest>
{
    private ProtocolCreateListenerRequest(string value) : base(value)
    {
    }

    public static readonly ProtocolCreateListenerRequest Tcp = new("TCP");

    public static readonly ProtocolCreateListenerRequest Udp = new("UDP");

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
