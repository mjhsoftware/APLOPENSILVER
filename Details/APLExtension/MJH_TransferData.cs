using System;
using System.Text;
using Windows.Foundation;
using Windows.UI.Xaml;
using System.ComponentModel;
using System.Collections.Generic;
using System.Collections;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using TypeScriptDefinitionsSupport;
using CSHTML5;

namespace APLExtension
{
	/// <summary>
	// Simple class created to Transfer data 
	/// </summary>
	
	// Result is string representation to send to APL, 
	// if rank is 1 or 2 then it is prefixed by one of (followed by delims6) then data
	// actual singleton indices, actual row/column indices determined by shape   
	// -1 all data seperated bya delims2, actual row/column indices determined by shape   
	// -2 all data seperated by delims2 at end of each data point, and delims6 at end of each row 
	// -3 all data seperated by delims2, inidices given are length of each row when rank 2
	// missing data uses default value

	public class TransferString
	{
		public TransferString() { }
		public string Class { get; set; } = "";                 // Class holding data property
		public string Instance { get; set; } = "";              // Instance holding data property
		public string Type { get; set; } = "";                  // Type of the data property
		public string Name { get; set; } = "";                  // Name of the data property
		public string Data { get; set; } = "";                  // Actual string representation of the data for property
		public string Index { get; set; } = "";                 // Indices of data in non-zero rank properties 
		public string Args { get; set; } = "";                  //
		public string Extras { get; set; } = "";                // Shape of higher rank property data
		public string Trans { get; set; } = "";                 // Transaction number
		public string Action { get; set; } = "";                // Action to be performed
		public string SerialNo { get; set; } = "";              // Serial number of the Instance
	}
	public static class TD
	{
		public static string delims = "!mjh!";  // Between fields
		public static string delims2 = "[mjh]"; // Between data items of single field, like Items (use " " if all numbers) SV
		public static string delims3 = "{mjh}"; // Between source data or fields
		public static string delims4 = " ";       // Between APLItem Type and Value
		public static string delims5 = "<mjh>"; // Between messages from server - buffered sends
		public static string delims6 = "#mjh#"; // End of row for matrices

		static char[] numeric = new char[] { '-', '0', '1', '2', '3', '4', '5', '6', '7', '8', '9', '.' };

		public static List<APLItem> GetAPLItems(APLItem aplitem)
		{
			List<APLItem> result = new List<APLItem>();
			if ("S" == aplitem.Type) result.Add(new APLItem("S", (String)aplitem.Value));
			else if ("I" == aplitem.Type) result.Add(new APLItem("I", (Int32)aplitem.Value));
			else if ("D" == aplitem.Type) result.Add(new APLItem("D", (Double)aplitem.Value));
			else if ("DT" == aplitem.Type) result.Add(new APLItem("DT", (DateTime)aplitem.Value));
			else if ("B" == aplitem.Type) result.Add(new APLItem("B", (Boolean)aplitem.Value));
			return result;
		}
		
		public static string RemoveWhiteSpace(this string input)
		{
			// Extension method used as       newstring = oldstring.RemoveWhiteSpace();
			return new string(input.ToCharArray()
				.Where(c => !Char.IsWhiteSpace(c))
				.ToArray());
		}
		
		public static List<APLItem> GetAPLItems(List<APLItem> aplitems)
		{
			List<APLItem> result = new List<APLItem>();
			List<String> temps;
			List<Int32> tempi;
			List<Double> tempd;
			List<Boolean> tempb;
			List<DateTime> tempdt;
			for (int i = 0; i < aplitems.Count; i++)
			{
				if ("S" == aplitems[i].Type) result.Add(new APLItem("S", (String)aplitems[i].Value));
				else if ("I" == aplitems[i].Type) result.Add((APLItem)aplitems[i]);
				else if ("D" == aplitems[i].Type) result.Add(new APLItem("D", (Double)aplitems[i].Value));
				else if ("DT" == aplitems[i].Type) result.Add(new APLItem("DT", (DateTime)aplitems[i].Value));
				else if ("B" == aplitems[i].Type) result.Add(new APLItem("B", (Boolean)aplitems[i].Value));
				else if ("SV" == aplitems[i].Type)
				{
					temps = aplitems[i].Value as List<String>;
					for (int j = 0; j < temps.Count; j++)
						result.Add(new APLItem("S", (String)temps[j]));
				}
				else if ("IV" == aplitems[i].Type)
				{
					tempi = aplitems[i].Value as List<Int32>;
					for (int j = 0; j < tempi.Count; j++)
						result.Add(new APLItem("I", (Int32)tempi[j]));
				}
				else if ("DV" == aplitems[i].Type)
				{
					tempd = aplitems[i].Value as List<Double>;
					for (int j = 0; j < tempd.Count; j++) result.Add(new APLItem("D", (Double)tempd[j]));
				}
				else if ("BV" == aplitems[i].Type)
				{
					tempb = aplitems[i].Value as List<Boolean>;
					for (int j = 0; j < tempb.Count; j++) result.Add(new APLItem("B", (Boolean)tempb[j]));
				}
				else if ("DTV" == aplitems[i].Type)
				{
					tempdt = aplitems[i].Value as List<DateTime>;
					for (int j = 0; j < tempdt.Count; j++) result.Add(new APLItem("DT", (DateTime)tempdt[j]));
				}
			}
			return result;
		}
		public static double GetDouble(APLItem input)
		{
			Double result;
			if (input.Type == "I") result = (Double)(Int32)input.Value;        // Handles Int32                  
			else if (input.Type == "D") result = (Double)input.Value;          // Handles Double
			else if (input.Type == "S") result = Convert.ToDouble(input.Value.ToString().RemoveWhiteSpace());  // Handles String 
			else
			{    // Handles 0 and 1 which may reduce to Boolean 0 / 1
				Boolean res;
				try
				{
					res = Convert.ToBoolean(input.Value);
				}
				catch
				{
					res = Convert.ToBoolean(Convert.ToInt32(input.Value));
				}
				if (res) result = 1.0;     // Double 1 
				else result = 0.0;         // Double 0 
			}
			return result;
		}
		public static Int32 GetInt(string input)
		{
			return Convert.ToInt32(input.RemoveWhiteSpace());
		}
		
		public static Int32 GetInt(APLItem input)
		{
			Int32 result;
			if (input.Type == "I") result = (Int32)input.Value;					// Handles Int32                  
			else if (input.Type == "D") result = (Int32)(Double)input.Value;	// Handles Double
			else if (input.Type == "S") result = Convert.ToInt32(input.Value.ToString().RemoveWhiteSpace());  // Handles String
			else
			{    // Handles 0 and 1 which may reduce to Boolean 0 / 1
				Boolean res;
				try
				{
					res = Convert.ToBoolean(input.Value);
				}
				catch
				{
					res = Convert.ToBoolean(Convert.ToInt32(input.Value));
				}
				if (res) result = 1;    // Int32 1 
				else result = 0;        // Int32 0 
			}
			return result;
		}
		
