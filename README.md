Marketplace Unity Package
===

## Description
This package contains the store layer for in-app purchases, update checks and rating on Cafe Bazaar, Myket, ZarinPal and Google Play. Keys stay in your project, never in this package.

## Dependencies
Add these to `Packages/manifest.json` before this package, or it cannot compile:
- [noname-oneup-singleton](https://github.com/sajadimn/noname-oneup-singleton)
- [noname-oneup-region](https://github.com/sajadimn/noname-oneup-region)

## How to use
1. Add this package. It creates the store configs and `MarketplaceData` in `Assets/Settings/Marketplace/Resources`.
2. `com.unity.purchasing`, `com.google.play.appupdate` and the OpenUPM scope install automatically. To change versions, edit `Assets/Settings/Marketplace/MarketplaceSdkVersionsConfig.asset`, then run `OneUp/Marketplace/Update SDKs`. `myketBilling` there is the Myket billing library version (default 2.2); a Myket build reads it, so no menu is needed.
3. Enter your values under `OneUp/Marketplace/Configs`. An empty package name uses the app identifier.
4. Add a build define: `CAFE_BAZAAR`, `MY_KET`, `ZARIN_PAL`, `GOOGLE_PLAY`, `APP_STORE`, `IN_GAME` or `TESTER`. A store that cannot run on the platform falls back to `InGame`.
5. Call `MarketplaceManager.Instance.Init(getUserId)` after `RegionManager` is ready. No scene object or prefab is needed.
6. The package creates `MarketplaceLoader.prefab` in `Assets/Settings/Marketplace` and attaches it to `loaderPrefab` in `MarketplaceData`. `Init` creates it under `MarketplaceManager`. Edit that prefab to change how it looks; its root needs a Canvas.

## Android files and build configs
Two folders hold files that must not be in the game all the time, so Unity must ignore them. Their names end in `~`, which Unity does not import.

- `Stores~` (inside this package): the Android files of each store. A build copies only the chosen store into `Assets/Plugins/Android/Market`, and the build restores the project afterwards. Only CafeBazaar and MyKet builds need this (`hasMarketFile` on). ZarinPal and Google Play have no market files. `Stores~/CafeBazaar` holds the Bazaar jar and its manifest. `Stores~/MyKet` holds only `MyketBilling.txt`, which marks a Myket build (see below). `Stores~/ZarinPal` holds the manifest template the package fills from `ZarinPalConfig`.
- `Market~` (in your project, `Assets/Settings/BuildPipeline/Market~`, created by the build pipeline package): the game's own `AndroidManifest.xml` for store builds, kept out of `Assets/Plugins/Android` until a build copies it there. Every store config points at it with `manifestPath`.

The package sets these build config paths itself when it is imported and whenever a config in `Assets/Settings/BuildPipeline` is imported (menu `OneUp/Marketplace/Set Build Config Paths` does it by hand). `CafeBazaar*` and `MyKet*` configs get `marketFilesPath` = `Packages/noname-oneup-marketplace/Stores~/<Store>`. `CafeBazaar*`, `MyKet*`, `ZarinPal*` and `GooglePlay*` configs get `manifestPath` = `Assets/Settings/BuildPipeline/Market~/AndroidManifest.xml`. The `Packages/...` form matters: a tarball package is unpacked to `Library/PackageCache/<name>@<hash>`, and the hash is different on every computer, so that path breaks builds elsewhere. An empty value, or an old `Library/PackageCache/...` path, is replaced; any other value you set is kept. The build pipeline turns `Packages/...` into the real folder on each computer.

## Myket billing
Myket ships its billing as the Gradle library `ir.myket:billing-unity` ([Myket docs](https://myket.ir/docs/technical/iab/unity/)). The library declares its own permission, queries, activities and receiver, so a Myket build needs no manifest and no jar. When `Assets/Plugins/Android/Market` holds `MyketBilling.txt`, `MyketGradleBuildStep` edits only Unity's generated Gradle project:
- `settings.gradle`: the `https://maven.myket.ir` repository
- launcher `build.gradle`: `implementation 'ir.myket:billing-unity:<myketBilling>'` and the `marketApplicationId`, `marketBindAddress` and `marketPermission` placeholders
- `unityLibrary/proguard-unity.txt`: the Myket keep rules

Your Gradle templates and `proguard-user.txt` stay as they are; remove old `com.myket` keep rules and Myket manifest lines from them. The library needs internet access to Myket's Maven repository at build time. It also brings a web payment fallback and Google's advertising ID library.

Myket consumes with the purchase object. `MyKet` keeps each purchase from a buy or a purchase query, so `SendConsume(sku, ...)` works as before; a SKU it has not kept is looked up with a purchase query first.

ZarinPal returns to the game with a deep link. Set `callbackScheme`, `callbackHost` and `callbackActivity` in `ZarinPalConfig`. The package fills the ZarinPal manifest from `Stores~/ZarinPal` before each build, and saving the config updates the current copy. With an empty callback the link is left out.

## Examples

✅️ Buy and consume
```c#
MarketplaceManager.Instance.PurchaseProduct(sku, false,
    purchase => MarketplaceManager.Instance.SendConsume(purchase.productId, true, GiveReward, OnError, OnNotAvailable),
    OnError, OnNotAvailable);
```

✅️ Recover paid purchases at startup
```c#
MarketplaceManager.Instance.PurchaseRecovered += GiveRewardForPurchase;
MarketplaceManager.Instance.RestorePurchases(GiveRewards, OnError);
```

Only one purchase or consume runs at a time. A late success after a timeout goes to `PurchaseRecovered`.

✅️ Find purchases paid but not consumed
```c#
MarketplaceManager.Instance.FindPendingPurchases();
```

Google Play sends unconsumed purchases again by itself. Myket and Cafe Bazaar keep them owned but never send them, so their stores run a purchase query and report each one; every found purchase goes to `PurchaseRecovered`. They do it when billing is ready, and `PurchaseDeliveryManager` asks again in `Init`, on return to the app and when the internet comes back. The delivery queue skips a token it already has, so a purchase is delivered once. Restore, consume and pending lookups share one store query (`MarketplacePurchaseQuery`); a lookup is not reported as a restore.

✅️ Deliver purchases with retries
```c#
PurchaseDeliveryManager.Instance.Init();
PurchaseDeliveryManager.Instance.CheckOnServer = (pending, onSuccess, onFailure) => VerifyReceipt(pending.purchaseData, onSuccess, onFailure);
PurchaseDeliveryManager.Instance.GiveRewards = pending => GiveRewardsFor(pending.purchaseData.productId);
PurchaseDeliveryManager.Instance.Changed += pending => ShowState(pending.state);

MarketplaceManager.Instance.PurchaseProduct(sku, false,
    purchase => PurchaseDeliveryManager.Instance.Deliver(purchase, price, () => GiveRewardsFor(purchase.productId)),
    OnError, OnNotAvailable);
```

`PurchaseDeliveryManager` sends paid purchases one at a time: the optional server check, then the store consume, then `onDelivered`, or `GiveRewards` for a purchase with none (recovered purchases). A token already delivered is skipped. A failure is retried after each delay in `MarketplaceData.retryDelaySeconds` (2, 5, 10); after the last one the purchase waits as `WaitingForRetry` until `Retry`, the app comes back from pause or the internet returns (checked every `internetCheckSeconds`). With no `CheckOnServer`, purchases go straight to consume. `PurchaseDeliveryRule` holds the retry and token checks for games that need them.

## Security
A ZarinPal deep link only shows that the player returned to the game. Confirm each payment on your server before giving a reward.
