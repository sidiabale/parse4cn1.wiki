<!-- START doctoc generated TOC please keep comment here to allow auto update -->
<!-- DON'T EDIT THIS SECTION, INSTEAD RE-RUN doctoc TO UPDATE -->


- [Generating / Updating TOCs](#generating--updating-tocs)

<!-- END doctoc generated TOC please keep comment here to allow auto update -->

This page contains handy tools, utilities, tips and tricks, etc.

# Setting up Push for Android 

Setting up Push notifications via Parse for Android is quite straightforward. parse4cn1 already includes the Parse Android native SDK so all that needs to be done is to configure **your cn1 app** so that it can use this SDK. This is achieved using cn1 build hints.

## Initialize the Parse SDK

The Parse SDK must be initialized. This must occur in an Android [Application](http://developer.android.com/reference/android/app/Application.html) context (not in an activity context). 

> Note: If initialization is done in an activity instead of in the Application class, Push notifications will only be received when the application is running as explained in the answers in [[1]](https://www.parse.com/questions/push-notification-in-android-while-app-closed), [[2]](https://parse.com/questions/cannot-send-push-to-android-after-app-is-closed-until-screen-unlock).

### Create an Application class
* In your cn1 app, go to the `/native/android` directory 
* Create a sub-directory path for `/your/app/package/name` if one does not exist
* Inside `/native/android/your/app/package/name`, create a Java class similar to the one below. Notice that it extends the Android [Application class](http://developer.android.com/reference/android/app/Application.html) and initializes the Parse SDK in the `onCreate` method.

        package your.app.package.name; // TODO: Change to your app's package name!!!
    
        import android.app.Application;
        import com.parse.Parse;
        import com.parse.ParseInstallation;
    
        public class ParseApplication extends Application {
    
            @Override
            public void onCreate() {
                super.onCreate();
                // Parse native SDK should be initialized in the application class 
                // and not in the activity otherwise push notifications will only be received 
                // when the application is running (which is generally undesirable)
    
                Parse.initialize(this, 
                    "<Your Parse App ApplicationID>",
                    "<Your Parse App ClientKey");
            
                // Creates a unique installation representing the given device
                // and persists it to the Parse backend. 
                // Without an installation, a device cannot be targeted for push notifications        
                ParseInstallation.getCurrentInstallation().saveInBackground();
            }
        }

### Specify your Application class in the AndroidManifest.xml
Android needs to know about your custom application class. This can be realized using the `android.xapplication_attr` cn1 build hint with value `android:name="your.app.package.name.ApplicationClassName"` where ApplicationClassName is the name of the Application class you created in the previous step.



## Set up push notifications

For push notifications to work, a push service, broadcast receivers and certain permissions are needed as explained in the [Parse Android Quick Start](https://parse.com/apps/quickstart#parse_push/android/native/existing). These are already provided by the Parse SDK and only need to be specified in your cn1 app's AndroidManifest.xml via cn1 build hints

### (Optional) Create a PushBroadcastReceiver
TODO

### Set up the Push service

Register the push service and broadcast receivers by adding the following to the `android.xapplication` build hint

    <service android:name="com.parse.PushService" />
    
    <receiver android:name="com.parse.ParseBroadcastReceiver">
      <intent-filter>
        <action android:name="android.intent.action.BOOT_COMPLETED" />
        <action android:name="android.intent.action.USER_PRESENT" />
      </intent-filter>
    </receiver>
    
    <!--
         IMPORTANT: Note that if you created a custom ParsePushBroadcastReceiver 
         as described above, make sure you change the value of the android:name atrribute below to 
         "your.app.package.name.PushBroadcastReceiverName"
	-->
    <receiver android:name="com.parse.ParsePushBroadcastReceiver"
    android:exported="false">
      <intent-filter>
        <action android:name="com.parse.push.intent.RECEIVE" />
        <action android:name="com.parse.push.intent.DELETE" />
        <action android:name="com.parse.push.intent.OPEN" />
      </intent-filter>
    </receiver>
    
    <receiver android:name="com.parse.GcmBroadcastReceiver"
    android:permission="com.google.android.c2dm.permission.SEND">
      <intent-filter>
        <action android:name="com.google.android.c2dm.intent.RECEIVE" />
        <action android:name="com.google.android.c2dm.intent.REGISTRATION" />
        <!--
         IMPORTANT: Change "your.app.package.name" to match your app's package name.
		-->
        <category android:name="your.app.package.name" />
      </intent-filter>
    </receiver>

### Set the required permissions

Add the following permissions required for Parse push to the AndroidManifest.xml via the  `android.xpermissions` build hint

    <uses-permission android:name="android.permission.INTERNET" />
    <uses-permission android:name="android.permission.ACCESS_NETWORK_STATE" />
    <uses-permission android:name="android.permission.WAKE_LOCK" />
    <uses-permission android:name="android.permission.VIBRATE" />
    <uses-permission android:name="android.permission.RECEIVE_BOOT_COMPLETED" />
    <uses-permission android:name="android.permission.GET_ACCOUNTS" />
    <uses-permission android:name="com.google.android.c2dm.permission.RECEIVE" />
    <!--
      IMPORTANT: Change "your.app.package.name" in the lines below
      to match your app's package name.
    -->
    <permission android:protectionLevel="signature"
        android:name="your.app.package.name.permission.C2D_MESSAGE" />
    <uses-permission android:name="your.app.package.name.permission.C2D_MESSAGE" />

## Compile and run
You're done. Compile your app, deploy to a (real) device, [send a push notification](https://parse.com/docs/android/guide#push-notifications-sending-pushes) and you should receive it on your device. If not:

  * Review the steps above for possible mistakes
  * Compare your implementation with that in the [parse4cn1 test app](https://github.com/sidiabale/parse4cn1/tree/master/test/CN1TestApp) (maybe also try compiling and deploying that app which features sending and receiving push notifications)
  * Debug via adb to see the device logging which might contain useful information
  * Check out the links below for more details

## Useful links
 * CN1 build hints: http://www.codenameone.com/advanced-build.html
 * Official Parse Android Push notification-related resources
   * Tutorial: https://parse.com/tutorials/android-push-notifications
   * Android guide: https://parse.com/docs/android/guide#push-notifications
   * Sample code (demo apps): https://github.com/ParsePlatform/PushTutorial
 * Relevant FAQ:
   * https://www.parse.com/questions/push-notification-in-android-while-app-closed
   * https://www.parse.com/questions/problem-with-push-notification-where-android-apps-force-stop