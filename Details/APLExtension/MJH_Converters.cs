using System;
using Windows.UI.Xaml;
using System.ComponentModel;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Windows.UI.Xaml.Data;
using Windows.Foundation;
using Windows.UI.Xaml.Media;
using Windows.UI;
using System.Reflection;
using System.Linq;
//
namespace APLExtension
{
    // Simple converter classes
    public class IntConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
            if (value == null)
            {
                return "-9";
            }
            else
            {
                int result = (int)Math.Truncate((Double)value);
                result = Math.Abs(result);
                return result.ToString();
            }
        }
        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
            return value;
        }
    }

    public class DecConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
            if (value == null)
            {
                return "-99";
            }
            else
            {
                double v = (double)value;
                double f = Math.Abs(v);
                double f1 = 10 * Math.Floor(f);         // 12.4 goes to 120   12.56 goes to 130
                double f2 = 10 * Math.Round(f, 1);    // 12.4 goes to 124   12.56 goes to 126
                double result = Math.Min(9, (f2 - f1));

                //           if (0>v) {
                //               result = -1 * result;
                //           }
                return ((int)result).ToString();
            }
        }
        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
            return value;
        }
    }

    public class ToPolyLineConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
//            Point[] points;
			List<Point> points;
            if (value == null)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
                points = new List<Point>() { a, b };
            }
            else
            {
//                points = (Point[])value;
                points = (List<Point>)value;
            }
//            if (points.Length == 0)
	        if (points.Count == 0)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
				points = new List<Point>() { a, b };
            }
			string output = "";
			for (int i=0;i<points.Count;i++) { output += "[" + i.ToString() + "] " + "X = " + points[i].X.ToString() + ", Y = " + points[i].Y.ToString(); }
            PathFigure figure = new PathFigure();
            figure.StartPoint = points[0];
            PathGeometry geometry = new PathGeometry();
//            for (int i = 1; i < points.Length; i++)
	        for (int i = 1; i < points.Count; i++)
            {
                LineSegment ls = new LineSegment();
                ls.Point = points[i];
                figure.Segments.Add(ls);
            }
            geometry.Figures.Add(figure);
            return geometry;
        }
        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class ToPointsConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
//            Point[] points;
            List<Point> points;
            if (value == null)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
                points = new List<Point> { a, b };
            }
            else
            {
//                points = (Point[])value;
                points = (List<Point>)value;
            }
//            if (points.Length == 0)
	        if (points.Count == 0)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
                points = new List<Point>() { a, b };
            }
			string output = "";
			for (int i=0;i<points.Count;i++) { output += "[" + i.ToString() + "] " + "X = " + points[i].X.ToString() + ", Y = " + points[i].Y.ToString(); }
            PathFigure figure;
            LineSegment ls;
            Point xy;
            PathGeometry geometry = new PathGeometry();
//            for (int i = 0; i < points.Length; i++)
	        for (int i = 0; i < points.Count; i++)
            {
                figure = new PathFigure();
                xy = points[i];
                figure.StartPoint = xy;
                ls = new LineSegment();
                xy.X += 1; xy.Y += 1;
                ls.Point = xy;
                figure.Segments.Add(ls);
                geometry.Figures.Add(figure);
            }
            return geometry;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class ToLinesConverter : IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, string language)
        {
//            Point[] points;
            List<Point> points;
            if (value == null)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
                points = new List<Point>() { a, b };
            }
            else
            {
//                points = (Point[])value;
                points = (List<Point>)value;
            }
//            if (points.Length == 0)
	        if (points.Count == 0)
            {
                Point a = new Point(); a.X = 0; a.Y = 0;
                Point b = new Point(); b.X = 0; b.Y = 0;
//                points = new Point[] { a, b };
                points = new List<Point>() { a, b };
            }
			string output = "";
			for (int i=0;i<points.Count;i++) { output += "[" + i.ToString() + "] " + "X = " + points[i].X.ToString() + ", Y = " + points[i].Y.ToString(); }
		    PathFigure figure;
            LineSegment ls;
            PathGeometry geometry = new PathGeometry();
