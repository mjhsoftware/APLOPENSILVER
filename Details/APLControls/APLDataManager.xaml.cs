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
    public partial class APLDataManager : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public object Query { get; set; }
		
        public bool InstanceRendered { get; set; } = false;

        public APLDataManager(string instance)
        {
            RunInit(instance);
        }

        public APLDataManager()
        {
            RunInit("");
        }
        public void RunInit(string instance)
        {
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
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
        }

        public void Render()
        {
        }

    }
}
