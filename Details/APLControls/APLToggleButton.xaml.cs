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
using Windows.UI.Xaml.Controls.Primitives;
//
namespace APLControls
{
    public partial class APLToggleButton : ToggleButton
    {
        public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public object PopupParent { get; set; }

        public APLToggleButton(string instance)
        {
			RunInit(instance);
		}
		
		public APLToggleButton()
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