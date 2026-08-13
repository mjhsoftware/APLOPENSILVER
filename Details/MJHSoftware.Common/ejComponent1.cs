using CSHTML5;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TypeScriptDefinitionsSupport;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Data;

namespace MJHSoftware.Common
{
    public partial class ejComponent : JSComponent
    {
        static readonly JSLibrary _jsLibrary = new JSLibrary(
            css: new string[]
            {
			},
            js: new string[]
            {
    //           "ms-appx:///QWC/scripts/ej.spreadsheet.js"
	        }
        );
		
        public override JSLibrary JSLibrary { get { return _jsLibrary; } }

	    partial void Initialize()
        {
            base.Initialize(initJSInstance: false);
		}

        protected override void InitializeJSInstance()
        {
		   // Get a reference to the HTML DOM representation of the control
           // object div = this.DomElement;

           // Make sure that the div has a unique ID  (JSId from newGUID)
           // Interop.ExecuteJavaScript("$0.id = $1", div, JSId);
			
		   // Render the control
		   // Model model = this.model;   	// when using new Model(){}
	       // if (model != null)			// when using new Model(){}
		   // {
		   //		    Interop.ExecuteJavaScript(@"jQuery('#' + $0).ejSpreadsheet($1);", JSId, model.UnderlyingJSInstance);
		   //		} else {
		   //			Interop.ExecuteJavaScript(@"jQuery('#' + $0).ejSpreadsheet();", JSId);
		   //		}
		   //	
	       // Initialize the underlying JS instance
           // this.UnderlyingJSInstance = Interop.ExecuteJavaScript(@"jQuery('#' + $0).data('ejSpreadsheet')", JSId);
	    }
    }
}
