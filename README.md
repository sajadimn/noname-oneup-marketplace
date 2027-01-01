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
2. `com.unity.purchasing`, `com.google.play.appupdate`, `com.google.play.review` and the OpenUPM scope install automatically. To change versions, edit `Assets/Settings/Marketplace/MarketplaceSdkVersionsConfig.asset`, then run `OneUp/Marketplace/Update SDKs`. `myketBilling` there is the Myket billing library version (default 2.2); a Myket build reads it, so no menu is needed.
3. Enter your values under `OneUp/Marketplace/Configs`. An empty package name uses the app identifier.
4. Add a build define: `CAFE_BAZAAR`, `MY_KET`, `ZARIN_PAL`, `GOOGLE_PLAY`, `APP_STORE`, `BALE`, `IN_GAME` or `TESTER`. A store that cannot run on the platform falls back to `InGame`.
5. Call `MarketplaceManager.Instance.Init(getUserId)` after `RegionManager` is ready. No scene object or prefab is needed.
6. The package creates `MarketplaceLoader.prefab` in `Assets/Settings/Marketplace` and attaches it to `loaderPrefab` in `MarketplaceData`. `Init` creates it under `MarketplaceManager`. Edit that prefab to change how it looks; its root needs a Canvas.

## Android files and build configs
Two folders hold files that must not be in the game all the time, so Unity must ignore them. Their names end in `~`, which Unity does not import.

- `Stores~` (inside this package): the Android files of each store. A build copies only the chosen store into `Assets/Plugins/Android/Market`, and the build restores the project afterwards. Only CafeBazaar and MyKet builds need this (`hasMarketFile` on). ZarinPal and Google Play have no market files. `Stores~/CafeBazaar` holds Bazaar's Unity bridge `PoolakeyBridge.aar` and `BazaarBilling.txt`, which marks a Bazaar build (see below). `Stores~/MyKet` holds only `MyketBilling.txt`, which marks a Myket build (see below). `Stores~/ZarinPal` holds the manifest template the package fills from `ZarinPalConfig`.
- `Market~` (in your project, `Assets/Settings/BuildPipeline/Market~`, created by the build pipeline package): the game's own `AndroidManifest.xml` for store builds, kept out of `Assets/Plugins/Android` until a build copies it there. Every store config points at it with `manifestPath`.

The package sets these build config paths itself when it is imported and whenever a config in `Assets/Settings/BuildPipeline` is imported (menu `OneUp/Marketplace/Set Build Config Paths` does it by hand). `CafeBazaar*` and `MyKet*` configs get `marketFilesPath` = `Packages/noname-oneup-marketplace/Stores~/<Store>`. `CafeBazaar*`, `MyKet*`, `ZarinPal*` and `GooglePlay*` configs get `manifestPath` = `Assets/Settings/BuildPipeline/Market~/AndroidManifest.xml`. The `Packages/...` form matters: a tarball package is unpacked to `Library/PackageCache/<name>@<hash>`, and the hash is different on every computer, so that path breaks builds elsewhere. An empty value, or an old `Library/PackageCache/...` path, is replaced; any other value you set is kept. The build pipeline turns `Packages/...` into the real folder on each computer.

