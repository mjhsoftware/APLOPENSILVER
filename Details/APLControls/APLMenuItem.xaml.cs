using System;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;
//
namespace APLControls
{
    public partial class APLMenuItem : StackPanel
    {
        public bool InstanceLoaded { get; set; } = true;
		public string InstanceName { get; set; }
		public string Id {get; set; }
        
        public string APLStyle { get; set; } = "";   //
        public string APLDataInstance { get; set; } = "";
        public string APLClassInstance { get; set; } = "";
		
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }
		
		public StackPanel Menus { get; set; }                           // Holds menu structures APLMenu and APLMenuItems
        
		public APLMenuItem(string instance)
		{
			RunInit(instance);
		}
		
        public APLMenuItem()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
			Menus = new StackPanel();
            InitializeComponent();
        }
    }
}