		public static Boolean GetBool(APLItem input)
		{
			Boolean result;
			if (input.Type == "I") result = 1 == (Int32)input.Value;    // Handles Int32                  
			else if (input.Type == "D") result = 1 == (Double)input.Value;   // Handles Double
			else
			{    // Handles 0 and 1 which may reduce to Boolean 0 / 1
				if ("B" == input.Type) result = TD.ConvertToBool(((Int32)input.Value).ToString());
				else if ("I" == input.Type) result = TD.ConvertToBool(((Int32)input.Value).ToString());
				else result = TD.ConvertToBool(((Double)input.Value).ToString());
			}
			return result;
		}
		public static bool startWithNumeric(string toCheck)
		{
			return toCheck != null
					&& toCheck.Length > 0
					&& numeric.Any(c => c == toCheck[0]);
		}
		public static void RequestRedraw(string instance)
		{
			CSHTML5.Extensions.WebSockets.WebSocket webSocket = (CSHTML5.Extensions.WebSockets.WebSocket)Application.Current.Resources["WebSocket"];
			CSHTML5.Extensions.WebSockets.WebSocket directwebSocket = (CSHTML5.Extensions.WebSockets.WebSocket)Application.Current.Resources["DirectWebSocket"];

			TransferString xstring = new TransferString();
			xstring.Type = "RequestRedraw";
			xstring.Instance = instance;
			string d = TD.FromTransferString(xstring);
			directwebSocket.Send(d);
		}
		public static bool ConvertToBool(string s)
		{
			bool result;
			if (null == s || 0 == s.Length) result = false;
			else if (s == "0") result = false;
			else if (s == "1") result = true;
			else if (s == "I 0") result = false;
			else if (s == "I 1") result = true;
			else
			{
				try
				{
					result = Convert.ToBoolean(s);
				}
				catch
				{
					result = Convert.ToBoolean(Convert.ToInt32(s));
				}
			}
			return result;
		}
		public static List<string> SplitL(string source, string delim)
		{
			List<string> result;
			if (source == null || source.Length == 0) result = new List<string>();
			else {
				string[] stringSeparators = new string[] { delim };
				string[] blank = new string[1] { " " };
				if (blank.Any(stringSeparators.Contains))
					result = source.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries).ToList();
				else
					result = source.Split(stringSeparators, StringSplitOptions.None).ToList();
			}
			return result;
		}
		
		public static string[] Split(string source, string delim)
		{
			string[] result;
			if (source == null || source.Length == 0) result = new string[0];
			else {
				string[] stringSeparators = new string[] { delim };
				string[] blank = new string[1] { " " };
				if (blank.Any(stringSeparators.Contains))
					result = source.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries);
				else
					result = source.Split(stringSeparators, StringSplitOptions.None);
            }
			return result;
		}
		public static string[] Split(string source)
		{
			if (source.Contains(delims2)) return Split(source, delims2);
			else if (source.Contains(delims3)) return Split(source, delims3);
			else return Split(source, " ");
		}
		public static int[] SplitIV(string source, string delim)
		{
			if (source.Length == 0) return new int[0];
			else
			{
				string[] s;
				string[] stringSeparators = new string[] { delim };
				string[] blank = new string[1] { " " };
				if (blank.Any(stringSeparators.Contains))
					s = source.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries);
				else
					s = source.Split(stringSeparators, StringSplitOptions.None);
				int[] result = new int[s.Length];
				for (int i = 0; i < s.Length; i++) result[i] = Convert.ToInt32(s[i]);
				return result;
			}
		}
		public static int[] SplitIV(string source)
		{
			return SplitIV(source, " ");
		}

        public static List<int> SplitIL(string source, string delim)
		{
			List<int> result;
			if (source.Length == 0) return new List<int>();
			else
			{
				string[] s;
				string[] stringSeparators = new string[] { delim };
				string[] blank = new string[1] { " " };
				if (blank.Any(stringSeparators.Contains))
					s = source.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries);
				else
					s = source.Split(stringSeparators, StringSplitOptions.None);
				result = new List<int>();
				for (int i = 0; i < s.Length; i++) result.Add(Convert.ToInt32(s[i]));
			}
			return result;
		}
		public static List<int> SplitIL(string source)
		{
			return SplitIL(source, " ");
		}

        public static double[] SplitDV(string source, string delim)
		{
			double[] result;
			if (source.Length == 0) return new double[0];
			else
			{
				string[] s;
				string[] stringSeparators = new string[] { delim };
				string[] blank = new string[1] { " " };
				if (blank.Any(stringSeparators.Contains))
					s = source.Split(stringSeparators, StringSplitOptions.RemoveEmptyEntries);
				else
					s = source.Split(stringSeparators, StringSplitOptions.None);
				result = new double[s.Length];
				for (int i = 0; i < s.Length; i++) result[i] = Convert.ToDouble(s[i]);
			}
			return result;
		}
		public static double[] SplitDV(string source)
		{
			return SplitDV(source, " ");
		}


        public static List<APLItem> DoAPLItem(string s)
		{
			List<APLItem> aplitem = new List<APLItem>();
			if (s == null || 0 == s.Length)
			{
				aplitem.Add(new APLItem("S", ""));
				return (aplitem);
			}
			string inp;
			string[] sv = Split(s, delims2);
			for (int j= 0; j < sv.Length; j++) {
				inp = sv[j];	
				if (inp.StartsWith("IV "))
				{
					List<int> vals = SplitIL(inp.Substring(3, inp.Length - 3));
					for (int i = 0; i < vals.Count; i++) aplitem.Add(new APLItem("I", vals[i]));
				}
				else if (inp.StartsWith("DV "))
				{
					double[] vals = SplitDV(inp.Substring(3, inp.Length - 3));
					for (int i = 0; i < vals.Length; i++) aplitem.Add(new APLItem("D", vals[i]));
				}
				else if (inp.StartsWith("BV "))
				{
					inp = inp.Substring(3, inp.Length - 3);
					for (int i = 0; i < inp.Length; i++) 
						if (inp[i].Equals('T')) aplitem.Add(new APLItem(true)); 
						else aplitem.Add(new APLItem(false));
				}
				else if (inp.StartsWith("SV "))
				{
					string[] vals = Split(inp.Substring(3, inp.Length - 3), delims3);
					for (int i = 0; i < vals.Length; i++) aplitem.Add(new APLItem("S", vals[i]));
				}
				else if (inp.StartsWith("DTV "))
    			{
					string[] vals = Split(inp);
					for (int i = 1; i < vals.Length; i++)
					{
						int yr = Convert.ToInt32(vals[i].Substring(0, 4));
						int mth = Convert.ToInt32(vals[i].Substring(4, 2));
						int day = Convert.ToInt32(vals[i].Substring(6, 2));
						aplitem.Add(new APLItem("DT", new DateTime(yr, mth, day)));
					}
				}
				else if (inp.StartsWith("I "))
				{
					List<int> vals = SplitIL(inp.Substring(2, inp.Length - 2));
					for (int i = 0; i < vals.Count; i++) aplitem.Add(new APLItem("I", vals[i]));
				}
				else if (inp.StartsWith("D "))
				{
					double[] vals = SplitDV(inp.Substring(2, inp.Length - 3));
					for (int i = 0; i < vals.Length; i++) aplitem.Add(new APLItem("D", vals[i]));
				}
				else if (inp.StartsWith("B "))
				{
					for (int i = 2; i < inp.Length; i++) if (inp.Equals('T')) aplitem.Add(new APLItem("B", true)); else aplitem.Add(new APLItem("B", false));
				}
				else if (inp.StartsWith("S "))
				{
					string[] vals = Split(inp.Substring(2, inp.Length - 2), delims2);
					for (int i = 0; i < vals.Length; i++) aplitem.Add(new APLItem("S", vals[i]));
				}
				else if (inp.StartsWith("DT "))
				{
					string[] vals = Split(inp);
					for (int i = 1; i < inp.Length; i++)
					{
						int yr = Convert.ToInt32(vals[i].Substring(0, 4));
						int mth = Convert.ToInt32(vals[i].Substring(4, 2));
						int day = Convert.ToInt32(vals[i].Substring(6, 2));
						aplitem.Add(new APLItem("DT", new DateTime(yr, mth, day)));
					}
				}
				else
				{
					throw new InvalidOperationException("Cannot convert to APLItem - initial code invalid");
				}
			}
			return aplitem;
		}
		// Result is string representation to send to APL, 
		// if rank is 1 or 2 then it is prefixed by one of (followed by delims6) then data
		// actual singleton indices, actual row/column indices determined by shape   
		// -1 all data seperated by delims2, actual row/column indices determined by shape   
		// -2 all data seperated by delims2 at end of each data point, and delims6 at end of each row 
		// -3 all data seperated by delims2, inidices given are length of each row when rank 2
		// -4 data is indexed as a vector or square 
		//    (ie)  -4 [start row], start col, [height], [width] indices determined by shape 
		// missing data uses default value

