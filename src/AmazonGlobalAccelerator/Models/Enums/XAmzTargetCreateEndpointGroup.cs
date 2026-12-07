using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateEndpointGroup>))]
public sealed class XAmzTargetCreateEndpointGroup : OpenStringEnum<XAmzTargetCreateEndpointGroup>
{
    private XAmzTargetCreateEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateEndpointGroup GlobalAcceleratorV20180706CreateEndpointGroup = new(
        "GlobalAccelerator_V20180706.CreateEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706CreateEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706CreateEndpointGroup => onGlobalAcceleratorV20180706CreateEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706CreateEndpointGroup, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706CreateEndpointGroup) onGlobalAcceleratorV20180706CreateEndpointGroup();
        else otherwise(Value);
    }
}
