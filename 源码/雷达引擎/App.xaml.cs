using System;
using System.Threading;
using System.Windows;
using System.Windows.Threading;

namespace 雷达引擎
{
    /// <summary>
    /// 应用入口。
    /// 恢复依据：反编译出的 雷达引擎.App 仅有 InitializeComponent / Main / 构造函数三处，
    /// 即 Visual Studio 生成的 WPF App 样板代码。Main 由 App.xaml（ApplicationDefinition）生成，
    /// 这里只补全局异常处理与单实例保护。
    /// </summary>
    public partial class App : Application
    {
        private static Mutex singleInstance;

        protected override void OnStartup(StartupEventArgs e)
        {
            bool created;
            singleInstance = new Mutex(true, "雷达引擎_SingleInstance", out created);
            if (!created)
            {
                MessageBox.Show("雷达引擎已在运行!", "提示");
                Shutdown();
                return;
            }

            DispatcherUnhandledException += OnUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += OnDomainException;
            base.OnStartup(e);
        }

        private void OnUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            MessageBox.Show(e.Exception.Message, "错误");
            e.Handled = true;
        }

        private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
        {
            MessageBox.Show(Convert.ToString(e.ExceptionObject), "错误");
        }

        protected override void OnExit(ExitEventArgs e)
        {
            if (singleInstance != null)
            {
                singleInstance.Dispose();
                singleInstance = null;
            }

            base.OnExit(e);
        }
    }
}
