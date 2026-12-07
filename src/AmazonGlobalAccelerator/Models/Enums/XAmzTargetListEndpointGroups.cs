using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListEndpointGroups>))]
public sealed class XAmzTargetListEndpointGroups : OpenStringEnum<XAmzTargetListEndpointGroups>
{
    private XAmzTargetListEndpointGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListEndpointGroups GlobalAcceleratorV20180706ListEndpointGroups = new(
        "GlobalAccelerator_V20180706.ListEndpointGroups");

    public TResult Match<TResult>(Func<TResult> onGlobalAcceleratorV20180706ListEndpointGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                GlobalAcceleratorV20180706ListEndpointGroups => onGlobalAcceleratorV20180706ListEndpointGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onGlobalAcceleratorV20180706ListEndpointGroups, Action<string> otherwise)
    {
        if (this == GlobalAcceleratorV20180706ListEndpointGroups) onGlobalAcceleratorV20180706ListEndpointGroups();
        else otherwise(Value);
    }
}
