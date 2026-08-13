using System;
using System.Collections.Generic;
using System.Linq;
using Windows.UI.Xaml;
//
namespace APLExtension
{
    public class MJH_CommonData
    {
    // Data Binding General Data class definition used as the Base Class
    //
		public string MJH_Instance { get; set; }  		// Instance name, eg MJH_Instance = "f.g" in 'f.g' qWC 'Grid'   
		public string MJH_Parent { get; set; }  		// Instance name of Parent
		public object MJH_ParentObj { get; set; }  	// Instance name of Parent Object
        public string MJH_Type { get; set; }     		// QWC type, eg MJH_Type = "APLGrid"          
        public object MJH_Self { get; set; }			// Underlying object, eg MJH_Self = new APLGrid
		public string MJH_ClassType {get;set;}			// Class type, eg MJH_ClassType = "qwcGrid_Data" 
		public object MJH_Class {get;set; }			// Class object, eg MJH_Class = new qwcGrid_Data 
	    public string MJH_SerialNo {get; set; }  		// Serial Number
		public bool MJH_Loaded {get;set;}			 	// Whether data is initialized 

		
        public MJH_CommonData(string name) { 
			MJH_Instance = name; 
			MJH_SerialNo = "";
			MJH_Loaded = false;
		}

        public static string GetName(string ns, MJH_CommonData instance)
        {
            Dictionary<string, object> instances;
            string name = "";

            if (Application.Current.Resources.Contains("Instances"))
            {
                instances = Application.Current.Resources["Instances"] as Dictionary<string, object>;
                name = (string) instances.FirstOrDefault(x => x.Value == instance.MJH_Self).Key;
            }
            return name;
        }
	}
}
