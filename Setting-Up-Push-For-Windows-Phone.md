# **The information described here only applies to parse.com hosted apps as push notification support for Windows Phone was not yet supported at the time of writing (January 2017) in the open source Parse Server. As such, it is also not available via parse4cn1!**

This page describes how to set up push notifications for Windows Phone in a CodenameOne app using push services provided by Parse.

<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Setting up Push for Windows Phone](#setting-up-push-for-windows-phone)
  - [Implement app logic for processing incoming push messages](#implement-app-logic-for-processing-incoming-push-messages)
  - [Add the dependencies](#add-the-dependencies)
  - [Enable Push Notification Capability](#enable-push-notification-capability)
  - [Integrate the Windows Phone Templates in Your Project](#integrate-the-windows-phone-templates-in-your-project)
    - [A note on ParseInstallation initialization](#a-note-on-parseinstallation-initialization)
  - [Compile and run](#compile-and-run)
  - [Useful links](#useful-links)
  - [Troubleshooting](#troubleshooting)
    - [1. Unable to install dependencies via NuGet](#1-unable-to-install-dependencies-via-nuget)
    - [2. Unable to receive push messages](#2-unable-to-receive-push-messages)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->


# Setting up Push for Windows Phone

Setting up Push notifications via Parse for Windows Phone requires directly making changes to your app's C# sources in Visual Studio. As such, you need to have a CN1 [subscription](https://www.codenameone.com/pricing.html) that allows you to include sources in your build as well as Visual Studio. If you don't have a Visual Studio license, check if you qualify to use the free [community edition](https://www.visualstudio.com/en-us/products/visual-studio-community-vs.aspx). 

> Note: At the time of writing, Parse currently only supports toast notifications as stated [here](https://parse.com/docs/dotnet/guide#push-notifications-push-on-windows-phone-8).

## Implement app logic for processing incoming push messages

> Note: On other platforms, this step usually happens at the end just before compilation. However, since you need the compiled sources to implement push notification handling, this step occurs first in the sequence. However, to avoid confusion it's probably a good idea to skip this step in the first iteration and go over the rest first. That will give you a general idea of how push works after which you can then come back to this step. The choice is yours...

If all you need is to be able to receive push messages and for your app to be opened when they are clicked, you can safely continue to the next step. However, if you have more advanced needs like processing incoming push data, switching forms based on contents of push messages, handling silent push messages, etc., you should definitely take a moment to review [this section](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation#reference-implementation) of the reference implementation that describes how you can realize such customizations.

## Add the dependencies

Install the Parse package and JSON.Net via NuGet. 

> Make sure you have the latest version of NuGet, cf. https://parse.com/questions/windows-phone-8-nuget-package-error

**Steps**

* After successfully building your CN1 Windows Phone app, download and unzip your source code to a directory of choice. Open the project in Visual Studio.

![Steps for installing the official Parse windows phone SDK](https://github.com/sidiabale/parse4cn1/wiki/res/Install-Parse-WP.png)

* (1) Right-click on your project and (2) select 'Manage NuGet packages...'
* (3) Search for 'Parse', (4) select the official Parse SDK for Windows Phone and (5) install.
* Repeat the above steps for JSON.Net


## Enable Push Notification Capability
Enable the ID_CAP_PUSH_NOTIFICATION capability in your `WMAppManifest.xml` as illustrated in the following image (credit: Parse Windows Phone [quick start guide](https://parse.com/apps/quickstart#parse_push/windows_phone/existing)). 

![Enable WP push](https://parse.com/images/docs/enable_wp_push.png)


## Integrate the Windows Phone Templates in Your Project

You will need to make a few changes to your project's `App.xaml.cs` and `MainPage.xaml.cs`. To simply the process, we have created template files that include all the changes that you need to make. Open the [App.xaml.template.cs](https://github.com/sidiabale/parse4cn1/wiki/push/wp_templates/App.xaml.template.cs) and [MainPage.xaml.template.cs](https://github.com/sidiabale/parse4cn1/wiki/push/wp_templates/MainPage.xaml.template.cs) in your favorite text editor and search for "[parse4cn1]" to discover what elements you need to integrate into your project. The code combined with the inline comments should be self-explanatory.

### A note on ParseInstallation initialization

Since CN1 native code is not supported on Windows Phone at the time of writing, the Parse installation is _asynchronously_ created in native code (see the `App.xaml.cs` template) and then forwarded to parse4cn1 via static callback [ParseInstallation.setInstallationId()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParseInstallation.html#setInstallationId-java.lang.String-). 

The implication of this approach is that there is no guarantee that the installation will already be created at the time your app invokes [ParsePush.getCurrentInstallation()](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParseInstallation.html#getCurrentInstallation--). This method already includes a single retry mechanism. However, it is still not foolproof. It is ultimately the responsibility of the app developer to ensure that they implement a robust means to retrieve the installation ID on Windows phone e.g. by periodic polling until the ID is retrieved or an error is reported. 

> _Tip:_ The error code in the `ParseException` thrown is very useful for detecting installation initialization state. Error codes > 0 are from the Parse backend whereas negative errors are local to parse4cn1. As a rule of thumb, if you get an error from the Parse backend (i.e., error code > 0), that means that creating the installation succeeded because the backend is only queried after the installation ID has been initialized by the Parse native SDK. In that case, it's probably useless to keep polling for the installation and to instead handle the ParseException as an error.

Typically, the installation object is retrieved in order to set channels. If the channels to which an app must subscribe are predefined, the most robust option is to set the channels via the native SDK upon creating the installation in `App.xaml.cs`. An example of how this can be done is documented in the Parse .NET [guide](https://parse.com/docs/dotnet/guide#push-notifications-using-channels) under section "Subscribing to Channels".

## Compile and run
You're done. Compile your app, deploy to a (real) device, send a push notification via the Parse.com push console or using [parse4cn1](https://github.com/sidiabale/parse4cn1/wiki/Usage-Examples#sending-pushes) and you should receive it on your device. If not:

  * Review the steps above for possible mistakes
  * Compare your implementation with that in the [parse4cn1 test app](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation#the-parse4cn1-test-app) (a .xap is already available for direct installation and testing)
  * Debug via adb to see the device logging which might contain useful information
  * Check out the links below for more details

## Useful links
 * Official Parse Windows Phone Push notification-related resources
   * Setup guide: https://parse.com/apps/quickstart#parse_push/windows/existing
   * Android guide: https://parse.com/docs/dotnet/guide#push-notifications
   * Sample code (demo apps): https://github.com/ParsePlatform/PushTutorial
   * SDK source code on github: https://github.com/ParsePlatform/Parse-SDK-dotNET

<!--
WP8 doc
- Sending and receiving push: https://msdn.microsoft.com/en-us/library/windows/apps/hh202967(v=vs.105).aspx
- App lifecycle and events: https://msdn.microsoft.com/en-us/library/windows/apps/ff817008(v=vs.105).aspx
- UI widgets e.g. status bar and notifications: https://msdn.microsoft.com/en-us/library/windows/apps/hh202884(v=vs.105).aspx
- Notification overview: https://msdn.microsoft.com/en-us/library/windows/apps/jj207004(v=vs.105).aspx
- Message dialog: https://msdn.microsoft.com/en-us/library/windows/apps/ms598690(v=vs.105).aspx
- WP behavior with toast notifications when app is running (not shown by default; see step 10 on how to catch) and when not: https://msdn.microsoft.com/en-us/library/windows/apps/hh202967(v=vs.105).aspx
- Toast notification overview: https://msdn.microsoft.com/en-us/library/windows/apps/jj662938(v=vs.105).aspx and how to send: https://msdn.microsoft.com/en-us/library/windows/apps/hh202945(v=vs.105).aspx
-->

## Troubleshooting ##

### 1. Unable to install dependencies via NuGet ###

If you encounter an error like the following, you most likely have an outdated version of NuGet (see [(1)](https://parse.com/questions/windows-phone-8-nuget-package-error) and [(2)](http://stackoverflow.com/questions/14070138/install-package-could-not-install-package-wptoolkit-error)). Update NuGet and try again.

    You are trying to install this package into a project that targets 'WindowsPhone,Version=v8.0', but the package does not contain any assembly references that are compatible with that framework. For more information, contact the package author.

<!--
2. {"code":135,"error":"at least one ID field (installationId,deviceToken) must be specified in this operation"}
Not sure what exactly caused it but it appears to be fixed now by explicitly including certain fields (even though they already exist) when subscribing to channels in [ParseInstallation](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParseInstallation.html#subscribeToChannels-java.util.List-).
-->

### 2. Unable to receive push messages ###
If you are unable to receive push messages, there are a few troubleshooting steps you can take:

1. Is your installation being created? Check this on the Parse.com [dashboard](https://www.parse.com/apps).
2. If the installation is created, is the field `deviceUris` filled? If it's not, you most likely failed to enable push capabilities as explained [above](#enable-push-notification-capability).
3. If these don't help, try googling or asking on the Parse discussion [forum](https://groups.google.com/forum/#!forum/parse-developers) or if you think it's a parse4cn1 issue, create a [ticket](https://github.com/sidiabale/parse4cn1/issues/new) in Github.