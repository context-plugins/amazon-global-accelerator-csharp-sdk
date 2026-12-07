using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The IP address type that an accelerator supports. For a custom routing accelerator, the value must be IPV4.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<IpAddressTypeVariantCbbemu>))]
public sealed class IpAddressTypeVariantCbbemu : OpenStringEnum<IpAddressTypeVariantCbbemu>
{
    private IpAddressTypeVariantCbbemu(string value) : base(value)
    {
    }

    public static readonly IpAddressTypeVariantCbbemu Ipv4 = new("IPV4");

    public static readonly IpAddressTypeVariantCbbemu DualStack = new("DUAL_STACK");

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
