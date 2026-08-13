using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using System;
using CSHTML5;
using APLExtension;
using System.ComponentModel;
using Windows.UI.Xaml.Media;
using Windows.Foundation;
using Windows.UI.Xaml.Input;
using Windows.System;
using Windows.UI.Xaml.Data;
using System.Reflection;
//
namespace APLControls {
    
	public partial class APLDQ_Class : Grid
	{
        public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo { get; set; }
				
		public APLDQ_Class(string instance)
        {
			RunInit(instance);
		}
		
		public APLDQ_Class()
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
