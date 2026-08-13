using CSHTML5;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
//
namespace APLExtension 
{
	
   public enum FullAlign
   {
		None,
		Top,
		Bottom,
		Left,
		Right
	}
	
	public class HintObject : BindableObject
    {
        public string Type = "HintObject";
        private string _instancetype;
        private object _instancevalue;
        private string _instancename;
        public string InstanceType
        {
            get { return _instancetype; }
            set { _instancetype = value; RaisePropertyChanged("InstanceType"); }
        }
        public object InstanceValue
        {
            get { return _instancevalue; }
            set { _instancevalue = value; RaisePropertyChanged("InstanceValue"); }
        }
        public string InstanceName
        {
            get { return _instancename; }
            set { _instancename = value; RaisePropertyChanged("InstanceName"); }
        }
        public string HowSet { get; set; } = "";           // Whether set as Name or Value(Class instance)
        public HintObject()
        {
            this.InstanceType = "";   // Indicates no type / like a null 
            this.InstanceValue = "";
            this.InstanceName = "";
            this.HowSet = "";
        }
        public HintObject(string source)
        {
            this.InstanceName = source;
            this.InstanceType = "";
            this.HowSet = "N";
        }
        public HintObject(string name, string type, object value)
        {
            this.InstanceName = name;
            this.InstanceType = type;
            this.InstanceValue = value;
            this.HowSet = "V";
        }
        public override string ToString()
        {
            return this.InstanceName;
        }
    }
   
	public class TipObject : BindableObject
    {
        public string Type = "TipObject";
        private object _instancevalue;
        private string _instancename;
        public string HowSet { get; set; } = "";           // Whether set as "N"ame or "V"alue(Class instance)
        public object InstanceValue
        {
            get { return _instancevalue; }
            set { _instancevalue = value; RaisePropertyChanged("InstanceValue"); }
        }
        public string InstanceName
        {
            get { return _instancename; }
            set { _instancename = value; RaisePropertyChanged("InstanceName"); }
        }
        public TipObject()
        {
            this.InstanceValue = "";
            this.InstanceName = "";
            this.HowSet = "";
        }
        public TipObject(string source)
        {
            this.InstanceName = source;
            this.InstanceValue = "";
            this.HowSet = "N";
        }
        public TipObject(string name, object value)
        {
            this.InstanceName = name;
            this.InstanceValue = value;
            this.HowSet = "V";
        }
        public override string ToString()
        {
            return this.InstanceName;
        }
    }
	
 	public class APLItem : BindableObject
	{
        private string _type;
        private object _value;
        public string Type
        {
            get { return _type; }
            set { _type = value; RaisePropertyChanged("Type"); }
        }
        public object Value
        {
            get { return _value; }
            set { _value = value; RaisePropertyChanged("Value"); }
        }
        public APLItem() {
            this.Type = "";   // Indicates no type / like a null 
            this.Value = "";
        }
        public APLItem(string source)
        {
			if (0 == source.Length)
            {
				this.Type = "S";
				this.Value = "";
			} else if (TD.startWithNumeric(source))
            {
                string[] s = TD.Split(source, " ");
                if (s.Length == 1)
                {
                    this.Type = "D";
                    this.Value = Convert.ToDouble(s[0]);
                } else
                {
                    List<Double> res = new List<Double>();
                    for (int ij = 0; ij < s.Length; ij++)
                    {
                        res.Add(Convert.ToDouble(s[ij]));
                    }
                    this.Type = "DV";
                    this.Value = res;
                }
			} else 
			{
				int ind = source.IndexOf(TD.delims4);
				string type;
				string data;
				if (ind == -1) {
					type = "S";
					data = source;
				} else
				{	
					type = source.Substring(0, ind);
					data = source.Substring(ind + 1);
				}
				BuildAPLItem(this, type, data);
			}	
        }
        public APLItem(string type, string value) {
            BuildAPLItem(this, type, value); 
        }
        public APLItem(int value)
        {
            this.Type = "I";
            this.Value = value;
        }
		
        public APLItem(int[] value)
        {
            this.Type = "IV";
            List<Int32> res = new List<Int32>();
            for (int i = 0; i < value.Length; i++)
			{
				res.Add(value[i]);	
			}
            this.Value = res;
        }
		
