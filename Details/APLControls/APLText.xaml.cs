using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using MJHSoftware.Common;
using TypeScriptDefinitionsSupport;
using System.Collections.ObjectModel;
using CSHTML5;
using ToJavaScriptObjectExtender;
using System.Collections.Generic;
using APLExtension;
//
namespace APLControls
{
    public partial class APLText : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;

		public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }

		public APLText()
		{
			RunInit("");
		}

        public APLText(string instance)
        {
			RunInit(instance);
        }

		public void RunInit(string instance) 
		{
			InitializeComponent();
			InstanceName = instance;
		}
		
		protected override string InitializeHtml()
        {
			string h = @"<div id='mjh_' ></div>";
			return h;
        }
       
	    protected override void OnJSInstanceLoaded()
        {   
			this.InstanceLoaded = true;
        }
		
		 public void RenderInit()
        {

			Id = Utils.LinkId(InstanceName);
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript("document.getElementById($0)", Id);
		}
    
        public void Render()
		{
		}
	}
}