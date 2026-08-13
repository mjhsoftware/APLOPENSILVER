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
    public partial class APLRadioButton : StackPanel
    {
        public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public string GridText { get; set; } = "";
		public bool InGrid { get; set; } = false;
		public object PopupParent { get; set; }

        public APLRadioButton(string instance)
        {
			RunInit(instance);
		}	
			
		public APLRadioButton()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InitializeComponent();
            
	//		if ("" == instance || null == instance) InstanceName = instance;
			 
			 InstanceName = instance;
			 
			Id = Utils.LinkId(InstanceName);
	    }
	}
}
