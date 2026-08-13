using System;
using MJHSoftware.Common;
using TypeScriptDefinitionsSupport;
using System.Collections.ObjectModel;
using CSHTML5;
using ToJavaScriptObjectExtender;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;

namespace APLControls
{
    public partial class APLFont : StackPanel
    {
		public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }
       
		public APLFont(string instance)
        {
				RunInit(instance);
		}
		
		public APLFont()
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
