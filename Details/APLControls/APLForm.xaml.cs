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
    
	public partial class APLForm : ChildWindow
	{
        public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo { get; set; }
		public object PopupParent { get; set; }
		
		public APLForm(string instance)
        {
			RunInit(instance);
		}
		
		public APLForm()
        {
			RunInit("");
		}

        // give yourself an access to one of the two following properties:
        private UIElement MJH_contentRoot;
        private TranslateTransform MJH_transform;
        private UIElement MJH_title;
        private bool dragable = true; 
        protected override void OnApplyTemplate()
        {
            base.OnApplyTemplate();
            MJH_contentRoot = GetTemplateChild("ContentRoot") as UIElement;
            MJH_title = GetTemplateChild("Chrome") as UIElement;
        }
       
 	    public void SetTransform(Double X, Double Y)
        {
            MJH_transform = new TranslateTransform();
            MJH_transform.X = X;
            MJH_transform.Y = Y;
            //Initialize the transform on the ChildWindow:
            MJH_contentRoot.RenderTransform = MJH_transform;
			
			string trans = "translateX(" + X.ToString() + "px) translateY(" +  Y.ToString() + "px)";
			Interop.ExecuteJavaScript("$0.style.transform = $1", Interop.GetDiv((FrameworkElement) MJH_contentRoot), trans);
   
        }
		
		public Point GetTransform()
        {
            Point p = new Point();
	        p.X = MJH_transform.X;
            p.Y = MJH_transform.Y;
            return p;
        }

        public void SetDragable(bool drag)
        {
            var title = Interop.GetDiv((FrameworkElement) MJH_title);
            dragable = drag;
            if (drag) Interop.ExecuteJavaScript("$0.style.pointerEvents = 'auto'", title);
            else Interop.ExecuteJavaScript("$0.style.pointerEvents = 'none'", title);
        }
        public bool GetDragable(bool drag)
        {
            return dragable;
        }

        public void RunInit(string instance)
        {
            InitializeComponent();
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
		} 
        
		public new void Close() 
		{
			TransferString xstring = new TransferString();
			xstring.Instance = this.Name;
			xstring.Type = "QWCEvent";
			xstring.Data = "Close";
			string ds = TD.FromTransferString(xstring);
			CSHTML5.Extensions.WebSockets.WebSocket webSocket = (CSHTML5.Extensions.WebSockets.WebSocket)Application.Current.Resources["WebSocket"];
			webSocket.Send(ds);
		}
		private void UpdateBindingKeyDown(object sender, KeyRoutedEventArgs e)
		{ 
			if (e.Key == VirtualKey.Escape)
			{ 
				APLForm fm = (APLForm)sender;
                TransferString ds = TD.ToTransferString("");
                ds.Name = "State";
                ds.Data = "0";
                ds.Instance = InstanceName;
                ds.Class = APL.GetClassByName(ds.Instance);
                object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, this);
                var arguments = new object[] { ds, true };  // As if entered from screen
                Assembly assembly = APL.GetAssembly("DataBinding", this);
                Type type = assembly.GetType("DataBinding" + "." + ds.Class);
                MethodInfo method = type.GetMethod("RunPropertyChangedIn");
                method.Invoke(obj, arguments);
            }
		}
	}	
}
