using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAccelerators>))]
public sealed class XAmzTargetListAccelerators : OpenStringEnum<XAmzTargetListAccelerators>
{
    private XAmzTargetListAccelerators(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAccelerators GlobalAcceleratorV20180706ListAccelerators = new(
        "GlobalAccelerator_V20180706.ListAccelerators");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListAccelerators,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == GlobalAcceleratorV20180706ListAccelerators => onGlobalAcceleratorV20180706ListAccelerators(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListAccelerators, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ListAccelerators) onGlobalAcceleratorV20180706ListAccelerators();
        else otherwise(Value);
    }
}
