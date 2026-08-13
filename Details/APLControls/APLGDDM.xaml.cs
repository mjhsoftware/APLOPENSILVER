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
    public partial class APLGDDM : Grid
    {
        public string InstanceName { get; set; }
		public string Id { get; set; }
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }

        public APLGDDM(string instance)
        {
			RunInit(instance);
		}
		
		public APLGDDM()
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
