using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using System.Reflection;
using Windows.UI.Xaml.Data;
using APLExtension;
using CSHTML5;
using TypeScriptDefinitionsSupport;
using MJHSoftware.Common;
using ToJavaScriptObjectExtender;
using Windows.UI.Input;
using Windows.UI.Xaml.Input;
using Windows.Foundation;
using System.Collections.Generic;
//
namespace APLControls
{
    public partial class APLRibbon : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
 	    public string InstanceName { get; set;}
		public string Id {get; set; }
		
	    public List<object> Children;
		
		public APLRibbon()
        {
            RunInit("");
	    }

        public APLRibbon(string instance)
        {
            RunInit(instance);
	    }

        public void RunInit(string instance)
        {
            InstanceName = instance;
			
			InitializeComponent();
            
        }
        
        protected override string InitializeHtml()
        {
			return @"<div id='mjh_' />";
        }

        public void RenderInit(double height, double width)
		{
		
			Id = Utils.LinkId(InstanceName);
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.ribbon.Ribbon(
																    { tabs: [
																			   {
																				    header: 'Home'
											                                    }
                                                                            ], created: $0})", (Action) OnCreated);
		
			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
		}
		
		public void OnCreated() 
		{
			object rib = Interop.ExecuteJavaScript("document.getElementById($0)", Id + "_tab");
			Interop.ExecuteJavaScript("$0.style.backgroundColor = $1", rib, "lightblue");
			Interop.ExecuteJavaScript("$0.children[0].style.display = 'none'", rib);
			
			this.InstanceLoaded = true;
			APLC.SetAfterCreate(this);
		}		
		
		public void Render()
        {
		}
    }
}
