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
using System.Linq;
//
namespace APLControls
{
    public partial class APLMenuBar : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
        public string InstanceName { get; set; }
		public string Id { get; set; }

     	public Dictionary<string, APLMenuItem> MenuIds { get; set; }    // String Id , MenuItem object
		public StackPanel Menus { get; set; }                           // Holds menu structures APLMenu and APLMenuItems
		public List<MI> MenuList;								 		// List of Menus
		public object PopupParent { get; set; }
		public string AlignRight {get; set; } = "";
		
		public APLMenuBar(string instance)
        {
			RunInit(instance);
        }
		public APLMenuBar()
        {
			RunInit("");
		}
		
		public void RunInit(string instance)
        {
            InstanceName = instance;
			
            InitializeComponent();

            MenuIds = new Dictionary<string,APLMenuItem>();
			Menus = new StackPanel();
			MenuList = new List<MI>();
	    }
		
		protected override string InitializeHtml()
        {
			return "<ul id='mjh_' ></ul>";
	    }
       
	    protected override void OnJSInstanceLoaded()
        {
 	        this.InstanceLoaded = true;
		}		

        public void RenderInit(string model)
        {
			
			Id = Utils.LinkId(InstanceName);
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new ej.navigations.Menu($0, '#' + $1);", Utils.StringToJSON(model), Id);
			Interop.ExecuteJavaScript("$0.addEventListener('beforeOpen',$1)", UnderlyingJSInstance, (Action<object>) OnBeforeOpen);	
			Interop.ExecuteJavaScript("$0.addEventListener('beforeItemRender',$1)", UnderlyingJSInstance, (Action<object>) OnBeforeItemRender);	
	    }
		
		public void Render()
		{
		}
	
		public void OnBeforeOpen(object args) 
		{
			string f = Utils.GetFullScreenName();
			if (!(null == f || 0 == f.Length)) { 
	            object inp = Interop.ExecuteJavaScript("document.getElementById($0).parentNode.parentNode", Id);
				object js = Interop.ExecuteJavaScript("document.getElementById($0.parentItem.id + '-ej2menu-' + $1 + '-popup')", args, Id);
				Interop.ExecuteJavaScript("$0.appendChild($1)", inp, js);
			}
		}
		
		public void OnBeforeItemRender(object args) 
		{
			bool setright = (bool) Interop.ExecuteJavaScript("$0.item.text === $1", args, AlignRight);
            if (setright) Interop.ExecuteJavaScript("$0.element.style.float = 'right'", args);
			else Interop.ExecuteJavaScript("$0.element.style.float = 'left'", args);
		}
		
		public void Add(string pid, string id, string text, string js, bool sep, double posn) 
		{
			MI mi;
			int pos = FindId(id);
			if (pos == -1) 
			{
				mi = new MI(pid, id, text, js, sep, posn);
				MenuList.Add(mi);
			}
			else 
			{
				mi = MenuList[pos];
				mi.pid = pid;
				mi.text = text;
				mi.json = js;
				mi.separator = sep;
				mi.posn = posn;
				MenuList[pos] = mi;
			}	
		}

		public void Remove(string id)
		{
			MI mi;
			int pos = FindId(id);
			if (pos != -1)
			{
				mi = MenuList[pos];
				MenuList.Remove(mi);
			}
		}		

		public int FindId(string id) 
		{
			MI mi;
			for (int i = 0; i<MenuList.Count; i++)
			{
				mi = MenuList[i];
				if (mi.id == id) return i;
			}	
			return -1;
		}
		
		public void Refresh()
		{
			string js = RenderRecurse("0");
			char trimChar = ',';
			js = js.TrimEnd(trimChar);
			js = "[" + js + "]"; 
			Interop.ExecuteJavaScript("$0.items = $1", this.UnderlyingJSInstance, Utils.StringToJSON(js));
			Interop.ExecuteJavaScript("$0.refresh()", this.UnderlyingJSInstance);			
		}
		
		string RenderRecurse(string pid)
		{
			string js = "";
			string a = "";
			string jst = "";
			List<MI> selmenus = MenuList
									.Where(p => p.pid == pid)
									.OrderBy(p => p.posn)
									.ToList();
			
			foreach (MI mi in selmenus)
			{
				if (pid == mi.pid)
				{	
					jst = "\"mjhid\": \"" + mi.id + "\"";
		       
					if (0 != mi.text.Length) jst += ",\"text\": \"" + mi.text + "\"";  
					
					if (mi.separator)
					{
						if (0 != jst.Length) jst += ",";
						jst = "\"separator\": true ";  
					}
					
					if (0 != mi.json.Length) 
					{
						if (0 != jst.Length) jst += ",";
						jst += mi.json;
					}	
					
					a = RenderRecurse(mi.id);
					char trimChar = ',';
					a = a.TrimEnd(trimChar);
					if (0 != a.Length)
					{
						a = "\"items\": [" + a + "]";
						if (0 != jst.Length) a = "," + a;
					}
					jst += a;
					if (0 != jst.Length) jst = "{" + jst + "}";	
					if (0 != js.Length) js = js + ",";
					js = js + jst;
				}
			}
			return js;
		}
	}
	
	public class MI 
	{
		public string pid { get; set; }
        public string id  { get; set; }
		public string text { get; set; }
		public string json  { get; set; }
		public bool separator  { get; set; }
		public double posn   { get; set; } 
		
        public MI() { 
			pid = "0";
			id = "";
			text = "";
			json = "";
			separator = false;
			posn = 0;
		}
		
		public MI(string p, string i, string t, string j, bool sep, double pos) { 
			pid = p;
			id = i;
			text = t;
			json = j;
			separator = sep;
			posn = pos;
		}
		
		public MI(string p, string i, string t, string j, bool sep) { 
			pid = p;
			id = i;
			text = t;
			json = j;
			separator = sep;
			posn = 0;
		}
		
		public MI(string p, string i, string t, string j) { 
			pid = p;
			id = i;
			text = t;
			json = j;
			separator = false;
			posn = 0;
		}
		
		public MI(string p, string i, string t) { 
			pid = p;
			id = i;
			text = t;
			json = "";
			separator = false;
			posn = 0;
		}
		
		public MI(string i, string t) { 
			pid = "0";
			id = i;
			text = t;
			json = "";
			separator = false;
			posn = 0;
		}
	}	
}