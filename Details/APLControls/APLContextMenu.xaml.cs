using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using MJHSoftware.Common;
using TypeScriptDefinitionsSupport;
using System.Collections.ObjectModel;
using CSHTML5;
using ToJavaScriptObjectExtender;
using System.Collections.Generic;
using APLExtension;
//
namespace APLControls
{
    public partial class APLContextMenu : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }

     	public Dictionary<string, APLMenuItem> MenuIds { get; set; }    // String Id , MenuItem object
		public StackPanel Menus { get; set; }                           // Holds menu structures APLMenu and APLMenuItems
		public object PopupParent { get; set; }
		
		public APLContextMenu(string instance)
        {
			RunInit(instance);
        }
		public APLContextMenu()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InstanceName = instance;
            InitializeComponent();

            MenuIds = new Dictionary<string,APLMenuItem>();
			Menus = new StackPanel();
	    }
		
		protected override string InitializeHtml()
        {
        	return "<ul id='mjh_'></ul>";
		}
       
	    protected override void OnJSInstanceLoaded()
        {
 	        this.InstanceLoaded = true;
		}		

        public void RenderInit(string model, object parent)
        {
         // Render the EJ2control

			Id = Utils.LinkId(InstanceName);
			
			if (0 == model.Length) model = "{ \"width\": \"100%\", \"cssClass\": \"mjhmenu\", \"items\": [] }";
           
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.navigations.ContextMenu($0, '#' + $1);", Utils.StringToJSON(model), Id);
			Interop.ExecuteJavaScript("$0.target = $1", this.UnderlyingJSInstance, parent);	
        }
				
		public void Render()
		{
		}
    }
}
