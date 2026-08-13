using System;
using System.Collections.ObjectModel;
using CSHTML5;
using System.Collections.Generic;
using Windows.UI.Xaml;
using Windows.UI.Xaml.Controls;
using Windows.UI.Xaml.Input;
using Windows.UI.Xaml.Data;
using APLExtension;
using Windows.System;
using System.Reflection;
//
namespace APLControls
{
    public partial class APLTextBox : TextBox
    {
        public string InstanceName { get; set; }
		public string Id { get; set; }
		
		public string SerialNo { get; set; }
		public string APLStyle { get; set; } = "";
		public string APLDataInstance { get; set; } = "";
		public string APLClassInstance { get; set; } = "";
		public string GridText { get; set; } = "";
		public bool InGrid { get; set; } = false;
		public object PopupParent { get; set; }

        public APLTextBox(string instance)
        {
			RunInit(instance);
		}		
		
		public APLTextBox()
        {
			RunInit("");
		}			
		public void RunInit(string instance)
        {
            InitializeComponent();
            InstanceName = instance;
			Id = Utils.LinkId(InstanceName);
        }

		private void UpdateBindingLostFocus(object sender, RoutedEventArgs e)
		{ 
			TextBox tx = (TextBox)sender;
//			if (0 != tx.Text.Length) 
//			{
				BindingExpression exp = tx.GetBindingExpression(TextBox.TextProperty);
				MJH_CommonData dobj = exp.DataItem as MJH_CommonData;
				string instance = dobj.MJH_Instance;
				TransferString ds = TD.ToTransferString("");
				ds.Name = exp.ParentBinding.Path.Path;
				ds.Data = tx.Text;
				ds.Instance = instance;
				ds.Class = APL.GetClassByName(ds.Instance);
				object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, this);
				var arguments = new object[] {ds, true};  // As if entered from screen
				Assembly assembly = APL.GetAssembly("DataBinding", this);
				Type type = assembly.GetType("DataBinding" + "." + ds.Class);
				MethodInfo method = type.GetMethod("RunPropertyChangedIn");
				method.Invoke(obj, arguments);
//			}
		}

		private void UpdateBindingKeyDown(object sender, KeyRoutedEventArgs e)
		{ 
			if (e.Key == VirtualKey.Enter)
			{ 
				TextBox tx = (TextBox)sender;
//				if (0!=tx.Text.Length)
//				{
					BindingExpression exp = tx.GetBindingExpression(TextBox.TextProperty);
					MJH_CommonData dobj = exp.DataItem as MJH_CommonData;	
					string instance = dobj.MJH_Instance;
					TransferString ds = TD.ToTransferString("");
					ds.Name = exp.ParentBinding.Path.Path;
					ds.Data = tx.Text;
					ds.Instance = instance;
					ds.Class = APL.GetClassByName(ds.Instance);
					object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, this);
					var arguments = new object[] {ds, true};    // As if entered from screen
					Assembly assembly = APL.GetAssembly("DataBinding", this);
					Type type = assembly.GetType("DataBinding" + "." + ds.Class);
					MethodInfo method = type.GetMethod("RunPropertyChangedIn");
					method.Invoke(obj, arguments);
//				}
			}
		}
		
		private void UpdateBindingLostFocusPW(object sender, RoutedEventArgs e)
		{ 
			PasswordBox tx = (PasswordBox)sender;
//			if (0 != tx.Password.Length) 
//			{
				BindingExpression exp = tx.GetBindingExpression(PasswordBox.PasswordProperty);
				MJH_CommonData dobj = exp.DataItem as MJH_CommonData;
				string instance = dobj.MJH_Instance;
				TransferString ds = TD.ToTransferString("");
				ds.Name = exp.ParentBinding.Path.Path;
				ds.Data = tx.Password;
				ds.Instance = instance;
				ds.Class = APL.GetClassByName(ds.Instance);
				object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, this);
				var arguments = new object[] {ds, true};  // As if entered from screen
				Assembly assembly = APL.GetAssembly("DataBinding", this);
				Type type = assembly.GetType("DataBinding" + "." + ds.Class);
				MethodInfo method = type.GetMethod("RunPropertyChangedIn");
				method.Invoke(obj, arguments);
//			}
		}

		private void UpdateBindingKeyDownPW(object sender, KeyRoutedEventArgs e)
		{ 
			if (e.Key == VirtualKey.Enter)
			{ 
				PasswordBox tx = (PasswordBox)sender;
//				if (0!=tx.Password.Length)
//				{
					BindingExpression exp = tx.GetBindingExpression(PasswordBox.PasswordProperty);
					MJH_CommonData dobj = exp.DataItem as MJH_CommonData;	
					string instance = dobj.MJH_Instance;
					TransferString ds = TD.ToTransferString("");
					ds.Name = exp.ParentBinding.Path.Path;
					ds.Data = tx.Password;
					ds.Instance = instance;
					ds.Class = APL.GetClassByName(ds.Instance);
					object obj = APL.GetInstance("DataBinding", ds.Class, ds.Instance, this);
					var arguments = new object[] {ds, true};    // As if entered from screen
					Assembly assembly = APL.GetAssembly("DataBinding", this);
					Type type = assembly.GetType("DataBinding" + "." + ds.Class);
					MethodInfo method = type.GetMethod("RunPropertyChangedIn");
					method.Invoke(obj, arguments);
//				}
			}
		}
	}
}	