//            for (int i = 0; i < points.Length; i += 2)
	        for (int i = 0; i < points.Count; i += 2)
            {
                figure = new PathFigure();
                figure.StartPoint = points[i];
                ls = new LineSegment();
                ls.Point = points[i + 1];
                figure.Segments.Add(ls);
                geometry.Figures.Add(figure);
            }
            return geometry;
        }

        public object ConvertBack(object value, Type targetType, object parameter, string language)
        {
            throw new NotSupportedException();
        }
    }

    public class APLColorConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
            String colorstring = "";
            APLItem aplitem;

            if (value == null)
            {
                colorstring = "WhiteSmoke";
            }
            else
            {
                aplitem = value as APLItem;
                if ("S" == aplitem.Type) colorstring = (string)aplitem.Value;
            }

            if (0 != colorstring.Length)
            {
                if ("#" != colorstring.Substring(0, 1))
                {
                    Assembly assembly = APL.GetAssembly("DataBinding", this);
                    String cl = APL.GetClassByName("qwc_Root");
                    if (cl == null)
                    {
                        return "WhiteSmoke";
                    }
                    else
                    {
						var obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
#if BRIDGE
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
#else
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root", true);
#endif					
		                MethodInfo method = cla.GetMethod("GetColor");
                        colorstring = (string)method.Invoke(obj, new[] { colorstring });
                    }
                }
                return colorstring;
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
                    return (c.ToString());
                }
                else
                {
                    return "WhiteSmoke";
                }
            }
        }
        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
            // throw new NotSupportedException();
            APLItem ai = new APLItem();
            ai.Type = "S";
            ai.Value = value.ToString();
            return ai;
        }
    }
    
	public class APLColorCSSConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
            String colorstring = "";
            APLItem aplitem;

            if (value == null)
            {
                colorstring = "whitesmoke";
            }
            else
            {
                aplitem = value as APLItem;
                if ("S" == aplitem.Type) colorstring = (string)aplitem.Value;
            }

            if (0 != colorstring.Length)
            {
                if ("#" != colorstring.Substring(0, 1))
                {
                    Assembly assembly = APL.GetAssembly("DataBinding", this);
                    String cl = APL.GetClassByName("qwc_Root");
                    if (cl == null)
                    {
                        return "whitesmoke";
                    }
                    else
                    {
                        var obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
#if BRIDGE
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
#else
						Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root", true);
#endif			
                        MethodInfo method = cla.GetMethod("GetColorCSS");
                        colorstring = (string)method.Invoke(obj, new[] { colorstring });
                    }
                }
                return colorstring;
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

        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
            // throw new NotSupportedException();
            APLItem ai = new APLItem();
            ai.Type = "S";
            ai.Value = value.ToString().ToLower();
            return ai;
        }
    }
    
	public class APLMultiColorConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
//            String[] colorstring;
            ObservableCollection<String> colorstring;
//            APLItem[] aplitem;
            ObservableCollection<APLItem> aplitem;

            if (value != null)
            {
//                aplitem = value as APLItem[];
                aplitem = value as ObservableCollection<APLItem>;
//                colorstring = new string[aplitem.Length];
                colorstring = new ObservableCollection<string>();
//                for (int i = 0; i < aplitem.Length; i++)
	            for (int i = 0; i < aplitem.Count; i++)
                {
                    if ("S" == aplitem[i].Type) colorstring[i] = (string)aplitem[i].Value;
                }
//                for (int i = 0; i < aplitem.Length; i++)
	            for (int i = 0; i < aplitem.Count; i++)
                {
                    if ("#" != colorstring[i].Substring(0, 1))
                    {
                        Assembly assembly = APL.GetAssembly("DataBinding", this);
                        String cl = APL.GetClassByName("qwc_Root");
                        if (cl == null)
                        {
                            colorstring[i] = "WhiteSmoke";
                        }
                        else
                        {
							var obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
#if BRIDGE
							Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
#else
							Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root", true);
#endif			
                            MethodInfo method = cla.GetMethod("GetColor");
                            colorstring[i] = (string)method.Invoke(obj, new[] { colorstring[i] });
                        }
                    }
                }
            } else
            {
//                aplitem = value as APLItem[];
//                colorstring = new string[aplitem.Length];
                aplitem = value as ObservableCollection<APLItem>;
                colorstring = new ObservableCollection<string>();
//                for (int j = 0; j < aplitem.Length; j++)
                for (int j = 0; j < aplitem.Count; j++)
                    if ("IV" == aplitem[j].Type)
                    {
                        List<Int32> ivalue = aplitem[j].Value as List<Int32>;
                        byte[] b = new byte[4];
                        b[0] = 255;
                        for (int i = 0; i < 3; i++)
                            b[i + 1] = System.Convert.ToByte(ivalue[i]);
                        Color c = Color.FromArgb(b[0], b[1], b[2], b[3]);
//                        colorstring[j] = c.ToString();
                        colorstring.Add(c.ToString());
                    } else
                    {
//                        colorstring[j] = "WhiteSmoke";
                        colorstring.Add("WhiteSmoke");
                    }
            }
            return colorstring;
        }

        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
//            string[] v = value as string[];
//            APLItem[] ai = new APLItem[v.Length];
//            for (int i = 0; i < v.Length; i++)
            ObservableCollection<string> v = value as ObservableCollection<string>;
            ObservableCollection<APLItem> ai = new ObservableCollection<APLItem>();