// Add Data


		// Join APLItem   Rank 0
		public static string Join(APLItem s)
		{
			if (s == null) return "";
			else return s.ToString();
		}
		// Join String Rank 1 Array
		public static string Join(APLItem[] sv)
		{
			return Join(sv, new List<int>());
		}
		public static string Join(APLItem[] sv, List<int> index)
		{
			string result = "";
			if (sv != null)
			{
				if (index.Count != 0 && index[0] < 0)
				{
					foreach (APLItem s in sv) result += s.ToString() + delims2;
					result = result.Substring(0, result.Length - delims2.Length);
					result = "-1" + delims6 + result;
				}
				else
				{
					int i;
					string ind = "";
					for (i = 0; i < index.Count; i++)
					{
						result += ((APLItem)sv[index[i]]).ToString() + delims2;
						ind += index[i].ToString() + " ";
					}
					if (0 != i) result = result.Substring(0, result.Length - delims2.Length);
					if (0 != i) ind = ind.Substring(0, ind.Length - 1);
					result = ind + delims6 + result;
				}
			}
			return result;
		}
		// Join APLItem Rank 1 List
		public static string Join(List<APLItem> sl, int shape)
		{
			List<int> sh = new List<int>() {-1};
			return Join(sl, new List<int>(), sh);
		}
				
		public static string Join(List<APLItem> sl, List<int> shape)
		{
			return Join(sl, new List<int>(), shape);
		}
		
		public static string Join(List<APLItem> sl, int shape, string ve)
		{
			List<int> sh = new List<int>() {shape};
			return Join(sl, new List<int>() { -1 } , sh);
		}
		
		public static string Join(List<APLItem> sl, List<int> shape, string ve)
		{
			return Join(sl, new List<int>(), shape);
		}
		public static string Join(List<APLItem> sl, List<int> index, List<int> shape)
		{
			string result = "";
			if (sl != null)
			{
				string ind = "-1";
//				if (index.Count == 0) index.Add(-1);
				if (index.Count !=0 && index[0] < 0)     // Replace data
				{
					int i;
					if (sl.Count < shape[0]) ind = "-3";
					for (i = 0; i < sl.Count; i++) result += sl[i].ToString() + delims2;
					if (0 != i) result = result.Substring(0, result.Length - delims2.Length);
				}
				else
				{
					ind = "";
					for (int i = 0; i < index.Count; i++)
					{
						result += sl[index[i]].ToString() + delims2;
						ind += index[i].ToString() + " ";
					}
					if (0 != result.Length) result = result.Substring(0, result.Length - delims2.Length);
					if (0 != ind.Length) ind = ind.Substring(0, ind.Length - 1);
				}
				result = ind + delims6 + result;
			}
			return result;
		}
		// Join APLItem Rank 2 Array
		public static string Join(APLItem[,] sa)
		{
			return Join(sa, new List<int>());
		}
		public static string Join(APLItem[,] sa, List<int> index)
		{
			if (sa == null) return "";
			else
			{
				string result = "";
				int rows = sa.GetLength(0);
				int cols = sa.GetLength(0);
	//			if (index.Count == 0) index = new List<Int32>() { -1 };
				if (index.Count > (int)(sa.Length / 2)) index = new List<Int32>() { -1 };
				if (index.Count !=0 && index[0] == -1)
				{
					int i, j;
					result += "-1" + delims6;
					for (i = 0; i < rows; i++)
					{
						for (j = 0; j < cols; j++)
						{
							result += sa[i, j].ToString() + delims2;
						}
						if (0 != j) result = result.Substring(0, result.Length - delims2.Length);
						result += delims6;
					}
					if (0 != i) result = result.Substring(0, result.Length - delims6.Length);
				}
				else
				{
					int i;
					string ind = "";
					for (i = 0; i < index.Count; i++)
					{
						int row = (int)Math.Floor((double)index[i] / cols);
						int col = index[i] - (row * cols);
						result += sa[row, col].ToString() + delims2;
						ind += index[i].ToString() + " ";
					}
					if (0 != i)
					{
						result = result.Substring(0, result.Length - delims2.Length);
						ind = ind.Substring(0, ind.Length - 1);
					}
					result = ind + delims6 + result;
				}
				return result;
			}
		}
		// Join Rank 2 List
		public static string Join(List<List<APLItem>> sv, List<int> shape)
		{
			return Join(sv, new List<int>(){-1}, shape, new APLItem(""));
		}
		public static string Join(List<List<APLItem>> sv, int[] shape)
		{
			return Join(sv, new List<int>(){-1}, new List<int>(){shape[0],shape[1]}, new APLItem(""));
		}
		public static string Join(List<List<APLItem>> sv, List<int> index, List<int> shape)
		{
			return Join(sv, index, shape, new APLItem(""));
		}
		
		public static String Join(List<List<APLItem>> sv, List<int> index, List<int> shape, APLItem def)
		{
			string result = "";
			if (sv != null)
			{
				string ind = "";
				int i, j;
	//			if (index.Count == 0) index.Add(-1);
				if (index[0] < 0)     // Replace
				{
					if (sv.Count < shape[0]) index[0] = -3;
					for (i = 0; i < sv.Count; i++)
					{
						List<APLItem> sl = sv[i];
						if (sl.Count < shape[1]) index[0] = -3;
						for (j = 0; j < sl.Count; j++) result += sl[j].ToString() + delims2;
						ind += sl.Count.ToString() + " ";
					}
					if (0 != i) ind = ind.Substring(0, ind.Length - 1);
					if (index[0] == -1) ind = "-1";                         // overwrite if not -3
					else ind = index[0].ToString() + " " + ind;
					result = ind + delims6 + result; 
				}
				else
				{
					ind = "";
					int row, col;
					for (i = 0; i < index.Count; i++)
					{
						row = (int)Math.Floor((double)index[i] / shape[2]);    // shape[2] = max width to process index
						col = index[i] - row * shape[1];
						if (row < sv.Count && col < sv[row].Count)
						{
							result += sv[row][col].ToString() + delims2;
							ind += index[i].ToString() + " ";
						}
						else
						{
							result += def + delims2;
							ind += index[i].ToString() + " ";
						}
					}
					if (0 != i)
					{
						result = result.Substring(0, result.Length - delims2.Length);
						ind = ind.Substring(0, ind.Length - 1);
					}
					result = ind + delims6 + result;
				}
			}
			return result;
		}
		
		public static String Join(List<List<APLItem>> sv,  List<int> shape, string ve)
		{
		    List<int> index = new List<int> {-1};
			return Join(sv, index, shape, new APLItem(""), ve);
		}
		
		public static String Join(List<List<APLItem>> sv, List<int> index, List<int> shape, APLItem def, string ve)
		{
			string result = "";
			if (sv != null)
			{
				string ind = "";
				int i, j;
	//			if (index.Count == 0) index.Add(-1);
				if (index[0] < 0)     // Replace
				{
					if (sv.Count < shape[0]) index[0] = -3;
					for (i = 0; i < sv.Count; i++)
					{
						List<APLItem> sl = sv[i];
						if (sl.Count < shape[2+i]) index[0] = -3;
						for (j = 0; j < sl.Count; j++) result += sl[j].ToString() + delims2;
						ind += sl.Count.ToString() + " ";
					}
					if (0 != i) ind = ind.Substring(0, ind.Length - 1);
					if (index[0] == -1) ind = "-1";                         // overwrite if not -3
					else ind = index[0].ToString() + " " + ind;
					result = ind + delims6 + result; 
				}
				else
				{
					ind = "";
					int row, col;
					for (i = 0; i < index.Count; i++)
					{
						row = (int)Math.Floor((double)index[i] / shape[1]);   // Shape[1] = max width, used to calculate index
						col = index[i] - row * shape[1];
						if (row < sv.Count && col < sv[row].Count)
						{
							result += sv[row][col].ToString() + delims2;
							ind += index[i].ToString() + " ";
						}
						else
						{
							result += def + delims2;
							ind += index[i].ToString() + " ";
						}
					}
					if (0 != i)
					{
						result = result.Substring(0, result.Length - delims2.Length);
						ind = ind.Substring(0, ind.Length - 1);
					}
					result = ind + delims6 + result;
				}
			}
			return result;
		}
		
		// APLItem UnJoin 0
		public static APLItem UnJoinAPLItem_0(String s)
		{
			if (s == null) return new APLItem("");
			else return new APLItem(s);
		}

		public static List<APLItem> UnJoinAPLItem_1(String s)
		{
			if (s == null) return new List<APLItem>();
			else return DoAPLItem(s);
		}

		public static APLItem[] UnJoinAPLItem_1A(string s, string index, string shape, APLItem[] outs)
		{
			List<int> ind = SplitIL(index);
			int shp = Convert.ToInt32(shape);
			return UnJoinAPLItem_1A(s, ind, shp, outs);
		}

		public static APLItem[] UnJoinAPLItem_1A(string s, List<int> index, int shape, APLItem[] outs)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			if (0 != index.Count && -1 == index[0])
			{ // Replace data 
				outs = new APLItem[shape];
				for (int i = 0; i < Math.Min(shape, aplitem.Count); i++)
					outs[i] = aplitem[i];
			}
	//		else if (0 != index.Count && -2 == index[0])
	//		{  // Length of data
	//			int l;
	//			for (int i = 0; i < shape[0]; i++)
	//			{
	//				if (i > index.Count - 2) break;
	//				if (k > aplitem.Count - 1) break;
	//				l = index[i + 1];
	//				List<APLItem> o = new List<APLItem>();
	//				for (int j = 0; j < l; j++)
	//				{
	//					if (k > aplitem.Count - 1) break;
	//					o.Add(aplitem[k]);
	//					k++;
	//				}
	//				outs.Add(o);
	//			}
	//		}
	//		else if (0 != index.Count && -3 == index[0])
	//		{ // Actual indices based on shape
	//			int row, col;
	//			List<APLItem> o;
	//			for (int i = 0; i < index.Count - 2; i++)
	//			{
	//				if (k > aplitem.Count - 1) break;
	//				row = (int)Math.Floor((double)i / shape[1]);     // shape 1 is max width
	//				col = i - (shape[1] * (row - 1));
	//				o = outs[row];
	//				o[col] = aplitem[k];
	//				outs[row] = o;
	//				k++;
	//			}
	//		}
	//		else if (0 != index.Count && -4 == index[0])
	//		{ // Actual indices based on shape
	//			List<APLItem> o;
	//			for (int i = index[1] - 1; i < index[1] + index[3] - 1; i++)
	//			{
	//				while (i < outs.Count - 1) outs.Add(new List<APLItem>());
	//				o = outs[i];
	//				for (int j = index[2] - 1; j < index[2] + index[4] - 1; j++)
	//				{
	//					while (j < o.Count - 1) o.Add(new APLItem(""));
	//					o[j] = aplitem[k];
	//					k++;
	//				}
	//				outs[i] = o;
	//			}
	//		}
			else
			{ // Actual indices based on shape
				for (int i = 0; i < Math.Min(shape, aplitem.Count) - 1; i++)
					outs[index[i + 1] - 1] = aplitem[i];
			}
			return outs;
		}
		
		public static APLItem[] UnJoinAPLItem_1A(string s)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			return aplitem.ToArray();
		}
		public static List<APLItem> UnJoinAPLItem_1L(string s)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			return aplitem;
		}
		
		public static APLItem[,] UnJoinAPLItem_2A(string s)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			APLItem[,] ap = new APLItem[1,aplitem.Count]; 
		    for (int i=0;i<aplitem.Count;i++) ap[0,i] = aplitem[i];
			return ap;
		}
		public static List<List<APLItem>> UnJoinAPLItem_2L(string s)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			List<List<APLItem>> ap = new List<List<APLItem>>();
			ap.Add(new List<APLItem>());
			for (int i = 0;i<aplitem.Count;i++) ap[0].Add(aplitem[i]);
			return ap;
		}
		
		public static List<APLItem> UnJoinAPLItem_1L(string s, string index, string shape, List<APLItem> outs)
		{
			List<int> ind = SplitIL(index);
			int shp = Convert.ToInt32(shape);
			return UnJoinAPLItem_1L(s, ind, shp, outs);
		}
		
		public static List<APLItem> UnJoinAPLItem_1L(string s, string index, string shape, List<APLItem> outs, string ve)
		{
			List<int> ind = SplitIL(index);
			int shp = Convert.ToInt32(shape);
			return UnJoinAPLItem_1L(s, ind, shp, outs, ve);
		}

        public static List<APLItem> UnJoinAPLItem_1L(string s, List<int> index, int shape, List<APLItem> outs)
		{
			List<int> shp = new List<int>(){shape};
			return UnJoinAPLItem_1L(s, index, shp, outs);
		}
		
		public static List<APLItem> UnJoinAPLItem_1L(string s, List<int> index, int shape, List<APLItem> outs, string ve)
		{
			List<int> shp = new List<int>(){shape};
			return UnJoinAPLItem_1L(s, index, shp, outs, ve);
		}
		public static List<APLItem> UnJoinAPLItem_1L(string s, List<int> index, List<int> shape, List<APLItem> outs)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			int k = 0;
			if (0 != index.Count && -1 == index[0])  // Replace data 
				outs = aplitem;// '
