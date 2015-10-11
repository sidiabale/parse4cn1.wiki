This page describes how to set up push notifications for iOS in a CodenameOne app using push services provided by Parse.

> Note: This solution is not compatible with push notifications provided by CodenameOne. **Make sure that the `includePush` build hint is set to `false` (`ios.includePush=false`)!**


<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Generating / Updating TOCs](#generating--updating-tocs)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

# Setting up Push for iOS 

Setting up Push notifications via Parse for iOS is not as straightforward as for Android. However, if you carefully follow the steps outlined here, you'd be up and running in no time. parse4cn1 already includes the Parse iOS native SDK so all that needs to be done is to configure **your cn1 app** so that it can use this SDK. This is achieved using cn1 build hints. However, first things first: Your iOS certificates need to be in place.

## Backend side
### Generating iOS 'resources' (certificates, provisioning profiles, app ID, etc.)

You'll need the following iOS 'resources':

 1. An app ID (Note that wildcard app ids are not allowed for push notifications!)
 2. Apple Push Notification SSL Certificates (also .p12 files for debug and release but different from the development and distribution certificates above)
 3. iOS Development and Distributions certificates (.p12 files for
   development and release builds, respectively)
 4. iOS Provisioning Profiles (.mobileprovisioning files one for debug and another for release)

#### Generating iOS certificates manually using Parse's tutorial
Parse also provides a step-by-step tutorial that you can follows [here](https://parse.com/tutorials/ios-push-notifications) to generate all the required resources manually. These are covered in steps 1 and 2 of the tutorial.

Some things to bear in mind if you follow the above tutorial:

* Section 1 of the tutorial shows you how to create an App ID (Resource 1) and the Push Notification SSL Certificates (Resource 2). In Section 2, it implicitly assumes that you already have regular iOS Development/Distribution certificates (e.g. see Step 2.6 where reference is made to 'your iOS Development certificate' whose creation was never described!). So you'll need to generate Resource 3 if you don't already have them. 
  * The easiest way, I can think of is to use the CN1 iOS wizard described below.
  * If you still want to make your ceritificates manually (it's not that hard though you'd need a Mac), bear in mind that CN1 expects you to export both the public and private keys. See item 2 under section 'iOS Code Signing Fail Checklist' on [the CN1 signing page](http://www.codenameone.com/manual/signing.html) for more details.

#### Generation (some of) the iOS certificates automatically using CN1's iOS wizard
Of course, there's the CodenameOne iOS wizard](http://www.codenameone.com/blog/ios-certificate-wizard.html) enables automated creation of some of these resources. At the time of writing (September 2015), it is possible to use to use the CN1 iOS wizard to generate Resources 1, 3 and 4. However, you'll need to generate your Push SSL certificates (i.e. Resource 2) yourself if you don't already have them. For this, you need a Mac and you can follow the Parse iOS tutorial referenced above.

Thus, to summarize, if you used the CN1 wizard (or already have your own App ID), you'll still need to follow Section 1.3. 'Configuring your App ID for Development Push Notifications' from the Parse tutorial above.

#### Other options
* There are numerous resources online for setting up an app for iOS push notifications; just google if you need help.
* You can also find another interesting tutorial on iOS push in general and set up steps [here](http://www.raywenderlich.com/32960/apple-push-notification-services-in-ios-6-tutorial-part-1). Note that this is not Parse-specific! So at least the "A Very Basic App" section is not relevant to you.

#### Troubleshooting
Here are some useful links for problems that you might face when manually creating your own certificates:

* Error 'this certificate was signed by an unknown authority': http://stackoverflow.com/questions/13820680/this-certificate-was-signed-by-an-unknown-authority
* 'No certificates are available' when following the Parse tutorial: http://stackoverflow.com/questions/25223644/no-certificates-are-available-when-adding-ios-provisioning-profile-for-parse-p

### Uploading the Apple Push Notification SSL Certificates to Parse

Follow the instructions in Section 3. 'Configuring the Parse App' of the Parse [iOS tutorial](https://parse.com/tutorials/ios-push-notifications) to upload your push certificate (Resource 2) from the previous section. You're now set for the app-side work. Hang on, we're almost there...

## App side

### Including required libraries
Some libraries are needed as described in the [quick start guide](https://parse.com/apps/quickstart#parse_push/ios/native/existing). These can be added via build hint `ios.add_libs`.
<!---
with value `Foundation.framework;AudioToolbox.framework;CFNetwork.framework;CoreGraphics.framework;CoreLocation.framework;QuartzCore.framework;Security.framework;StoreKit.framework;SystemConfiguration.framework;libz.dylib;libsqlite3.dylib;Parse.a;Bolts.a` Note that `Parse.a` and `Bolts.a` are already include in parse4cn1 so you don't need to add those libraries yourself; the build hint is enough.
-->
parse4cn1 already includes them via the newly introduce build hints in cn1libs feature described [here](https://www.codenameone.com/blog/deprecations-simplified-cn1lib-installs-theme-layering.html). To see the list of already included dependencies, see the parse4cn1 [appended properties](https://github.com/sidiabale/parse4cn1/blob/master/codenameone_library_appended.properties) file.

<!--
> Note: If your app is using the -ObjC linker flag (i.e. build hint `ios.objC=true`) required by some third-party libraries, you need to *add* the following extra dependencies in to your `ios.add_libs`: `Accounts.framework;Social.framework`-->

### Initialize the Parse SDK

The Parse SDK must be initialized. This needs to be done in the AppDelegate.m file via build hint injections.

#### Include the Parse header

Add build hint `ios.glAppDelegateHeader` with value `#import "Parse.h"`  to your app.

#### Initialize and register for push notifications

Add build hint `ios.afterFinishLaunching` with the following value (after replacing "yourParseApplicationId" and "yourClientKey" with the right values).

    [Parse setApplicationId:@"yourParseApplicationId" clientKey:@"yourClientKey"];
    
    UIUserNotificationType userNotificationTypes = (UIUserNotificationTypeAlert |
                                                  UIUserNotificationTypeBadge |
                                                  UIUserNotificationTypeSound);
    
    UIUserNotificationSettings *settings = [UIUserNotificationSettings settingsForTypes:userNotificationTypes categories:nil];
    
    [application registerUserNotificationSettings:settings];
    [application registerForRemoteNotifications];
  

### Handle push notifications

TODO


## Compile and run
You're done. Compile your app, deploy to a (real) device, [send a push notification](https://parse.com/docs/ios/guide#push-notifications-sending-pushes) and you should receive it on your device. If not:

  * Review the steps above for possible mistakes
  * Compare your implementation with that in the [parse4cn1 test app](https://github.com/sidiabale/parse4cn1/tree/master/test/CN1TestApp) (maybe also try compiling and deploying that app which features sending and receiving push notifications)
  * Debug via adb to see the device logging which might contain useful information
  * Check out the links below for more details

## Useful links
 * CN1 build hints: http://www.codenameone.com/advanced-build.html
 * Official Parse iOS Push notification-related resources
   * Tutorial: https://parse.com/tutorials/ios-push-notifications
   * Quick start guide: https://parse.com/apps/quickstart#parse_push/ios/native/existing
   * iOS guide: https://parse.com/docs/ios/guide#push-notifications
   * Sample code (demo apps): https://github.com/ParsePlatform/PushTutorial
 * Relevant FAQ:
   * 