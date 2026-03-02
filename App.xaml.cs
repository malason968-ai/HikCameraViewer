

using Prism.Ioc;
using System.Windows;
using MessagePipe;
using Prism.Regions;
using Prism.DryIoc;
using Microsoft.Extensions.DependencyInjection;
using System.Threading;
using System;
using HikCamera;

namespace Simbo.ToolBox.HikCamera
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : PrismApplication
    {
        private Mutex mutex;

        protected override Window CreateShell()
        {
            var win = Container.Resolve<MainWindow>();
            return win;
        }

        protected override void RegisterTypes(IContainerRegistry containerRegistry)
        {
            //containerRegistry.RegisterServices(services =>
            //{
            //    services.AddMessagePipe().
            //    AddUdpInterprocess("127.0.0.1", 3216, options =>
            //    {
            //        options.InstanceLifetime = InstanceLifetime.Singleton;
            //    });
            //});

            containerRegistry.Register<MainWindow>();
        }
        protected override async void OnStartup(StartupEventArgs e)
        {
            //必须有个Window 不然会自动关闭进程
            ShutdownMode = ShutdownMode.OnExplicitShutdown;
            mutex = new Mutex(true, "HikCameraViewer", out var createdNew);

            if (!createdNew)
            {
                Current.MainWindow.Activate();
                return;
            }

            base.OnStartup(e);            
        }
    }

}
