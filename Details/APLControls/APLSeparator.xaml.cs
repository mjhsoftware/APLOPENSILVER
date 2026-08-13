using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;
//
namespace APLControls
{
    public partial class APLSeparator : StackPanel
    {
        public bool InstanceLoaded { get; set; } = true;
   	    public string InstanceName { get; set; }
		public string Id {get; set; }
		
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }
		
        public APLSeparator()
        {
			RunInit("");
		}
		
		public APLSeparator(string instance)
        {
			RunInit(instance);
		}
		
		public void RunInit(string instance)
        {
            InitializeComponent();
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
        }
	}
}	