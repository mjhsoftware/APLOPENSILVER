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
    public partial class APLProgressBar : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id {get; set; }
		public object IdObj {get; set; }
		
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		
        public bool InstanceRendered { get; set; } = false;

        public APLProgressBar(string instance)
        {
            RunInit(instance);
        }

        public APLProgressBar()
        {
            RunInit("");
        }
        public void RunInit(string instance)
        {
            InstanceName = instance;
            InitializeComponent();
        }

        protected override string InitializeHtml()
        {
            return "<div id='mjh_' ></div>";
        }

        protected override void OnJSInstanceLoaded()
        {
            this.InstanceLoaded = true;
        }

        public void RenderInit(Double Height)
        {
            //    Render the EJ2control
			
			Id = Utils.LinkId(InstanceName);
            string orientation; 
            if (APLStyle == "Vert") orientation = "Vertical";			
			else                 	orientation = "Horizontal"; 
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.progressbar.ProgressBar(
								         { height: $0, trackThickness: $1, progressThickness: $1, width: $2, value: $3
										  ,orientation : $4, trackColor: '#ffffff' })", Height.ToString(), Height, Width.ToString(), 0, orientation);
										  
            Interop.ExecuteJavaScript("$0.load = $1", this.UnderlyingJSInstance, (Action<object>)OnCreated);
            Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
	    }

        public void Render()
        {
        }

        public void RefreshMargin(Thickness m)
		{
			Interop.ExecuteJavaScript("$0.style = 'margin-left: ' + $1 + 'px; margin-right: 0px;'", IdObj, m.Left);
			Interop.ExecuteJavaScript("$0.parentElement.style = 'margin-top: ' + $1 + 'px ; margin-bottom: 0px;' ", IdObj, m.Top);
		}	
		
		public void OnCreated(object arg)
        {
            IdObj = Interop.ExecuteJavaScript("document.getElementById($0).parentElement", Id);
			this.InstanceLoaded = true;
	
			APLC.SetAfterCreate(this);
	    }
    }
}
