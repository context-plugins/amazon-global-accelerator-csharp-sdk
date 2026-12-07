using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListCrossAccountResources>))]
public sealed class XAmzTargetListCrossAccountResources : OpenStringEnum<XAmzTargetListCrossAccountResources>
{
    private XAmzTargetListCrossAccountResources(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListCrossAccountResources GlobalAcceleratorV20180706ListCrossAccountResources = new(
        "GlobalAccelerator_V20180706.ListCrossAccountResources");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListCrossAccountResources,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListCrossAccountResources => onGlobalAcceleratorV20180706ListCrossAccountResources(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListCrossAccountResources, Action<string> otherwise)
    {
        if (this ==
            GlobalAcceleratorV20180706ListCrossAccountResources) onGlobalAcceleratorV20180706ListCrossAccountResources();
        else otherwise(Value);
    }
}
