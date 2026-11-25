using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace SonicRetro.SonLVL.API
{
	// this was created in an attempt to make debugging easier... and then I realized that you can call `LevelData.Log` and it'll appear in the GUI log window
	// based on https://codereview.stackexchange.com/questions/111358/eventlistt-a-generic-list-implementation-that-raises-events-when-items-are-add
	public class ObservableList<T> : IList<T>
	{
		private readonly List<T> _list;

		public ObservableList()
		{
			_list = new List<T>();
		}

		public event EventHandler<ObservableListEventArgs<T>> ItemAdded;
		public event EventHandler<ObservableListEventArgs<T>> ItemRemoved;
		public ObservableList(IEnumerable<T> list)
		{
			_list = new List<T>(list);
		}
		public ObservableList(int capacity)
		{
			_list = new List<T>(capacity);
		}
		private void RaiseEvent(EventHandler<ObservableListEventArgs<T>> eventHandler, T item, int index)
		{
			eventHandler?.Invoke(this, new ObservableListEventArgs<T>(item, index));
		}

		public IEnumerator<T> GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return _list.GetEnumerator();
		}

		public void Add(T item)
		{
			int index = _list.Count;
			_list.Add(item);
			RaiseEvent(ItemAdded, item, index);
		}
		public void AddRange(IEnumerable<T> collection)
		{
			foreach (T item in collection)
			{
				Add(item);
			}
		}

		public void Clear()
		{
			for (var index = 0; index < _list.Count; index++)
			{
				var item = _list[index];
				RaiseEvent(ItemRemoved, item, index);
			}

			_list.Clear();
		}

		public bool Contains(T item)
		{
			return _list.Contains(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_list.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			var index = _list.IndexOf(item);

			if (_list.Remove(item))
			{
				RaiseEvent(ItemRemoved, item, index);
				return true;
			}

			return false;
		}



		public int Count => _list.Count;
		public bool IsReadOnly => false;

		public int IndexOf(T item)
		{
			return _list.IndexOf(item);
		}

		public void Insert(int index, T item)
		{
			_list.Insert(index, item);
			RaiseEvent(ItemRemoved, item, index);
		}

		public void RemoveAt(int index)
		{
			var item = _list[index];
			_list.RemoveAt(index);
			RaiseEvent(ItemRemoved, item, index);
		}

		public T this[int index]
		{
			get { return _list[index]; }
			set { _list[index] = value; }
		}

		public T[] ToArray()
		{
			return _list.ToArray();
		}
	}

	public class ObservableListEventArgs<T> : EventArgs
	{
		public ObservableListEventArgs(T item, int index)
		{
			Item = item;
			Index = index;
		}

		public T Item { get; }
		public int Index { get; }
	}
}
