This page describes how to set your CodenameOne app up to use push notification services provided by Parse. Parse simplifies the process of configuring push notifications while giving app developers sufficient flexibility in creating an implementation that is customized to meet their app's requirements. Parse4CN1 now exposes this power to CN1 apps!

<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Overview of Push Support in Parse4CN1](#overview-of-push-support-in-parse4cn1)
- [Parse4CN1 Push Notification Architecture](#parse4cn1-push-notification-architecture)
  - [Architecture](#architecture)
  - [ParseInstallation](#parseinstallation)
  - [ParsePush](#parsepush)
- [What next?](#what-next)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

# Overview of Push Support in Parse4CN1

The following table gives an overview of push functional available to CN1 apps via parse4cn1 as well as the requirements

| Platform | CN1 subscription | Other requirements |
|:-------:	|:-------:	|:------:|
| Android | Any | None |
| iOS | Any | Mac for resigning app (see setup guide below for more details) |
| Windows Phone | A [subscription](https://www.codenameone.com/pricing.html) that allows you to include sources in your build (at least 'Basic' at the time of writing) | Visual Studio for recompiling app (see setup guide below for more details) |

<!--
| Platform | Features* | CN1 subscription | Other requirements |
|:-------:	|:-------|:-------:	|:------:|
| Android | Status bar notification of incoming messages, foreground push, background push, app open via push, hidden push | Any | None |
| iOS | Status bar notification of incoming messages, foreground push, app open via push, hidden push | Any | Mac for resigning app |
| Windows Phone | Status bar notification of incoming messages, foreground push, app open via push | Basic (for 'include sources' feature) | Visual Studio for recompiling app |

*The features are briefly described below. Details of how these can be realized are explained in the [setup guides][TODO: Link to section on setting up on this page] for the different platforms and the reference implementation provided in the [Parse4CN1 test app][TODO: Link to page describing test app].

*Statur bar notification of incoming message*: When a push message is received, a notification of the message is displayed in the app.

*Foreground push*: When a push message is received and the app is in the foreground, the app is directly notified via an appropriate [callback][TODO: Link to IPushCallback#foreground].

*Background push*: 
-->


# Parse4CN1 Push Notification Architecture
Push notification is very native business - Apple, Google, Microsoft just to name a few all how their own push architectures. That makes setting up push notifications painful. Parse hides a lot of that pain by providing:

* Native Android, iOS and Windows Phone [SDKs](https://parse.com/docs/downloads) for subscribing for and receiving push
* Options for sending push messages via the Parse console, [REST API](https://parse.com/docs/rest/guide/#push-notifications-sending-pushes) and/or native SDKs
* Comprehensive guides and tutorials for setting up push in your app

Although the above resources are very helpful, there are still some details you need in order to successfully get push via Parse up and running in your CN1 app. Before going into the details, it's perhaps useful to have an overview. Thus, this section describes the push notification architecture of parse4cn1. If you're not interested in how things work internally, you can skip to the ["What's next"](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Overview#what-next) section.

## Architecture

Parse4CN1 harnesses the infrastructure provided by Parse to integrate push services into CodenameOne apps. Parse4CN1 attempts to do as much as possible in a cross-platform manner. However, for push notifications, it is impossible to do everything in a cross-platform fashion.  As such, parse4cn1 has been extended with Parse native SDK integration. The following figure gives an overview of the push notification architecture in parse4cn1.

> Note that the `/native/<platform>` folders contain instructions on how to update the corresponding Parse SDK if ever needed.

![parse4cn1 push notification architecture](https://github.com/sidiabale/parse4cn1/wiki/res/Push-Notification-Overview.png)

Two push-related classes `ParseInstallation` and `ParsePush` are included in the cross-platform layer of parse4cn1. 

## ParseInstallation

A `ParseInstallation` represents an installation of your app on a specific device. Creation of Parse installation objects is delegated to the native Parse SDKs (which know exactly what fields are required in an installation on each platform to enable push support for that platform). 

Once the Parse installation has been created, information about the installation is required in the cross-platform layer to enable retrieval and modification of the installation. To accomplish this, parse4cn1 uses CN1's native interfaces for retrieving the `installationId` for Android and iOS (and triggering creation of the installation, if necessary). However, since native interfaces are not supported on Windows Phone at the time of writing (October, 2015), retrieval of the `installationId`on the Windows Phone platform cannot be triggered from the app. Instead, the installation is created in the native SDK and the required information is asynchronously provided to the `ParseInstallation` class via static method [callback](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParseInstallation.html#setInstallationId-java.lang.String-). After the `ParseInstallation` has been successfully created, everything related to installation management (retrieval, updating, etc.) can again be done in the cross-platform layer of parse4cn1 via the Parse REST API.


## ParsePush
Without exception, setting up of push notifications occurs in the Parse native SDKs on all platforms. In this regard, all the `ParsePush` class does is to provide [methods](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html) for uniformly handling incoming push notifications and delivering the payload to the app. 

However, `ParsePush` has another very important function: It exposes the functionality for *sending* push messages via the Parse REST API without any dependence on the Parse native SDKs. It also features the advanced targeting push messaging provided by Parse. See push notification [usage examples](https://github.com/sidiabale/parse4cn1/wiki/Usage-Examples#sending-pushes) for more details.

# What next?
The path your about to take is not for the faint-hearted. Managing your own push is fun, gives you flexibility but is certainly by far not the easiest thing to get up and running. However, we're here to help. To start using push, check out the step-by-step parse4cn1 push notification setup guide(s) below for the platform(s) of your interest. These setup guides describe a [reference implementation](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation). However, depending on your app's requirements, you might want to tweak the implementation to meet your specific needs.

> Note that if you implement interesting tweaks that you think might be useful to others, duty demands that you share, e.g. via the CN1 Google group or by filing an [issue](https://github.com/sidiabale/parse4cn1/issues/new) so that this wiki can be updated. Thanks in advance! 

* [Parse4CN1 Android push setup guide](https://github.com/sidiabale/parse4cn1/wiki/Setting-Up-Push-For-Android)
* [Parse4CN1 iOS push setup guide](https://github.com/sidiabale/parse4cn1/wiki/Setting-Up-Push-For-iOS)
* [Parse4CN1 Windows Phone push setup guide](https://github.com/sidiabale/parse4cn1/wiki/Setting-Up-Push-For-WindowsPhone)

Once you're done with setting up, you might want to have a look at the push notification [usage examples](https://github.com/sidiabale/parse4cn1/wiki/Usage-Examples#push-notifications). 

Enjoy!