//			else if (0 != index.Count && -2 == index[0])
//			{  // Length of data
//				while ((index[1] - 1) >= outs.Count) outs.Add(new APLItem(""));
//				for (int i = 0; i < index[1] - 1; i++) outs[i] = aplitem[i];
//			}
//			else if (0 != index.Count && -3 == index[0])
//			{ // Actual indices based on shape
//				for (int i = 1; i < index.Count - 1; i++)
//				{
//					while (index[i] > outs.Count) outs.Add(new APLItem(""));
//					outs[index[i] - 1] = aplitem[k];
//					k++;
//				}
//			}
//			else if (0 != index.Count && -4 == index[0])
//			{ // Actual indices based on shape
//				for (int i = index[1] - 1; i < index[1] + index[2] - 1; i++)
//				{
//					while (i >= outs.Count) outs.Add(new APLItem(""));
//					outs[i] = aplitem[k];
//					k++;
//				}
//			}
			else
			{ // Actual indices based on shape
				for (int i = 1; i < index.Count - 1; i++)
				{
					while (index[i] > outs.Count) outs.Add(new APLItem(""));
					outs[index[i] - 1] = aplitem[k];
					k++;
				}
			}
			return outs;
		}
		public static List<APLItem> UnJoinAPLItem_1L(string s, List<int> index, List<int> shape, List<APLItem> outs, string ve)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			int k = 0;
			if (0 != index.Count && -1 == index[0])  // Replace data 
				outs = aplitem;// '
