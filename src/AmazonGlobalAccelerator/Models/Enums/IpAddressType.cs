using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The IP address type that an accelerator supports. For a standard accelerator, the value can be IPV4 or DUAL_STACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressType>))]
public sealed class IpAddressType : OpenStringEnum<IpAddressType>
{
    private IpAddressType(string value) : base(value)
    {
    }

    public static readonly IpAddressType Ipv4 = new("IPV4");

    public static readonly IpAddressType DualStack = new("DUAL_STACK");

    public TResult Match<TResult>(Func<TResult> onIpv4, Func<TResult> onDualStack, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ipv4 => onIpv4(),
            _ when this == DualStack => onDualStack(),
            _ => otherwise(Value)
        };

    public void Match(Action onIpv4, Action onDualStack, Action<string> otherwise)
    {
        if (this == Ipv4) onIpv4();
        else if (this == DualStack) onDualStack();
        else otherwise(Value);
    }
}
