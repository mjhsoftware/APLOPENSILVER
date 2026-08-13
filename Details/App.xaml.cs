using APLControls;
using APLExtension;
using DataBinding;
using System;
using CSHTML5;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.Foundation;
namespace QWC
{
    public sealed partial class App : Application
    {
        APLExtension.DataContextExtension d;
        public App()
        {
            this.InitializeComponent();
            // Enter construction logic here...
            try
            {
                DataBinding.SenderClass a = new DataBinding.SenderClass();
                Application.Current.Resources["SenderClass"] = a;
                Application.Current.Resources["QWC"] = this;
            } catch { }
            var mainPage = new MainPage();
			Interop.ExecuteJavaScript("if (mjh_filesloaded) mjh_filesloaded['page'] = $0", mainPage);
            Window.Current.Content = mainPage;
        }
    }
}
