using System;
using System.Windows;
using System.Windows.Markup;
using Windows.UI.Xaml;
using System.Reflection;
using System.Threading;
using Windows.Foundation;
using System.Linq;
using System.Threading.Tasks;
using CSHTML5.Extensions.WebSockets;
using CSHTML5;
using Newtonsoft.Json;
using System.Collections;
using System.Text;
using System.Windows.Browser;
using ToJavaScriptObjectExtender;
using TypeScriptDefinitionsSupport;
using System.Collections.Generic;
//
namespace APLExtension
{
	public static class Utils
    {
		// IconsFile is a dictionary of loaded icon/png/jpg/svg etc files by path&name, <string full file name, string icon name to identify file> 
		static Dictionary<string, string> IconsFile = new Dictionary<string, string>();

        // IconsProp is a dictionary of properties of any loaded file, <key = props = int[2], icon name = string>  
		static Dictionary<Tuple<int,int>, string> IconsProp = new Dictionary<Tuple<int,int>, string>();
        // Tupple<int,int> is [1] = height, [2] = width 
		
		// IconsSprite is a dictionary of positions within any loaded sprite file, <key = props = int[2], icon name = string>  
		static Dictionary<Tuple<int,int>, string> IconsSprite = new Dictionary<Tuple<int,int>, string>();
        // int[2] key is [1] = row, [2] = col 
        // values are 0 or negative as the viewport is static and the file conceptually moves below it, 
		// so for the viewport to appear to move right along the file - the file in effect must move left so a negative offset 		
		
		static Int32 IconsNext = 0;    // Used to increment icon suffixes to keep unique, for internal use only
		
		public static Size GetImageSize(string file)
		{
			object img = Interop.ExecuteJavaScript("new Image();");
			Interop.ExecuteJavaScript("$0.src = $1", img, file);
			Size sz = new Size();
			sz.Height = (double) Interop.ExecuteJavaScript("$0.height", img);
			sz.Width = (double) Interop.ExecuteJavaScript("$0.width", img);
			return sz;
		}
	
		public static string GetFile(string file)
		{
		    // returns the Icon to load the file using CSS
			
		    if (IconsFile.ContainsKey(file)) return IconsFile[file];
			else {
				Size sz = GetImageSize(file);   
				string icon = "mjh_icon_" + (IconsNext++).ToString();
				IconsFile.Add(file,icon);
				string css = "." + icon + "{";
				css += "background-image: url('" + file +"'); /* Path to your sprite sheet */";
                css += "display: inline-block;";
				css += "}";
				LoadCSS(css);
				return icon;		
			}
		}	

		public static string GetIconSize(int height, int width)
		{
			// Gets the icon to detemine how the icon defined by the file icon is displayed
			// height = Height of the icon 
			// width  = Width of the icon
			// height = +ve, width = +ve gives actual sizes for scaling - aspect ratio is ignored	
            // if one of height or width is 0, then this is assumed auto and aspect ratio is considered as the other value is applied
            // if width or height are negative, this is assumed to be a % value - unless sprite = 1 when it is an offset
  			
			Tuple<int,int> key = new Tuple<int,int>(height, width);
			if (IconsProp.ContainsKey(key)) return IconsProp[key];
			else 
			{
				string icon = "mjh_icon_" + (IconsNext++).ToString();
				IconsProp.Add(key,icon);
				string css = "." + icon + "{";
				
				string widthc, heightc;
				
				if (width > 0) widthc = width.ToString() + "px";
				else if (width < 0 ) widthc = (0-width).ToString() + "%";
				else widthc = "auto";
		
				if (height > 0) heightc = height.ToString() + "px";
				else if (height < 0 ) heightc = (0-height).ToString() + "%";
				else heightc = "auto";

				css += "width: " + widthc + "; /* Width of individual icon */ ";
				css += "height: " + heightc + "; /* Height of individual icon */";
				css += "}";
									
				LoadCSS(css);
				return icon;		
			}			
		}

