using System;
using System.Collections.ObjectModel;
using CSHTML5;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;
//
namespace APLControls
{
    public partial class APLStatusBar : StackPanel
    {
        public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }

        public APLStatusBar(string instance)
        {
			RunInit(instance);
		}
		
		public APLStatusBar()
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