		public APLItem(double value)
        {
            this.Type = "D";
            this.Value = value;
        }

		public APLItem(double[] value)
        {
            this.Type = "DV";
            List<Double> res = new List<Double>();
            for (int i = 0; i < value.Length; i++)
			{
				res.Add(value[i]);	
			}
            this.Value = res;
        }
		
		public APLItem(bool value)
        {
            this.Type = "B";
            this.Value = value;
        }

		public APLItem(bool[] value)
        {
            this.Type = "BV";
            List<Boolean> res = new List<Boolean>();
            for (int i = 0; i < value.Length; i++)
			{
				res.Add(value[i]);	
			}
            this.Value = res;
        }
		
		public APLItem(DateTime value)
        {
            this.Type = "DT";
            this.Value = value;
        }

		public APLItem(DateTime[] value)
		{
            this.Type = "DTV";
            List<DateTime> res = new List<DateTime>();
            for (int i = 0; i < value.Length; i++)
			{
				res.Add(value[i]);	
			}
            this.Value = res;
        }
        public APLItem(string type, object value)
        {
            this.Type = type;
            this.Value = value;
        }
		public override string ToString()
		{
            string result = "";
            string type;

            type = this.Type;
            if ("" == type)
            {
                result = "";
            } else if ("I" == type)
            {
                result = "I" + TD.delims4 + ((int)this.Value).ToString();
            } else if (type == "S")
            {
                result = "S" + TD.delims4 + (String)this.Value;
            } else if (type == "D")
            {
                result = "D" + TD.delims4 + ((Double)this.Value).ToString();
            } else if (type == "B")
            {
                result = "B" + TD.delims4;
                if ("true" == ((Boolean)this.Value).ToString().ToLower())
                {
                    result += "1";
                } else
                {
                    result += "0";
                }
            } else if (type == "DT")
            {
                result = "DT" + TD.delims4 + ((DateTime)this.Value).ToString("MMddyyyyHHmmssfff");
            }
            else if (type == "SV")
            {
                result = "SV" + TD.delims4;
                if (this.Value != null)
                {
                    List<string> ivalue = this.Value as List<string>;
					if (ivalue == null) 
					{
						result += TD.delims3;
                    } else 
					{
						for (int i = 0; i < ivalue.Count; i++)
						{
							result = result + ivalue[i].ToString() + TD.delims3;
						}
						result = result.Substring(0, result.Length - TD.delims3.Length);
					}
				}	
            } else if (type == "IV")
            {
                result = "IV" + TD.delims4;
                if (this.Value != null)
                {
                    List<int> ivalue = this.Value as List<int>;
					if (ivalue == null) result += TD.delims3;
                    else 
					{
						for (int i = 0; i < ivalue.Count; i++)
						{
							result = result + ivalue[i].ToString() + " ";
						}
						result = result.Substring(0, result.Length - 1);
					}
				}	
            }
            else if (type == "DV")
            {
                result = "DV" + TD.delims4;
                if (this.Value != null)
                {
                    List<double> ivalue = this.Value as List<double>;
					if (ivalue == null) result += TD.delims3;
                    else 
					{
						for (int i = 0; i < ivalue.Count; i++)
						{
							result = result + ivalue[i].ToString() + " ";
						}
						result = result.Substring(0, result.Length - 1);
					}
				}	
            } else if (type == "BV")
            {
                result = "BV" + TD.delims4;
                if (this.Value != null)
                {
                    List<bool> ivalue = this.Value as List<bool>;
					if (ivalue == null) 
						result += TD.delims3;
                    else 
					{
						for (int i = 0; i < ivalue.Count; i++)
						{
							if ("true" == ivalue[i].ToString().ToLower())
							{
								result += "1 ";
							} else
							{
								result += "0 ";
							}
						}
						result = result.Substring(0, result.Length - 1);
					}
				}	
            } else if (type == "DTV")
            {
                result = "DTV" + TD.delims4;
                if (this.Value != null)
                {
                    List<DateTime> ivalue = this.Value as List<DateTime>;
					if (ivalue == null) result += TD.delims3;
                    else 
					{
						for (int i = 0; i < ivalue.Count; i++)
						{
							result = result + ivalue[i].ToString() + " ";
						}
					}
					result = result.Substring(0, result.Length - 1);
				}
            }
			return result;
        }
   
