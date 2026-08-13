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
using Windows.UI.Input;
using Windows.UI.Xaml.Input;
using Windows.Foundation;
//
namespace APLControls
{
    public partial class APLTreeView : ejComponent
    {
        public Point LastPosn;
		public int LastButton = 0;
		public int LastState = 0;
		public int LastClickCount = 0;
		public int NodeIndex = 0;
		public object style;
		
		public bool InstanceLoaded { get; set; } = false;
		public string InstanceName { get; set; } 
		public string Id { get; set; }
		
		public object PopupParent { get; set; }
		
  	    public APLTreeView()
		{
			RunInit("");
		}

        public APLTreeView(string instance)
        {
            RunInit(instance);
        }

        public void RunInit(string instance) {

            InstanceName = instance;
			InitializeComponent();
			
	    }
		
		protected override string InitializeHtml()
        {
			string h = @"<div id='mjh_' ></div>";
			return h;
        }
       
	    protected override void OnJSInstanceLoaded()
        {
 			this.InstanceLoaded = true;
        }
		
		 public void RenderInit()
     {
         // Get a reference to the HTML DOM representation of the control
         //   object div = this.DomElement;
         // Render the control
  
			Id = Utils.LinkId(InstanceName);

			this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"new ej.navigations.TreeView(
			                                                        { checkbox: false 
																	 ,fields: {	id: 'id', text: 'text'
                                                                               ,parentID: 'pid', hasChildren: 'hasChildren'
																			   ,expanded: 'expanded', dataSource: []
																			   ,isChecked: 'checked', selected: 'selected'
																			   ,iconCss: 'iconCss', imageUrl: 'imageUrl'
   																			   ,htmlAttributes: 'htmlAttributes'
																			  }
																	, cssClass: 'mjhTree' 
																	, created: $0
																	, nodeEdited: $2
																	, nodeSelecting: $1
																	})", (Action) OnCreated, (Action<object>) OnSelect, (Action<object>) OnNodeEdited);
			
			style = Interop.ExecuteJavaScript("document.createElement('style')");
			Interop.ExecuteJavaScript("document.getElementById($0).appendChild($1)", Id, style);
			
			Interop.ExecuteJavaScript("$0.appendTo('#' + $1)", this.UnderlyingJSInstance, Id);	
		
		// Triggers on mouse hover/keydown event
			Interop.ExecuteJavaScript("$0.addEventListener('mouseover',$1)", this.UnderlyingJSInstance, (Action<object>) OnMouseOver);	
			Interop.ExecuteJavaScript("$0.addEventListener('keydown',$1)", this.UnderlyingJSInstance, (Action<object>) OnKeyDown);	
	 }
    
	public void OnMouseOver(object arg) 
	{
      Interop.ExecuteJavaScript("mjhTreeViewSetHeight($0.node, $1)",arg, this.UnderlyingJSInstance);
    }
    public void OnKeyDown(object arg) 
	{
      Interop.ExecuteJavaScript("mjhTreeViewSetHeight($0.node, $1)",arg, this.UnderlyingJSInstance);
    }
	// Triggers on node selection
    public void OnSelect(object arg) 
	{
      Interop.ExecuteJavaScript("mjhTreeViewSetHeight($0.node, $1)",arg, this.UnderlyingJSInstance);
    }
	
	public void OnNodeEdited(object arg) 
	{
      Interop.ExecuteJavaScript("mjhTreeViewSetHeight($0.node, $1)",arg, this.UnderlyingJSInstance);
    }
	
	public void OnCreated() 
	{
		this.InstanceLoaded = true;
		APLC.SetAfterCreate(this);
	}		
	
    public void Render()
	{
	}
	
   }
}
