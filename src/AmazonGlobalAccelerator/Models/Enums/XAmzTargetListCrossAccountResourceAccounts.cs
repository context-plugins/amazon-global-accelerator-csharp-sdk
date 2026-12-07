using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCrossAccountResourceAccounts>))]
public sealed class XAmzTargetListCrossAccountResourceAccounts : OpenStringEnum<XAmzTargetListCrossAccountResourceAccounts>
{
    private XAmzTargetListCrossAccountResourceAccounts(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCrossAccountResourceAccounts GlobalAcceleratorV20180706ListCrossAccountResourceAccounts = new(
        "GlobalAccelerator_V20180706.ListCrossAccountResourceAccounts");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCrossAccountResourceAccounts,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCrossAccountResourceAccounts => onGlobalAcceleratorV20180706ListCrossAccountResourceAccounts(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCrossAccountResourceAccounts, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCrossAccountResourceAccounts) onGlobalAcceleratorV20180706ListCrossAccountResourceAccounts();
        else otherwise(Value);
    }
}