## Rating
`MarketplaceManager.Instance.GetCurrentMarketplace()?.Rate()` asks the current store for a rating.
- Google Play and ZarinPal, game installed from Google Play: Google's in-app review window opens inside the game (`com.google.play.review`). If Google returns an error, or the plugin is not in the project, the game's Google Play page opens instead.
- Google Play and ZarinPal, game installed another way (Google's window would stay hidden with no error): the phone's list of stores opens, or the Google Play page in the browser when there is no store.
- Cafe Bazaar and Myket: the store's rating form opens, or the game's page on the store's website when the store app is missing.

`AppPage()` opens the game's page: on Google Play and ZarinPal directly in Google Play, then the list of stores, then the browser; on Cafe Bazaar and Myket in the store app, then on its website. The game can only see that a store app is missing, not that the store has no page for the game.

Google limits how often its window appears and does not report whether it appeared or what the player chose. It appears only in a build installed from Google Play (an internal testing track is enough). Google's [guidelines](https://developer.android.com/guide/playcore/in-app-review) say not to ask players for their opinion before the window and not to give rewards for a review.

With Minify on, keep Google's classes, or the window fails and the store page opens: `-keep class com.google.android.play.core.** { *; }`.

## Myket billing
Myket ships its billing as the Gradle library `ir.myket:billing-unity` ([Myket docs](https://myket.ir/docs/technical/iab/unity/)). The library declares its own permission, queries, activities and receiver, so a Myket build needs no manifest and no jar. When `Assets/Plugins/Android/Market` holds `MyketBilling.txt`, `MyketGradleBuildStep` edits only Unity's generated Gradle project:
- `settings.gradle`: the `https://maven.myket.ir` repository
- launcher `build.gradle`: `implementation 'ir.myket:billing-unity:<myketBilling>'` and the `marketApplicationId`, `marketBindAddress` and `marketPermission` placeholders, and a packaging exclude for `META-INF/versions/9/OSGI-INF/MANIFEST.MF`, which two of the library's dependencies (okhttp `logging-interceptor` and `jspecify`) both carry; without it the release resource merge fails
- `unityLibrary/proguard-unity.txt`: the Myket keep rules

Your Gradle templates and `proguard-user.txt` stay as they are; remove old `com.myket` keep rules and Myket manifest lines from them. The library needs internet access to Myket's Maven repository at build time. It also brings a web payment fallback and Google's advertising ID library.

Myket consumes with the purchase object. `MyKet` keeps each purchase from a buy or a purchase query, so `SendConsume(sku, ...)` works as before; a SKU it has not kept is looked up with a purchase query first.

## Cafe Bazaar billing
Cafe Bazaar's billing is the Poolakey library ([Poolakey](https://github.com/cafebazaar/Poolakey), Unity bridge from [PoolakeyUnitySdk](https://github.com/cafebazaar/PoolakeyUnitySdk)). Its C# scripts (namespace `Bazaar`) are in the package and the bridge is in `Stores~/CafeBazaar`. The library declares its own activity, permission and queries, so a Bazaar build needs no manifest and no jar. When `Assets/Plugins/Android/Market` holds `BazaarBilling.txt`, `BazaarGradleBuildStep` edits only Unity's generated Gradle project:
- `settings.gradle`: the `https://jitpack.io` repository
- launcher `build.gradle`: `implementation 'com.github.cafebazaar.Poolakey:poolakey:<bazaarPoolakey>'` and `implementation 'org.jetbrains.kotlin:kotlin-stdlib-jdk7:<bazaarKotlin>'`
- `unityLibrary/proguard-unity.txt`: the Bazaar keep rules

The build needs internet access to JitPack. Remove old Bazaar manifest lines (`billing.service`, `BazaarIABProxyActivity`, `PAY_THROUGH_BAZAAR`) and old Bazaar keep rules from your project. `CafeBazaarConfig.key` is the RSA key from the Bazaar panel, as before. The bridge takes the product IDs of a price request as one comma-separated text (`Payment.ProductIds`); `Payment.GetSkuDetails` accepts a list and joins it. Bazaar consumes with the purchase token; `CafeBazaar` keeps each purchase from a buy or a purchase query, so `SendConsume(sku, ...)` works as before.

Myket and Bazaar keep purchases in `MarketplaceOwnedPurchases<T>`, a plain class that turns one store query into consumes, pending reports and the restore list.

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

✅️ Saved delivery queue

`PurchaseDeliveryManager` saves every purchase in its queue (product, receipt, price, consumed) and removes it after the reward. `Init` restores the list: a purchase not consumed yet is checked and consumed again, one already consumed is rewarded at once. By default the list is a PlayerPrefs string (`PurchaseDeliveryManager.SaveKey`). To use your own save, set both before `Init`:
```c#
PurchaseDeliveryManager.Instance.LoadQueue = () => mySave.purchaseQueue;
PurchaseDeliveryManager.Instance.SaveQueue = json => { mySave.purchaseQueue = json; Save(); };
```

✅️ Engine store (Editor only)

Menu `OneUp/Marketplace/Engine Store`: Purchases Succeed, Purchases Fail, Consume Fails, Paid But Not Reported (the store keeps the purchase and reports it on the next `FindPendingPurchases`, as after a killed app), and Off. While a mode is on, the Editor uses `EngineMarketplace` (prices 1000) for every store type; `Find Pending Purchases` asks for found purchases in play mode. Player builds always use the real store. The mode is kept in EditorPrefs (`MarketplaceEngineStore.ModeKey`).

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

## Bale
With [noname-oneup-bale](https://github.com/sajadimn/noname-oneup-bale) in the project and the `BALE` define, a web build sells through the Bale wallet. Products and prices come from the Bale server (prices there are in rials; the game gets them divided by `priceDivisor` in `BaleStoreConfig`, 10 = tomans). A purchase succeeds only after the server saw Bale's payment message, never from the page's own "paid" answer; `SendConsume` marks it delivered on the server. A payment the server confirms later goes to `PurchaseRecovered` on the next `FindPendingPurchases`.

Bale without a server cannot take payments: `MarketplaceManager.Instance.CanPay` is then false, so hide what costs real money. It is also false for `InGame`, and true for every other store.

## Security
A ZarinPal deep link only shows that the player returned to the game. Confirm each payment on your server before giving a reward.

## Changelog
- 1.8.1: a new `BaleStoreConfig` has `priceType` IRR instead of USD. A config that already exists keeps its value: set it to IRR by hand.
- 1.8.0: Bale as a store for web builds (define `BALE`, optional package `noname-oneup-bale`), and `CanPay`. The purchase timeout stops while a store shows its own payment page (`PaymentPageOpened`, sent only by Bale). Other stores behave as before.
- 1.7.0: rating and store pages always have a next step. On Google Play and ZarinPal, a game not installed from Google Play opens the list of stores instead of Google's window, and `AppPage()` opens Google Play directly before trying the list and the browser. Cafe Bazaar and Myket open their website when the store app is missing. New `StoreLink` opens a store link with a web address as the fallback.
- 1.6.0: on ZarinPal, `Rate()` opens Google's in-app review window like Google Play, with the store page as the fallback. Google Play, the other stores and `AppPage()` behave as before.
- 1.5.0: on Google Play, `Rate()` opens Google's in-app review window instead of the store page, with the store page as the fallback. The installer adds `com.google.play.review` 1.8.4 (`review` in `MarketplaceSdkVersionsConfig`). Other stores and `AppPage()` behave as before.
- 1.4.3: compiles on every platform. The Google Play store and Play update check are built only for Android and the Editor, where Google's Play libraries exist, so iOS and desktop builds no longer fail; a new project on the desktop platform compiles. Android behaves as before.
