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
    public partial class APLDocumentEditor : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }

        public bool InstanceRendered { get; set; } = false;

        public APLDocumentEditor(string instance)
        {
            RunInit(instance);
        }

        public APLDocumentEditor()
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

        public void RenderInit(string parent)
        {
            //    Render the EJ2control
			
			Id = Utils.LinkId(InstanceName);
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.documenteditor.DocumentEditor({})");
            Interop.ExecuteJavaScript("$0.created = $1", this.UnderlyingJSInstance, (Action<object>)OnCreated);
            Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
	    }

        public void Render()
        {
        }

        public void OnCreated(object arg)
        {
            this.InstanceLoaded = true;
            APLC.SetAfterCreate(this);
        }
    }
}
