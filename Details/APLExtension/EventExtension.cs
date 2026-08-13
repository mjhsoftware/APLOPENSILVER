using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using Windows.UI.Xaml;
using System.Reflection;
//
namespace APLExtension
{
    // Simple Markup extension classes
  
    [ContentProperty("CB")]
    public class EventExtension : MarkupExtension
	{
		// {apl:Event RunFn,NS=namespace,Left=leftarg}
        // {apl:Event CB=RunFn,NS=namespace,Left=leftarg}
        
		public string CB { get; set; }
        public string Left { get; set; }
        public string NS { get; set; }
		public string Pre { get; set; }
		public string Post { get; set; }
		
        public EventExtension(string cb)
        {
            CB = cb;                          // Allows {apl:Event callBack,NS=namespace,Left=leftarg} 
        }
        public EventExtension() { }           // Allows {apl:Event CB=callback,NS=namespace,Left=leftarg}

        #if BRIDGE
		public override object ProvideValue(ServiceProvider sp)
        {

			if (null == CB)
            {
				throw new InvalidOperationException("Must specify an APL callback function, CB=");
            } else
            {
				if (null == NS)
                {
					NS = "";
                }
                if (null == Left)
                {
					Left = "";
                }
				if (null == Pre)
                {
					Pre = "";                // Pre processing   ns = C#prefn(ns)  
                }
                if (null == Post)
                {
					Post = "";               // Post processing - present signals sync event   ns = C#postfn(ns) 
                }
            }
            return null;
        }
		#else
		public override object ProvideValue(IServiceProvider sp)
        {

			if (null == CB)
            {
				throw new InvalidOperationException("Must specify an APL callback function, CB=");
            } else
            {
				if (null == NS)
                {
					NS = "";
                }
                if (null == Left)
                {
					Left = "";
                }
				if (null == Pre)
                {
					Pre = "";                // Pre processing   ns = C#prefn(ns)  
                }
                if (null == Post)
                {
					Post = "";               // Post processing - present signals sync event   ns = C#postfn(ns) 
                }
            }
            return null;
        }
		#endif
    }
}