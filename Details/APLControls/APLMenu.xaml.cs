using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;
//
namespace APLControls
{
    public partial class APLMenu : StackPanel 
	{
		public bool InstanceLoaded { get; set; } = true;
		public string InstanceName { get; set; }
		public string Id {get; set; }
		public string SerialNo { get; set; }
		public StackPanel Menus { get; set; } 
		public object PopupParent { get; set; }		
        
		 public APLMenu()
		{
			RunInit("");
		}

        public APLMenu(string instance)
        {
            RunInit(instance);
        }

        public void RunInit(string instance) {

            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
			Menus = new StackPanel();
            InitializeComponent();
        }
    }
}
