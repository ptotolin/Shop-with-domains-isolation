# Architecture Documentation

## Overview

The project implements a shop system with resources (Gold, Health, VIP, Location) and bundles for purchase. The architecture is built on Domain-Driven Design (DDD) and MVP (Model-View-Presenter) pattern principles.

## Architecture

### Domain-Driven Design

The project is divided into independent domains, each in its own Assembly Definition:

- **Core** - base interfaces and abstractions (`IResource`, `ICost`, `IReward`, `PlayerData`)
- **Gold** - gold domain (resource, rewards, costs)
- **Health** - health domain (resource, rewards, costs)
- **VIP** - VIP status domain (resource, rewards, costs)
- **Location** - locations domain (resource, rewards, no costs)
- **Shop** - shop domain (bundles, UI, presenters)

Each domain depends only on `Core`, which ensures loose coupling and the ability to develop independently.

### MVP (Model-View-Presenter)

**View** (`BundleView`, `ResourceView`):
- Responsible only for UI display
- Publishes user action events
- Contains no business logic

**Presenter** (`ShopPresenter`, `BundleDetailPresenter`, `TopBarPresenter`):
- Handles events from View
- Manages business logic
- Updates View in response to data changes

**Model** (`PlayerData`, `Bundle`, resources):
- Stores data
- Notifies about changes through events

## Key Components

### PlayerData (Singleton)

Centralized storage for all player resources. Uses `Dictionary<Type, IResource>` to store resources by type.

**Events:**
- `EventNewResourceRegistered` - fired when a new resource type is registered
- Resources themselves notify about changes through `IResource.EventValueChanged`

### IResource / BaseResource<T>

Interface for all resources in the game. Implements:
- `Name` - resource name
- `Value` - resource value (generic for type-safety)
- `DisplayValue` - string representation for UI
- `CanAdd()` - whether the resource can be added via "+" button
- `Add(int amount)` - adding resource
- `EventValueChanged` - value change event

**Implementations:**
- `GoldResource : BaseResource<int>` - integer value
- `HealthResource : BaseResource<int>` - integer value
- `VIPResource : BaseResource<VIPData>` - complex object with hours
- `LocationResource : BaseResource<LocationData>` - ScriptableObject with location name

### ICost / CostBase

Interface for purchase cost. Implements:
- `CanAfford(PlayerData)` - check if payment is possible
- `Spend(PlayerData)` - deduct resource
- `GetRequiredAmount()` - amount of required resource

### IReward / RewardBase

Interface for reward. Implements:
- `CanApply(PlayerData)` - whether the reward can be applied (e.g., Location is already set)
- `Apply(PlayerData)` - apply reward

### Bundle

ScriptableObject containing lists of `CostBase` and `RewardBase`. Allows designers to configure bundles in Unity Editor without code.

### BundlePurchaseHandler

Static class with bundle purchase logic:
- `CanPurchase(Bundle)` - check purchase possibility with costs grouped by resource
- `PurchaseAsync(Bundle)` - asynchronous purchase with network request simulation (3 seconds)

## Design Decisions

### 1. Polymorphism Instead of Type Checking

Instead of `if (resource is LocationResource)`, polymorphism is used:
- `IResource.CanAdd()` - Location returns `false`
- `IReward.CanApply()` - LocationReward checks if location is already set

### 2. Centralized Purchase Logic

All purchase logic is extracted into `BundlePurchaseHandler` to avoid duplication between `ShopPresenter` and `BundleDetailPresenter`.

### 3. Events for UI Updates

Resources notify about changes through `EventValueChanged`, which allows UI to automatically update without polling (periodic state checking).

### 4. ScriptableObjects for Configuration

Bundles, costs, and rewards are ScriptableObjects, which allows configuring them in Unity Editor without code changes.

### 5. Singleton for PlayerData

`PlayerData` is implemented as a Singleton for global access, as it is the central storage for player data.

## Known Issues (Workarounds)

### Workaround #1: Creating New Object to Trigger Event

**Problem:** When changing properties inside a reference type (e.g., `VIPData.VIPHours`), the `EventValueChanged` event doesn't fire because the object reference doesn't change.

**Current Solution:** A new object is created to change the value:
```csharp
// Instead of: currentData.Value.VIPHours += amount;
currentData.Value = new VIPData(currentData.Value.VIPHours + amount);
```

**Where it occurs:**
- `VIPReward.Apply()` - creating new `VIPData`
- `VIPResource.Add()` - creating new `VIPData`
- `VIPCost.Spend()` - creating new `VIPData`

**Why it's a workaround:** New objects have to be created just to trigger the event, which is inefficient and unintuitive.

## Scene Structure

- **SampleScene** - main scene with bundle list and top bar
- **BundleDetailScene** - scene with details of one bundle (opened by clicking "i")

## Scene Navigation

Data transfer between scenes is done through the static class `BundleSceneData.SelectedBundle`.

## Resource Initialization

Each domain has a `*ResourceInitializer` (MonoBehaviour) that initializes the resource at scene start if it doesn't already exist in `PlayerData`.

