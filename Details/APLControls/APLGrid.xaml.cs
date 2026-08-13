using System;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using System.Reflection;
using Windows.UI.Xaml.Data;
using APLExtension;
using CSHTML5;
using TypeScriptDefinitionsSupport;
using MJHSoftware.Common;
using ToJavaScriptObjectExtender;
using Windows.UI.Input;
using Windows.UI.Xaml.Input;
using Windows.Foundation;
using System.Collections.Generic;
//
namespace APLControls
{
    public partial class APLGrid : ejComponent
    {
        public bool InstanceLoaded { get; set; } = false;
 	    public string InstanceName { get; set;}
		public string Id {get; set; }
		
		public object PopupParent { get; set; }

        public Grid MainContainer;									// 
	
		public Point LastPosn;
		public int LastButton = 0;
		public int LastState = 0;
		public int LastClickCount = 0;
        public Grid Inputs { get; set; }
		public List<object> Children;
		
		public Boolean ShowHeaders { get; set; } = false;
		private double gheight = 0;
		private double gwidth = 0;
			
        public APLGrid()
        {
            RunInit("");
	    }

        public APLGrid(string instance)
        {
            RunInit(instance);
	    }

        public void RunInit(string instance)
        {
            InstanceName = instance;
			
			InitializeComponent();
            
            Inputs = new Grid();
        }
        
        protected override string InitializeHtml()
        {
			return @"<div id='mjh_' />";
        }

        public void RenderInit(double height, double width)
		{
		
			Id = Utils.LinkId(InstanceName);
			
			gheight = height;
			gwidth = width;
			
			this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.spreadsheet.Spreadsheet(
																    { showRibbon: false, showFormulaBar: false
																	, allowCellFormatting: true, showSheetTabs: false
																	, allowScrolling: true, allowEditing: true
																	, scrollSettings: {isFinite: true, enableVirtualization: false}
																	, selectionSettings: {mode: 'Single'}
																	, sheets: [{showHeaders: false
																	          , rowCount: 1, colCount: 1
																	          , rows: [{index: 0, height: $0
																			           , cells: [{index: 0, value: '' }]
																			          }]
																	          , columns: [{width: $1}]
																			  }]
																	, created: $2})", gheight, gwidth, (Action) OnCreated);

			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);
		}
		
		public void OnCreated() 
		{
			object grd = Interop.ExecuteJavaScript("document.getElementById($0 + '_sheet_panel')", Id);
			Interop.ExecuteJavaScript("$0.style.height = $1", grd, "0px");
			Interop.ExecuteJavaScript("$0.style.width = $1", grd, "0px");
	
			Interop.ExecuteJavaScript("$0.element.style.display = $1", this.UnderlyingJSInstance, "block");
			Interop.ExecuteJavaScript("$0.element.style.minHeight = $1", this.UnderlyingJSInstance, "0px");
			Interop.ExecuteJavaScript("$0.element.style.minWidth = $1", this.UnderlyingJSInstance, "0px");
			Interop.ExecuteJavaScript("$0.element.style.borderWidth = $1", this.UnderlyingJSInstance, "0px");
			Interop.ExecuteJavaScript("$0.element.style.backgroundColor = $1", this.UnderlyingJSInstance, "white");
			Interop.ExecuteJavaScript("$0.element.style.width = $1", this.UnderlyingJSInstance, gwidth.ToString() + "px");
			Interop.ExecuteJavaScript("$0.element.style.height = $1", this.UnderlyingJSInstance, gheight.ToString() + "px");
			
			this.InstanceLoaded = true;
			APLC.SetAfterCreate(this);
		}		
		
		public void Render()
        {
		}
    }
}
