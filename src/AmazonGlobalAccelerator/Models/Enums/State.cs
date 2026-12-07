using System;
using System.Text.Json.Serialization;
using AmazonGlobalAccelerator.Core.Enum;

namespace AmazonGlobalAccelerator.Models.Enums;

/// <summary>
/// The state of the address pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State PendingProvisioning = new("PENDING_PROVISIONING");

    public static readonly State Ready = new("READY");

    public static readonly State PendingAdvertising = new("PENDING_ADVERTISING");

    public static readonly State Advertising = new("ADVERTISING");

    public static readonly State PendingWithdrawing = new("PENDING_WITHDRAWING");

    public static readonly State PendingDeprovisioning = new("PENDING_DEPROVISIONING");

    public static readonly State Deprovisioned = new("DEPROVISIONED");

    public static readonly State FailedProvision = new("FAILED_PROVISION");

    public static readonly State FailedAdvertising = new("FAILED_ADVERTISING");

    public static readonly State FailedWithdraw = new("FAILED_WITHDRAW");

    public static readonly State FailedDeprovision = new("FAILED_DEPROVISION");

    public TResult Match<TResult>(Func<TResult> onPendingProvisioning,
        Func<TResult> onReady,
        Func<TResult> onPendingAdvertising,
        Func<TResult> onAdvertising,
        Func<TResult> onPendingWithdrawing,
        Func<TResult> onPendingDeprovisioning,
        Func<TResult> onDeprovisioned,
        Func<TResult> onFailedProvision,
        Func<TResult> onFailedAdvertising,
        Func<TResult> onFailedWithdraw,
        Func<TResult> onFailedDeprovision,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == PendingProvisioning => onPendingProvisioning(),
            _ when this == Ready => onReady(),
            _ when this == PendingAdvertising => onPendingAdvertising(),
            _ when this == Advertising => onAdvertising(),
            _ when this == PendingWithdrawing => onPendingWithdrawing(),
            _ when this == PendingDeprovisioning => onPendingDeprovisioning(),
            _ when this == Deprovisioned => onDeprovisioned(),
            _ when this == FailedProvision => onFailedProvision(),
            _ when this == FailedAdvertising => onFailedAdvertising(),
            _ when this == FailedWithdraw => onFailedWithdraw(),
            _ when this == FailedDeprovision => onFailedDeprovision(),
            _ => otherwise(Value)
        };

    public void Match(Action onPendingProvisioning,
        Action onReady,
        Action onPendingAdvertising,
        Action onAdvertising,
        Action onPendingWithdrawing,
        Action onPendingDeprovisioning,
        Action onDeprovisioned,
        Action onFailedProvision,
        Action onFailedAdvertising,
        Action onFailedWithdraw,
        Action onFailedDeprovision,
        Action<string> otherwise)
    {
        if (this == PendingProvisioning) onPendingProvisioning();
        else if (this == Ready) onReady();
        else if (this == PendingAdvertising) onPendingAdvertising();
        else if (this == Advertising) onAdvertising();
        else if (this == PendingWithdrawing) onPendingWithdrawing();
        else if (this == PendingDeprovisioning) onPendingDeprovisioning();
        else if (this == Deprovisioned) onDeprovisioned();
        else if (this == FailedProvision) onFailedProvision();
        else if (this == FailedAdvertising) onFailedAdvertising();
        else if (this == FailedWithdraw) onFailedWithdraw();
        else if (this == FailedDeprovision) onFailedDeprovision();
        else otherwise(Value);
    }
}
