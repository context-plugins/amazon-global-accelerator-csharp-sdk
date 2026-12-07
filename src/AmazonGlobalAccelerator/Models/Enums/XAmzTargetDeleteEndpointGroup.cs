using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteEndpointGroup>))]
public sealed class XAmzTargetDeleteEndpointGroup : OpenStringEnum<XAmzTargetDeleteEndpointGroup>
{
    private XAmzTargetDeleteEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteEndpointGroup GlobalAcceleratorV20180706DeleteEndpointGroup = new(
        "GlobalAccelerator_V20180706.DeleteEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706DeleteEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706DeleteEndpointGroup => onGlobalAcceleratorV20180706DeleteEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706DeleteEndpointGroup, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706DeleteEndpointGroup) onGlobalAcceleratorV20180706DeleteEndpointGroup();
        else otherwise(Value);
    }
}
