using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Markup;
using Windows.UI.Xaml;
using Windows.UI;
using System.Reflection;
using System.Threading;
using System.Linq;
using System.Threading.Tasks;
using CSHTML5.Extensions.WebSockets;
using System.Collections.ObjectModel;
using Windows.UI.Xaml.Controls;
using APLExtension;
using CSHTML5;
//
namespace APLControls
{
    public static class APLC
    {
        public static void BuildFontList(object root)
        {
            Type type = root.GetType();                              // You should check for null values before!
            PropertyInfo prop = type.GetProperty("DataContext");    // You should check if the Quack methodstring name = ((MJH_CommonData)obj.DataContext).MJH_Instance;
            var dc = prop.GetValue(root, null);

            List<string> fontFamily = (List<string>) dc.GetType().GetProperty("FontFamily").GetValue(dc, null);
            List<List<string>> fontList = (List<List<string>>) dc.GetType().GetProperty("FontList").GetValue(dc, null);

            List<List<APLItem>> f = new List<List<APLItem>>();
            for (int r = 0; r < fontFamily.Count; r++)
            {

                f.Add(new List<APLItem>());
                f[r].Add(new APLItem(fontList[r][0]));      // Font name
                double[] sz = (double[])Interop.ExecuteJavaScript("get_text_size($0,$1)", fontFamily[r], "A");
                f[r].Add(new APLItem(sz[0]));               // Character height
                f[r].Add(new APLItem(0));                   // Fixed width or not
                f[r].Add(new APLItem(0));                   // Italic or not
                f[r].Add(new APLItem(0));                   // Underline or not
                f[r].Add(new APLItem(0));                   // Weight(interger)
                f[r].Add(new APLItem(0));                   // Angle of rotation
                f[r].Add(new APLItem(0));                   // Character Set(0 for Unicode)
            }
            dc.GetType().GetProperty("FontList").SetValue(dc, f);
        }
		
		public static string LastName(Object obj)
        {
            Type type = obj.GetType();                              // You should check for null values before!
            PropertyInfo prop = type.GetProperty("DataContext");    // You should check if the Quack methodstring name = ((MJH_CommonData)obj.DataContext).MJH_Instance;
            var dc = prop.GetValue(obj, null);

            string name = (string)dc.GetType().GetProperty("MJH_Instance").GetValue(dc, null);

            int pos = 1 + name.LastIndexOf(".");
            name = name.Substring(pos);
            return name;
        }

        public static string GetObjSerialNo(Object obj)
        {
            Type type = obj.GetType();                              // You should check for null values before!
            PropertyInfo prop = type.GetProperty("DataContext");    // You should check if the Quack methodstring name = ((MJH_CommonData)obj.DataContext).MJH_Instance;
            var dc = prop.GetValue(obj, null);

            string sno = (string)dc.GetType().GetProperty("MJH_SerialNo").GetValue(dc, null);
            return sno;
        }
		
		public static void SetAfterCreate(Object obj)
        {
            Type type = obj.GetType();                              // You should check for null values before!
            PropertyInfo prop = type.GetProperty("DataContext");    // You should check if the Quack methodstring name = ((MJH_CommonData)obj.DataContext).MJH_Instance;
            var dc = prop.GetValue(obj, null);
			dc.GetType().GetProperty("AfterCreate").SetValue(dc, true);  
        }
		
		public static void SendText(object obj, string text)
        {
            Assembly assembly = APL.GetAssembly("DataBinding");
			Type type = obj.GetType();                              // You should check for null values before!
            PropertyInfo prop = type.GetProperty("DataContext");    // You should check if the Quack methodstring name = ((MJH_CommonData)obj.DataContext).MJH_Instance;
            var dc = prop.GetValue(obj, null);
			var aa = dc.GetType().GetProperty("Caption");
			var bb = dc.GetType().GetProperty("TextCaption");
			
	//		.SetValue(dc, text);  
		    string cc = "mjhhello";	
        }
// Insert here
    }

	public static class ColourCSS
    {
        public static Object Convert(Object value, Type targetType, Object parameter, string language)
        {
            String colourstring = "";
            APLItem aplitem;

            if (value == null) colourstring = "whitesmoke";
            else
            {
                aplitem = value as APLItem;
                if ("S" == aplitem.Type) colourstring = (string)aplitem.Value;
            }

            if (0 != colourstring.Length)
            {
                if ("#" != colourstring.Substring(0, 1))
                {
                    Assembly assembly = APL.GetAssembly("DataBinding");
                    String cl = APL.GetClassByName("qwc_Root");
                    if (cl == null) return "whitesmoke";
                    else
                    {
                        var obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
#if BRIDGE
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
#else
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root", true);
#endif			
                        MethodInfo method = cla.GetMethod("GetColorCSS");
                        colourstring = (string)method.Invoke(obj, new[] { colourstring });
                    }
                }
                return colourstring;
            }
            else
            {
                aplitem = value as APLItem;
                if ("IV" == aplitem.Type)
                {
                    List<Int32> ivalue = aplitem.Value as List<Int32>;
                    byte[] b = new byte[4];
                    b[0] = 255;
                    for (int i = 0; i < 3; i++)
                        b[i + 1] = System.Convert.ToByte(ivalue[i]);
                    Color c = Color.FromArgb(b[0], b[1], b[2], b[3]);
                    return (c.ToString().ToLower());
                }
                else
                {
                    return "whitesmoke";
                }
            }
        }

        public static Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
            // throw new NotSupportedException();
            APLItem ai = new APLItem();
            ai.Type = "S";
            ai.Value = value.ToString().ToLower();
            return ai;
        }

        public static string GetColour(string col, string def)
        {
            return GetColour(new APLItem(col), def);
        }

        public static string GetColour(APLItem col)
        {
            return GetColour(col, "black");
        }

        public static string GetColour(APLItem col, string def)
        {
            if ((0 == col.Type.Length) || ("S" == col.Type && "" == (string)col.Value)) col = new APLItem(def);
            string cols = (String)ColourCSS.Convert(col, null, null, null);
            if (9 == cols.Length && cols.Substring(0, 1) == "#") cols = cols.Substring(0, 1) + cols.Substring(3);
            return cols;
        }
    }
}		