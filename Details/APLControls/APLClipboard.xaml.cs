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
    public partial class APLClipboard : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
		public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo  { get; set; } = "";

		public APLClipboard()
		{
			RunInit("");
		}

        public APLClipboard(string instance)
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
			string h = @"<input id='mjh_'></input>";
			return h;
        }
       
	    protected override void OnJSInstanceLoaded()
        {   
			this.InstanceLoaded = true;
        }
		
		 public void RenderInit(string model)
        {
			Id = Utils.LinkId(InstanceName);
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript("document.getElementById($0)", Id);
		}
	
		public void Render()
		{
		}
	}
}