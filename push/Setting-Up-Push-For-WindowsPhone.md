This page describes how to set up push notifications for Windows Phone in a CodenameOne app using push services provided by Parse.

<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Setting up Push for Windows Phone](#setting-up-push-for-windows-phone)
  - [Add the Dependencies](#add-the-dependencies)
  - [Integrate the Windows Phone Templates in Your Project](#integrate-the-windows-phone-templates-in-your-project)
  - [Compile and run](#compile-and-run)
  - [Useful links](#useful-links)
  - [Troubleshooting](#troubleshooting)
    - [1. Unable to install dependencies via NuGet](#1-unable-to-install-dependencies-via-nuget)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->


# Setting up Push for Windows Phone

Setting up Push notifications via Parse for Windows Phone requires directly making changes to your app's C# sources in Visual Studio. As such, you need to have a CN1 [subscription](https://www.codenameone.com/pricing.html) that allows you to include sources in your build. 

> Notes:
> 1. At the time of writing, Parse currently only supports toast notifications as stated [here](https://parse.com/docs/dotnet/guide#push-notifications-push-on-windows-phone-8).

## Add the Dependencies

Install the Parse package and JSON.Net via NuGet. 

> Make sure you have the latest version of NuGet, cf. https://parse.com/questions/windows-phone-8-nuget-package-error

**Steps**

* After successfully building your CN1 Windows Phone app, download and unzip your source code to a directory of choice. Open the project in Visual Studio.

![Steps for installing the official Parse windows phone SDK](https://github.com/sidiabale/parse4cn1/wiki/res/Install-Parse-WP.png)

* (1) Right-click on your project and (2) select 'Manage NuGet packages...'
* (3) Search for 'Parse', (4) select the official Parse SDK for Windows Phone and (5) install.
* Repeat the above steps for JSON.Net

## Integrate the Windows Phone Templates in Your Project

You will need to make a few changes to your project's `App.xaml.cs` and `MainPage.xaml.cs`. To simply the process, we have created template files that include all the changes that you need to make. Open the [App.xaml.cs template](https://github.com/sidiabale/parse4cn1/wiki/push/wp_templates/App.xaml.cs) and [MainPage.xaml.cs template](https://github.com/sidiabale/parse4cn1/wiki/push/wp_templates/MainPage.xaml.cs) in your favorite text editor and search for "[parse4cn1]" to discover what elements you need to integrate into your project. The code should be self-explanatory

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
   * SDK source code on github: hhttps://github.com/ParsePlatform/Parse-SDK-dotNET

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

If you encounter an error like the following, you most likely have an outdated version of NuGet (see [[1]](https://parse.com/questions/windows-phone-8-nuget-package-error) and [[2]](http://stackoverflow.com/questions/14070138/install-package-could-not-install-package-wptoolkit-error)). Update NuGet and try again.

    You are trying to install this package into a project that targets 'WindowsPhone,Version=v8.0', but the package does not contain any assembly references that are compatible with that framework. For more information, contact the package author.

<!--
2. {"code":135,"error":"at least one ID field (installationId,deviceToken) must be specified in this operation"}
Not sure what exactly caused it but it appears to be fixed now by explicitly including certain fields (even though they already exist) when subscribing to channels in [ParseInstallation](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParseInstallation.html#subscribeToChannels-java.util.List-).
-->