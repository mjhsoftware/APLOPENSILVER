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
    public class CommandExtension : MarkupExtension
    {
		// {apl:Command RunFn,NS=namespace,Left=leftarg}
        // {apl:Command CB=RunFn,Active=callback,NS=namespace,Left=leftarg}
        public string CB { get; set; }
        public string Left { get; set; }
        public string Active { get; set; }
        public string NS { get; set; }
        
		public CommandExtension(string cb)
        {
			CB = cb;     	                     // Allows {apl:Event callBack,NS=namespace,Left=leftarg} 
        }
        public CommandExtension() { }           // Allows {apl:Event CB=callback,NS=namespace,Left=leftarg}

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
            }
            return null;
        }
		#endif
    }
}