//			else if (0 != index.Count && -2 == index[0])
//			{  // Length of data
//				while ((index[1] - 1) >= outs.Count) outs.Add(new APLItem(""));
//				for (int i = 0; i < index[1] - 1; i++) outs[i] = aplitem[i];
//			}
//			else if (0 != index.Count && -3 == index[0])
//			{ // Actual indices based on shape
//				for (int i = 1; i < index.Count - 1; i++)
//				{
//					while (index[i] > outs.Count) outs.Add(new APLItem(""));
//					outs[index[i] - 1] = aplitem[k];
//					k++;
//				}
//			}
//			else if (0 != index.Count && -4 == index[0])
//			{ // Actual indices based on shape
//				for (int i = index[1] - 1; i < index[1] + index[2] - 1; i++)
//				{
//					while (i >= outs.Count) outs.Add(new APLItem(""));
//					outs[i] = aplitem[k];
//					k++;
//				}
//			}
			else
			{ // Actual indices based on shape
				for (int i = 1; i < index.Count - 1; i++)
				{
					while (index[i] > outs.Count) outs.Add(new APLItem(""));
					outs[index[i] - 1] = aplitem[k];
					k++;
				}
			}
			return outs;
		}
		
		public static List<APLItem> UnJoinAPLItem_1E(string s, int index, int shape, List<APLItem> outs)
		{
			List<int> sh = new List<int>(){shape};
			List<int> ind = new List<int>(){index};
			return  UnJoinAPLItem_1E(s, ind, sh, outs);
		}
		public static List<APLItem> UnJoinAPLItem_1E(string s, List<int> index, int shape, List<APLItem> outs)
		{
			List<int> sh = new List<int>(){shape};
			return  UnJoinAPLItem_1E(s, index, sh, outs);
		}
		
		public static List<APLItem> UnJoinAPLItem_1E(string s, int index, List<int> shape, List<APLItem> outs)
		{
			List<int> ind = new List<int>(){index};
			return  UnJoinAPLItem_1E(s, ind, shape, outs);
		}
		public static List<APLItem> UnJoinAPLItem_1E(string s, List<int> index, List<int> shape, List<APLItem> outs)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			int k = 0;
			if (0 != index.Count && -1 == index[0])  // Replace data 
				outs = aplitem;// '
//			else if (0 != index.Count && -2 == index[0])
//			{  // Length of data
//				while ((index[1] - 1) >= outs.Count) outs.Add(new APLItem(""));
//				for (int i = 0; i < index[1] - 1; i++) outs[i] = aplitem[i];
//			}
//			else if (0 != index.Count && -3 == index[0])
//			{ // Actual indices based on shape
//				for (int i = 1; i < index.Count - 1; i++)
//				{
//					while (index[i] > outs.Count) outs.Add(new APLItem(""));
//					outs[index[i] - 1] = aplitem[k];
//					k++;
//				}
//			}
//			else if (0 != index.Count && -4 == index[0])
//			{ // Actual indices based on shape
//				for (int i = index[1] - 1; i < index[1] + index[2] - 1; i++)
//				{
//					while (i >= outs.Count) outs.Add(new APLItem(""));
//					outs[i] = aplitem[k];
//					k++;
//				}
//			}
			else
			{ // Actual indices based on shape
				for (int i = 1; i < index.Count - 1; i++)
				{
					while (index[i] > outs.Count) outs.Add(new APLItem(""));
					outs[index[i] - 1] = aplitem[k];
					k++;
				}
			}
			return outs;
		}

		public static APLItem[,] UnJoinAPLItem_2A(string s, string index, string shape, APLItem[,] outs)
		{
			List<int> ind = SplitIL(index);
			int[] shp = SplitIV(shape);
			return UnJoinAPLItem_2A(s, ind, shp, outs);
		}
		public static APLItem[,] UnJoinAPLItem_2A(string s, List<int> index, int[] shape, APLItem[,] outs)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			int k = 0;
			if (0 != index.Count && -1 == index[0])
			{ // Replace data 
				outs = new APLItem[shape[0], shape[1]];
				for (int i = 0; i < shape[0]; i++)
					for (int j = 0; j < shape[1]; j++)
					{
						if (k < aplitem.Count) outs[i, j] = aplitem[k];
						k++;
					}

			}
