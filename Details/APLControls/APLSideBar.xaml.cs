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
    public partial class APLSideBar : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }

        public bool InstanceRendered { get; set; } = false;

        public APLSideBar(string instance)
        {
            RunInit(instance);
        }

        public APLSideBar()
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
            return "<aside id='mjh_' ></aside>";
        }

        protected override void OnJSInstanceLoaded()
        {
            this.InstanceLoaded = true;
        }

        public void RenderInit(string parent)
        {
            //    Render the EJ2control
			
			Id = Utils.LinkId(InstanceName);

	        this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.navigations.Sidebar({ width: '280px', type: 'Over'})");
           
  		    string id2 = InstanceName.Replace(".","-");
			Interop.ExecuteJavaScript("$0.target = document.getElementById('mjh_2_' + $1)", this.UnderlyingJSInstance, id2);
			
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
