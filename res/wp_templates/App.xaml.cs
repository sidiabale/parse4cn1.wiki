using System; 
using System.Diagnostics;
using System.Resources;
using System.Windows;
using System.Windows.Markup;
using System.Windows.Navigation;
using Microsoft.Phone.Controls;
using Microsoft.Phone.Shell;
using Main.Resources;
using Parse; /* [parse4cn1] 
              * Install the Parse package via NuGet. Make sure you have the 
              * latest version of NuGet, cf. https://parse.com/questions/windows-phone-8-nuget-package-error
              */
using com.parse4cn1.nativeinterface;

namespace Main{
    public partial class App : Application
    {
        public static PhoneApplicationFrame RootFrame { get; private set; }
        public App()
        {
            UnhandledException += Application_UnhandledException;

            // [parse4cn1] begin
            // Initialize and create installation as early as possible to increase the 
            // chance that the installation ID is already available the first time the app queries for it
            // (since saving the installation occurs asynchronously, we can't guarantee that it always 
            // happens before the CN1 app's start() method is invoked, where typically the installation
            // would be required). It's up to the CN1 app to decide how to respond if the ID is not yet ready
            // e.g. by polling.
            try
            {
                ParseClient.Initialize("<your parse app id>", "<your parse .NET key NOT client or REST api key!>");
                this.Startup += async (sender, args) => {
                    // Track both regular and push app opens
                    ParseAnalytics.TrackAppOpenedAsync(RootFrame);
                    
                    // Create and/or save an installation. A Parse installation identifies
					// an installation of your app on a given Windows Phone device.
                    var installation = ParseInstallation.CurrentInstallation;
                    await installation.SaveAsync();
					
					// Notify parse4cn1 of your installation. This is necessary since CN1 native code is not 
					// yet supported on Windows Phone so the app cannot request for the InstallationId when it needs it.
                    com.parse4cn1.ParseInstallation.setInstallationId(global::com.codename1.impl.SilverlightImplementation.toJava(ParseInstallation.CurrentInstallation.InstallationId.ToString()));
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine("An exception occurred while initializing Parse!!! Error: " + ex);
            }
            // [parse4cn1] end

            InitializeComponent();
            InitializePhoneApplication();
            InitializeLanguage();
            if (Debugger.IsAttached)
            {
                Application.Current.Host.Settings.EnableFrameRateCounter = true;
                PhoneApplicationService.Current.UserIdleDetectionMode = IdleDetectionMode.Disabled;
            }
        }
        private void Application_Launching(object sender, LaunchingEventArgs e) {
        }
        private void Application_Activated(object sender, ActivatedEventArgs e) {
        }
        private void Application_Deactivated(object sender, DeactivatedEventArgs e) {
        }
        private void Application_Closing(object sender, ClosingEventArgs e) {
        }
        private void RootFrame_NavigationFailed(object sender, NavigationFailedEventArgs e) {
            if (Debugger.IsAttached) {
                Debugger.Break();
            }
        }
        private void Application_UnhandledException(object sender, ApplicationUnhandledExceptionEventArgs e) {
            if (Debugger.IsAttached) {
                Debugger.Break();
            }
        }
        #region Phone application initialization
        private bool phoneApplicationInitialized = false;
        private void InitializePhoneApplication() {
            if (phoneApplicationInitialized)
                return;
            RootFrame = new PhoneApplicationFrame();
            RootFrame.Navigated += CompleteInitializePhoneApplication;
            RootFrame.NavigationFailed += RootFrame_NavigationFailed;
            RootFrame.Navigated += CheckForResetNavigation;
            phoneApplicationInitialized = true;
        }
        private void CompleteInitializePhoneApplication(object sender, NavigationEventArgs e) {
            if (RootVisual != RootFrame)
                RootVisual = RootFrame;
            RootFrame.Navigated -= CompleteInitializePhoneApplication;
        }
        private void CheckForResetNavigation(object sender, NavigationEventArgs e) {
            if (e.NavigationMode == NavigationMode.Reset)
                RootFrame.Navigated += ClearBackStackAfterReset;
        }
        private void ClearBackStackAfterReset(object sender, NavigationEventArgs e) {
            RootFrame.Navigated -= ClearBackStackAfterReset;
            if (e.NavigationMode != NavigationMode.New && e.NavigationMode != NavigationMode.Refresh)
                return;
            while (RootFrame.RemoveBackEntry() != null){
                ; 
            }
        }
        #endregion
        private void InitializeLanguage() {
            try {
                RootFrame.Language = XmlLanguage.GetLanguage(AppResources.ResourceLanguage);
                FlowDirection flow = (FlowDirection)Enum.Parse(typeof(FlowDirection), AppResources.ResourceFlowDirection);
                RootFrame.FlowDirection = flow;
            }
            catch {
                if (Debugger.IsAttached) {
                    Debugger.Break();
                }
                throw;
            }
        }
    }
}
