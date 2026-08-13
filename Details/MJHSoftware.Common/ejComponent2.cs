using CSHTML5;
using System;
using System.Collections.Generic;
using AnonymousTypes;
using ToJavaScriptObjectExtender;
using TypeScriptDefinitionsSupport;

namespace MJHSoftware.Common
{
    public partial class ejComponent : IJSObject
    {
        public object UnderlyingJSInstance { get; set; }

	    partial void Initialize();

        public ejComponent()
        {
            this.UnderlyingJSInstance = Interop.ExecuteJavaScript("new Object()");
            this.Initialize();
        }
	}
}
