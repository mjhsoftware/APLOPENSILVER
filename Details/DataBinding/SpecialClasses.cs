using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using APLExtension;

namespace DataBinding
{
	public class SenderClass
	{
        public SenderClass()
        {
        }
	}
	
	public class Cell
	{
		public double row {get; set; }		// 	row not set
		public double col {get; set; }		// column not set

		public Cell() {
			this.row = -1;
			this.col = -1;
		}
		
		public Cell(double row, double col)
		{
			this.row = row;
			this.col = col;
		}

        public override string ToString() {
            return "[" + row.ToString() + ";" + col.ToString() + "]";
        }
    }
		
	public class CellIndex
    {
        public double rowIndex { get; set; }
		public double colIndex { get; set; }
				
		public CellIndex() { }
		
		public CellIndex(double row, double col)
		{
			this.rowIndex = row;
			this.colIndex = col;
		}
        public override string ToString()
        {
            return "[" + rowIndex.ToString() + ";" + colIndex.ToString() + "]";
        }
    }
	
	public class Position : INotifyPropertyChanged
    {
      private double _X;
	  private double _Y;
      // Declare the event
      public event PropertyChangedEventHandler PropertyChanged;

     public override string ToString() {
         return X.ToString() + " : " + Y.ToString();
     }

        public Position()
      {
      }

      public Position(double x, double y)
      {
          this.X = x;
		  this.Y = y;
      }
      
      public double X {
          get { return _X; }
          set
          {
              _X = value;
              // Call OnPropertyChanged whenever the property is updated
              OnPropertyChanged("X");
          }
      }
	  
	  public double Y {
          get { return _Y; }
          set
          {
              _Y = value;
              // Call OnPropertyChanged whenever the property is updated
              OnPropertyChanged("Y");
          }
      }

      // Create the OnPropertyChanged method to raise the event
      protected void OnPropertyChanged(string name)
      {
          PropertyChangedEventHandler handler = PropertyChanged;
          if (handler != null)
          {
              handler(this, new PropertyChangedEventArgs(name));
          }
      }
   }
#if !BRIDGE
   public class TaskQueue
    {  // https://stackoverflow.com/questions/32993301/rising-events-without-blocking-and-receiving-events-in-the-right-order
        private Task previous = Task.FromResult(false);
        private object key = new object();

        public Task<T> Enqueue<T>(Func<Task<T>> taskGenerator)
        {
            lock (key)
            {
                var next = previous.ContinueWith(t => taskGenerator()).Unwrap();
                previous = next;
                return next;
            }
        }
        public Task Enqueue(Func<Task> taskGenerator)
        {
            lock (key)
            {
                var next = previous.ContinueWith(t => taskGenerator()).Unwrap();
                previous = next;
                return next;
            }
        }
    }
#endif
}