		public static string GetSpritePosn(int row, int col)
		{
			// Gets the icon to detemine the viewport start position of the icon within a sprite file
			// row     = Row offset of the icon in the file, normally 0 as Sprite file are generally split by Width 
			// column  = Column offset of the icon in the file.
			// 	
            // 
            // 
			
  			Tuple<int,int> key = new Tuple<int,int>(row, col);
			if (IconsSprite.ContainsKey(key)) return IconsSprite[key];
			else 
			{
				string icon = "mjh_icon_" + (IconsNext++).ToString();
				IconsSprite.Add(key,icon);
				string css = "." + icon + "{";
				css += "background-position: " + col.ToString() + "px " + row.ToString() + "px;"; 
				css += "}";
									
				LoadCSS(css);
				return icon;		
			}			
		}
		
		public static void LoadCSS(string cssText) 
		{
		    object style = Interop.ExecuteJavaScript("document.createElement('style')");
			Interop.ExecuteJavaScript("$0.type = 'text/css'",style);
			bool flg = (bool) Interop.ExecuteJavaScript("$0.styleSheet",style);
			if (flg) 
				Interop.ExecuteJavaScript("$0.styleSheet.cssText = $1", style, cssText); 					// For IE
			else 
				Interop.ExecuteJavaScript("$0.appendChild(document.createTextNode($1))", style, cssText);  	// For other browsers

			Interop.ExecuteJavaScript("document.head.appendChild($0)", style);
		}

        public static string GetIcons(string file, int height, int width, int row, int col)
		{
			return GetFile(file) + " " + GetIconSize(height, width) + " " + GetSpritePosn(row, col);  
		}

        public static string GetIcons(string file, int height, int width)
		{
			return GetFile(file) + " " + GetIconSize(height, width);  
		}
		
		public static string GetIcons(string file, int width)
		{
			return GetFile(file) + " " + GetIconSize(0, width);
		}

		
		public static string LinkId(string instancename)
		{
			string id = instancename.Replace(".","-");
			string id2 = "mjh_2_" + id;
			id = "mjh_" + id;
			object objid = Interop.ExecuteJavaScript("document.getElementById('mjh_')");
			if (objid != null)
			{
				object objid2 = Interop.ExecuteJavaScript("document.getElementById($0)", id);
		        if (objid2 != null) Interop.ExecuteJavaScript("$0.id = $1", objid2, id2);
				Interop.ExecuteJavaScript("$0.id = $1", objid, id);
			}
			return id;
		}	

		public static double ConvertCssHeightToDouble(string cssHeight)
		{
			// Remove the "px" part and convert the remaining string to double
			if (cssHeight.EndsWith("px"))
				cssHeight = cssHeight.Replace("px", "");
			
			if (double.TryParse(cssHeight, out double result))
				return result;
			else
               throw new FormatException("Invalid CSS height format.");
        }
		
		public static string GetFullScreenName()
        {
            Assembly assembly = APL.GetAssembly("DataBinding", null);
            String cl = APL.GetClassByName("qwc_Root");
            object obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
            Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
            MethodInfo method = cla.GetMethod("GetFullScreenName");

            string name = (string)method.Invoke(obj, "");
            return name;
        }
		
        public static bool IsRoot(string instancename) {
			return !GetAllInstances().Contains(instancename);
		}			

 	    public static List<string> GetAllInstances()
        {
            Dictionary<string, object>  instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
            return instances.Keys.ToList();
        }   
		
		public static object GetIdByDataId(object e, string name) {
			string nm = (string) Interop.ExecuteJavaScript("$0.getAttribute('dataid')",e);
			object elem = e;
			List<string> names = new List<string>();
			if (0 ==name.Length) names.Add("cshtml5-root");
			else if (name == "*") names = GetAllInstances();
        	else names.Add(name);
			while (nm == null || !names.Any(nm.Contains)) {
				elem = Interop.ExecuteJavaScript("$0.parentNode", elem);
				nm = (string)Interop.ExecuteJavaScript("$0.getAttribute('dataid')", elem);
			}
			if (nm == "cshtml5-root") return null;
			else return elem;
		}
		
