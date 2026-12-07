<!-- Generated file — do not edit; regenerated with the SDK. -->

# Operations — operations

Accessor: `client.Operations` · Source: `src/AmazonGlobalAccelerator/Api/Operations.cs` · 8 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AdvertiseByoipCidr2

- **Auth**: `options.Sigv4`
- **Signature**: `AdvertiseByoipCidr2(AdvertiseByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdvertiseByoipCidr2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdvertiseByoipCidr2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/AdvertiseByoipCidr2Request.cs` |
| `XAmzTargetAdvertiseByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAdvertiseByoipCidr.cs` |
| `AdvertiseByoipCidr2Error` | `src/AmazonGlobalAccelerator/Errors/AdvertiseByoipCidr2Error.cs` |

### AllowCustomRoutingTraffic2

- **Auth**: `options.Sigv4`
- **Signature**: `AllowCustomRoutingTraffic2(AllowCustomRoutingTraffic2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AllowCustomRoutingTraffic2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllowCustomRoutingTraffic2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/AllowCustomRoutingTraffic2Request.cs` |
| `XAmzTargetAllowCustomRoutingTraffic` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAllowCustomRoutingTraffic.cs` |
| `AllowCustomRoutingTraffic2Error` | `src/AmazonGlobalAccelerator/Errors/AllowCustomRoutingTraffic2Error.cs` |

### DenyCustomRoutingTraffic2

- **Auth**: `options.Sigv4`
- **Signature**: `DenyCustomRoutingTraffic2(DenyCustomRoutingTraffic2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DenyCustomRoutingTraffic2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DenyCustomRoutingTraffic2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/DenyCustomRoutingTraffic2Request.cs` |
| `XAmzTargetDenyCustomRoutingTraffic` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDenyCustomRoutingTraffic.cs` |
| `DenyCustomRoutingTraffic2Error` | `src/AmazonGlobalAccelerator/Errors/DenyCustomRoutingTraffic2Error.cs` |

### DeprovisionByoipCidr2

- **Auth**: `options.Sigv4`
- **Signature**: `DeprovisionByoipCidr2(DeprovisionByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeprovisionByoipCidr2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeprovisionByoipCidr2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/DeprovisionByoipCidr2Request.cs` |
| `XAmzTargetDeprovisionByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeprovisionByoipCidr.cs` |
| `DeprovisionByoipCidr2Error` | `src/AmazonGlobalAccelerator/Errors/DeprovisionByoipCidr2Error.cs` |

### ListCrossAccountResourceAccounts

- **Auth**: `options.Sigv4`
- **Signature**: `ListCrossAccountResourceAccounts(ListCrossAccountResourceAccountsRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCrossAccountResourceAccountsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCrossAccountResourceAccountsRequest` | `src/AmazonGlobalAccelerator/Requests/Operations/ListCrossAccountResourceAccountsRequest.cs` |
| `XAmzTargetListCrossAccountResourceAccounts` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCrossAccountResourceAccounts.cs` |
| `ListCrossAccountResourceAccountsError` | `src/AmazonGlobalAccelerator/Errors/ListCrossAccountResourceAccountsError.cs` |

### ListCrossAccountResources

- **Auth**: `options.Sigv4`
- **Signature**: `ListCrossAccountResources(ListCrossAccountResourcesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCrossAccountResourcesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCrossAccountResourcesOperationRequest` | `src/AmazonGlobalAccelerator/Requests/Operations/ListCrossAccountResourcesOperationRequest.cs` |
| `XAmzTargetListCrossAccountResources` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCrossAccountResources.cs` |
| `ListCrossAccountResourcesError` | `src/AmazonGlobalAccelerator/Errors/ListCrossAccountResourcesError.cs` |

### ProvisionByoipCidr2

- **Auth**: `options.Sigv4`
- **Signature**: `ProvisionByoipCidr2(ProvisionByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ProvisionByoipCidr2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProvisionByoipCidr2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/ProvisionByoipCidr2Request.cs` |
| `XAmzTargetProvisionByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetProvisionByoipCidr.cs` |
| `ProvisionByoipCidr2Error` | `src/AmazonGlobalAccelerator/Errors/ProvisionByoipCidr2Error.cs` |

### WithdrawByoipCidr2

- **Auth**: `options.Sigv4`
- **Signature**: `WithdrawByoipCidr2(WithdrawByoipCidr2Request request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<WithdrawByoipCidr2Error>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WithdrawByoipCidr2Request` | `src/AmazonGlobalAccelerator/Requests/Operations/WithdrawByoipCidr2Request.cs` |
| `XAmzTargetWithdrawByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetWithdrawByoipCidr.cs` |
| `WithdrawByoipCidr2Error` | `src/AmazonGlobalAccelerator/Errors/WithdrawByoipCidr2Error.cs` |