//            for (int i = 0; i < v.Length; i++)
	        for (int i = 0; i < v.Count; i++)
			{
				ai.Add(new APLItem("S",v[i].ToString()));
//                ai[i].Type = "S";
//                ai[i].Value = v[i].ToString();
            }
            return ai;
        }
    }
    
	public class APLMultiColorCSSConverter : IValueConverter
    {
        public Object Convert(Object value, Type targetType, Object parameter, string language)
        {
//            String[] colorstring;
//            APLItem[] aplitem;
			ObservableCollection<string> colorstring;
			ObservableCollection<APLItem> aplitem;

            if (value != null)
            {
//                aplitem = value as APLItem[];
				aplitem = value as ObservableCollection<APLItem>;
//                colorstring = new string[aplitem.Length];
                colorstring = new ObservableCollection<string>();
//                for (int i = 0; i < aplitem.Length; i++)
	            for (int i = 0; i < aplitem.Count; i++)
                {
//                    if ("S" == aplitem[i].Type) colorstring[i] = (string)aplitem[i].Value;
                    if ("S" == aplitem[i].Type) colorstring.Add((string)aplitem[i].Value);
                }
//                for (int i = 0; i < aplitem.Length; i++)
	            for (int i = 0; i < aplitem.Count; i++)
                {
                    if ("#" != colorstring[i].Substring(0, 1))
                    {
                        Assembly assembly = APL.GetAssembly("DataBinding", this);
                        String cl = APL.GetClassByName("qwc_Root");
                        if (cl == null)
                        {
                            colorstring[i] = "whitesmoke";
                        }
                        else
                        {
                            var obj = APL.GetInstance("DataBinding", cl, "qwc_Root", null);
#if BRIDGE
							Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root");
#else
							Type cla = assembly.GetType("DataBinding" + "." + "qwc_Root", true);
#endif			
                            MethodInfo method = cla.GetMethod("GetColorCSS");
                            colorstring[i] = (string)method.Invoke(obj, new[] { colorstring[i] });
                        }
                    }
                }
            }
            else
            {
//              aplitem = value as APLItem[];
//              colorstring = new string[aplitem.Length];
//              for (int j = 0; j < aplitem.Length; j++)
                aplitem = value as ObservableCollection<APLItem>;
                colorstring = new ObservableCollection<string>();
                for (int j = 0; j < aplitem.Count; j++) {
                    if ("IV" == aplitem[j].Type)
                    {
                        List<Int32> ivalue = aplitem[j].Value as List<Int32>;
                        byte[] b = new byte[4];
                        b[0] = 255;
                        for (int i = 0; i < 3; i++)
                            b[i + 1] = System.Convert.ToByte(ivalue[i]);
                        Color c = Color.FromArgb(b[0], b[1], b[2], b[3]);
//                        colorstring[j] = c.ToString().ToLower();
                        colorstring.Add(c.ToString().ToLower());
                    }
                    else
                    {
//                        colorstring[j] = "whitesmoke";
                        colorstring.Add("whitesmoke");
                    }
				}	
            }
            return colorstring;
        }

        public Object ConvertBack(Object value, Type targetType, Object parameter, string language)
        {
//            string[] v = value as string[];
//            APLItem[] ai = new APLItem[v.Length];
//            for (int i = 0; i < v.Length; i++)
            ObservableCollection<string> v = value as ObservableCollection<string>;
            ObservableCollection<APLItem> ai = new ObservableCollection<APLItem>();
            for (int i = 0; i < v.Count; i++)

            {
//                ai[i].Type = "S";
//                ai[i].Value = v[i].ToString().ToLower();
				ai.Add(new APLItem("S",v[i].ToString().ToLower()));
            }
            return ai;
        }
    }
	
	public class IndexInt32Converter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            int index = System.Convert.ToInt32(parameter);
			List<int> data = value as List<int>;
			int res;
			if (index < data.Count) res = (int) data[index];
			else res = 0;
		    return(res);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	public class IndexDoubleConverter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            int index = System.Convert.ToInt32(parameter);
			List<double> data = value as List<double>;
			double res;
			if (index < data.Count) res = (double) data[index];
			else res = 0;
		    return(res);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	public class IndexStringConverter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            int index = System.Convert.ToInt32(parameter);
			List<string> data = value as List<string>;
			string res;
			if (index < data.Count) res = (string) data[index];
			else res = "";
		    return(res);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	public class IndexAPLColorConverter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            int index = System.Convert.ToInt32(parameter);
			List<APLItem> data = value as List<APLItem>;
			APLColorConverter c = new APLColorConverter();
			string res;
			if (index < data.Count) 
			{
				APLItem d = data[index];
				res = (string) c.Convert(d, targetType, parameter, language);
			} else res = "Black";
			return(res);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	public class IndexAPLColourConverter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            int index = System.Convert.ToInt32(parameter);
			List<APLItem> data = value as List<APLItem>;
			APLColorConverter c = new APLColorConverter();
			string res;
			if (index < data.Count) 
			{
				APLItem d = data[index];
				res = (string) c.Convert(d, targetType, parameter, language);
			} else res = "Black";
			return(res);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	// Does a math equation on the bound value.
	// Use @VALUE in your mathEquation as a substitute for bound value
	// Operator order is parenthesis first, then Left-To-Right (no operator precedence)
	
	// Obtained from https://rachel53461.wordpress.com/2011/08/20/the-math-converter/      
	// Thanks Rachel
	
	public class MathsIConverter : MathIConverter {}
	public class MathsDConverter : MathDConverter {}
		
	public class MathIConverter : IValueConverter 
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
            MathDConverter cl = new MathDConverter();
            double res = (double) cl.Convert(value, targetType, parameter, language);
			int resi = (int) Math.Round(res);	
		    return(resi);
		}
		
		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
	
	public class MathDConverter : IValueConverter
	{
		private static readonly char[] _allOperators = new[] { '+', '-', '*', '/', '%', '(', ')' };

		private static readonly List<string> _grouping = new List<string> { "(", ")" };
		private static readonly List<string> _operators = new List<string> { "+", "-", "*", "/", "%" };

		#region IValueConverter Members

		public object Convert(object value, Type targetType, object parameter, string language)
		{
			// Returns Double  
			// Parse value into equation and remove spaces
			var mathEquation = parameter as string;
			mathEquation = mathEquation.Replace(" ", "");
			mathEquation = mathEquation.Replace("@VALUE", value.ToString());

			// Validate values and get list of numbers in equation
			var numbers = new List<double>();
			double tmp;

			foreach (string s in mathEquation.Split(_allOperators))
			{
				if (s != string.Empty)
				{
					if (double.TryParse(s, out tmp))
					{
						numbers.Add(tmp);
					} else
					{
						// Handle Error - Some non-numeric, operator, or grouping character found in string
						throw new InvalidCastException();
					}
				}
			}

			// Begin parsing method
			EvaluateMathString(ref mathEquation, ref numbers, 0);

			// After parsing the numbers list should only have one value - the total
			return numbers[0];
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}

    #endregion

		// Evaluates a mathematical string and keeps track of the results in a List<double> of numbers
		private void EvaluateMathString(ref string mathEquation, ref List<double> numbers, int index)
		{
			// Loop through each mathemtaical token in the equation
			string token = GetNextToken(mathEquation);

			while (token != string.Empty)
			{
				// Remove token from mathEquation
				mathEquation = mathEquation.Remove(0, token.Length);

				// If token is a grouping character, it affects program flow
				if (_grouping.Contains(token))
				{
					switch (token)
					{
						case "(":
							EvaluateMathString(ref mathEquation, ref numbers, index);
							break;

						case ")":
							return;
					}
				}

				// If token is an operator, do requested operation
				if (_operators.Contains(token))
				{
					// If next token after operator is a parenthesis, call method recursively
					string nextToken = GetNextToken(mathEquation);
					if (nextToken == "(")
					{
						EvaluateMathString(ref mathEquation, ref numbers, index + 1);
					}

					// Verify that enough numbers exist in the List<double> to complete the operation
					// and that the next token is either the number expected, or it was a ( meaning
					// that this was called recursively and that the number changed
					if (numbers.Count > (index + 1) &&
						nextToken == "(" || double.Parse(nextToken) == numbers[index + 1])     // Fix suggested Timmy Fuller    
					{
						switch (token)
						{
							case "+":
								numbers[index] = numbers[index] + numbers[index + 1];
								break;
							case "-":
								numbers[index] = numbers[index] - numbers[index + 1];
								break;
							case "*":
								numbers[index] = numbers[index] * numbers[index + 1];
								break;
							case "/":
								numbers[index] = numbers[index] / numbers[index + 1];
								break;
							case "%":
								numbers[index] = numbers[index] % numbers[index + 1];
								break;
						}
						numbers.RemoveAt(index + 1);
					} else
					{
						// Handle Error - Next token is not the expected number
						throw new FormatException("Next token is not the expected number");
					}
				}

				token = GetNextToken(mathEquation);
			}
		}

		// Gets the next mathematical token in the equation
		private string GetNextToken(string mathEquation)
		{
			// If we're at the end of the equation, return string.empty
			if (mathEquation == string.Empty)
			{
				return string.Empty;
			}

			// Get next operator or numeric value in equation and return it
			string tmp = "";
			foreach (char c in mathEquation)
			{
				if (_allOperators.Contains(c))
				{
					return (tmp == "" ? c.ToString() : tmp);
				} else
				{
					tmp += c;
				}
			}
			return tmp;
		}
	}
}
