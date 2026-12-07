using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateEndpointGroup>))]
public sealed class XAmzTargetUpdateEndpointGroup : OpenStringEnum<XAmzTargetUpdateEndpointGroup>
{
    private XAmzTargetUpdateEndpointGroup(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateEndpointGroup GlobalAcceleratorV20180706UpdateEndpointGroup = new(
        "GlobalAccelerator_V20180706.UpdateEndpointGroup");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706UpdateEndpointGroup,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706UpdateEndpointGroup => onGlobalAcceleratorV20180706UpdateEndpointGroup(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706UpdateEndpointGroup, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706UpdateEndpointGroup) onGlobalAcceleratorV20180706UpdateEndpointGroup();
        else otherwise(Value);
    }
}
