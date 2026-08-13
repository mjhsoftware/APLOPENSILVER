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
    public partial class APLImageList : StackPanel
    {
		public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		       
		public APLImageList(string instance)
        {
				RunInit(instance);
		}
		
		public APLImageList()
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
