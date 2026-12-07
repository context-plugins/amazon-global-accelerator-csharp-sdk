using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetWithdrawByoipCidr>))]
public sealed class XAmzTargetWithdrawByoipCidr : OpenStringEnum<XAmzTargetWithdrawByoipCidr>
{
    private XAmzTargetWithdrawByoipCidr(string value) : base(value)
    {
    }

    public static readonly XAmzTargetWithdrawByoipCidr GlobalAcceleratorV20180706WithdrawByoipCidr = new(
        "GlobalAccelerator_V20180706.WithdrawByoipCidr");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706WithdrawByoipCidr,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706WithdrawByoipCidr => onGlobalAcceleratorV20180706WithdrawByoipCidr(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706WithdrawByoipCidr, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706WithdrawByoipCidr) onGlobalAcceleratorV20180706WithdrawByoipCidr();
        else otherwise(Value);
    }
}
