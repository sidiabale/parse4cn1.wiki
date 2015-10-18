using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using Main.Resources;
using System.Windows.Shapes;
using System.Windows.Media;
// [parse4cn1] begin
// Install the Parse and JSON.Net packages via NuGet. Make sure you have the 
// latest version of NuGet, cf. https://parse.com/questions/windows-phone-8-nuget-package-error
// Note: You can use another JSON library if desired.
using Parse; 
using Newtonsoft.Json;
// [parse4cn1] end;


namespace Main
{
    public partial class MainPage : PhoneApplicationPage
    {
    public static String BUILD_KEY = "dcd419e6-8be5-425b-838e-de03151a1bb7";
    public static String PACKAGE_NAME = "your.package.name";
    public static String BUILT_BY_USER = "youremail@service.com";
    public static String APP_NAME = "Main";
    public static String APP_VERSION = "1.0";
        private Main instance;

        // Constructor
        public MainPage()
        {
            // [parse4cn1] begin
            ParsePush.ParsePushNotificationReceived += (sender, args) => {
                // As far as I can tell from the documentation and tests, this only occcurs
                // when the app is in the foreground. 
                // See: https://msdn.microsoft.com/en-us/library/windows/apps/jj662938(v=vs.105).aspx 
                // and step 10 here https://msdn.microsoft.com/en-us/library/windows/apps/hh202967(v=vs.105).aspx
                // If the app is in the background or not running 
                // at all, a toast message is added to the status bar.
                // If the above does not hold, detecting app state and calling the proper handler should
                // also be quite straightforward.
                // For app lifecycle and event see: https://msdn.microsoft.com/en-us/library/windows/apps/ff817008(v=vs.105).aspx
                var strPayload = args.StringPayload;

                if (!com.parse4cn1.ParsePush.handlePushReceivedForeground(global::com.codename1.impl.SilverlightImplementation.toJava(strPayload)))
                {
                    // When message is not handled, a reasonable 'do something' behavior is to show a message box
                    // if the data has an alert (message to be shown) and/or title field (value to be displayed in notification)
                    // see: https://parse.com/docs/dotnet/guide#push-notifications-sending-options
                    var payload = args.Payload;
                    object title;
                    if (!payload.TryGetValue("title", out title))
                    {
                        title = "Remote notification received";
                    }
                    object alert;
                    if (!payload.TryGetValue("alert", out alert))
                    {
                        alert = "";
                    }
                    MessageBox.Show(alert as string, title as string, MessageBoxButton.OK);
                }
            };
            // [parse4cn1] end

            InitializeComponent();
            Loaded += delegate {
                if (instance == null) {
                    com.codename1.impl.SilverlightImplementation.setCanvas(this, LayoutRoot);
                    com.codename1.ui.Display.init(null);
                    com.codename1.ui.Display disp = (com.codename1.ui.Display)com.codename1.ui.Display.getInstance();
                    disp.setProperty(global::com.codename1.impl.SilverlightImplementation.toJava("package_name"), global::com.codename1.impl.SilverlightImplementation.toJava(PACKAGE_NAME));
                    disp.setProperty(global::com.codename1.impl.SilverlightImplementation.toJava("built_by_user"), global::com.codename1.impl.SilverlightImplementation.toJava(BUILT_BY_USER));
                    disp.setProperty(global::com.codename1.impl.SilverlightImplementation.toJava("build_key"), global::com.codename1.impl.SilverlightImplementation.toJava(BUILD_KEY));
                    disp.setProperty(global::com.codename1.impl.SilverlightImplementation.toJava("AppName"), global::com.codename1.impl.SilverlightImplementation.toJava(APP_NAME));
                    disp.setProperty(global::com.codename1.impl.SilverlightImplementation.toJava("AppVersion"), global::com.codename1.impl.SilverlightImplementation.toJava(APP_VERSION));
                    instance = new Main();
                    instance.start();
                    PhoneApplicationService.Current.Activated += Current_Activated;
                    PhoneApplicationService.Current.Deactivated += Current_Deactivated;

                    bool firstTime = com.codename1.io.Preferences.get(global::com.codename1.impl.SilverlightImplementation.toJava("cn1_first_time_req"), true);
                    if (firstTime)
                    {
                        com.codename1.io.Preferences.set(global::com.codename1.impl.SilverlightImplementation.toJava("cn1_first_time_req"), false);
                        Request r = new Request();
                        r.setPost(false);
                        r.setFailSilently(true);
                        r.setUrl(global::com.codename1.impl.SilverlightImplementation.toJava("https://codename-one.appspot.com/registerDeviceServlet"));
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("a"), 
                            global::com.codename1.impl.SilverlightImplementation.toJava("parse4cn1TestApp"));
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("b"),
                            global::com.codename1.impl.SilverlightImplementation.toJava(BUILD_KEY));
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("by"),
                            global::com.codename1.impl.SilverlightImplementation.toJava(BUILT_BY_USER));
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("p"),
                            global::com.codename1.impl.SilverlightImplementation.toJava(PACKAGE_NAME));
                        java.lang.String ver = (java.lang.String)disp.getProperty(
                            com.codename1.impl.SilverlightImplementation.toJava("AppVersion"),
                            com.codename1.impl.SilverlightImplementation.toJava("1.0"));
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("v"), ver);
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("pl"), (java.lang.String)disp.getPlatformName());
                        r.addArgument(global::com.codename1.impl.SilverlightImplementation.toJava("u"), global::com.codename1.impl.SilverlightImplementation.toJava(""));
                        com.codename1.io.NetworkManager n = (com.codename1.io.NetworkManager)com.codename1.io.NetworkManager.getInstance();
                        n.addToQueue(r);
                    }
                }
            };
        }

        void Current_Deactivated(object sender, DeactivatedEventArgs e) {
            instance.stop();
        }

        void Current_Activated(object sender, ActivatedEventArgs e) {
            if (!com.codename1.impl.SilverlightImplementation.exitLock) {
                instance.start();
            }
        }

        // [parse4cn1] begin
        protected override void OnNavigatedTo(NavigationEventArgs e)
        {
            var jsonData = ParsePush.PushJson(e);
            if (jsonData != null && jsonData.Count != 0)
            {
                string jsonStr = JsonConvert.SerializeObject(jsonData);
                com.parse4cn1.ParsePush.handlePushOpen(global::com.codename1.impl.SilverlightImplementation.toJava(jsonStr), 
                    false /* From experiments, app is still transiting to the foreground so we don't consider it as being in foreground yet */);
            }
        }
        // [parse4cn1] end

        protected override void OnNavigatedFrom(NavigationEventArgs e) {
            instance.stop();
        }
    }
    public class Request : com.codename1.io.ConnectionRequest
    {
        public Request()
        {
            @this();
        }

        public override void readResponse(global::java.io.InputStream n1)
        {
            java.io.DataInputStream di = new java.io.DataInputStream();
            di.@this(n1);
            long l = di.readLong();
            com.codename1.io.Preferences.set(global::com.codename1.impl.SilverlightImplementation.toJava("DeviceId__$"), l);
        }
    }
}
