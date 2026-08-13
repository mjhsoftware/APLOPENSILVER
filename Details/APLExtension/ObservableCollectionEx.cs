using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.ComponentModel;
//
namespace APLExtension
{
    public delegate void ItemsChangedEventHandler(object sender, ItemsChangedEventArgs args);
    public class ObservableCollectionEx<T> : ObservableCollection<T>
    {
        public event ItemsChangedEventHandler ItemsChanged;
     			
   	    #region Constructors
        public ObservableCollectionEx() : base()
        {
            CollectionChanged += ObservableCollection_CollectionChanged;
        }

        public ObservableCollectionEx(IEnumerable<T> c) : base(c)
        {
            CollectionChanged += ObservableCollection_CollectionChanged;
        }

        public ObservableCollectionEx(List<T> l) : base(l)
        {
            CollectionChanged += ObservableCollection_CollectionChanged;
        }

        #endregion
        public void NotifyPropertyChanged(string e)
        {
            OnPropertyChanged(new PropertyChangedEventArgs(e));
        }
		public void NotifyCollectionChanged()
        {
            OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
        }
        public new void Clear()
        {
            foreach (var item in this)
            {
                INotifyPropertyChanged i;
                if (item is INotifyPropertyChanged)
                {
                    i = (INotifyPropertyChanged)item;
                    i.PropertyChanged -= Element_PropertyChanged;
                }
            }
            base.Clear();
        }

        private void ObservableCollection_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e)
        {
            INotifyPropertyChanged i;
            List<int> index = new List<int>();

            if (e.OldItems != null)
            {
                foreach (var item in e.OldItems)
                {
                    if (item != null && item is INotifyPropertyChanged)
                    {
                        i = (INotifyPropertyChanged)item;
                        i.PropertyChanged -= Element_PropertyChanged;
                        index.Add(-100);     // -1 is all, -100 is removed so treat as all  Math.Max(i,-1);
                    }
                }
            }
            if (e.NewItems != null)
            {
                foreach (var item in e.NewItems)
                {
                    if (item != null && item is INotifyPropertyChanged)
                    {
                        i = (INotifyPropertyChanged)item;
                        i.PropertyChanged -= Element_PropertyChanged;
                        i.PropertyChanged += Element_PropertyChanged;
                    }
                    index.Add(this.IndexOf((T)item));
                }
            }
            if (0 != index.Count)
            {
                ItemsChangedEventArgs args = new ItemsChangedEventArgs(index, "");
                if (ItemsChanged != null) ItemsChanged(this, args);
            }
        }
        private void Element_PropertyChanged(object sender, PropertyChangedEventArgs e) {
            int index = this.IndexOf((T)sender);
            ItemsChangedEventArgs args = new ItemsChangedEventArgs(index, e.PropertyName);
            if (ItemsChanged != null) ItemsChanged(this, args);
        }
	}
	
    /// <summary>
    /// Provides data for the <see cref="ObservableCollection{T}.ItemsChanged"/> event.
    /// </summary>
	
    public class ItemsChangedEventArgs : PropertyChangedEventArgs
    {
        /// <summary>
        /// Gets the index in the collection for which the property change has occurred.
        /// </summary>
        /// <value>
        /// Index in parent collection.
        /// </value>
        public List<int> CollectionIndex { get; }
  
		/// <summary>
        /// Initializes a new instance of the <see cref="ItemsChangedEventArgs"/> class.
        /// </summary>
        /// <param name="index">The index in the collection of changed item.</param>
        /// <param name="name">The name of the property that changed.</param>
        public ItemsChangedEventArgs(int index, string name) : base(name)
        {
            CollectionIndex = new List<int>(){ index };
        }
        public ItemsChangedEventArgs(List<int> index, string name) : base(name)
        {
            CollectionIndex = index;
        }
        /// <summary>
        /// Initializes a new instance of the <see cref="ItemsChangedEventArgs"/> class.
        /// </summary>
        /// <param name="index">The index.</param>
        /// <param name="args">The <see cref="PropertyChangedEventArgs"/> instance containing the event data.</param>
        public ItemsChangedEventArgs(int index, PropertyChangedEventArgs args) : this (index, args.PropertyName)
        { }
		public ItemsChangedEventArgs(List<int> index, PropertyChangedEventArgs args) : this (index, args.PropertyName)
        { }
    }
}