//			else if (0 != index.Count && -2 == index[0])
//			{  // Length of data
//				int l;
//				for (int i = 0; i < shape[0]; i++)
//				{
//					l = (int)Math.Min(index[i + 1], shape[1]);
//					for (int j = 0; j < l; j++)
//					{
//						outs[i, j] = aplitem[k];
//						k++;
//					}
//				}
//			}
//			else if (0 != index.Count && -3 == index[0])
//			{ // Actual indices based on shape
//				int row, col;
//				for (int i = 1; i < index.Count - 1; i++)
//				{
//					row = (int)Math.Floor((double)i / shape[1]);
//					col = i - (row * i);
//					outs[row, col] = aplitem[k];
//					k++;
//				}
//			}
//			else if (0 != index.Count && -4 == index[0])
//			{ // Actual indices based on shape
//				for (int i = index[1] - 1; i < index[1] + index[3] - 1; i++)
//					for (int j = index[2] - 1; j < index[2] + index[4] - 1; j++)
//					{
//						outs[i, j] = aplitem[k];
//						k++;
//					}
//			}
			else
			{ // Actual indices based on shape
				int row, col;
				for (int i = 1; i < index.Count - 1; i++)
				{
					row = (int)Math.Floor((double)i / shape[1]);
					col = i - (row * i);
					outs[row, col] = aplitem[k];
					k++;
				}
			}
			return outs;
		}
		public static List<List<APLItem>> UnJoinAPLItem_2L(string s, string index, string shape, List<List<APLItem>> outs)
		{
			List<int> ind = SplitIL(index);
			int[] shp = SplitIV(shape);
			return UnJoinAPLItem_2L(s, ind, shp, outs);
		}

		public static List<List<APLItem>> UnJoinAPLItem_2L(string s, List<int> index, int[] shape, List<List<APLItem>> outs)
		{
			List<APLItem> aplitem = DoAPLItem(s);
			int k = 0;
			if (0 != index.Count && -1 == index[0])
			{ // Replace data 
				outs = new List<List<APLItem>>();
				for (int i = 0; i < shape[0]; i++)
				{
					List<APLItem> o = new List<APLItem>();
					for (int j = 0; j < shape[1]; j++)
					{
						if (k > aplitem.Count - 1) break;
						o.Add(aplitem[k]);
						k++;
					}
					outs.Add(o);
					if (k > aplitem.Count - 1) break;
				}
			}
//			else if (0 != index.Count && -2 == index[0])
//			{  // Length of data
//				int l;
//				for (int i = 0; i < shape[0]; i++)
//				{
//					if (i > index.Count - 2) break;
//					if (k > aplitem.Count - 1) break;
//					l = index[i + 1];
//					List<APLItem> o = new List<APLItem>();
//					for (int j = 0; j < l; j++)
//					{
//						if (k > aplitem.Count - 1) break;
//  					o.Add(aplitem[k]);
//						k++;
//					}
//					outs.Add(o);
//				}
//			}
//			else if (0 != index.Count && -3 == index[0])
//			{ // Actual indices based on shape
//				int row, col;
//				List<APLItem> o;
//				for (int i = 0; i < index.Count - 2; i++)
//				{
//					if (k > aplitem.Count - 1) break;
//					row = (int)Math.Floor((double)i / shape[1]);
//					col = i - (shape[1] * (row - 1));
//					o = outs[row];
//					o[col] = aplitem[k];
//					outs[row] = o;
//					k++;
//				}
//			}
//			else if (0 != index.Count && -4 == index[0])
//			{ // Actual indices based on shape
//				List<APLItem> o;
//				for (int i = index[1] - 1; i < index[1] + index[3] - 1; i++)
//				{
//					while (i < outs.Count - 1) outs.Add(new List<APLItem>());
//					o = outs[i];
//					for (int j = index[2] - 1; j < index[2] + index[4] - 1; j++)
//					{
//						while (j < o.Count - 1) o.Add(new APLItem(""));
//						o[j] = aplitem[k];
//						k++;
//					}
//					outs[i] = o;
//				}
//			}
			else
			{ // Actual indices based on shape
				int row, col;
				List<APLItem> o;
				for (int i = 0; i < index.Count; i++)
				{
					for (k=0; k < aplitem.Count; k++)
					{
						row = (int)Math.Floor((double)i / shape[1]);
						col = i - (shape[1] * row);
						while (row >= outs.Count) outs.Add(new List<APLItem>());
						o = outs[row];
						while (col >= o.Count) o.Add(new APLItem(""));    		 
						o[col] = aplitem[k];
						outs[row] = o;
					}
				}
			}
			return outs;
		}
		public static List<List<APLItem>> UnJoinAPLItem_2E(string s, int index, List<int> shape)
		{
			List<int> ind = new List<int>(){index};
			return  UnJoinAPLItem_2E(s, ind, shape);
		}
		
		public static List<List<APLItem>> UnJoinAPLItem_2E(string s, List<int> index, List<int> shape)
        {
            string[] sv = Split(s, delims2);
			List<List<APLItem>> outs = new List<List<APLItem>>();
            List<APLItem> aplitem;
            List<APLItem> o;
//          int k = 0;
//          if (0 != index.Count && -1 == index[0])
//          { // Replace data 
            for (int i = 0; i < sv.Length; i++)           // Rows
            {
                aplitem = DoAPLItem(sv[i]);
                o = new List<APLItem>();
                for (int j = 0; j < aplitem.Count; j++)
					o.Add(aplitem[j]);
                outs.Add(o);
            }
//            } else
//            { // Actual indices based on shape
//                int row, col;
//				o = new List<APLItem>();
//				for (int i=0;i<index.Count;i++){
//                 aplitem = DoAPLItem(sv[i]);
//					for (int j=0;j<aplitem.Count;j++)
//						o.Add(aplitem[j]);
//                }
//				outs.Add(o);
//            }
            return outs;
        }
		
	//	public static List<List<Visibility>> MSplitList_Visibility(string source)
	//	{
	//		List<List<Visibility>> result = new List<List<Visibility>>();
	//		for (int i = 0; i < source.Length; i++)
	//		{
	//			if ("V" == source[i] || "v" == source[i]) result
