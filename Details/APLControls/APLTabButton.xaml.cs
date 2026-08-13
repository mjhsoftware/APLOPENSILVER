using System;
using System.Collections.ObjectModel;
using CSHTML5;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Data;
using APLExtension;
using Windows.System;
using System.Reflection;
//
namespace APLControls
{
    public partial class APLTabButton : Border
    {
        public string InstanceName { get; set; }
		public string Id {get; set; }
	    public string SerialNo { get; set; }
		public object PopupParent { get; set; }

        public APLTabButton(string instance)
        {
			RunInit(instance);
		}
		
		public APLTabButton()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InitializeComponent();
            InstanceName = instance;
			
			Id = Utils.LinkId(InstanceName);
		}
	}
}	