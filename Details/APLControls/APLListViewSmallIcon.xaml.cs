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
    public partial class APLListViewSmallIcon : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
		public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public object PopupParent { get; set; }
		public object ListElement { get; set; }
		public object ListScroll { get; set; }
		string cl; 
	
    	public APLListViewSmallIcon()
		{
			RunInit("");
		}

        public APLListViewSmallIcon(string instance)
        {
            RunInit(instance);
        }

        public void RunInit(string instance) 
		{

            InitializeComponent();
			InstanceName = instance;
			cl = APL.GetClassByName(InstanceName);
			if ("_Data" == cl.Substring(cl.Length-5,5)) cl = cl.Substring(0,cl.Length-5);
		}
		
		protected override string InitializeHtml()
        {
    	    string h = @"<input id='mjh_'></input>";
			return h;
        }
       
	    protected override void OnJSInstanceLoaded()
        {   
			this.InstanceLoaded = true;
        }
		
		 public void RenderInit(string model)
        {
			// Render the EJ2 control
			
			Id = Utils.LinkId(InstanceName);
			
			if (0 == model.Length) this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.lists.ListView()");
			else this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.lists.ListView($0)", Utils.StringToJSON(model));
			
			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
			Interop.ExecuteJavaScript("setTimeout($0,100)", (Action) OnLoad);
		}
	
		public void OnLoad() 
		{
			double index = (double) APL.GetProperty(cl, InstanceName, "Index", this);
			int fontsize = (int) APL.GetProperty(cl, InstanceName, "FontSize", this);
		//	this.ListScroll = Interop.ExecuteJavaScript("document.getElementById($0 + '_parent').parentElement", Id);
			
		//	index = (index - 1) * (fontsize + 4);
		//	Interop.ExecuteJavaScript("$0.scrollTop = $1", this.ListScroll, index);
		//	Interop.ExecuteJavaScript("$0.addEventListener('scroll',$1)", this.ListScroll, (Action<object>) OnScroll);	
		}
		
		public void OnScroll(object e) {
			int fontsize = (int) APL.GetProperty(cl, InstanceName, "FontSize", this);
		//	double sctop = (double) Interop.ExecuteJavaScript("$0.scrollTop", this.ListScroll);
		//	double index = 1 + (double) Math.Floor((double) sctop / (fontsize + 4));
		//	APL.SetProperty(cl, InstanceName, "Index", this, index);
		}			
		
		public void Render()
		{
		}
	}
}