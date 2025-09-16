using BiometricEnroller.ViewModels;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Linq;
using System.ServiceProcess;
using System.Threading.Tasks;
using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Http;
using BiometricEnroller.Stores;
using BiometricEnroller.Interfaces;
using BiometricEnroller.Services;
using System.Net.Http;
using Microsoft.Win32;
using System.Windows.Input;
using System.Reflection;
using System.Runtime.InteropServices;


namespace BiometricEnroller
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private IServiceProvider _serviceProvider;

        public App()
        {
        }

        private void ConfigureServices(ServiceCollection services, string[] startupArgs)
        {
            string token = startupArgs.Length == 0 ? string.Empty : startupArgs[0];
            token = "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiJ9.eyJpc3MiOiJodHRwczpcL1wvb25lLXNwYWNlLmNvLnphIiwiYXVkIjoiaHR0cHM6XC9cL29uZS1zcGFjZS5jby56YSIsImlhdCI6MTY2OTAxODk3MCwiZXhwIjoxNjY5MTA1MzcwLCJzaWQiOiIxMmRmZDVmMS0zNmMxLTQ2ZjctYmI0OC0yNmRhYjZhMmYwNWEiLCJlbnJscnVpZCI6IjI0MWQwMGQwLTY1ZTMtNDgyYy1iMTA2LTgwNTE3YzAyNTkyMiIsImVucmxlZXVpZCI6IjI0MWQwMGQwLTY1ZTMtNDgyYy1iMTA2LTgwNTE3YzAyNTkyMiJ9.Lnhikne5uvsALp99-8n2zpBb6seOEgGVjnMrmItVRcp5huNulwXak0HxPiuA2dlPC2s95SBWr6zIylbqWb2BVPsom8716b1-YCxfuqie_PfoRTQcDm6zzwznxop_Rks5M0XXVFPcfL77IMyYR96rk6hnITVN9YcQD77Ltt4x7hvjCzPxKJDyXx-fSuPK71h2t32lhl1AIzTX40vPPCTm0eBiYY4HwBz_Xe_TyEPSiA4AcBq8mw8aYaE0FSpSsGJK8d-5Li8KcrO_fbuBCDE-p7nQ-0qAgti5TTSCoOrGOqXrv4_sVV11i7gt0I_Biv__hjCmng9GM_HNRpc3kMCjrA";

            //services.Add
            services.AddHttpClient("AuthService", httpClient =>
            {
                httpClient.BaseAddress = new Uri("http://localhost:8080/api/v1/biometrics/fingerprint/");
                httpClient.DefaultRequestHeaders.Add("Service-Authorization", token);
            });
            // "eyJ0eXAiOiJKV1QiLCJhbGciOiJSUzI1NiJ9.eyJpc3MiOiJodHRwczpcL1wvb25lLXNwYWNlLmNvLnphIiwiYXVkIjoiaHR0cHM6XC9cL29uZS1zcGFjZS5jby56YSIsImlhdCI6MTY2MzA3MTg2MywiZXhwIjoxNjYzMTU4MjYzLCJzaWQiOiIxMmRmZDVmMS0zNmMxLTQ2ZjctYmI0OC0yNmRhYjZhMmYwNWEiLCJlbnJscnVpZCI6IjI0MWQwMGQwLTY1ZTMtNDgyYy1iMTA2LTgwNTE3YzAyNTkyMiIsImVucmxlZXVpZCI6IjI0MWQwMGQwLTY1ZTMtNDgyYy1iMTA2LTgwNTE3YzAyNTkyMiJ9.fMcA4QUA9VCMHJAXtkXXBfrtjPYXcLuQ_KNUW5i2oEexS5tPtsG5i_7o_2TIcJReW3kkRDyHAXqlOPGPh_DjCKaAgjLSFn2xNrMCxW_c4l26GeI3wXaaYjkFxdtY7wiwZ1Ew5HZPSAuK7kiWaPxhSBXMlwrv2R6i8v1M4agv67CeSxCfGwNGF0_CfRNVH8-x9dzmOe5uUzi_zfjosEx9l7uAvp8yEcscikjDrC9_tE733ZC0x7gU-eY8jilxhR-Qsz7fK9T2vXMsJJFU-9Y-sDrZSawBPgqhzSUWejTZLkEsGS9cNxe3uK8ZSqaAuLXcJ3gJRlHJWrNjQSueA7Unww"
            services.AddSingleton<IBiometricRepo, BiometricRepo>();
            services.AddSingleton<IWindowService, WindowService>();
            services.AddSingleton<NavigationStore>();
            services.AddSingleton<MainWindow>();
        }

        protected override void OnStartup(StartupEventArgs e)
        {
            ServiceCollection services = new ServiceCollection();
            // get token from startup args
            ConfigureServices(services, e.Args);
            _serviceProvider = services.BuildServiceProvider();

            MainWindow = _serviceProvider.GetService<MainWindow>();
            MainWindow.Show(); ;

            base.OnStartup(e);
        }
    }
}
