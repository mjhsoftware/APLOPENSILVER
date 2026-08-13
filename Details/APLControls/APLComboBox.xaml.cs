using System;
using MJHSoftware.Common;
using TypeScriptDefinitionsSupport;
using System.Collections.ObjectModel;
using CSHTML5;
using ToJavaScriptObjectExtender;
using Windows.UI.Xaml;
using APLExtension;
using Windows.UI.Xaml.Controls;
//
namespace APLControls
{
    public partial class APLComboBox : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
		public string InstanceName { get; set; }
		public string Id { get; set; }
			
		public bool InstanceRendered { get; set; } = false;
		public bool InstanceInGrid { get; set; } = false;
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		
		public string GridText { get; set; } = "";
		public bool InGrid { get; set; } = false;
		public object OldZIndex { get; set; } = 0;
		public object ListElement { get; set; }
		public double ScrollHeight { get; set; }
		
		public bool AllowClose  { get; set; } = false;
		
         public APLComboBox(string instance)
		{
			RunInit(instance);
		}

        public APLComboBox()
        {
            RunInit("");
        }

        public void RunInit(string instance) 
		{
			InstanceName = instance;
			
			InitializeComponent();
			
			string parent = APL.GetParentName(instance);
            string pcl = APL.GetClassByName(parent);
	    }		
		
		protected override string InitializeHtml()
        {
            return "<input class='mjhclickElement' type='text' tabindex='1' id='mjh_' />";
		}
       
		public void RenderInit(string model)
        {
		
			Id = Utils.LinkId(InstanceName);
			
			if (0 == model.Length)
			{
				model = "{ \"placeholder\": \"Select a value\", \"autofill\": true ";
				model += ", \"fields\": { \"value\": \"value\", \"text\": \"text\" }";
				model += ", \"dataSource\": []  }";
			}
			if (APLStyle == "DropEdit")
				this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.dropdowns.ComboBox($0)", Utils.StringToJSON(model));
		    else if (APLStyle == "Drop" || APLStyle == "Simple")
				this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.dropdowns.DropDownList($0)", Utils.StringToJSON(model));
			
			Interop.ExecuteJavaScript("$0.addEventListener('created',$1)", this.UnderlyingJSInstance, (Action) OnCreated);
			Interop.ExecuteJavaScript("$0.addEventListener('open',$1)", this.UnderlyingJSInstance, (Action<object>) OnOpen);	
			Interop.ExecuteJavaScript("$0.addEventListener('close',$1)", this.UnderlyingJSInstance, (Action<object>) OnClose);
		
			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
		}	
		
		public void OnCreated() 
		{
				this.InstanceLoaded = true;
				
			// APLC.SetAfterCreate(this);
		}
		
		public void OnOpen(object args) 
		{
			string f = Utils.GetFullScreenName();
			if (!(null == f || 0 == f.Length)) 
			{ 
			    OldZIndex = APL.GetProperty(APLClassInstance, InstanceName, "ZIndex", this);
				APL.SetProperty(APLClassInstance, InstanceName, "ZIndex", this, 1001);
        	    object inp = Interop.ExecuteJavaScript("document.getElementById($0).parentNode", Id);
				Interop.ExecuteJavaScript("$0.appendChild($1.popup.element)", inp, args);
			}
			Interop.ExecuteJavaScript("setTimeout($0,100)", (Action) OnLoad);
		}
		
		public void OnLoad() 
		{
			double index = (double) APL.GetProperty(APLClassInstance, InstanceName, "Index", this);
			this.ListElement = Interop.ExecuteJavaScript("document.getElementById($0 + '_options').parentElement", Id);
			this.ScrollHeight = (double) Interop.ExecuteJavaScript("$0.children[0].children[0].scrollHeight", this.ListElement);
			if (index > 1) Interop.ExecuteJavaScript("$0.scrollTop = $1", this.ListElement, this.ScrollHeight*(index-1));
			Interop.ExecuteJavaScript("$0.addEventListener('scroll',$1)", this.ListElement, (Action<object>) OnScroll);	
			if (APLStyle == "Simple")
			{	
				Interop.ExecuteJavaScript("$0.showPopup()", this.UnderlyingJSInstance);
				string id = InstanceName.Replace(".","-");
			    object inp = Interop.ExecuteJavaScript("document.getElementById($0)", "mjh_" + id);
				Interop.ExecuteJavaScript("$0.parentElement.children[2].style.display = 'None'", inp);
				object pop = Interop.ExecuteJavaScript("document.getElementById($0)", "mjh_" + id + "_popup"); 
				Interop.ExecuteJavaScript("$0.parentElement.append($1)", inp, pop);
				int top = 32;
				int left = 0;
				Interop.ExecuteJavaScript("$0.style.top = $1", pop, top.ToString() + "px"); 
				Interop.ExecuteJavaScript("$0.style.left = $1", pop, left.ToString() + "px");
			}
		}

		public void OnClose(object args) 
		{
			if (APLStyle == "Simple") 
				Interop.ExecuteJavaScript("$0.cancel = $1", args, !AllowClose);
            else 
			{		
				this.ScrollHeight = 0;
				string f = Utils.GetFullScreenName();
				if (!(null == f || 0 == f.Length)) { 
					APL.SetProperty(APLClassInstance, InstanceName, "ZIndex", this, OldZIndex);
				}
			}
		}
        
		public void OnScroll(object args) 
		{
			double index = (double) Interop.ExecuteJavaScript("$0.scrollTop", this.ListElement);
			if (this.ScrollHeight != 0) 
			{
				index = 1 + Math.Floor((double)index / this.ScrollHeight);
				APL.SetProperty(APLClassInstance, InstanceName, "Index", this, index);
			}
		}

        public void Render()
        {
        }
		
		
	}
}
