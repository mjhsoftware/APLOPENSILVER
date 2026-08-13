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
    [ContentProperty("Instance")]
    public class DataContextExtension : MarkupExtension
    {
        public string Instance { get; set; }
        public string NS { get; set; }
        public string Class { get; set; }
        public DataContextExtension(string instance)
        {
            Instance = instance;                          // Allows {apl:DataContext instance,NS=namespace} 
        }
        public DataContextExtension() { }                 // Allows {apl:DataContext Instance=instance,NS=namespace}

        #if BRIDGE
		public override object ProvideValue(ServiceProvider sp)
        {

            object obj = null;

            if (null == Instance)
            {
                throw new InvalidOperationException("Must specify an instance Instance=");
            }
            else if (null == NS)
            {
                throw new InvalidOperationException("Must specify a namespace NS=");
            }
            else if (null == Class)
            {
                throw new InvalidOperationException("Must specify a class Class=");
            }
            else
            {
                object sender = (sp as IProvideValueTarget).TargetObject;
                obj = APL.GetInstance(NS, Class, Instance, sender);
            }

            return obj;
        }
		#else
		public override object ProvideValue(IServiceProvider sp)
        {

            object obj = null;

            if (null == Instance)
            {
                throw new InvalidOperationException("Must specify an instance Instance=");
            }
            else if (null == NS)
            {
                throw new InvalidOperationException("Must specify a namespace NS=");
            }
            else if (null == Class)
            {
                throw new InvalidOperationException("Must specify a class Class=");
            }
            else
            {
                object sender = (sp as IProvideValueTarget).TargetObject;
                obj = APL.GetInstance(NS, Class, Instance, sender);
            }

            return obj;
        }
		#endif
	}
} 