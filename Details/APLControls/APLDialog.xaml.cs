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
    public partial class APLDialog : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";

         public APLDialog()
        {
            RunInit("");
        }
       
	    public APLDialog(string instance)
        {
            RunInit(instance);
        }

        public void RunInit(string instance)
        {
            InitializeComponent();
			InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
        }

        protected override string InitializeHtml()
        {
            return "<div id='mjh_' ></div>";
        }

        protected override void OnJSInstanceLoaded()
        {
            this.InstanceLoaded = true;
        }

        public void RenderInit(string model)
        {
            //    Render the EJ2control
			
			Id = Utils.LinkId(InstanceName);
			
			if (0 == model.Length) this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.popups.Dialog({})");
			else this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.popups.Dialog($0)", Utils.StringToJSON(model));
		
            string id2 = InstanceName.Replace(".","-");
			Interop.ExecuteJavaScript("$0.target = document.getElementById('mjh_2_' + $1)", this.UnderlyingJSInstance, id2);
			
			Interop.ExecuteJavaScript("$0.created = $1", this.UnderlyingJSInstance, (Action<object>)OnCreated);
			Interop.ExecuteJavaScript("$0.open = $1", this.UnderlyingJSInstance, (Action<object>)OnOpen);
            Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
	    }

        public void Render()
        {
        }

        public void OnCreated(object arg)
        {
            this.InstanceLoaded = true;
            APLC.SetAfterCreate(this);
			
			int no = (int) Interop.ExecuteJavaScript("$0.buttons.length", this.UnderlyingJSInstance);
			for (int i=0; i < no; i++)
			    Interop.ExecuteJavaScript("$0.buttons[$1].click = $2", this.UnderlyingJSInstance, i, (Action<object>)OnClick);
			
			Interop.ExecuteJavaScript("$0.target.parentElement.style.marginTop = '0px'", this.UnderlyingJSInstance);
			Interop.ExecuteJavaScript("$0.target.parentElement.style.marginLeft = '0px'", this.UnderlyingJSInstance);
        }
		
		public void OnOpen(object args)
		{
			//Preventing the default dialog focus
			Interop.ExecuteJavaScript("$0.preventFocus = true", args);
		}
		
		public void OnClick(object args)
        {
            // Empty definition to allow compilation
            // Actual MsgBox_Style_Object.cs for real definition
        }
  	}
}
        