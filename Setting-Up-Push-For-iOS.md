This page describes how to set up push notifications for iOS in a CodenameOne app using push services provided by Parse.

> Note: This solution is not compatible with push notifications provided by CodenameOne. **Make sure that the `includePush` build hint is set to `false` (`ios.includePush=false`)!**


<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Setting up Push for iOS](#setting-up-push-for-ios)
  - [Backend side](#backend-side)
    - [Generating iOS 'resources' (certificates, provisioning profiles, app ID, etc.)](#generating-ios-resources-certificates-provisioning-profiles-app-id-etc)
      - [Generating iOS certificates manually using Parse's tutorial](#generating-ios-certificates-manually-using-parses-tutorial)
      - [Generation (some of) the iOS certificates automatically using CN1's iOS wizard](#generation-some-of-the-ios-certificates-automatically-using-cn1s-ios-wizard)
      - [Other options](#other-options)
      - [Troubleshooting](#troubleshooting)
    - [Uploading the Apple Push Notification SSL Certificates to Parse](#uploading-the-apple-push-notification-ssl-certificates-to-parse)
  - [App side](#app-side)
    - [Adding the Parse iOS SDK to your app](##adding-the-parse-ios-sdk-to-your-app)
    - [Including push entitlements](#including-push-entitlements)
    - [Initializing the Parse SDK](#initializing-the-parse-sdk)
      - [Including the required headers](#including-the-required-headers)
      - [Initializing and registering for push notifications](#initializing-and-registering-for-push-notifications)
    - [Handling push notifications](#handling-push-notifications)
      - [Responding to push notification registration](#responding-to-push-notification-registration)
      - [Handling incoming push messages](#handling-incoming-push-messages)
      - [(Optional) Enabling remote notifications background mode](#optional-enabling-remote-notifications-background-mode)
    - [Implementing app logic for processing incoming push messages](#implementing-app-logic-for-processing-incoming-push-messages)
  - [Compiling and running](#compiling-and-running)
  - [Troubleshooting](#troubleshooting-1)
    - [1. App installation fails with "no valid 'aps-environment' entitlement string found for application" error](#1-app-installation-fails-with-no-valid-aps-environment-entitlement-string-found-for-application-error)
    - [2. Unable to receive push messages](#2-unable-to-receive-push-messages)
  - [Useful links](#useful-links)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

# Setting up Push for iOS 

Setting up Push notifications via Parse for iOS is not as straightforward as for Android. However, if you carefully follow the steps outlined here, you'd be up and running in no time. This is achieved using cn1 build hints. However, first things first: Your iOS certificates need to be in place.

## Backend side
### Generating iOS 'resources' (certificates, provisioning profiles, app ID, etc.)

You'll need the following iOS 'resources':

 1. An app ID (Note that wildcard app ids are not allowed for push notifications!)
 2. Apple Push Notification SSL Certificates (`.p12` files for
   development and release builds, respectively)
 3. iOS Development and Distributions certificates (also `.p12` files for debug and release but different from the push notification SSL certificates above)
 4. iOS Provisioning Profiles (`.mobileprovision` files; one for debug and another for release)

#### Generating iOS certificates manually using Parse's tutorial
Parse also provides a step-by-step tutorial that you can follows [here](https://github.com/ParsePlatform/PushTutorial/blob/master/iOS/README.md#1-creating-the-ssl-certificate) to generate all the required resources manually. These are covered in steps 1 and 2 of the tutorial.

Some things to bear in mind if you follow the above tutorial:

* Section 1 of the tutorial shows you how to create an App ID (Resource 1) and the Push Notification SSL Certificates (Resource 2). In Section 2, it implicitly assumes that you already have regular iOS Development/Distribution certificates (e.g. see Step 2.6 where reference is made to 'your iOS Development certificate' whose creation was never described!). So you'll need to generate the development and distribution certificates  (Resource 3) if you don't already have them. 
  * The easiest way is to use the CN1 iOS wizard described [below](#generation-some-of-the-ios-certificates-automatically-using-cn1s-ios-wizard).
  * However, if you still want to generate your ceritificates manually (it's not that hard though you'd need a Mac), bear in mind that CN1 expects you to select both the public and private keys when exporting your .p12 files. See item 2 under section 'iOS Code Signing Fail Checklist' on [the CN1 signing page](http://www.codenameone.com/manual/signing.html) for more details.

#### Generation (some of) the iOS certificates automatically using CN1's iOS wizard
Of course, there's the [CodenameOne iOS wizard](http://www.codenameone.com/blog/ios-certificate-wizard.html) that enables automated creation of some of these resources. At the time of writing (January 2017), it is possible to use to use the CN1 iOS wizard to generate Resources 1, 3 and 4 even for free CN1 users. However, you'll need to generate your Push SSL certificates (i.e. Resource 2) yourself if you don't already have them or a CN1 subscription that allows the wizard to generate them for you. For this, you need a Mac and you can follow the Parse iOS tutorial referenced above.

#### Other options
* There are numerous resources online for setting up an app for iOS push notifications; just google if you need help.
* You can also find another interesting tutorial on iOS push in general and set up steps [here](http://www.raywenderlich.com/32960/apple-push-notification-services-in-ios-6-tutorial-part-1). Note that this is not Parse-specific! So at least the "A Very Basic App" section is not relevant to you.

#### Troubleshooting
Here are some useful links for problems that you might face when manually creating your own certificates:

* Error 'this certificate was signed by an unknown authority': http://stackoverflow.com/questions/13820680/this-certificate-was-signed-by-an-unknown-authority
* 'No certificates are available' when following the Parse tutorial: http://stackoverflow.com/questions/25223644/no-certificates-are-available-when-adding-ios-provisioning-profile-for-parse-p

### Uploading the Apple Push Notification SSL Certificates to Parse

Follow the instructions in Section 3. 'Configuring the Parse App' of the Parse [iOS tutorial](https://github.com/ParsePlatform/PushTutorial/blob/master/iOS/README.md#1-creating-the-ssl-certificate) to upload your push notification SSL certificate (Resource 2) from the previous section. 

* If using a self-hosted Parse Server, follow the configuration steps [here](https://github.com/ParsePlatform/parse-server/wiki/Push#2-configure-parse-server).
* If using a Parse Server hosting service like [back4app](https://docs.back4app.com/docs/parse-migration/push-notification/) or [sashido.io](https://blog.sashido.io/how-to-set-up-ios-push-notifications-in-sashido/), follow the corresponding documentation on how to upload your Push SSL certificate to their backend.

You're now set for the app-side work. Hang on, we're almost there...

## App side

### Adding the Parse iOS SDK to your app
Thanks to [cocoapod support](https://www.codenameone.com/blog/cocoapods.html) in CodenameOne, updating the Parse iOS SDK can easily be done in the application by adding the following build hints:

`ios.pods=Parse ~> x.y.z` 
_where x.y.z is the target Parse iOS SDK version, e.g. `1.12.0`_

`ios.pods.platform=7.0`

> Push notification on iOS was successfully tested using Parse iOS SDK 1.12.0 but should in principle work with newer versions. Note though that updating to the latest SDK shouldn't be needed as parse4cn1 only uses the SDK for installation and push notification-related functionality which is not likely to change quite often.  As such, it's advisable to at least begin with this tested and trusted version to limit the risks of introducing additional problems in an already complex process.

### Including push entitlements
Certain push-related information contained in the provisioning profile (Resource 4) needs to be added to the Entitlements of your app during compilation. Otherwise, push will not work (on some versions of iOS, the app might not even install).

To accomplish this, add the build hint `ios.includePushEnt` with value `true`. This build hint should not be confused with `ios.includePush` which enables push services from CN1 and must be `false` since Parse push and CN1 push services are incompatible. All `ios.includePushEnt` will do is to add the necessary _entitlements_ to your app. See [this thread](https://groups.google.com/d/topic/codenameone-discussions/2FlnhDixJlo/discussion) from the CN1 discussion forum for more information.

### Initializing the Parse SDK

The Parse SDK must be initialized. This needs to be done in the `AppDelegate.m` file via build hint injections as described next.

#### Including the required headers

Add build hint `ios.glAppDelegateHeader` with value `#import "Parse.h" \n #import "com_parse4cn1_nativeinterface_Utils.h"`  to your app.

> Note: The second header is a utility class that is included in parse4cn1 and contains various useful methods. See the source code ([.h](https://github.com/sidiabale/parse4cn1/blob/master/native/ios/com_parse4cn1_nativeinterface_Utils.m), [.m](https://github.com/sidiabale/parse4cn1/blob/master/native/ios/com_parse4cn1_nativeinterface_Utils.h)) and the usage in the subsequent sections. If you don't need it, skip it.

#### Initializing and registering for push notifications

Add build hint `ios.afterFinishLaunching` with the following value (after replacing "yourApplicationId", "yourClientKey" and "yourServerUrl" with the right values) and remove the comment lines added to help you understand what's happening.

    [Parse initializeWithConfiguration:[ParseClientConfiguration configurationWithBlock:^(id<ParseMutableClientConfiguration> configuration) {
	   configuration.applicationId = @"yourApplicationId;
	   configuration.clientKey = @"yourClientKey";
	   configuration.server = @"yourServerUrl";
	}]];
    
    UIUserNotificationType userNotificationTypes = (UIUserNotificationTypeAlert |
                                                  UIUserNotificationTypeBadge |
                                                  UIUserNotificationTypeSound);
    
    UIUserNotificationSettings *settings = [UIUserNotificationSettings settingsForTypes:userNotificationTypes categories:nil];
    
    [application registerUserNotificationSettings:settings];
    [application registerForRemoteNotifications];
    
    // Track app open as described Parse iOS guide
    // https://parse.com/docs/ios/guide#push-notifications-tracking-pushes-and-app-opens
    if (application.applicationState != UIApplicationStateBackground) {
      // Track an app open here if we launch with a push, unless
      // "content_available" was used to trigger a background push (introduced
      // in iOS 7). In that case, we skip tracking here to avoid double
      // counting the app-open.
      BOOL preBackgroundPush = ![application  respondsToSelector:@selector(backgroundRefreshStatus)];
      BOOL oldPushHandlerOnly = ![self respondsToSelector:@selector(application:didReceiveRemoteNotification:fetchCompletionHandler:)];
      BOOL noPushPayload = ![launchOptions objectForKey:UIApplicationLaunchOptionsRemoteNotificationKey];
      if (preBackgroundPush || oldPushHandlerOnly || noPushPayload) {
        [PFAnalytics trackAppOpenedWithLaunchOptions:launchOptions];
      }
  
      // Check if app is opened via push and respond accordingly
      NSString *msg;
      NSDictionary *notificationPayload = launchOptions[UIApplicationLaunchOptionsRemoteNotificationKey];
      if (notificationPayload && preBackgroundPush && oldPushHandlerOnly) {
        // Not completely sure if the above checks are completely correct. The intention is that:
        // In the iOS 7+ situations, we don't handle app open via push here because it will be handled in 
        // application:didReceiveRemoteNotification:fetchCompletionHandler.
        msg = @"didFinishLaunchingWithOptions(): App opened via remote notification. Payload=";
        NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:notificationPayload];
        msg = [msg stringByAppendingString:json];
        [com_parse4cn1_nativeinterface_Utils handleAppOpenedViaPush:notificationPayload];
    } else {
      msg = @"didFinishLaunchingWithOptions(): App opened normally";
    }
    
    [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg]; // Debug-only. Can be removed.
  }

Basically, the code above does the following:

1. Initialize the Parse SDK
2. Register for Push
3. Track app opens and also notify your CN1 app via parse4cn1's ParsePush class's [callback interface](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html) if the app is opened by clicking a push notification. The latter is delegated to the helper [utility class](https://github.com/sidiabale/parse4cn1/blob/master/native/ios/com_parse4cn1_nativeinterface_Utils.m) that takes care of things like converting the NSDictionary to a ([flattened](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation#a-note-on-the-push-payload)) JSON string and making sure that callbacks to your CN1 app take place when the app is in a right lifecycle state. Have a look at the utility class and the comments there for more details.

Here's a comment-free, line break-free version of the code above that you can directly add to the build hint (of course, after changing "yourApplicationId", "yourClientKey" and "yourServerUrl" to meaningful values):
 

    [Parse initializeWithConfiguration:[ParseClientConfiguration configurationWithBlock:^(id<ParseMutableClientConfiguration> configuration) { configuration.applicationId = @"yourApplicationId; configuration.clientKey = @"yourClientKey"; configuration.server = @"yourServerUrl"; }]]; UIUserNotificationType userNotificationTypes = (UIUserNotificationTypeAlert | UIUserNotificationTypeBadge | UIUserNotificationTypeSound); UIUserNotificationSettings *settings = [UIUserNotificationSettings settingsForTypes:userNotificationTypes categories:nil]; [application registerUserNotificationSettings:settings]; [application registerForRemoteNotifications]; if (application.applicationState != UIApplicationStateBackground) { BOOL preBackgroundPush = ![application respondsToSelector:@selector(backgroundRefreshStatus)]; BOOL oldPushHandlerOnly = ![self respondsToSelector:@selector(application:didReceiveRemoteNotification:fetchCompletionHandler:)]; BOOL noPushPayload = ![launchOptions objectForKey:UIApplicationLaunchOptionsRemoteNotificationKey]; if (preBackgroundPush || oldPushHandlerOnly || noPushPayload) { [PFAnalytics trackAppOpenedWithLaunchOptions:launchOptions]; } NSString *msg; NSDictionary *notificationPayload = launchOptions[UIApplicationLaunchOptionsRemoteNotificationKey]; if (notificationPayload && preBackgroundPush && oldPushHandlerOnly) { msg = @"didFinishLaunchingWithOptions(): App opened via remote notification. Payload="; NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:notificationPayload]; msg = [msg stringByAppendingString:json]; [com_parse4cn1_nativeinterface_Utils handleAppOpenedViaPush:notificationPayload]; } else{ msg = @"didFinishLaunchingWithOptions(): App opened normally"; } [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg]; }

### Handling push notifications

Handling incoming push messages requires implementing a few iOS app lifecycle methods. These need to be added to your AppDelegate body via build hint `ios.glAppDelegateBody`. For clarity, each of the methods is explained separately after which a 'squashed' line break and comment-free version of the entire code is provided.

#### Responding to push notification registration

Upon successful registration for remote notifications (already done [above](#initializing-and-registering-for-push-notifications)), the following callback is triggered.

    - (void)application:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken { 
      PFInstallation *currentInstallation = [PFInstallation currentInstallation];  
      currentInstallation.deviceToken = @"";
      [currentInstallation setDeviceTokenFromData:deviceToken]; 
    
      [currentInstallation saveInBackgroundWithBlock:^(BOOL succeeded, NSError *error) {
        if (succeeded) {
          [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:@"didRegisterForRemoteNotificationsWithDeviceToken(): Installation saved in background"];
          [com_parse4cn1_nativeinterface_Utils notifyPushRegistrationSuccess];
        }
    
        if (error) {
          [com_parse4cn1_nativeinterface_Utils notifySaveInstallationFailure:error.localizedDescription];
        }
      }];
    } 
   
   The above implementation creates the `ParseInstallation` object. If installation creation fails, the app is notified of the installation update failure. Conversely, successful registration is also reported as push registration success.

If registration for push notification fails, the following callback is triggered. Again, this implementation notifies the app of the failure.

    - (void)application:(UIApplication *)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error {   
      [com_parse4cn1_nativeinterface_Utils handlePushRegistrationError:error.localizedDescription];  
    } 
    
#### Handling incoming push messages
Now the fun begins! When a push notification is received, one of the following callbacks is triggered. 
> According to the official [documentation](https://developer.apple.com/library/ios/documentation/UIKit/Reference/UIApplicationDelegate_Protocol/index.html?hl=ar#//apple_ref/occ/intfm/UIApplicationDelegate/application:didReceiveRemoteNotification:), if both methods are present the `application:didReceiveRemoteNotification:fetchCompletionHandler` will be called. This version is recommeded especially if you target iOS 7+ because "[u]nlike the `application:didReceiveRemoteNotification:` method, which is called only when your app is running in the foreground, the system calls this method when your app is running in the foreground or background". In addition, if you enabled the remote notifications background mode [as explained [here](#optional-enabling-remote-notifications-background-mode)], "the system launches your app (or wakes it from the suspended state) and puts it in the background state when a remote notification arrives", according to the iOS official [documentation](https://developer.apple.com/library/ios/documentation/UIKit/Reference/UIApplicationDelegate_Protocol/index.html?hl=ar#//apple_ref/occ/intfm/UIApplicationDelegate/application:didReceiveRemoteNotification:fetchCompletionHandler:). If you need to target devices running earlier versions that iOS 7, your only option is the `application:didReceiveRemoteNotification:` method. If you're not sure, just include both :)

    - (void)application:(UIApplication *)application didReceiveRemoteNotification:(NSDictionary *)userInfo {
        // Track app open as described Parse iOS guide
        if (application.applicationState == UIApplicationStateInactive) {
          // The application was just brought from the background to the foreground,
          // so we consider the app as having been "opened by a push notification."
          [PFAnalytics trackAppOpenedWithRemoteNotificationPayload:userInfo];
        }
        
        // Handle incoming push notification
        NSString *msg = @"didReceiveRemoteNotification(): userInfo=";
        NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:userInfo];
        msg = [msg stringByAppendingString:json];
        [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg];
        
        if (![com_parse4cn1_nativeinterface_Utils handlePushReceived:userInfo]) {
          [PFPush handlePush:userInfo]; // Safe as a popup will only be shown if app is in the foreground.
        }
    }

Both methods delegate handling of incoming push messages to the utility class that in turn triggers the right [callback](http://sidiabale.github.io/parse4cn1/javadoc/com/parse4cn1/ParsePush.IPushCallback.html) in your CN1 app depending on the current application state. If you choose not to use the utility class for any reason, feel free to implement your own handling. 

    - (void)application:(UIApplication *)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler {
      // Track app open as described Parse iOS guide
      if (application.applicationState == UIApplicationStateInactive) {
        [PFAnalytics trackAppOpenedWithRemoteNotificationPayload:userInfo];
      }
    
      // Handle incoming push notification
      NSString *msg = @"didReceiveRemoteNotification_fetchCompletionHandler(): userInfo=";
      NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:userInfo];
      msg = [msg stringByAppendingString:json];
      [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg];
       
      if (![com_parse4cn1_nativeinterface_Utils handlePushReceived:userInfo]) {
        [PFPush handlePush:userInfo]; // Safe as a popup will only be shown if app is in the foreground.
      }
       
       // By default, we assume no data is fetched. Depending on the use case, this should be replaced with a more elaborate implementation
       completionHandler(UIBackgroundFetchResultNoData);
    }

`application:didReceiveRemoteNotification:fetchCompletionHandler` enables background retrieval. An illustration of a possible use case is provided in the Parse push notification [documentation](http://parseplatform.github.io/docs/ios/guide/#push-notifications-receiving-pushes) for iOS.

Putting everything together, you get the following blob which needs to be added to build hint `ios.glAppDelegateBody`

    - (void)application:(UIApplication *)application didRegisterForRemoteNotificationsWithDeviceToken:(NSData *)deviceToken {   PFInstallation *currentInstallation = [PFInstallation currentInstallation];    currentInstallation.deviceToken = @"";   [currentInstallation setDeviceTokenFromData:deviceToken];   [currentInstallation saveInBackgroundWithBlock:^(BOOL succeeded, NSError *error) {     if (succeeded) {       [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:@"didRegisterForRemoteNotificationsWithDeviceToken(): Installation saved in background"];     }      if (error) {         UIAlertView *alert = [[UIAlertView alloc] initWithTitle:@"Installation not saved" message:error.localizedDescription delegate:nil cancelButtonTitle:@"Ok" otherButtonTitles:nil, nil];         [alert show];         [alert autorelease];     }   }]; } - (void)application:(UIApplication *)application didFailToRegisterForRemoteNotificationsWithError:(NSError *)error {     UIAlertView *alert = [[UIAlertView alloc] initWithTitle:@"Push Registration Error" message:error.localizedDescription delegate:nil cancelButtonTitle:@"Ok" otherButtonTitles:nil, nil];   [alert show];   [alert autorelease];    } - (void)application:(UIApplication *)application didReceiveRemoteNotification:(NSDictionary *)userInfo {     if (application.applicationState == UIApplicationStateInactive) {       [PFAnalytics trackAppOpenedWithRemoteNotificationPayload:userInfo];     }         NSString *msg = @"didReceiveRemoteNotification(): userInfo=";     NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:userInfo];     msg = [msg stringByAppendingString:json];     [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg];         if (![com_parse4cn1_nativeinterface_Utils handlePushReceived:userInfo]) {       [PFPush handlePush:userInfo];     } }  - (void)application:(UIApplication *)application didReceiveRemoteNotification:(NSDictionary *)userInfo fetchCompletionHandler:(void (^)(UIBackgroundFetchResult))completionHandler {   if (application.applicationState == UIApplicationStateInactive) {     [PFAnalytics trackAppOpenedWithRemoteNotificationPayload:userInfo];   }    NSString *msg = @"didReceiveRemoteNotification_fetchCompletionHandler(): userInfo=";   NSString *json = [com_parse4cn1_nativeinterface_Utils dictToJson:userInfo];   msg = [msg stringByAppendingString:json];   [com_parse4cn1_nativeinterface_Utils logDebugPlusStateInfo:msg];      if (![com_parse4cn1_nativeinterface_Utils handlePushReceived:userInfo]) {     [PFPush handlePush:userInfo];   }     completionHandler(UIBackgroundFetchResultNoData); }

> *Tip:* If you use Notepad++, stripping the new lines is pretty easy via menu option `Edit >>  Blank Operations >> EOL to space`

#### (Optional) Enabling remote notifications background mode

You might be interested in enabling remote notification background mode which effectively means that the OS would be able to wake up your app for it to respond to incoming so-called 'silent' or 'hidden' push messages. 

As explained [here](http://hayageek.com/ios-silent-push-notifications/), this option can be enabled by adding build hint `ios.plistInject` with value:

    <key>UIBackgroundModes</key>
    <array>
        <string>remote-notification</string>
    </array>

> Silent push messages are so named because they are usually oblivious to the user of your app, i.e., no badge, alert or 'status bar' notification is created for such messages. You push payload needs to include the `content-available` key with value 1 (see the official iOS [documentation](https://developer.apple.com/library/ios/documentation/NetworkingInternet/Conceptual/RemoteNotificationsPG/Chapters/ApplePushService.html) for more details or simply google for "iOS silent notifications").

### Implementing app logic for processing incoming push messages

If all you need is to be able to receive push messages and for your app to be opened when they are clicked, you can safely continue to the next step. However, if you have more advanced needs like processing incoming push data, switching forms based on contents of push messages, handling silent push messages, etc., you should definitely take a moment to review [this section](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation#reference-implementation) of the reference implementation that describes how you can realize such customizations.


<!-- ## Compiling 

You're now ready to compile your app. However, you're unfortunately not yet done. An additional resigning step is needed. This is because, at the time of writing (October, 2015), the Entitlements generated by the iOS build does not include some information needed for push. [This thread](https://groups.google.com/d/msg/codenameone-discussions/2FlnhDixJlo/3THrU1_bDgAJ) on the forum explains in more details. It is up to our friends at CodenameOne to decide whether they will support us and make life easier or they'll choose to stick to the status quo in order to ["keep the lights on"](https://groups.google.com/d/msg/codenameone-discussions/2FlnhDixJlo/usNA3niwDwAJ). In any case, there's a workaround - resigning the app yourself as explained below.

<!-- ### Resigning your app
Resigning requires a few steps that need to be performed on a Mac. The steps are described below:

> Note: If you don't resign your app, on some iOS versions, you'll gladly get an error like "no valid 'aps-environment' entitlement string found for application" (see relevant Google search results [here](https://www.google.com/search?q=no%20valid%20aps-environment%20entitlement%20string%20found%20for%20application&rct=j).). However, on the iOS 9 (and maybe even iOS 8), the app seems to now install successfully. However, you'll simply not receive any push messages and there'll be no errors whatsoever. **So if you think you've done everything in this guide but still are not receiving push messages, make sure you revisit the resigning step!!!** Better still, just do it right now.

You'll need the following resources:

* Your `.ipa` file which is one of the outputs of your iOS build
* An Entitlements file which you need to create as explained shortly
* The `.mobileprovision` file that you used during the build (cf. Resource 4 [above](#generating-ios-resources-certificates-provisioning-profiles-app-id-etc))

<!-- #### 1. Creating an Entitlements file

Create a text file `Entitlements.plist`. It is an XML file has the following structure:

    <?xml version="1.0" encoding="UTF-8"?>
    <!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
    <plist version="1.0">
       <dict>
           // TODO: Copy contents from your .mobileprovision file under key 'entitlements'
        </dict>
    </plist>

The `<dict>...</dict>` should contain information from the same .mobileprovision file that you used to build the app. More specifically, search for `<key>Entitlements</key>` in your `.mobileprovision` file and copy the contents of the`<dict>...</dict>` block that immediately follows it into your `Entitlements.plist` file. For your convenience, an Entitlements.plist template as illustrated above is available [here](https://github.com/sidiabale/parse4cn1/wiki/push/ios_templates/Entitlements.plist) for you to download and modify.

<!-- #### 2. Resigning
There are several links online explaining how to resign an iOS app. At the time of writing, the following works (in a command shell on a Mac)

* Unzip the .ipa. The following command would unzip the .ipa to a Payload folder in the current directory: 

    `unzip MyApp.ipa`

* Remove old resources:

    `rm -r "Payload/Main.app/_CodeSignature" "Payload/Main.app/CodeResources" 2> /dev/null | true`

* Update the provisioning profile:

    `cp MyProvisioningProfile.mobileprovision "Payload/Main.app/embedded.mobileprovision"`

* Resign using the `Entitlements.plist` file you create above and your identity, e.g. "iPhone Developer <_firstname_> <_lastname_> (see codesign command [documentation](https://developer.apple.com/library/mac/documentation/Darwin/Reference/ManPages/man1/codesign.1.html) for more info on signing identities)

    `codesign -f -s "<_Your Identity_>" --resource-rules "Payload/Main.app/ResourceRules.plist" --entitlements Entitlements.plist "Payload/Main.app"`

* Zip your application:

    `zip -qr NewName.ipa Payload`

* (Optional) Clean up:

    `rm -r Payload`

> _Tip:_ You probably can find a script online that automates this process or write one for yourself if you like.

<!-- #### 3. On the air deployment via Parse hosting
If you have a physical Mac, you can simply deploy your newly resigned `.ipa` to the connected iOS device. However, if you rely on virtual Mac devices or services like [MacInCloud](http://www.macincloud.com/), you might need a means to once again be able to deploy your app on the fly. 

The good news is that every Parse.com project also includes free cloud hosting which you can use. Read more about it [here](https://www.parse.com/apps/quickstart#hosting). Of course, you can also use your own hosting.

The steps are roughly:

* Log into https://www.codenameone.com/build-server.html
* Download the icon and iTunesArtWork from the "Downloadable Files" section of your build. You should already have the .ipa since you must have resigned it. You obviously need to use the resigned .ipa instead of the generated by the build server.
* Click on the 'Install on Device' button. This should open a windows with an 'Install Button'
* Right-click on the link and copy its address (or get it via the page source). It should look like: `itms-services://?action=download-manifest&url=https://codename-one.appspot.com/4709189979996160.plist`
* Open the https part, e.g., `https://codename-one.appspot.com/4709189979996160.plist` part and dowload the `.plist` file.
* Edit the plist file in any text editor and replace the paths with those from the resources you uploaded to your hosting.
* Create an install page similar to the one the build server generated. Typically, I just copy the CN1 install page and update the `https://codename-one.appspot.com/4709189979996160.plist` to match the location of my own plist.
* It's important that you access your install page over **https** not http otherwise you might face installation problems

![iOS deploy resigned app via Parse](https://github.com/sidiabale/parse4cn1/wiki/res/ParseTestApp-iOS-Deploy-Via-Parse.jpg)

-->

## Compiling and running
You're done! Compile your app (using your own certificates, of course), deploy to a (real) device, send a push notification via the Parse dashboard push console or using [parse4cn1](https://github.com/sidiabale/parse4cn1/wiki/Usage-Examples#sending-pushes) and you should receive it on your device. If not:

  * Review the steps above for possible mistakes
  * Compare your implementation with that in the [parse4cn1 test app](https://github.com/sidiabale/parse4cn1/wiki/Push-Notifications-Reference-Implementation#the-parse4cn1-test-app) (maybe also try compiling and deploying that app which features sending and receiving push notifications).
  * Debug using xcode
  * Check out the troubleshooting and links sections below for more tips

## Troubleshooting
### 1. App installation fails with "no valid 'aps-environment' entitlement string found for application" error

You most likely forgot to enable push entitlements as explained [here](#including-push-entitlements).

### 2. Unable to receive push messages
If you are unable to receive push messages, there are a few troubleshooting steps you can take:

1. Did you enable push entitlements as explained [here](#including-push-entitlements)?
2. Is your installation being created? Check this on the Parse dashboard.
3. If the installation is created, confirm that the installation object has non-empty `deviceToken` and `installationId` fields and that `deviceType=ios`. Moreover, fields `appIdentifier` (=packageName) and `appName` should be filled with expected values from your CN1 app's settings. If any of the above fields is missing, it is most likely the case that you have a typo in one of your build hints or you skipped some steps. Double- and triple-check your work!
4. If these don't help, try googling or asking on the Parse discussion [forum](https://groups.google.com/forum/#!forum/parse-developers) or if you think it's a parse4cn1 issue, create a [ticket](https://github.com/sidiabale/parse4cn1/issues/new) in Github.

## Useful links
 * CN1 build hints: http://www.codenameone.com/advanced-build.html
 * Official Parse iOS Push notification-related resources
   * Tutorial: https://github.com/ParsePlatform/PushTutorial/tree/master/iOS
   * Quick start guide: https://github.com/ParsePlatform/parse-server/wiki/Push#apns-ios
   * iOS guide: http://parseplatform.github.io/docs/ios/guide/#push-notifications
   * Sample code (demo apps): https://github.com/ParsePlatform/PushTutorial
 * iOS documentation
   * App lifecycle: https://developer.apple.com/library/ios/documentation/iPhone/Conceptual/iPhoneOSProgrammingGuide/TheAppLifeCycle/TheAppLifeCycle.html
   * Handling notifications in general: https://developer.apple.com/library/ios/documentation/NetworkingInternet/Conceptual/RemoteNotificationsPG/Chapters/IPhoneOSClientImp.html#//apple_ref/doc/uid/TP40008194-CH103-SW1
 * Relevant FAQ:
   * Error: "no valid 'aps-environment' entitlement string found for application" 
     * https://www.google.nl/webhp?sourceid=chrome-instant&rlz=1C1CHFX_enNL640NL640&ion=1&espv=2&ie=UTF-8#q=no%20valid%20aps-environment%20entitlement%20string%20found%20for%20application
   * Manually signing 
     * http://stackoverflow.com/questions/5681172/bundle-identifier-and-push-certificate-aps-environment-entitlement-error
     * http://stackoverflow.com/questions/15634188/resigning-an-ios-provisioning-profile
     * http://stackoverflow.com/questions/6896029/re-sign-ipa-iphone
   * Device token registration not working
     * http://stackoverflow.com/questions/31116849/parse-com-devicetoken-and-pfinstallation-not-saved
     * http://stackoverflow.com/questions/31181428/parse-installation-table-not-registering-devicetoken