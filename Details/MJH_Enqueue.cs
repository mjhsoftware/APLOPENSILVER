using System;
using APLExtension;
using System.Reflection;
using APLControls;
using System.Collections.Generic;
using Windows.UI.Xaml;
using DataBinding;
using CSHTML5;

namespace QWC
{
    public static class NQ
    {
        public static String DoAddVisual(TransferString ds, object actthis)
        {
            object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);
            var arguments = new object[] { ds };
            Assembly assembly = APL.GetAssembly("DataBinding", actthis);

            string cl = APL.GetClassByName(ds.Instance);
            if (cl.Contains("_Data")) cl = cl.Substring(0, cl.Length - 5);
            Type type = assembly.GetType("DataBinding" + "." + cl);

            MethodInfo method = type.GetMethod("DoAddVisual");

            if (Utils.IsStatic(method))
                return (String)method.Invoke(null, arguments);
            else
                return (String)method.Invoke(((MJH_CommonData)obj).MJH_Class, arguments);
        }

        public static String DoRunEvent(TransferString ds, object actthis)
        {
            object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);
            var arguments = new object[] { ds };
            Assembly assembly = APL.GetAssembly("DataBinding", actthis);

            string cl = APL.GetClassByName(ds.Instance);
            if (cl.Contains("_Data")) cl = cl.Substring(0, cl.Length - 5);
            Type type = assembly.GetType("DataBinding" + "." + cl);

            MethodInfo method = type.GetMethod("DoRunEvent");

            string result = "";
            if (method != null)
            {
                if (Utils.IsStatic(method))
                    result = (String)method.Invoke(null, arguments);
                else
                    result = (String)method.Invoke(((MJH_CommonData)obj).MJH_Class, arguments);
            }
            return result;
        }

        public static String DoRunMethod(TransferString ds, object actthis)
        {
            string result = "";
            object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);
            var arguments = new object[] { ds };
            Assembly assembly = APL.GetAssembly("DataBinding", actthis);
            string cl = APL.GetClassByName(ds.Instance);

            if (cl.Contains("_Data")) cl = cl.Substring(0, cl.Length - 5);
            Type type = assembly.GetType("DataBinding" + "." + cl);
            MethodInfo method = type.GetMethod("Do" + ds.Data);

            if (method != null)
            {
                if (Utils.IsStatic(method)) result = (String)method.Invoke(null, arguments);
                else result = (String)method.Invoke(((MJH_CommonData)obj).MJH_Class, arguments);
            }
            return result;
        }

        public static string DoGetSerialNo(TransferString ds, object actthis)
        {
            MJH_CommonData obj = (MJH_CommonData)APL.GetInstance("DataBinding", ds.Class, ds.Instance, actthis);
            string result = obj.MJH_SerialNo;
            return result;
        }

        private static object LockInstances = new Object();

        public static string DoDelete(TransferString ds, object actthis)
        {
            if (ds.Class == "qwc_Root") return ("");
            string result = "";

            object obj = APL.GetInstance(ds.SerialNo);
            var arguments = new object[] { ds };
            Assembly assembly = APL.GetAssembly("DataBinding", actthis);
            if (0 != ds.SerialNo.Length)
            {
                string cl = APL.GetClassBySerialNo(ds.SerialNo);
				if (0 != cl.Length) {
					if (cl.Contains("_Data")) cl = cl.Substring(0, cl.Length - 5);
					Type type = assembly.GetType("DataBinding" + "." + cl);

					MethodInfo method = type.GetMethod("DoDelete");

					if (method != null)
					{
						if (Utils.IsStatic(method))
							result = (String)method.Invoke(null, arguments);
						else
						{
							MJH_CommonData self = (MJH_CommonData)obj;
							result = (String)method.Invoke(self.MJH_Class, arguments);
						}
					}
			   }
                return result;
            }
            else return "";
        }
		public static string DoSetAccelerator(TransferString ds, object actthis)
        {
            int key = Convert.ToInt32(ds.Args);
            if (key != 0)
            { // Add
                Accelerator.Add(key, ds.Instance);
            } else 
            { // Remove
                Accelerator.Remove(key, ds.Instance);

            }
            return "";
        }
    }
}