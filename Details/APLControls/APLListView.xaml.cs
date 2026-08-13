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
    public partial class APLListView : StackPanel
    {
		public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public object PopupParent { get; set; }
		public object ListElement { get; set; }
		public object ListScroll { get; set; }
		
		public Dictionary<string, object> Views;
       
	    public object UnderlyingJSInstance {get; set; }
	   
		public APLListView(string instance)
        {
				RunInit(instance);
		}
		
		public APLListView()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
           InitializeComponent();
           InstanceName = instance;
		   Id = Utils.LinkId(InstanceName);
		}
		
		public void RenderInit(string model)
        {		
		}
		
		public void Render()
        {		
		}
	}
}