//						}0
//		}

		public static List<Visibility> SplitList_Visibility(string source)
		{
			List<Visibility> result = new List<Visibility>();
			for (int i=0;i<source.Length;i++)
			{
				if ('V' == source[i] || 'v' == source[i]) result.Add(Visibility.Visible);
                else result.Add(Visibility.Collapsed);
            }				
			return result;
		}
		public static Visibility Split_Visibility(string source)
		{
			Visibility result;
			if (0 == source.Length) result = Visibility.Visible;
			else if ('V' == source[0] || 'v' == source[0]) result = Visibility.Visible;
            else result = Visibility.Collapsed;
        	return result;
		}

		public static List<List<bool>> MSplitList_Boolean(string source)
		{
			return new List<List<bool>>();
		}
		public static List<bool> SplitList_Boolean(string source, string delim)
		{
			string[] s = Split(source, delim);
			List<bool> result = new List<bool>();
			foreach (string data in s) result.Add(TD.ConvertToBool(data));
			return result;
		}
		public static List<bool> SplitList_Boolean(string source)
		{
			return SplitList_Boolean(source, " ");
		}

		public static List<List<APLItem>> MSplitList_APLItem(string source)
		{
			string[] buffer = Split(source, delims6);
			List<List<APLItem>> result = new List<List<APLItem>>();
			for (int i = 0; i < buffer.Length; i++)
			{
				result.Add(SplitList_APLItem(buffer[i]));
			}
			return result;
		}
		public static List<APLItem> SplitList_APLItem(string source)
		{
			return SplitList_APLItem(source, delims2);
		}
		public static List<APLItem> SplitList_APLItem(string origsource, string delim)
		{
			List<APLItem> result = new List<APLItem>();
			string[] buffer = Split(origsource, delim);
			if (buffer.Length == 1 && buffer[0].Substring(0, 3) == "SV ")
			{
				string[] buffer2 = Split(buffer[0].Substring(3), delims3);
				for (int i = 0; i < buffer2.Length; i++) result.Add(new APLItem(buffer2[i]));
			}
			else for (int i = 0; i < buffer.Length; i++) result.Add(new APLItem(buffer[i]));
			return result;
		}

		public static List<Point> SplitList_Point(string source)
		{
			return SplitList_Point(source, " ");
		}
		public static List<Point> SplitList_Point(string source, string delim)
		{
			List<Point> result = new List<Point>();

			string[] s = Split(source, " ");
			Point p;
			for (int i = 0; i < s.Length; i++)
			{
				p = new Point();
				p.Y = Convert.ToDouble(s[i]);
				i++;
				if (i < s.Length) p.X = Convert.ToDouble(s[i]);
				result.Add(p);
			}
			return result;
		}
		public static List<List<int>> MSplitList_Int32(string source)
		{
			string[] buffer = Split(source, delims6);
			List<List<Int32>> result = new List<List<Int32>>();
			for (int i = 0; i < buffer.Length; i++)
			{
				result.Add(SplitList_Int32(buffer[i]));
			}
			return result;
		}
		public static List<int> SplitList_Int32(string source)
		{
			return SplitList_Int32(source, " ");
		}
		public static List<int> SplitList_Int32(string source, string delim)
		{
			string[] s = Split(source, delim);
			List<int> result = new List<int>();
			foreach (string data in s) result.Add(Convert.ToInt32(data));
			return result;
		}
		public static List<string> SplitList_String(string source)
		{
			return SplitList_String(source, delims2);
		}
		public static List<string> SplitList_String(string source, string delim)
		{
			string[] s = Split(source, delim);
			List<string> result = new List<string>();
			foreach (string data in s) result.Add(data);
			return result;
		}
		public static List<Double> SplitList_Double(string source)
		{
			return SplitList_Double(source, " ");
		}

		public static List<Double> SplitList_Double(string source, string delim)
		{
			List<Double> result = new List<Double>();
			double d;
			string[] s = Split(source, " ");
			foreach (string data in s) result.Add(Convert.ToDouble(data));
			return result;
		}
		public static List<DateTime> SplitList_DateTime(string source)
		{
			return SplitList_DateTime(source, " ");
		}
		public static List<DateTime> SplitList_DateTime(string source, string delim)
		{
			string[] s = Split(source, delim);
			List<DateTime> result = new List<DateTime>();
			foreach (string data in s) result.Add(DateTime.Parse(data));
			return result;
		}
		public static int[] ListToArray_Double(List<int> s)
		{
			int[] result = new int[s.Count];
			for (int i = 0; i < s.Count; i++) result[i] = s[i];
			return result;
		}
		public static int[] ListToArray_Int32(List<int> s)
		{
			int[] result = new int[s.Count];
			for (int i = 0; i < s.Count; i++) result[i] = s[i];
			return result;
		}

		public static APLItem ToAPLItem(string source)
		{
			return new APLItem(source);
		}
		public static string FromAPLItem(APLItem aplitem)
		{
			return aplitem.ToString();
		}
		public static string JoinAPLItem(APLItem[] aplitems, string delim)
		{
			string result = "";
			for (int i = 0; i < aplitems.Length; i++) result += TD.FromAPLItem(aplitems[i]) + delim;

			if (0 != result.Length) result = result.Substring(0, result.Length - delim.Length);
			return result;
		}
		public static string JoinAPLItem(APLItem[] aplitems)
		{
			return JoinAPLItem(aplitems, delims2);
		}

		public static bool StringEqual(String[] str1, String[] str2)
		{
			bool result = true;
			if (str1.Length == str2.Length)
			{
				for (int i = 0; i < str1.Length; i++)
				{
					if (str1[i] != str2[i])
					{
						result = false;
						break;
					}
				}
			}
			else result = false;
			return result;
		}
		public static TransferString ToTransferString(string source)
		{
			TransferString result = new TransferString();
			string[] s = TD.Split(source, delims);
			string parm;
			for (int i = 0; i < s.Length; i++)
			{
				parm = s[i].Substring(0, 2);
				if (parm == "Cl") result.Class = s[i].Substring(2);
				else if (parm == "Is") result.Instance = s[i].Substring(2);
				else if (parm == "Ty") result.Type = s[i].Substring(2);
				else if (parm == "Na") result.Name = s[i].Substring(2);
				else if (parm == "Da") result.Data = s[i].Substring(2);
				else if (parm == "In") result.Index = s[i].Substring(2);
				else if (parm == "Ar") result.Args = s[i].Substring(2);
				else if (parm == "Ex") result.Extras = s[i].Substring(2);
				else if (parm == "Tr") result.Trans = s[i].Substring(2);
				else if (parm == "Ac") result.Action = s[i].Substring(2);
				else if (parm == "Se") result.SerialNo = s[i].Substring(2);
			}
			if (null == result.Trans || 0 == result.Trans.Length)
			{
				// throw(new ArgumentException("Invalid Transaction"));
				result.Trans = APL.Transaction();
			}
			return result;
		}
		public static String FromTransferString(TransferString ts)
		{
			String result = "";
			if (null == ts.Trans || 0 == ts.Trans.Length) ts.Trans = APL.Transaction();
			if (ts.Class != null && 0 != ts.Class.Length) result += "Cl" + ts.Class + delims;
			if (ts.Instance != null && 0 != ts.Instance.Length) result += "Is" + ts.Instance + delims;
			if (ts.Type != null && 0 != ts.Type.Length) result += "Ty" + ts.Type + delims;
			if (ts.Name != null && 0 != ts.Name.Length) result += "Na" + ts.Name + delims;
			if (ts.Data != null && 0 != ts.Data.Length) result += "Da" + ts.Data + delims;
			if (ts.Index != null && 0 != ts.Index.Length) result += "In" + ts.Index + delims;
			if (ts.Args != null && 0 != ts.Args.Length) result += "Ar" + ts.Args + delims;
			if (ts.Extras != null && 0 != ts.Extras.Length) result += "Ex" + ts.Extras + delims;
			if (ts.Trans != null && 0 != ts.Trans.Length) result += "Tr" + ts.Trans + delims;
			if (ts.Action != null && 0 != ts.Action.Length) result += "Ac" + ts.Action + delims;
			if (ts.SerialNo != null && 0 != ts.SerialNo.Length) result += "Se" + ts.SerialNo + delims;
			if (result.Length >= delims.Length) result = result.Substring(0, result.Length - delims.Length);
			return result;
		}
		public static object GetConvertedData(string data, Type type)
		{
			object obj;
			string name = type.Name;
			if (name == "String") obj = data;
			else if (name == "Boolean")
			{
				obj = false;
				if (data == "1" || "TRUE" == data.ToUpper()) obj = true;
			}
			else if (name == "List") obj = new List<string>(TD.Split(data, delims2));
			else if (name == "String[]") obj = TD.Split(data, delims2);
			else if (name == "Int32") obj = Convert.ChangeType(data, type);
			else if (name == "Double") obj = Convert.ChangeType(data, type);
			else obj = Convert.ChangeType(data, type);
			return obj;
		}
		public static List<List<APLElement>> SplitMatrixDouble(string source, int rows, int cols)
		{
			string[] s = Split(source, " ");
			List<List<APLElement>> result;
			result = new List<List<APLElement>>();
			List<APLElement> row;
			int cint = 0;
			row = new List<APLElement>();
			foreach (string data in s)
			{
				APLElement aplelement = new APLElement();
				if (cint < cols)
				{
					aplelement.Name = cint.ToString();
					aplelement.Value = Convert.ToDouble(data);
					row.Add(aplelement);
				}
				else
				{
					result.Add(row);
					cint = 0;
					row = new List<APLElement>();
					aplelement.Name = cint.ToString();
					aplelement.Value = Convert.ToDouble(data);
					row.Add(aplelement);
				}
				cint++;
			}
			if (rows != 0) result.Add(row);
			return result;
		}
		public static string JoinMatrix(List<List<APLElement>> oc, string delim)
		{
			string result = "";
			string s = "";
			foreach (List<APLElement> row in oc)
			{
				foreach (APLElement obj in row)
				{
					if (obj.Value is Int32) s = "I " + obj.Value.ToString();
					else if (obj.Value is String) s = "S " + (String)obj.Value;
					else if (obj.Value is Double) s = "D " + obj.Value.ToString();
					else if (obj.Value is Boolean) s = "B " + obj.Value.ToString();
					else if (obj.Value is int[])
					{
						s = "";
						int[] ivalue = obj.Value as int[];
						for (int i = 0; i < ivalue.Length; i++) s += "," + ivalue[i].ToString();
						s = "IV" + s.Substring(1);
					}
					else if (obj.Value is DateTime) s = "DT" + ((DateTime)obj.Value).ToString("MMddyyyyHHmmssfff");
					result = result + s + delim;
				}
			}
			if (0 != result.Length) result = result.Substring(0, result.Length - delim.Length);
			return result;
		}
		public static List<List<APLElement>> SplitMatrix(string source, string delim, int rows, int cols)
		{
			List<List<APLElement>> result;
			if (startWithNumeric(source)) result = SplitMatrixDouble(source, rows, cols);
			else
			{
				string[] s = Split(source, delim);
				result = new List<List<APLElement>>();
				List<APLElement> row;
				row = new List<APLElement>();
				int cint = 0;
				for (int i = 0; i < s.Length; i++)
				{
					string type = s[i].Substring(0, 2);
					string data = s[i].Substring(2);
					APLElement aplelement = new APLElement();
					if (cint < cols)
					{
						if (type == "S ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = data;
							row.Add(aplelement);
						}
						else if (type == "I ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = Convert.ToDouble(data);
							row.Add(aplelement);
						}
						else if (type == "D ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = Convert.ToDouble(data);
							row.Add(aplelement);
						}
						else if (type == "B ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = TD.ConvertToBool(data);
							row.Add(aplelement);
						}
						else if (type == "IV")
						{
							aplelement.Name = cint.ToString();
							char[] delimiters = new char[] { ',', ' ' };
							string[] stringArray = data.Split(delimiters);
							int[] intArray = new int[stringArray.Length];
							for (int ind = 0; ind < stringArray.Length; ind++)
								intArray[ind] = int.Parse(stringArray[ind]);
							aplelement.Value = intArray;
						}
						else if (type == "DT ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = DateTime.Parse(data);
							row.Add(aplelement);
						}
						else
						{
							if (startWithNumeric(type))
							{
								aplelement.Name = cint.ToString();
								aplelement.Value = Convert.ToDouble(data);
								row.Add(aplelement);
							}
							else
							{
								aplelement.Name = cint.ToString();
								aplelement.Value = type + data;
								row.Add(aplelement);
							}
						}
					}
					else
					{
						result.Add(row);
						cint = 0;
						row = new List<APLElement>();
						if (type == "S ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = data;
							row.Add(aplelement);
						}
						else if (type == "I ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = Convert.ToDouble(data);
							row.Add(aplelement);
						}
						else if (type == "D ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = Convert.ToDouble(data);
							row.Add(aplelement);
						}
						else if (type == "B ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = TD.ConvertToBool(data);
							row.Add(aplelement);
						}
						else if (type == "IV")
						{
							aplelement.Name = cint.ToString();
							char[] delimiters = new char[] { ',', ' ' };
							string[] stringArray = data.Split(delimiters);
							int[] intArray = new int[stringArray.Length];
							for (int ind = 0; ind < stringArray.Length; ind++)
								intArray[ind] = int.Parse(stringArray[ind]);
							aplelement.Value = intArray;
						}
						else if (type == "DT ")
						{
							aplelement.Name = cint.ToString();
							aplelement.Value = DateTime.Parse(data);
							row.Add(aplelement);
						}
						else
						{
							if (startWithNumeric(type))
							{
								aplelement.Name = cint.ToString();
								aplelement.Value = Convert.ToDouble(data);
								row.Add(aplelement);
							}
							else
							{
								aplelement.Name = cint.ToString();
								aplelement.Value = type + data;
								row.Add(aplelement);
							}
						}
					}
					cint++;
				}
				if (rows != 0) result.Add(row);
			}
			return result;
		}
		public static object ConvertToBest(object inp)
		{
			if (inp == null) return inp;
			if (inp is string)
			{
				string str = inp as string;
				bool bvalue;
				if (bool.TryParse(str, out bvalue)) return bvalue;
				else
				{
					int ivalue;
					if (int.TryParse(str, out ivalue)) return ivalue;
					else
					{
						double dvalue;
						if (double.TryParse(str, out dvalue)) return dvalue;
						else return str;
					}
				}
			}
			else return inp;
		}

		//	public static bool MatrixEqual(List<List<APLItem>> A, List<List<APLItem>> B)
		//	{
		//		int acount = A.Count;
		//		int bcount = B.Count;
		//		int j = Math.Max(acount, bcount);
		//		int vala;
		//		int valb;
		//		List<APLItem> rowA;
		//		List<APLItem> rowB;
		//		for (int i = 0; i < j ; i++)
		//		{ 
		//			if (acount < j && bcount < j)
		//			{
		//				rowA = A[i];
		//				rowB = B[i];
		//				int rowACount = rowA.Count;
		//				int rowBCount = rowB.Count;
		//				int ab = (int) Math.Max(rowACount, rowBCount);
		//				for (int k = 0; k < ab; k++)
		//				{
		//					if (k < rowACount && k < rowBCount) if (rowA[k] != rowB[k]) return false;
		//					if (k >= rowACount) if (0 != rowB[k]) return false;
		//					if (k >= rowBCount) if (0 != rowA[k]) return false;
		//				}
		//			} else if (acount >= j)
		//			{				
		//				rowB = B[i];
		//				for (int k = 0; k < rowB.Count; k++) if (0 != rowB[k]) return false;
		//			} else if (bcount >= j) 
		//			{
		//				rowA = A[i];
		//				for (int k = 0; k < rowA.Count; k++) if (0 != rowA[k]) return false;
		//			}
		//		}
		//		return true;
		//	}
		//	public static bool MatrixEqual(List<List<int>> A, List<List<int>> B)
		//	{
		//		int acount = A.Count;
		//		int bcount = B.Count;
		//		int j = Math.Max(acount, bcount);
		//		int vala;
		//		int valb;
		//		List<int> rowA;
		//		List<int> rowB;
		//		for (int i = 0; i < j ; i++)
		//		{ 
		//			if (acount < j && bcount < j)
		//			{
		//				rowA = A[i];
		//				rowB = B[i];
		//				int rowACount = rowA.Count;
		//				int rowBCount = rowB.Count;
		//				int ab = (int) Math.Max(rowACount, rowBCount);
		//				for (int k = 0; k < ab; k++)
		//				{
		//					if (k < rowACount && k < rowBCount) if (rowA[k] != rowB[k]) return false;
		//					if (k >= rowACount) if (0 != rowB[k]) return false;
		//					if (k >= rowBCount) if (0 != rowA[k]) return false;
		//				}
		//			} else if (acount >= j)
		//			{				
		//				rowB = B[i];
		//				for (int k = 0; k < rowB.Count; k++) if (0 != rowB[k]) return false;
		//			} else if (bcount >= j) 
		//			{
		//				rowA = A[i];
		//				for (int k = 0; k < rowA.Count; k++) if (0 != rowA[k]) return false;
		//			}
		//		}
		//		return true;
		//	}
		public static List<List<APLItem>> MatrixCopy(List<List<APLItem>> A)
		{
			List<List<APLItem>> result = new List<List<APLItem>>();
			for (int i = 0; i < A.Count; i++)
			{
				List<APLItem> row = A[i];
				List<APLItem> B = new List<APLItem>();
				for (int k = 0; k < row.Count; k++) B.Add(row[i]);
				result.Add(B);
			}
			return result;
		}
		public static List<List<int>> MatrixCopy(List<List<int>> A)
		{
			List<List<int>> result = new List<List<int>>();
			for (int i = 0; i < A.Count; i++)
			{
				List<int> row = A[i];
				List<int> B = new List<int>();
				for (int k = 0; k < row.Count; k++) B.Add(row[i]);
				result.Add(B);
			}
			return result;
		}
		public static List<List<double>> MatrixCopy(List<List<double>> A)
		{
			List<List<double>> result = new List<List<double>>();
			for (int i = 0; i < A.Count; i++)
			{
				List<double> row = A[i];
				List<double> B = new List<double>();
				for (int k = 0; k < row.Count; k++) B.Add(row[i]);
				result.Add(B);
			}
			return result;
		}
		public static List<List<bool>> MatrixCopy(List<List<bool>> A)
		{
			List<List<bool>> result = new List<List<bool>>();
			for (int i = 0; i < A.Count; i++)
			{
				List<bool> row = A[i];
				List<bool> B = new List<bool>();
				for (int k = 0; k < row.Count; k++) B.Add(row[i]);
				result.Add(B);
			}
			return result;
		}
		public static List<APLItem> ListCopy(List<APLItem> A)
		{
			List<APLItem> result = new List<APLItem>();
			for (int i = 0; i < A.Count; i++) result.Add(A[i]);
			return result;
		}
		public static List<int> ListCopy(List<int> A)
		{
			List<int> result = new List<int>();
			for (int i = 0; i < A.Count; i++) result.Add(A[i]);
			return result;
		}
	}
}