		public static List<List<string>> ToStringArray(List<APLItem> fapli)
        {
            List<List<string>> fullresult = new List<List<string>>();
            List<string> result = new List<string>();
            string type;
            for (int aa = 0; aa < fapli.Count; aa++)
            {

                APLItem apli = fapli[aa];
                type = apli.Type;
                if ("" == type) result.Add("");
                else if ("I" == type) result.Add(((int)apli.Value).ToString());
                else if (type == "S") result.Add(((string)apli.Value).ToString());
                else if (type == "D") result.Add(((double)apli.Value).ToString());
                else if (type == "B")
                {
                    if ((Boolean)apli.Value) result.Add("true");
                    else result.Add("false");
                }
                else if (type == "SV")
                {
                    if (apli.Value != null)
                    {
                        List<string> xx = (List<string>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i]);   //this is complete copy for others

                    }
                }
                else if (type == "IV")
                {
                    if (apli.Value != null)
                    {
                        List<int> xx = (List<int>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i].ToString());
                    }
                }
                else if (type == "DV")
                {
                    if (apli.Value != null)
                    {
                        List<double> xx = (List<double>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i].ToString());
                    }
                }
                fullresult.Add(result);
                result = new List<string>();
            }
            return fullresult;
        }

        public static List<List<string>> ToStringArray(APLItem[] fapli)
        {
            List<List<string>> fullresult = new List<List<string>>();
            List<string> result = new List<string>();
            string type;
            for (int aa = 0; aa < fapli.Length; aa++)
            {

                APLItem apli = fapli[aa];
                type = apli.Type;
                if ("" == type) result.Add("");
                else if ("I" == type) result.Add(((int)apli.Value).ToString());
                else if (type == "S") result.Add(((string)apli.Value).ToString());
                else if (type == "D") result.Add(((double)apli.Value).ToString());
                else if (type == "B")
                {
                    if ((Boolean)apli.Value) result.Add("true");
                    else result.Add("false");
                }
                else if (type == "SV")
                {
                    if (apli.Value != null)
                    {
                        List<string> xx = (List<string>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i]);   //this is complete copy for others

                    }
                }
                else if (type == "IV")
                {
                    if (apli.Value != null)
                    {
                        List<int> xx = (List<int>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i].ToString());
                    }
                }
                else if (type == "DV")
                {
                    if (apli.Value != null)
                    {
                        List<double> xx = (List<double>)apli.Value;
                        for (int i = 0; i < xx.Count; i++)
                            result.Add(xx[i].ToString());
                    }
                }
                fullresult.Add(result);
                result = new List<string>();
            }
            return fullresult;
        }
        public static bool IsStatic(MethodInfo method)
        {
            if (Interop.IsRunningInTheSimulator)
            {
                return false;
            }
            else
            {
                return method.IsStatic;
            }
        }

        public static string JSONToString(object args)
        {
            string res;
            try
            {
                var resx = Interop.ExecuteJavaScript("JSON.stringify($0)", args);
                res = Convert.ToString(resx);
            }
            catch
            {
                res = args.ToString();
            }
            return res;
        }

        public static object StringToJSON(string json)
        {
            JSObject a = Utils.ToJSObjectFromString(json);
            return a.ToJavaScriptObject();
        }

        public static List<int> StringToIntArray(string input)
        {
            string delimiter = "[]";
            List<int> intarray = new List<int>(Array.ConvertAll(input.Split(new[] { delimiter }, StringSplitOptions.RemoveEmptyEntries), int.Parse));
            return intarray;
        }

        public static JSObject ToJSObjectFromString(string o)
        {
            try {
				var result = Interop.ExecuteJavaScript("JSON.parse($0)", o);
				return new JSObject(result);
			} catch {
				string mjhxx = o;
				var result2 = Interop.ExecuteJavaScript("JSON.parse($0)", o);
				return new JSObject(result2);
			}
        }

        public static JSObject ToJSObject(object o)
        {
            var result = Interop.ExecuteJavaScript("JSON.parse($0)", JsonConvert.SerializeObject(o));
            return new JSObject(result);
        }

        public static object GetNestedPropertyValue(object obj, string path)
        {
            return GetNestedPropertyValue(obj, path.Split('.'));
        }

        static object GetNestedPropertyValue(object obj, string[] path)
        {
            object value = null;

            var prop = obj.GetType().GetProperty(path[0]);
            if (prop != null)
            {
                value = prop.GetValue(obj);
                if (path.Length > 1)
                    value = GetNestedPropertyValue(value, path.Skip(1).ToArray());
            }

            return value;
        }

        public static IEnumerable<Type> GetItemTypes(this IEnumerable e)
        {
            return e.GetType()
                    .GetInterfaces()
                    .Where(t => t.IsGenericType
                        && t.GetGenericTypeDefinition() == typeof(IEnumerable<>))
                    .Select(t => t.GetGenericArguments()[0]);
        }

        public static Type GetItemType(this IEnumerable enumerable)
        {
            Type itemType = null;
            var genericEnumerable = enumerable.Cast<object>();

            if (genericEnumerable.Count() > 0)
                itemType = genericEnumerable.First().GetType();
            else
            {
                var itemTypes = enumerable.GetItemTypes();
                if (itemTypes.Count() == 1)
                    itemType = itemTypes.First();
            }

            return itemType;
        }

        public static Dictionary<string, string> GetAppsResource(string name, string file)
        {
            string webpage;
            string[] items;
            if (Interop.IsRunningInTheSimulator)
            {
                 webpage = "http://localhost:1234/QWC/" + file;
            }
            else
            {
                // 	string original = HtmlPage.Document.DocumentUri.OriginalString;
                string original = (string)Interop.ExecuteJavaScript("location.origin");

                if (!original.EndsWith("/")) original = original + "/";
                webpage = original + name + "/" + file;
            }
            try
            {
                    System.Net.WebClient wc = new System.Net.WebClient();
					string webData = wc.DownloadString(webpage);
					webData = webData.Replace("\r", ";");
					webData = webData.Replace("\n", ";");
					webData = webData.Replace("\"", ";");
					items = webData.Split(new char[] { '=', ';', ',', ':', '}', '{', ' '  }, StringSplitOptions.RemoveEmptyEntries);
			}
            catch
            {
                items = new String[0];
            }

            Dictionary<string, string> apps = new Dictionary<string, string>();

            for (int i = 0; i < items.Length - 1; i = i + 2)
            {
                try
                {
                    apps.Add(items[i], items[i + 1]);
                }
                catch
                {
                    //       MessageBox.Show("Already added >" + items[i] + "+" + items[i + 1] + "<");
                }
            }
            return apps;
        }


        public static string GetAppResource(Dictionary<string, string> apps, string name)
        {
            string result;
            try
            {
                result = apps[name];
            }
            catch
            {
                result = "";
            }
            return result;
        }

    }

    public delegate void EventReturnedEventHandler(string message);

    public static partial class APL
    {
        public static Assembly GetAssembly(String ns)
        {
            object thisobj;
			if (ns == "DataBinding") thisobj = Application.Current.Resources["SenderClass"];
            else if (ns == "QWC") thisobj = Application.Current.Resources["QWC"];
			else thisobj = Application.Current.Resources["SenderClass"];   // DataBinding by default - Fix
			
            Assembly assembly = thisobj.GetType().Assembly;
            return assembly;
        }
		
		public static Assembly GetAssembly(String ns, Object thisobj)
        {
            if (ns == "DataBinding") thisobj = Application.Current.Resources["SenderClass"];
            if (ns == "QWC") thisobj = Application.Current.Resources["QWC"];

            Assembly assembly = thisobj.GetType().Assembly;
            return assembly;
        }

        static int MaxTransaction = 0;
        static string t;
        static object mytransobject = new object();
        public static string Transaction()
        {
            lock (mytransobject)
            {
                t = 'C' + MaxTransaction.ToString();
                MaxTransaction += 1;
            }
            return t;
        }

        public static bool HasProperty(this object obj, string propertyName)
        {
            return obj.GetType().GetProperty(propertyName) != null;
        }

        private static object LockInstances = new Object();

        public static object MakeInstance(string ns, string cl, string name, object sender)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                }
                else
                {
                    instances = new Dictionary<string, object>();
                    classes = new Dictionary<string, string>();
                }
                Assembly assembly = GetAssembly(ns, sender);
                Type type = assembly.GetType(ns + "." + cl);
                obj = Activator.CreateInstance(type, name);
                int max = 1 + (int)Application.Current.Resources["MaxSerialNo"];
                Application.Current.Resources["MaxSerialNo"] = max;
                ((MJH_CommonData)obj).MJH_SerialNo = max.ToString();

                if (instances.ContainsKey(name))         // old instance   ContainsKey
                {
                    string oldserialno = ((MJH_CommonData)instances[name]).MJH_SerialNo;
                    string oldname = name + ".MJH_SNO" + oldserialno;
                    if (!instances.ContainsKey(oldname))       // ContainsKey
                    {
                        instances.Add(oldname, instances[name]);
                        classes.Add(oldname, classes[name]);
                    }
                    else
                    {
                        instances[oldname] = instances[name];
                        classes[oldname] = classes[name];
                    }
                    ((MJH_CommonData)instances[oldname]).MJH_Instance = oldname;

                    instances[name] = obj;
                    classes[name] = cl;
                }
                else
                {
                    instances.Add(name, obj);
                    classes.Add(name, cl);

                }
                Application.Current.Resources["Instances"] = instances;
                Application.Current.Resources["Classes"] = classes;
            }
            InitInstance(name, obj);
            return obj;
        }
        static void InitInstance(string instance, object obj)
        {
            Assembly assembly = APL.GetAssembly("DataBinding", obj);
            String cl = APL.GetClassByName(instance);
            Type type = assembly.GetType("DataBinding" + "." + cl);
            var arguments = new object[] { instance, obj };
            MethodInfo method = type.GetMethod("InitInstance");
            if (method != null)
            {
                if (Utils.IsStatic(method)) method.Invoke(null, arguments);
                else method.Invoke(obj, arguments);
            }
        }
		
		
		// Insert GetAbsolutePosn
		
		// Insert GetAbsoluteSize
		
        public static object GetInstance(string ns, string cl, string name, object sender)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;

                    if (instances.ContainsKey(name))     // ContainsKey
                        obj = instances[name] as object;
                    else
                    {
                        Console.Write("[1] Instance <" + name + "> not created yet!!");
                        obj = null;
                    }
                }
                else throw (new System.ArgumentException("[2] Instance <" + name + "> not created yet!!"));
            }
            return obj;
        }

        public static object GetInstance(string ns, string cl, object[] args, object sender)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;
            string name;
            if (0 != args.Length)
            {
                name = (string)args[0];

            }
            else throw (new System.ArgumentException("Instance name cannot be empty"));

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;

                    if (instances.ContainsKey(name))              // ContainsKey
                    {
                        obj = instances[name] as object;
                    }
                    else throw (new System.ArgumentException("[3] Instance <" + name + "> not created yet!!"));

                }
                else throw (new System.ArgumentException("[4] Instance <" + name + "> not created yet!!"));
            }
            return obj;
        }

        public static object GetParentObject(string name)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                    if (instances.ContainsKey(name))              // ContainsKey
                        obj = instances[name] as object;
                    else throw (new System.ArgumentException("[3] Instance <" + name + "> not created yet!!"));
                }
                else throw (new System.ArgumentException("[4] Instance <" + name + "> not created yet!!"));
            }
            MJH_CommonData cd = (MJH_CommonData)obj;
            return cd.MJH_Self;
        }

        public static object GetInstanceObject(string name)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                    if (instances.ContainsKey(name))              // ContainsKey
                        obj = instances[name] as object;
                    else throw (new System.ArgumentException("[3] Instance <" + name + "> not created yet!!"));
                }
                else throw (new System.ArgumentException("[4] Instance <" + name + "> not created yet!!"));
            }
            return obj;
        }

        public static object GetInstance(string serialno)
        {
            Object obj = null;
            Dictionary<string, object> instances;
            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    foreach (KeyValuePair<string, object> entry in instances)
                    {
                        // do something with entry.Value or entry.Key
                        if (((MJH_CommonData)entry.Value).MJH_SerialNo == serialno)
                        {
                            return entry.Value;
                        }
                    }
                }
            }
            return obj;
        }

        public static string GetClassBySerialNo(string serialno)
        {
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;
            if (Application.Current.Resources.Contains("Instances"))
            {
                lock (LockInstances)
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    foreach (KeyValuePair<string, object> entry in instances)
                    {
                        // do something with entry.Value or entry.Key
                        if (((MJH_CommonData)entry.Value).MJH_SerialNo == serialno)
                        {
                            if (Application.Current.Resources.Contains("Classes"))
                            {
                                classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                                if (classes.ContainsKey(entry.Key))           // ContainsKey
                                {
                                    return classes[entry.Key];
                                }
                            }
                        }
                    }
                }
            }
            return "";
        }

        public static object GetInstance(string name, string classname)
        {
            Object obj;
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                    if (instances.ContainsKey(name))              // ContainsKey
                        obj = instances[name] as object;
                    else throw (new System.ArgumentException("[3] Instance <" + name + "> not created yet!!"));
                }
                else throw (new System.ArgumentException("[4] Instance <" + name + "> not created yet!!"));
            }
            return obj;
        }

        public static void DeleteInstance(string name)
        {
            // name is either Name.MJH_SNOserialnumber
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                    bool x;
                    string serialno;
                    if (instances.ContainsKey(name))       // name normally is xx.MJH_SNOnumber         // ContainsKey
                    {
                        serialno = ((MJH_CommonData)instances[name]).MJH_SerialNo;
                        x = instances.Remove(name);
                        x = classes.Remove(name);
                        string newname = name + "MJH_SNO" + serialno;
                        if (instances.ContainsKey(newname)) x = instances.Remove(newname);        // ContainsKey
                        if (classes.ContainsKey(newname)) x = classes.Remove(newname);			// ContainsKey
                    }
                    // Check if deleting the current version (no serial number)
                    string oldname = name;
                    string oldserialno;
                    int i = oldname.IndexOf(".MJH_SNO");
                    if (i > -1)                                 // Serial no found
                    {
                        oldserialno = oldname.Substring(i + 8);
                        oldname = oldname.Substring(0, i);
                        if (instances.ContainsKey(oldname))				// ContainsKey
                        {
                            if (oldserialno == ((MJH_CommonData)instances[oldname]).MJH_SerialNo)
                            {
                                x = instances.Remove(oldname);
                                if (classes.ContainsKey(oldname)) x = classes.Remove(oldname);		// ContainsKey
                            }
                        }
                    }
                    Application.Current.Resources["Instances"] = instances;
                    Application.Current.Resources["Classes"] = classes;
                }
            }
        }

        public static void DeleteInstance(string name, string sno)
        {
            Dictionary<string, object> instances;
            Dictionary<string, string> classes;

            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
                    bool x;
                    if (instances.ContainsKey(name))       // name normally is xx.MJH_SNOnumber		// ContainsKey
                    {
                        string serialno = ((MJH_CommonData)instances[name]).MJH_SerialNo;
                        if (serialno == sno && classes.ContainsKey(name)) x = classes.Remove(name);    // ContainsKey
                        if (serialno == sno) x = instances.Remove(name);
                        string newname = name + ".MJH_SNO" + serialno;
                        if (instances.ContainsKey(newname)) x = instances.Remove(newname);       // ContainsKey
                        if (classes.ContainsKey(newname)) x = classes.Remove(newname);           // ContainsKey
                    }
                    Application.Current.Resources["Instances"] = instances;
                    Application.Current.Resources["Classes"] = classes;
                }
            }
        }

        public static string GetName(object instance)
        {
            Dictionary<string, object> instances;
            string name = "";
            if (Application.Current.Resources.Contains("Instances"))
            {
                instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                name = (string)instances.FirstOrDefault(x => x.Value == instance).Key;
            }
            return name;
        }

        public static string GetClassByName(string name)
        {
            // name = Instance name eg: "f.gr"
            // returns the name of class for the instance eg: "qwcGrid_Data"

            Dictionary<string, string> classes;

            if (Application.Current.Resources.Contains("Classes"))
				classes = Application.Current.Resources["Classes"] as Dictionary<string, string>;
            else return null;

            if(String.Equals(name, "qwc_Root") || String.Equals(name, "#") || 0 == name.Length) return "qwc_Root";
			else if (classes.ContainsKey(name)) return classes[name] as string;
            else return null;
        }

        public static object GetObjectByName(string name)
        {
            FrameworkElement obj = Application.Current.Resources["FrameworkElement"] as FrameworkElement;
            return obj.FindName(name);
        }

        public static object GetObjectByName(string objname, string name)
        {
            if (Application.Current.Resources.ContainsKey(objname))          // ContainsKey
            {
                FrameworkElement obj = Application.Current.Resources[objname] as FrameworkElement;
                return obj.FindName(name);
            }
            else
            {
                return null;
            }
        }

        public static string GetParentName(string name)
        {
            int i = name.LastIndexOf('.');
            string parent = "";
            if (i != -1)
            {
                parent = name.Remove(i);
                bool extra = false;
                if (name.Length > i + 8)                // ".MJH_SNO" should definitely be false 
                {
                    if (name.Substring(i + 1, 7) == "MJH_SNO") extra = true;
                    if (extra)
                    {
                        name = parent;
                        int i2 = name.LastIndexOf('.');
                        parent = "";
                        if (i2 != -1)
                        {
                            parent = name.Remove(i2);
                        }
                    }
                }
            }
            return parent;
        }

        public static string GetNameFromSelf(object self)
        {
            Dictionary<string, object> instances;
            string name = "";

            if (Application.Current.Resources.Contains("Instances"))
            {
                instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                name = (string)instances.FirstOrDefault(x => ((MJH_CommonData)x.Value).MJH_Self == self).Key;
            }
            return name;
        }

        public static object GetInstanceFromSelf(object self)
        {
            Dictionary<string, object> instances;
            object instance = null;

            if (Application.Current.Resources.Contains("Instances"))
            {
                instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                instance = instances.FirstOrDefault(x => ((MJH_CommonData)x.Value).MJH_Self == self).Value;
            }
            return instance;
        }

        public static object GetInstanceByName(string name)
        {
            Object obj = null;
            Dictionary<string, object> instances;
            lock (LockInstances)
            {
                if (Application.Current.Resources.Contains("Instances"))
                {
                    instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                    if (instances.ContainsKey(name))
                    {
                        obj = instances[name];
                    }
                }
            }
            return obj;
        }

        public static List<string> GetChildren(string name)
        {
            // name = name of Parent for which children required
            Dictionary<string, object> instances;
            List<string> children = null;
            if (Application.Current.Resources.Contains("Instances"))
            {
                instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                foreach (var item in instances)
                {
                    string xname = (string)item.Key;
                    int len = xname.Length;
                    if (name == xname.Substring(0, len))
                    {
                        string next = xname.Substring(len);
                        if (next != "")
                        {
                            if (next.Substring(0, 1) == ".")
                            {
                                next = next.Substring(1);   // remove first .
                                int i = next.IndexOf(".");
                                if (i != -1)
                                {
                                    next = next.Substring(0, i);
                                }
                                children.Add(name + "." + next);
                            }
                        }
                    }
                }
            }
            return children;
        }

        public static object GetProperty(string instance, string propertyname, object thisobj)
        {
            string classname = APL.GetClassByName(instance);
            Assembly assembly = APL.GetAssembly("DataBinding", thisobj);
            var obj = APL.GetInstance("DataBinding", classname, instance, null);
            Type cla = assembly.GetType("DataBinding" + "." + classname);
            MethodInfo method = cla.GetMethod("GetProperty");
            return method.Invoke(obj, new[] { propertyname });
        }
		public static object GetProperty(string name, string instance, string propertyname, object thisobj)
        {
            string classname = name + "_Data";
            Assembly assembly = APL.GetAssembly("DataBinding", thisobj);
            var obj = APL.GetInstance("DataBinding", classname, instance, null);
            Type cla = assembly.GetType("DataBinding" + "." + classname);
            MethodInfo method = cla.GetMethod("GetProperty");
            return method.Invoke(obj, new[] { propertyname });
        }
        public static void SetProperty(string instance, string propertyname, object thisobj, object value)
        {
            string classname = APL.GetClassByName(instance);
            Assembly assembly = APL.GetAssembly("DataBinding", thisobj);
            var obj = APL.GetInstance("DataBinding", classname, instance, null);
            Type cla = assembly.GetType("DataBinding" + "." + classname);
            MethodInfo method = cla.GetMethod("SetValue");
            method.Invoke(obj, new[] { propertyname, value });
        }
		public static void SetProperty(string name, string instance, string propertyname, object thisobj, object value)
        {
            string classname = name + "_Data";
            Assembly assembly = APL.GetAssembly("DataBinding", thisobj);
            var obj = APL.GetInstance("DataBinding", classname, instance, null);
            Type cla = assembly.GetType("DataBinding" + "." + classname);
            MethodInfo method = cla.GetMethod("SetValue");
            method.Invoke(obj, new[] { propertyname, value });
        }
        public static void SetPropertyScreen(string name, string instance, string propertyname, object thisobj, object value, bool screenentry)
        {
            string classname = name + "_Data";
            Assembly assembly = APL.GetAssembly("DataBinding", thisobj);
            var obj = APL.GetInstance("DataBinding", classname, instance, null);
            Type cla = assembly.GetType("DataBinding" + "." + classname);
            MethodInfo method = cla.GetMethod("SetValueScreen");
            method.Invoke(obj, new[] { propertyname, value, screenentry });
        }
        // myobject.SetPropertyValue("myProperty","myValue");
        // myobject.GetPropertyValue("myProperty");


        public static event EventReturnedEventHandler EventReturned;

        public static void RaiseEventReturned(string e)
        {
            if (EventReturned == null)
            {
            }
            else
            {
                EventReturned(e);
            }
        }

        public static Task<string> CallWebSocketAndWait(string message)
        {
            TaskCompletionSource<string> tcs = new TaskCompletionSource<string>();

            EventReturnedEventHandler handler = null;

            EventReturned += handler = (e) =>
            {
                EventReturned -= handler;
                bool x = tcs.TrySetResult(e);
            };

            //          WebSocket webSocket = (WebSocket) Application.Current.Resources["DirectWebSocket"];
            WebSocket webSocket = (WebSocket)Application.Current.Resources["WebSocket"];
            webSocket.Send(message);

            return tcs.Task;
        }

        public static void log(string message)
        {
            DateTime dt = DateTime.Now;
            string year = dt.Year.ToString();
            string month = "00" + dt.Month.ToString();
            month = month.Substring(month.Length - 2);
            string day = "00" + dt.Day.ToString();
            day = day.Substring(day.Length - 2);
            string t = year + "/" + month + "/" + day + "T";
            t = t + dt.ToString().Substring(11);
            string msec = "000" + dt.Millisecond.ToString();
            t = t + "." + msec.Substring(msec.Length - 3);
            CSHTML5.Interop.ExecuteJavaScript("console.log($0)", t + " " + message);
        }
    }

    public static class PropertyExtension
    {
        public static void SetPropertyValue(this object obj, string propName, object value)
        {
            obj.GetType().GetProperty(propName).SetValue(obj, value, null);
        }

        public static object GetPropertyValue(this object obj, string propName)
        {
            return obj.GetType().GetProperty(propName).GetValue(obj, null);
        }
    }
}
