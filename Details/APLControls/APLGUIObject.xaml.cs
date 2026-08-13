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
    public partial class APLGUIObject : ContentControl
    {
		public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		       
		public APLGUIObject(string instance)
        {
				RunInit(instance);
		}
		
		public APLGUIObject()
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
