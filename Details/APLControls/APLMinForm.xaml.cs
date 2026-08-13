using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using APLExtension;
//
namespace APLControls {
    public partial class APLMinForm : Button
    {
        public string InstanceName { get; set; }
		public string Id { get; set; }
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }
		
		public APLMinForm(string instance)
        {
			RunInit(instance);
		}
		
		public APLMinForm()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InstanceName = instance;
            InitializeComponent();
			Id = Utils.LinkId(InstanceName);
        }
    }
}