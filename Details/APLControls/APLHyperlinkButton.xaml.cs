using System;
using System.Collections.ObjectModel;
using CSHTML5;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Data;
using APLExtension;
using Windows.System;
using System.Reflection;
//
namespace APLControls
{
    public partial class APLHyperlinkButton : HyperlinkButton
    {
        public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public string GridText { get; set; } = "";
		public bool InGrid { get; set; } = false;
		public object PopupParent { get; set; }
		
        public APLHyperlinkButton(string instance)
        {
			RunInit(instance);
		}
		
		public APLHyperlinkButton()
		{
			RunInit("");
		}
	
		public void RunInit(string instance)
        {
            InitializeComponent();
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
		}
	}
}	