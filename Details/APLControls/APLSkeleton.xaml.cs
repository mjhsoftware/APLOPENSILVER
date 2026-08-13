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
    public partial class APLSkeleton : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id {get; set; }

        public bool InstanceRendered { get; set; } = false;

        public APLSkeleton(string instance)
        {
            RunInit(instance);
        }

        public APLSkeleton()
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
			
			object content;
			object sbdiv;
			object aside = Interop.ExecuteJavaScript("document.getElementById($0)", Id);
			if (0 == parent.Length)
            {
                Grid g = (Grid)APL.GetObjectByName("QWCGrid");
                content = Interop.GetDiv(g);
                sbdiv = Interop.GetDiv(this);
            }
            else
            {
                string type = APL.GetClassByName(parent);
				sbdiv = Interop.GetDiv(this);
                if (type == "qwcForm_Data")
                {
                    APLForm afm = (APLForm)APL.GetParentObject(parent);
                    var formobj = CSHTML5.Interop.GetDiv(afm);
                    content = Interop.ExecuteJavaScript("$0.querySelector(\"[dataid='FormContentPresenter']\")", formobj);
                }
                else if (type == "qwcSubForm_Data")
                {
                    APLForm afm = (APLForm)APL.GetParentObject(parent);
					var formobj = CSHTML5.Interop.GetDiv(afm);
                    content = Interop.ExecuteJavaScript("$0.querySelector(\"[dataid='FormContentPresenter']\")", formobj);
                }
                else if (type == "qwcGroup_Data")
                {
                    APLGroup par = (APLGroup)APL.GetParentObject(parent);
					Grid g = (Grid) par.Children[5];
                    content = Interop.GetDiv(g);
		        } else 
				{
					content = null;
				}	
		    }
			
            string contentname = "content_" + parent;
			contentname = contentname.Replace(".", "$");
            this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.notifications.Skeleton({ width: '280px', type: 'Over', target: $0 })", "."+contentname);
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
