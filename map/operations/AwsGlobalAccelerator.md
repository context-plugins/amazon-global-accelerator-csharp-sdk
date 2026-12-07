<!-- Generated file — do not edit; regenerated with the SDK. -->

# AwsGlobalAccelerator — operations

Accessor: `client.AwsGlobalAccelerator` · Source: `src/AmazonGlobalAccelerator/Api/AwsGlobalAccelerator.cs` · 49 operations

**Type sources**: the file declaring each type an operation names (`RawError` excluded — see sdk-map.md).

### AddCustomRoutingEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `AddCustomRoutingEndpoints(AddCustomRoutingEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddCustomRoutingEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddCustomRoutingEndpointsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AddCustomRoutingEndpointsOperationRequest.cs` |
| `XAmzTarget` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTarget.cs` |
| `AddCustomRoutingEndpointsError` | `src/AmazonGlobalAccelerator/Errors/AddCustomRoutingEndpointsError.cs` |

### AddEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `AddEndpoints(AddEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AddEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AddEndpointsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AddEndpointsOperationRequest.cs` |
| `XAmzTargetAddEndpoints` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAddEndpoints.cs` |
| `AddEndpointsError` | `src/AmazonGlobalAccelerator/Errors/AddEndpointsError.cs` |

### AdvertiseByoipCidr

- **Auth**: `options.Sigv4`
- **Signature**: `AdvertiseByoipCidr(AdvertiseByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AdvertiseByoipCidrError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AdvertiseByoipCidrOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AdvertiseByoipCidrOperationRequest.cs` |
| `XAmzTargetAdvertiseByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAdvertiseByoipCidr.cs` |
| `AdvertiseByoipCidrError` | `src/AmazonGlobalAccelerator/Errors/AdvertiseByoipCidrError.cs` |

### AllowCustomRoutingTraffic

- **Auth**: `options.Sigv4`
- **Signature**: `AllowCustomRoutingTraffic(AllowCustomRoutingTrafficOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<AllowCustomRoutingTrafficError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `AllowCustomRoutingTrafficOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/AllowCustomRoutingTrafficOperationRequest.cs` |
| `XAmzTargetAllowCustomRoutingTraffic` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetAllowCustomRoutingTraffic.cs` |
| `AllowCustomRoutingTrafficError` | `src/AmazonGlobalAccelerator/Errors/AllowCustomRoutingTrafficError.cs` |

### CreateAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `CreateAccelerator(CreateAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateAcceleratorOperationRequest.cs` |
| `XAmzTargetCreateAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateAccelerator.cs` |
| `CreateAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/CreateAcceleratorError.cs` |

### CreateCustomRoutingAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomRoutingAccelerator(CreateCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCustomRoutingAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomRoutingAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingAcceleratorOperationRequest.cs` |
| `XAmzTargetCreateCustomRoutingAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateCustomRoutingAccelerator.cs` |
| `CreateCustomRoutingAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingAcceleratorError.cs` |

### CreateCustomRoutingEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomRoutingEndpointGroup(CreateCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCustomRoutingEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomRoutingEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingEndpointGroupOperationRequest.cs` |
| `XAmzTargetCreateCustomRoutingEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateCustomRoutingEndpointGroup.cs` |
| `CreateCustomRoutingEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingEndpointGroupError.cs` |

### CreateCustomRoutingListener

- **Auth**: `options.Sigv4`
- **Signature**: `CreateCustomRoutingListener(CreateCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateCustomRoutingListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateCustomRoutingListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateCustomRoutingListenerOperationRequest.cs` |
| `XAmzTargetCreateCustomRoutingListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateCustomRoutingListener.cs` |
| `CreateCustomRoutingListenerError` | `src/AmazonGlobalAccelerator/Errors/CreateCustomRoutingListenerError.cs` |

### CreateEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `CreateEndpointGroup(CreateEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateEndpointGroupOperationRequest.cs` |
| `XAmzTargetCreateEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateEndpointGroup.cs` |
| `CreateEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/CreateEndpointGroupError.cs` |

### CreateListener

- **Auth**: `options.Sigv4`
- **Signature**: `CreateListener(CreateListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<CreateListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `CreateListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/CreateListenerOperationRequest.cs` |
| `XAmzTargetCreateListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetCreateListener.cs` |
| `CreateListenerError` | `src/AmazonGlobalAccelerator/Errors/CreateListenerError.cs` |

### DeleteAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteAccelerator(DeleteAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteAcceleratorOperationRequest.cs` |
| `XAmzTargetDeleteAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteAccelerator.cs` |
| `DeleteAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/DeleteAcceleratorError.cs` |

### DeleteCustomRoutingAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomRoutingAccelerator(DeleteCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCustomRoutingAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomRoutingAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingAcceleratorOperationRequest.cs` |
| `XAmzTargetDeleteCustomRoutingAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteCustomRoutingAccelerator.cs` |
| `DeleteCustomRoutingAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingAcceleratorError.cs` |

### DeleteCustomRoutingEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomRoutingEndpointGroup(DeleteCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCustomRoutingEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomRoutingEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingEndpointGroupOperationRequest.cs` |
| `XAmzTargetDeleteCustomRoutingEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteCustomRoutingEndpointGroup.cs` |
| `DeleteCustomRoutingEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingEndpointGroupError.cs` |

### DeleteCustomRoutingListener

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteCustomRoutingListener(DeleteCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteCustomRoutingListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteCustomRoutingListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteCustomRoutingListenerOperationRequest.cs` |
| `XAmzTargetDeleteCustomRoutingListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteCustomRoutingListener.cs` |
| `DeleteCustomRoutingListenerError` | `src/AmazonGlobalAccelerator/Errors/DeleteCustomRoutingListenerError.cs` |

### DeleteEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteEndpointGroup(DeleteEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteEndpointGroupOperationRequest.cs` |
| `XAmzTargetDeleteEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteEndpointGroup.cs` |
| `DeleteEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/DeleteEndpointGroupError.cs` |

### DeleteListener

- **Auth**: `options.Sigv4`
- **Signature**: `DeleteListener(DeleteListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeleteListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeleteListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeleteListenerOperationRequest.cs` |
| `XAmzTargetDeleteListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeleteListener.cs` |
| `DeleteListenerError` | `src/AmazonGlobalAccelerator/Errors/DeleteListenerError.cs` |

### DenyCustomRoutingTraffic

- **Auth**: `options.Sigv4`
- **Signature**: `DenyCustomRoutingTraffic(DenyCustomRoutingTrafficOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DenyCustomRoutingTrafficError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DenyCustomRoutingTrafficOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DenyCustomRoutingTrafficOperationRequest.cs` |
| `XAmzTargetDenyCustomRoutingTraffic` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDenyCustomRoutingTraffic.cs` |
| `DenyCustomRoutingTrafficError` | `src/AmazonGlobalAccelerator/Errors/DenyCustomRoutingTrafficError.cs` |

### DeprovisionByoipCidr

- **Auth**: `options.Sigv4`
- **Signature**: `DeprovisionByoipCidr(DeprovisionByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DeprovisionByoipCidrError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DeprovisionByoipCidrOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DeprovisionByoipCidrOperationRequest.cs` |
| `XAmzTargetDeprovisionByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDeprovisionByoipCidr.cs` |
| `DeprovisionByoipCidrError` | `src/AmazonGlobalAccelerator/Errors/DeprovisionByoipCidrError.cs` |

### DescribeAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAccelerator(DescribeAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeAcceleratorOperationRequest.cs` |
| `XAmzTargetDescribeAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeAccelerator.cs` |
| `DescribeAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/DescribeAcceleratorError.cs` |

### DescribeAcceleratorAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeAcceleratorAttributes(DescribeAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeAcceleratorAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeAcceleratorAttributesOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeAcceleratorAttributesOperationRequest.cs` |
| `XAmzTargetDescribeAcceleratorAttributes` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeAcceleratorAttributes.cs` |
| `DescribeAcceleratorAttributesError` | `src/AmazonGlobalAccelerator/Errors/DescribeAcceleratorAttributesError.cs` |

### DescribeCustomRoutingAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomRoutingAccelerator(DescribeCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCustomRoutingAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomRoutingAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingAcceleratorOperationRequest.cs` |
| `XAmzTargetDescribeCustomRoutingAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeCustomRoutingAccelerator.cs` |
| `DescribeCustomRoutingAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingAcceleratorError.cs` |

### DescribeCustomRoutingAcceleratorAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomRoutingAcceleratorAttributes(DescribeCustomRoutingAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCustomRoutingAcceleratorAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomRoutingAcceleratorAttributesOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingAcceleratorAttributesOperationRequest.cs` |
| `XAmzTargetDescribeCustomRoutingAcceleratorAttributes` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeCustomRoutingAcceleratorAttributes.cs` |
| `DescribeCustomRoutingAcceleratorAttributesError` | `src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingAcceleratorAttributesError.cs` |

### DescribeCustomRoutingEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomRoutingEndpointGroup(DescribeCustomRoutingEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCustomRoutingEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomRoutingEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingEndpointGroupOperationRequest.cs` |
| `XAmzTargetDescribeCustomRoutingEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeCustomRoutingEndpointGroup.cs` |
| `DescribeCustomRoutingEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingEndpointGroupError.cs` |

### DescribeCustomRoutingListener

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeCustomRoutingListener(DescribeCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeCustomRoutingListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeCustomRoutingListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeCustomRoutingListenerOperationRequest.cs` |
| `XAmzTargetDescribeCustomRoutingListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeCustomRoutingListener.cs` |
| `DescribeCustomRoutingListenerError` | `src/AmazonGlobalAccelerator/Errors/DescribeCustomRoutingListenerError.cs` |

### DescribeEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeEndpointGroup(DescribeEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeEndpointGroupOperationRequest.cs` |
| `XAmzTargetDescribeEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeEndpointGroup.cs` |
| `DescribeEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/DescribeEndpointGroupError.cs` |

### DescribeListener

- **Auth**: `options.Sigv4`
- **Signature**: `DescribeListener(DescribeListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<DescribeListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `DescribeListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/DescribeListenerOperationRequest.cs` |
| `XAmzTargetDescribeListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetDescribeListener.cs` |
| `DescribeListenerError` | `src/AmazonGlobalAccelerator/Errors/DescribeListenerError.cs` |

### ListAccelerators

- **Auth**: `options.Sigv4`
- **Signature**: `ListAccelerators(ListAcceleratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListAcceleratorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListAcceleratorsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListAcceleratorsOperationRequest.cs` |
| `XAmzTargetListAccelerators` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListAccelerators.cs` |
| `ListAcceleratorsError` | `src/AmazonGlobalAccelerator/Errors/ListAcceleratorsError.cs` |

### ListByoipCidrs

- **Auth**: `options.Sigv4`
- **Signature**: `ListByoipCidrs(ListByoipCidrsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListByoipCidrsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListByoipCidrsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListByoipCidrsOperationRequest.cs` |
| `XAmzTargetListByoipCidrs` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListByoipCidrs.cs` |
| `ListByoipCidrsError` | `src/AmazonGlobalAccelerator/Errors/ListByoipCidrsError.cs` |

### ListCustomRoutingAccelerators

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomRoutingAccelerators(ListCustomRoutingAcceleratorsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomRoutingAcceleratorsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomRoutingAcceleratorsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingAcceleratorsOperationRequest.cs` |
| `XAmzTargetListCustomRoutingAccelerators` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCustomRoutingAccelerators.cs` |
| `ListCustomRoutingAcceleratorsError` | `src/AmazonGlobalAccelerator/Errors/ListCustomRoutingAcceleratorsError.cs` |

### ListCustomRoutingEndpointGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomRoutingEndpointGroups(ListCustomRoutingEndpointGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomRoutingEndpointGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomRoutingEndpointGroupsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingEndpointGroupsOperationRequest.cs` |
| `XAmzTargetListCustomRoutingEndpointGroups` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCustomRoutingEndpointGroups.cs` |
| `ListCustomRoutingEndpointGroupsError` | `src/AmazonGlobalAccelerator/Errors/ListCustomRoutingEndpointGroupsError.cs` |

### ListCustomRoutingListeners

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomRoutingListeners(ListCustomRoutingListenersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomRoutingListenersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomRoutingListenersOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingListenersOperationRequest.cs` |
| `XAmzTargetListCustomRoutingListeners` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCustomRoutingListeners.cs` |
| `ListCustomRoutingListenersError` | `src/AmazonGlobalAccelerator/Errors/ListCustomRoutingListenersError.cs` |

### ListCustomRoutingPortMappings

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomRoutingPortMappings(ListCustomRoutingPortMappingsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomRoutingPortMappingsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomRoutingPortMappingsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingPortMappingsOperationRequest.cs` |
| `XAmzTargetListCustomRoutingPortMappings` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCustomRoutingPortMappings.cs` |
| `ListCustomRoutingPortMappingsError` | `src/AmazonGlobalAccelerator/Errors/ListCustomRoutingPortMappingsError.cs` |

### ListCustomRoutingPortMappingsByDestination

- **Auth**: `options.Sigv4`
- **Signature**: `ListCustomRoutingPortMappingsByDestination(ListCustomRoutingPortMappingsByDestinationOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListCustomRoutingPortMappingsByDestinationError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListCustomRoutingPortMappingsByDestinationOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListCustomRoutingPortMappingsByDestinationOperationRequest.cs` |
| `XAmzTargetListCustomRoutingPortMappingsByDestination` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListCustomRoutingPortMappingsByDestination.cs` |
| `ListCustomRoutingPortMappingsByDestinationError` | `src/AmazonGlobalAccelerator/Errors/ListCustomRoutingPortMappingsByDestinationError.cs` |

### ListEndpointGroups

- **Auth**: `options.Sigv4`
- **Signature**: `ListEndpointGroups(ListEndpointGroupsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListEndpointGroupsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListEndpointGroupsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListEndpointGroupsOperationRequest.cs` |
| `XAmzTargetListEndpointGroups` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListEndpointGroups.cs` |
| `ListEndpointGroupsError` | `src/AmazonGlobalAccelerator/Errors/ListEndpointGroupsError.cs` |

### ListListeners

- **Auth**: `options.Sigv4`
- **Signature**: `ListListeners(ListListenersOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListListenersError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListListenersOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListListenersOperationRequest.cs` |
| `XAmzTargetListListeners` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListListeners.cs` |
| `ListListenersError` | `src/AmazonGlobalAccelerator/Errors/ListListenersError.cs` |

### ListTagsForResource

- **Auth**: `options.Sigv4`
- **Signature**: `ListTagsForResource(ListTagsForResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ListTagsForResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ListTagsForResourceOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ListTagsForResourceOperationRequest.cs` |
| `XAmzTargetListTagsForResource` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetListTagsForResource.cs` |
| `ListTagsForResourceError` | `src/AmazonGlobalAccelerator/Errors/ListTagsForResourceError.cs` |

### ProvisionByoipCidr

- **Auth**: `options.Sigv4`
- **Signature**: `ProvisionByoipCidr(ProvisionByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<ProvisionByoipCidrError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `ProvisionByoipCidrOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/ProvisionByoipCidrOperationRequest.cs` |
| `XAmzTargetProvisionByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetProvisionByoipCidr.cs` |
| `ProvisionByoipCidrError` | `src/AmazonGlobalAccelerator/Errors/ProvisionByoipCidrError.cs` |

### RemoveCustomRoutingEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveCustomRoutingEndpoints(RemoveCustomRoutingEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveCustomRoutingEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveCustomRoutingEndpointsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/RemoveCustomRoutingEndpointsOperationRequest.cs` |
| `XAmzTargetRemoveCustomRoutingEndpoints` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetRemoveCustomRoutingEndpoints.cs` |
| `RemoveCustomRoutingEndpointsError` | `src/AmazonGlobalAccelerator/Errors/RemoveCustomRoutingEndpointsError.cs` |

### RemoveEndpoints

- **Auth**: `options.Sigv4`
- **Signature**: `RemoveEndpoints(RemoveEndpointsOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<RemoveEndpointsError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `RemoveEndpointsOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/RemoveEndpointsOperationRequest.cs` |
| `XAmzTargetRemoveEndpoints` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetRemoveEndpoints.cs` |
| `RemoveEndpointsError` | `src/AmazonGlobalAccelerator/Errors/RemoveEndpointsError.cs` |

### TagResource

- **Auth**: `options.Sigv4`
- **Signature**: `TagResource(TagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<TagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `TagResourceOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/TagResourceOperationRequest.cs` |
| `XAmzTargetTagResource` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetTagResource.cs` |
| `TagResourceError` | `src/AmazonGlobalAccelerator/Errors/TagResourceError.cs` |

### UntagResource

- **Auth**: `options.Sigv4`
- **Signature**: `UntagResource(UntagResourceOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UntagResourceError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UntagResourceOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UntagResourceOperationRequest.cs` |
| `XAmzTargetUntagResource` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUntagResource.cs` |
| `UntagResourceError` | `src/AmazonGlobalAccelerator/Errors/UntagResourceError.cs` |

### UpdateAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAccelerator(UpdateAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateAcceleratorOperationRequest.cs` |
| `XAmzTargetUpdateAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateAccelerator.cs` |
| `UpdateAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/UpdateAcceleratorError.cs` |

### UpdateAcceleratorAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateAcceleratorAttributes(UpdateAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateAcceleratorAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateAcceleratorAttributesOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateAcceleratorAttributesOperationRequest.cs` |
| `XAmzTargetUpdateAcceleratorAttributes` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateAcceleratorAttributes.cs` |
| `UpdateAcceleratorAttributesError` | `src/AmazonGlobalAccelerator/Errors/UpdateAcceleratorAttributesError.cs` |

### UpdateCustomRoutingAccelerator

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomRoutingAccelerator(UpdateCustomRoutingAcceleratorOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCustomRoutingAcceleratorError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomRoutingAcceleratorOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingAcceleratorOperationRequest.cs` |
| `XAmzTargetUpdateCustomRoutingAccelerator` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateCustomRoutingAccelerator.cs` |
| `UpdateCustomRoutingAcceleratorError` | `src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingAcceleratorError.cs` |

### UpdateCustomRoutingAcceleratorAttributes

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomRoutingAcceleratorAttributes(UpdateCustomRoutingAcceleratorAttributesOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCustomRoutingAcceleratorAttributesError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 409, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomRoutingAcceleratorAttributesOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingAcceleratorAttributesOperationRequest.cs` |
| `XAmzTargetUpdateCustomRoutingAcceleratorAttributes` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateCustomRoutingAcceleratorAttributes.cs` |
| `UpdateCustomRoutingAcceleratorAttributesError` | `src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingAcceleratorAttributesError.cs` |

### UpdateCustomRoutingListener

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateCustomRoutingListener(UpdateCustomRoutingListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateCustomRoutingListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateCustomRoutingListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateCustomRoutingListenerOperationRequest.cs` |
| `XAmzTargetUpdateCustomRoutingListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateCustomRoutingListener.cs` |
| `UpdateCustomRoutingListenerError` | `src/AmazonGlobalAccelerator/Errors/UpdateCustomRoutingListenerError.cs` |

### UpdateEndpointGroup

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateEndpointGroup(UpdateEndpointGroupOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateEndpointGroupError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateEndpointGroupOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateEndpointGroupOperationRequest.cs` |
| `XAmzTargetUpdateEndpointGroup` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateEndpointGroup.cs` |
| `UpdateEndpointGroupError` | `src/AmazonGlobalAccelerator/Errors/UpdateEndpointGroupError.cs` |

### UpdateListener

- **Auth**: `options.Sigv4`
- **Signature**: `UpdateListener(UpdateListenerOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<UpdateListenerError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `UpdateListenerOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/UpdateListenerOperationRequest.cs` |
| `XAmzTargetUpdateListener` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetUpdateListener.cs` |
| `UpdateListenerError` | `src/AmazonGlobalAccelerator/Errors/UpdateListenerError.cs` |

### WithdrawByoipCidr

- **Auth**: `options.Sigv4`
- **Signature**: `WithdrawByoipCidr(WithdrawByoipCidrOperationRequest request, RequestOptions? requestOptions = null, CancellationToken cancellationToken = default)`
  - required: `XAmzTarget`
- **Returns**: `void` (Task)
- **Error**: `ApiException<WithdrawByoipCidrError>` — **Case A (typed)**
- **Error accessors**: `TryGetNoContent([NotNullWhen(true)] out RawError? value)` [400, 403, 404, 500] · `TryGetRawError([NotNullWhen(true)] out RawError? error)` [fallback]

| Type | Source |
| --- | --- |
| `WithdrawByoipCidrOperationRequest` | `src/AmazonGlobalAccelerator/Requests/AwsGlobalAccelerator/WithdrawByoipCidrOperationRequest.cs` |
| `XAmzTargetWithdrawByoipCidr` | `src/AmazonGlobalAccelerator/Models/Enums/XAmzTargetWithdrawByoipCidr.cs` |
| `WithdrawByoipCidrError` | `src/AmazonGlobalAccelerator/Errors/WithdrawByoipCidrError.cs` |

