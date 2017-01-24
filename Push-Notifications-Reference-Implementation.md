Parse simplifies the process of configuring push notifications while giving app developers sufficient flexibility in creating an implementation that is customized to meet their app's requirements. This page describes a reference push implementation and in the process guides you through different design/implementation considerations that hopefully will help in providing some direction. 
<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Reference Push Flow Diagram](#reference-push-flow-diagram)
- [The Parse4CN1 test app](#the-parse4cn1-test-app)
  - [Screenshots](#screenshots)
  - [Executables](#executables)
  - [Source code](#source-code)
- [Reference Implementation](#reference-implementation)
  - [Push message received](#push-message-received)
    - [A note on 'secret' push messages](#a-note-on-secret-push-messages)
    - [A note on the push payload](#a-note-on-the-push-payload)
  - [Push message opened](#push-message-opened)
    - [A note on tracking opening of push messages](#a-note-on-tracking-opening-of-push-messages)
    - [A note on badging](#a-note-on-badging)
  - [Push registration (failure)](#push-registration-failure)
  - [Discussion](#discussion)
    - [Consistently handling push messages](#consistently-handling-push-messages)
      - [Step 1: Check for buffered push messages in the `start()` CN1 lifecycle method](#step-1-check-for-buffered-push-messages-in-the-start-cn1-lifecycle-method)
      - [Step 2: Implement the `IPushCallback` interface](#step-2-implement-the-ipushcallback-interface)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

# Reference Push Flow Diagram
The following flowchart abstracts from the different platforms and defines a reference flow for handling incoming push messages. 

![parse4cn1 reference push flow](https://github.com/sidiabale/parse4cn1/wiki/res/Push-Notification-Reference-Flow.png)

> Note that the above flow is a 'happy flow', i.e., it does not include error handling. However, it's obviously important that you also consider error situations in your implementation.

# The Parse4CN1 test app
The parse4cn1 test app is a CN1 app (with an unpretty UI) that was always part of the parse4cn1 project for unit test purposes. It now also features options to sending and handling push notifications in different app states. This is a very good way to better understand how the reference implementation that will be subsequently described works. 

## Screenshots
The following are screenshots taken from the app on different platforms.

<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-Android-Push-Example.jpg" width="300" alt="ParseTestApp Android main page" align="top">
<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-iOS-Main-Page.jpg" width="300" alt="ParseTestApp iOS main page" align="top">
<!--<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-WP-Main-Page.jpg" width="300" alt="ParseTestApp WP main page" align="top">-->

The following screenshots illustrate handling of push messages on the different platforms and in different states.

* The screenshot from Android illustrates the case where the app is opened via a push notification but was not completely in the foreground when `ParsePush` received the push notification payload. As such, the payload was buffered. The app was subsequently able to check for and retrieve the push payload via [ParsePush.isAppOpenedViaPushNotification()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#isAppOpenedViaPushNotification--) and [ParsePush.getPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getPushDataUsedToOpenApp--), respectively.
* The screenshot from iOS illustrates the case where the app is opened by clicking on a push notification _and_ the app is already in the foreground so the [IPushCallback.onAppOpenedViaPush()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onAppOpenedViaPush-ca.weblite.codename1.json.JSONObject-) was invoked directly. In this regard, the dialog box title 'Push opened (foreground)' is somewhat confusing. It could better be 'App opened via push (callback)' or something along that line.
<!--* The screenshot from Windows Phone illustrates the case where the app receives a push message while in the foreground so the [IPushCallback.onPushReceivedForeground()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushReceivedForeground-ca.weblite.codename1.json.JSONObject-) was invoked directly. -->

<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-Android-Main-Page.jpg" width="300" alt="Android push example" align="top">
<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-iOS-Push-Example.jpg" width="300" alt="iOS push example" align="top">
<!-- <img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-WP-Push-Example.jpg" width="300" alt="WP push example" align="top"> -->

For debugging purposes, the log output of pars4cn1 is included in the app as illustrated below. Note that iOS includes additional (debug) logging since setting up push on iOS is by far the trickiest especially figuring out the application state when a push message is received/opened.

<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-Android-Log-Output.jpg" width="300" alt="Android logging" align="top">
<img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-iOS-Log-Output.jpg" width="300" alt="iOS logging" align="top">
<!-- <img src="https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-WP-Log-Output.jpg" width="300" alt="WP logging" align="top"> -->

<!-- 
![Android log tab](https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-Android-Logging-Tab.jpg)
![WP log tab](https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-WP-Logging-Tab.jpg)
-->

## Executables

Precompiled versions of this app based on parse4cn1 [release 3.1](https://github.com/sidiabale/parse4cn1/releases/tag/parse4cn1-3.1) are available for direct installation and testing. 

* Android: Get the .apk [here](https://github.com/sidiabale/parse4cn1/wiki/push/binaries/Parse4CN1TestApp-3.1.apk)
<!-- * Windows Phone: Get the .xap [here].(https://github.com/sidiabale/parse4cn1/wiki/push/binaries/Parse4CN1TestApp.xap) (you might get a deployment error 0x80070126. Not sure why it happens but the good news is that the app still installs and works so ignore it). -->
* iOS: You need to compile the app with your own iOS certificate and provision profile to be able to run on your own test devices. See further instructions in the relevant section of the iOS setup guide [here](https://github.com/sidiabale/parse4cn1/wiki/Setting-Up-Push-For-iOS#compiling).

> **Note:** This test app uses a test Parse backend project with free quota limitations. So if you intend to do extensive testing, please create your own Parse backend and recompile the app. Any abuse of this test project will not just affect you but everyone else that uses it so please be considerate in the number and frequency of your test push messages.

## Source code

The source code is available on Github. The [Main](https://github.com/sidiabale/parse4cn1/blob/master/test/CN1TestApp/src/com/parse4cn1/TestApp/Main.java) class and the [StateMachine](https://github.com/sidiabale/parse4cn1/blob/master/test/CN1TestApp/src/userclasses/StateMachine.java) class are particularly interesting with respect to push notifications.

# Reference Implementation
The reference flow described above is demonstrated by a reference implementation in the parse4cn1 test app described in the previous section. This implementation is already covered in the parse4cn1 push [setup guides](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Overview#what-next) for the different platforms and will not be repeated here. Instead, this section identifies platform-specific implementations/difference w.r.t. the steps outlined in the reference flow. 

> **Important:** 
>
> 1. In the discussion that follows, unless otherwise stated explicitly, "scheduling of a notification" on ALL platforms only happens when the push payload contains an `alert` (or, in the case of Android/Windows Phone, a `title`). Furthermore, on Windows Phone, hidden messages are not supported so messages without an `alert` or `title` are completely 'lost' and never scheduled as notifications.
> 2. This information in this section is based on experience gained during implementing push notifications in the parse4cn1 test app and thus may be incomplete or, in some respects, even incorrect. If you notice any errors, please file an [issue](https://github.com/sidiabale/parse4cn1/issues/new) so that this page can be updated.

## Push message received
This section covers states (1), (2), (4) and (5) in the reference flow above.

| Platform | App in foreground | App running but not in foreground 	| App not running |
|:-------:	|:-------|:-------|:----------|
|Android| [IPushCallback.onPushReceivedForeground()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushReceivedForeground-ca.weblite.codename1.json.JSONObject-) will be called with the JSON payload.  If the app does not handle the message, and there's notification data (an alert and/or title), a status bar notification is scheduled. Otherwise, the message is considered hidden/unprocessed and buffered for the app. The app can retrieve this data later via [ParsePush.getUnprocessedData()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getUnprocessedPushData--). Note that any unprocessed data will be lost when the app is killed| [IPushCallback.onPushReceivedBackground()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushReceivedBackground-ca.weblite.codename1.json.JSONObject-) will be called with the JSON payload.  If the app does not handle the message, the behavior is exactly the same as for app in foreground |If there's notification data (an `alert` and/or `title`), a status bar notification is scheduled. Otherwise, the data is considered unprocessed and buffered for the app just as in the case where the app is in the foreground|
|iOS|[IPushCallback.onPushReceivedForeground()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushReceivedForeground-ca.weblite.codename1.json.JSONObject-) will be called with the JSON payload.  If the app does not handle the message, handling is delegated to the Parse SDK (which as of October 2015 shows a popup dialog with the push `alert` text if available)|**The OS automatically schedules a notification.** Unlike for Android, scheduling of a notification cannot be decided by the app in this case. Furthermore, if there's no `alert` AND the field `content-available=1`, the message is considered hidden/unprocessed in the refernce implementation and buffered for the app. The app can retrieve this data later (e.g., when it enters the foreground) via [ParsePush.getUnprocessedData()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getUnprocessedPushData--). On the other hand, if there's an `alert` and/or `content-available<>1`, [IPushCallback.onPushReceivedBackground()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushReceivedBackground-ca.weblite.codename1.json.JSONObject-) will be called with the JSON payload |**The OS automatically schedules a notification except if the message is a silent one.** If the message is a silent one (`content-available=1`), no notification will be scheduled. Moreover, if background mode is also enabled as explained [here](https://github.com/sidiabale/parse4cn1/wiki/Setting-Up-Push-For-iOS#optional-enabling-remote-notifications-background-mode), the app would be woken up to handle the silent message according to spec. However, from experiments, it's not 100% clear when the `application:didReceiveRemoteNotification:fetchCompletionHandler` callback is triggered and in what state the app will be. The latter will determine how the message is handled. As such, it is tricky to depend on specific callbacks/behavior here; it's best to employ this case for exactly what it's intended: Background processing of incoming data. |
<!-- |Windows Phone|Same callback as for iOS is invoked. If the app does not handle the message, a MessageBox is shown with a default `title` if one is not present and an empty message if there's no push `alert` text|**The OS automatically schedules a notification.** There's no callback whatsoever since the platform does not provide any hooks for this.|Same as for 'app running but not in foreground'| -->


### A note on 'secret' push messages
As already mentioned above:

<!-- * Experiments suggest that Windows Phone does not support secret push messages. If a push message has no `alert` or `title`, it will simply be ignored. -->
* A push message with no `alert` and not `title` on Android will automatically be considered a 'secret' push for which no notification will be scheduled. Handling will depend on app state as already explained [above](#push-message-received).
* A push message with `content-available=1` qualifies as a secret message on iOS and will be handled as described [above](#push-message-received). However, see the following [remark](https://github.com/ParsePlatform/parse-server/wiki/Push#silent-notifications) about how to properly set this parameter when using Parse Server.

### A note on the push payload

Each platform has its own specification of the push payload. Furthermore, Parse may include it's own additional field(s). Gladly, it is possible to make the push payload received by the app consistent across all platforms as explained below.

Consider an example incoming push message with the following fields.
```
alert = "Parse + CN1 combined rocks!"
title = "Sample push"
content-available = "1"
user-defined = "my data"

```

The received push message on Android is as follows. Notice that it includes a Parse-specific `push-hash` field that can safely be ignored by your app.

```
{ 
  "push_hash": "<a_hash_value>",
  "alert": "Parse + CN1 combined rocks!", 
  "content-available": "1", 
  "title": "Sample push", 
  "user-defined": "my data" 
}
```

The received push message on Windows phone is as follows:

```
{
  "alert": "Parse + CN1 combined rocks!", 
  "content-available": "1", 
  "title": "Sample push", 
  "user-defined": "my data" 
}
```

The received push message on iOS is as follows:

```
{
  "aps": { 
    "alert": "Parse + CN1 combined rocks!", 
    "content-available": "1"
  },
  "title": "Sample push", 
  "user-defined": "my data" 
}
```

It is desirable to have as much consistency in the payload delivered to the app as possible. As such, the [iOS utility class](https://github.com/sidiabale/parse4cn1/blob/master/native/ios/com_parse4cn1_nativeinterface_Utils.m) included in parse4cn1 and used in the reference implementation flattens any incoming push message to result in: 

```
{ 
  "alert": "Parse + CN1 combined rocks!", 
  "content-available": "1", 
  "title": "Sample push", 
  "user-defined": "my data" 
}
```


## Push message opened
This section covers state (3) in the reference flow above. 

> Note that if the app is not running when the message is opened, the app is always started by the OS on all platforms. Thus, it's only interesting to consider the cases where the app is already running.

| Platform | App in foreground | App not in foreground |
|:-------:	|:-------|:-------|
|Android|[IPushCallback.onAppOpenedViaPush()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onAppOpenedViaPush-ca.weblite.codename1.json.JSONObject-) will be invoked with the JSON push payload |The data is buffered for the app which would be able to retrieve it via [ParsePush.getPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getPushDataUsedToOpenApp--) as soon as it enters the foreground |
|iOS|[IPushCallback.onAppOpenedViaPush()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onAppOpenedViaPush-ca.weblite.codename1.json.JSONObject-) will be invoked with the JSON push payload|The incoming data is temporarily buffered until the app fully enters foreground at which time [IPushCallback.onAppOpenedViaPush()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onAppOpenedViaPush-ca.weblite.codename1.json.JSONObject-) will be invoked with the JSON push payload. The reason for this is that, from experiments, behavior is indeterministic if push messages are forwarded to the app while it's transitioning to the foreground (i.e., in `Inactive` state). In some cases, the push payload was not yet available when the CN1 `start()` lifecycle method was called and thus it was missed; whereas in other cases, the payload was available. This timing-related indeterminism makes it very hard for the app to handle this case in a consistent way if the payload is handled based on iOS lifecycle state. Thus, the choice to always delay delivering the message until we're sure that the app is in foreground.|
<!-- |Windows Phone|The data is buffered for the app which would be able to retrieve it via [ParsePush.getPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getPushDataUsedToOpenApp--) as soon as it enters the foreground. This is because, from experiments, the native hook `Page.OnNavigatedTo()` where this state is detected always appeared to occur while the app is still transitioning to the foreground so attempting to deliver the message directly did not seem to work well|The data is buffered for the app which would typically retrieve it via [ParsePush.getPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getPushDataUsedToOpenApp--) as soon as it enters the foreground| -->

<!--
<!-- ### A note on tracking opening of push messages -->
One of the nice features offered by Parse is the ability to actually track the opening of push notifications.

![Track opening of push notifications](https://github.com/sidiabale/parse4cn1/wiki/res/Tracking-App-Open.png)

The reference implementation includes the necessary Parse Analytics to do so, i.e., this should just work. Bear in mind though that push messages that do not result in 'status bar' notifications, e.g. silent push messages or push messages that are directly handled on Android as described above, will NOT be traceable like this.
-->

### A note on badging
Usually, it is logical to clear/update the badge icon when a push message is opened. At the time of writing, badging the app icon is only supported by Parse on iOS. This means that although it's possible to set and retrieve the badge count on all platforms as illustrated in the relevant [usage examples](https://github.com/sidiabale/parse4cn1/wiki/Usage-Examples#badging), changes to the icon badge number will only be seen on iOS. 

## Push registration (failure)
Since push registration is completely handled in native code on all platforms and is not triggered by explicit user request, the `ParsePush` does not include any method to register for push notifications.

However, push notification registration might fail, in which case, it is very useful to be notified if registration fails. The [IPushCallback.onPushRegistrationFailed()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html#onPushRegistrationFailed-com.parse4cn1.ParseException-) exists for this purpose. Detecting push failure is basically a best effort guess on Android  since at the time of writing (January 2017), it is [unclear](https://groups.google.com/d/msg/parse-developers/tKO-TiDk27E/9avI-BNTAQAJ) how to exactly detect if push registration failed based on the API exposed by the Parse SDK. On Android, the implementation simply reports failure if creating/saving the `ParseInstallation` fails. On iOS, there's an explicit `application didFailToRegisterForRemoteNotificationsWithError` callback for detecting push registration failure so this is used. Moreover, `ParseInstallation` creation failure is also reported.


## Discussion
### Consistently handling push messages
As can be clearly seen from the above section, it is nearly impossible to consistently handle all push callback and `ParsePush` methods for retrieving buffered push data in exactly the same way on all platform due to differences in the platforms and the way they handle incoming push messages. Of course, in some cases, the implementation is simply a choice of the developer of the reference implementation.

It is up to each app developer to determine how to treat incoming push messages given the platforms of interest and their app requirements. The [parse4cn1 test app](#the-parse4cn1-test-app) illustrates a possible approach that can be broken down in two steps.

> If your need is basically being able to receive push messages and have your app opened when the messages are clicked, you do *not* need to implement the `IPushCallback` or use any of the `ParsePush` methods to handling buffered push messages.

#### Step 1: Check for buffered push messages in the `start()` CN1 lifecycle method

Every CN1 app has a `start()` method in the main class. This seems like the best place to check for any buffered push messages. The following methods are provided for that purpose:

* [ParsePush.isAppOpenedViaPushNotification()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#isAppOpenedViaPushNotification--)  and [ParsePush.getPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getPushDataUsedToOpenApp--) which relate to app opening via push messages. It is solely the app's responsibility to correctly and consistently call [ParsePush.resetPushDataUsedToOpenApp()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#resetPushDataUsedToOpenApp--) after this data has been consumed to avoid false positives at a later time.
*  [ParsePush.isUnprocessedPushDataAvailable()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#isUnprocessedPushDataAvailable--) and [ParsePush.getUnprocessedData()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#getUnprocessedPushData--) which relate to handling unprocessed (a.k.a. silent) push messages. Again, it is solely the app's responsibility to correctly and consistently call [ParsePush.resetUnprocessedPushData()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.html#resetUnprocessedPushData--) after this data has been consumed to avoid false positives at a later time.

#### Step 2: Implement the `IPushCallback` interface
The choice of where to implement the [IPushCallback](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html) interface methods is again up to the developer. This can be done in the same main class where `start()` is defined or somewhere else.