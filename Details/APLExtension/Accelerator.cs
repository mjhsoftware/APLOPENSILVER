using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI.Xaml;
using CSHTML5;
//
namespace APLExtension
{
    public static class Accelerator
    {
    // Class for supporting the Accelerator property in qWC
    // Dictionary<int, List<string>> accelerator
    // key   = (100xUnicode index of key) + key modifier 
	// value = List of instance names needing the Select event if key pressed
	// key Index "A"=65 "B"=66 "C"=67 "D"=68 "E"=69 "F"=70 "H"=72 "I"=73 "J"=74 "K"=75 "L"=76 "M"=77 "N"=78 "O"=79 "P"=80 "Q"=81 "R"=82 "S"=83 "T"=84 "U=85 "V"=86 "W"=87 "X"=88 "Y"=89 "Z"=90
	//           "0"=48 "1"=49 "2"=50 "3"=51 "4"=52 "5"=53 "6"=54 "7"=55 "8"=56 "9"=57  
	//           "F1=112 "F2"=113 "F3"=114 "F4"=115 "F5"=116 "F6"=117 "F7"=118 "F8"=119 "F9"=120 "F10"=121 "F11"=122 "F12"=123
    //           "F13=124 "F14"=125 "F15"=126 "F16"=127 "F17"=128 "F18"=129 "F19"=130 "F20"=131 "F21"=132 "F22"=133 "F23"=134 "F24"=135 
    //  Modifier "none"=0 "Shift"=1 "Shft"=1 "Ctrl"=2 "Ctl"=2 "Alt"=4 "AltGr"=8
	//bug 
		private static Dictionary<int, List<string>> accelerator;	     
		private static object LockAccelerator = new Object();

        public static void Add(int key, string instance)
        {
			lock(LockAccelerator)
			{
				if (Application.Current.Resources.Contains("AcceleratorData"))
				{
					accelerator = (Dictionary<int, List<string>>) Application.Current.Resources["AcceleratorData"];
				} else {	
					accelerator = new Dictionary<int, List<string>>();
				}
			    if (accelerator.ContainsKey(key))
				{
					List<string> names = accelerator[key];
					if (!names.Contains(instance))
					{
						names.Add(instance);
						Application.Current.Resources["AcceleratorData"] = accelerator;
					}
				} else	
				{
					if (0 == accelerator.Count)
					{
						Interop.ExecuteJavaScript("document.addEventListener('keydown', $0)",(Action<object>) RunonSelect_Accel);
					}
					List<string> names = new List<string>();
					names.Add(instance);
					accelerator.Add(key,names);
					Application.Current.Resources["AcceleratorData"] = accelerator;
				}
				
			}
        }
		
		public static void Remove(int key, string instance)
        {
			lock(LockAccelerator)
			{
				if (Application.Current.Resources.Contains("AcceleratorData"))
				{
					if (accelerator.ContainsKey(key))
					{
						List<string> names = accelerator[key];
						if (names.Contains(instance))
						{
							names.Remove(instance);		
							if (0 == names.Count) 
							{
								accelerator.Remove(key);
							}
						}
					}	
					if (0 == accelerator.Count)
					{
						Application.Current.Resources.Remove("AcceleratorData");
						Interop.ExecuteJavaScript("document.removeEventListener('keydown', $0)",(Action<object>) RunonSelect_Accel);
					} else
					{	
						Application.Current.Resources["AcceleratorData"] = accelerator;
					}	
				}
			}
        }
		
		public static void RunonSelect_Accel(object e)
        {
			if (Application.Current.Resources.Contains("AcceleratorData"))
			{
				int key = (int)Interop.ExecuteJavaScript("$0.keyCode", e);
				key = key * 100;
				bool shiftKey = (bool)Interop.ExecuteJavaScript("$0.shiftKey", e);
				if (shiftKey) key += 1;
				bool ctrlKey = (bool)Interop.ExecuteJavaScript("$0.ctrlKey", e);
				if (ctrlKey) key += 2;
				bool altKey = (bool)Interop.ExecuteJavaScript("$0.altKey", e);
				if (altKey) key += 4;
				bool metaKey = (bool)Interop.ExecuteJavaScript("$0.metaKey", e);
				if (metaKey) key += 8;
				if (accelerator.ContainsKey(key))
				{
					List<string> names = accelerator[key];
					string ds;
					foreach (string name in names)
					{
						TransferString xstring = new TransferString();
						xstring.Instance = name;
						xstring.Type = "QWCEventNoReturn";
						xstring.Data = "Select";
						xstring.Class = APL.GetClassByName(name);
						ds = TD.FromTransferString(xstring);
						CSHTML5.Extensions.WebSockets.WebSocket webSocket = (CSHTML5.Extensions.WebSockets.WebSocket)Application.Current.Resources["WebSocket"];
						webSocket.Send(ds);
					}
				}
				Interop.ExecuteJavaScript("$0.returnValue = false", e);
			}
		}
	}
}
