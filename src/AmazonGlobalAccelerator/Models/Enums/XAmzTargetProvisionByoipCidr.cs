using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetProvisionByoipCidr>))]
public sealed class XAmzTargetProvisionByoipCidr : OpenStringEnum<XAmzTargetProvisionByoipCidr>
{
    private XAmzTargetProvisionByoipCidr(string value) : base(value)
    {
    }

    public static readonly XAmzTargetProvisionByoipCidr GlobalAcceleratorV20180706ProvisionByoipCidr = new(
        "GlobalAccelerator_V20180706.ProvisionByoipCidr");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ProvisionByoipCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ProvisionByoipCidr => onGlobalAcceleratorV20180706ProvisionByoipCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ProvisionByoipCidr, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ProvisionByoipCidr) onGlobalAcceleratorV20180706ProvisionByoipCidr();
        else otherwise(Value);
    }
}