        private static void BuildAPLItem(APLItem aplitem, string type, string data)
        {
            if (type == "S")
            {
                aplitem.Type = "S";
                aplitem.Value = data;
            }
            else if (type == "I")
            {
                aplitem.Type = "I";
                aplitem.Value = Convert.ToInt32(data);
            }
            else if (type == "D")
            {
                aplitem.Type = "D";
                aplitem.Value = Convert.ToDouble(data);
            }
            else if (type == "B")
            {
                aplitem.Type = "B";
                aplitem.Value = TD.ConvertToBool(data);
            }
            else if (type == "DT")
            {
                aplitem.Type = "DT";
                aplitem.Value = DateTime.Parse(data);
            }
            else if (type == "SV")
            {
                aplitem.Type = "SV";
                aplitem.Value = TD.SplitList_String(data, TD.delims3);
            }
            else if (type == "IV")
            {
                aplitem.Type = "IV";
                if (data.Contains(TD.delims3))
                    aplitem.Value = TD.SplitList_Int32(data, TD.delims3);
                else
                    aplitem.Value = TD.SplitList_Int32(data, " ");
            }
            else if (type == "DV")
            {
                aplitem.Type = "DV";
                if (data.Contains(TD.delims3))
                    aplitem.Value = TD.SplitList_Double(data, TD.delims3);
                else
                    aplitem.Value = TD.SplitList_Double(data, " ");
            }
            else if (type == "DTV")
            {
                aplitem.Type = "DTV";
                if (data.Contains(TD.delims3))
                    aplitem.Value = TD.SplitList_DateTime(data, TD.delims3);
                else
                    aplitem.Value = TD.SplitList_DateTime(data, " ");
            }
            else
            {
                data = type + TD.delims4 + data;
                int ivalue = 0;
                double dvalue = 0;
                DateTime dtvalue = DateTime.MinValue;
                if (int.TryParse(data, out ivalue))
                {
                    aplitem.Type = "I";
                    aplitem.Value = ivalue;
                }
                else if (double.TryParse(data, out dvalue))
                {
                    aplitem.Type = "D";
                    aplitem.Value = dvalue;
                }
                else if ((bool) Interop.ExecuteJavaScript("validateDate($0)", data) && DateTime.TryParse(data, out dtvalue) && dtvalue != DateTime.MinValue)
                {
                    aplitem.Type = "DT";
                    aplitem.Value = dtvalue;

                }
                else
                {
                    aplitem.Type = "S";
                    aplitem.Value = data;
                }
            }
        }
    }

    public class APLItemRC : BindableObject
    {
        public APLItemRC() { }

        public APLItemRC(string value)
        {
            this.Type = "S";
            this.Value = value;
        }

        public APLItemRC(int value)
        {
            this.Type = "I";
            this.Value = value;
        }

        public APLItemRC(string type, object value)
        {
            this.Type = type;
            this.Value = value;
        }

        string _type;
        object _value;
        int _row = 0;
        int _column = 0;

        public string Type
        {
            get { return _type; }
            set { _type = value; RaisePropertyChanged("Type"); }
        }

        public object Value
        {
            get { return _value; }
            set { _value = value; RaisePropertyChanged("Value"); }
        }
        public int Row
        {
            get { return _row; }
            set { _row = value; RaisePropertyChanged("Row"); }
        }
        public int Column
        {
            get { return _column; }
            set { _column = value; RaisePropertyChanged("Column"); }
        }
    }

    public class APLElement : BindableObject
	{
       string _name;
	   int _celltype;
       Object _value;

       public string Name
       {
            get { return _name; }
            set { _name = value; RaisePropertyChanged("Name"); }
        }
		
		public int CellType
        {
            get { return _celltype; }
            set { _celltype = value; RaisePropertyChanged("CellType"); }
         }

		 public Object Value
         {
            get { return _value; }
            set { _value = value; RaisePropertyChanged("Value"); }
         }
	}
}
