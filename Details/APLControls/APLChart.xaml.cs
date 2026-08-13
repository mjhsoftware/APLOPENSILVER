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
    public partial class APLChart : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
		public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public object PopupParent { get; set; }

		public APLChart()
		{
			RunInit("");
		}

        public APLChart(string instance)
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
        	 string h = @"<div id='mjh_'></div>";
			return h;
        }
       
	    protected override void OnJSInstanceLoaded()
        {   
			this.InstanceLoaded = true;
        }
		
		 public void RenderInit(string model)
        {
			// Render the EJ2 control
			
			Id = Utils.LinkId(InstanceName);
			
			if (0 == model.Length) this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.charts.Chart($0)", Utils.StringToJSON(model));
     		else this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.charts.Chart($0)", Utils.StringToJSON(model));
			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
		}
	
        public void Render()
		{
		}
	}
}