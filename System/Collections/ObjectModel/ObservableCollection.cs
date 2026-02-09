using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace System.Collections.ObjectModel
{
	// Token: 0x020003B9 RID: 953
	[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
	[__DynamicallyInvokable]
	[Serializable]
	public class ObservableCollection<T> : Collection<T>, INotifyCollectionChanged, INotifyPropertyChanged
	{
		// Token: 0x060023DF RID: 9183 RVA: 0x000A87E0 File Offset: 0x000A69E0
		[__DynamicallyInvokable]
		public ObservableCollection()
		{
		}

		// Token: 0x060023E0 RID: 9184 RVA: 0x000A87F3 File Offset: 0x000A69F3
		public ObservableCollection(List<T> list) : base((list != null) ? new List<T>(list.Count) : list)
		{
			this.CopyFrom(list);
		}

		// Token: 0x060023E1 RID: 9185 RVA: 0x000A881E File Offset: 0x000A6A1E
		[__DynamicallyInvokable]
		public ObservableCollection(IEnumerable<T> collection)
		{
			if (collection == null)
			{
				throw new ArgumentNullException("collection");
			}
			this.CopyFrom(collection);
		}

		// Token: 0x060023E2 RID: 9186 RVA: 0x000A8848 File Offset: 0x000A6A48
		private void CopyFrom(IEnumerable<T> collection)
		{
			IList<T> items = base.Items;
			if (collection != null && items != null)
			{
				foreach (T item in collection)
				{
					items.Add(item);
				}
			}
		}

		// Token: 0x060023E3 RID: 9187 RVA: 0x000A889C File Offset: 0x000A6A9C
		[__DynamicallyInvokable]
		public void Move(int oldIndex, int newIndex)
		{
			this.MoveItem(oldIndex, newIndex);
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x060023E4 RID: 9188 RVA: 0x000A88A6 File Offset: 0x000A6AA6
		// (remove) Token: 0x060023E5 RID: 9189 RVA: 0x000A88AF File Offset: 0x000A6AAF
		[__DynamicallyInvokable]
		event PropertyChangedEventHandler INotifyPropertyChanged.PropertyChanged
		{
			[__DynamicallyInvokable]
			add
			{
				this.PropertyChanged += value;
			}
			[__DynamicallyInvokable]
			remove
			{
				this.PropertyChanged -= value;
			}
		}

		// Token: 0x1400002C RID: 44
		// (add) Token: 0x060023E6 RID: 9190 RVA: 0x000A88B8 File Offset: 0x000A6AB8
		// (remove) Token: 0x060023E7 RID: 9191 RVA: 0x000A88F0 File Offset: 0x000A6AF0
		[__DynamicallyInvokable]
		[method: __DynamicallyInvokable]
		[NonSerialized]
		public virtual event NotifyCollectionChangedEventHandler CollectionChanged;

		// Token: 0x060023E8 RID: 9192 RVA: 0x000A8925 File Offset: 0x000A6B25
		[__DynamicallyInvokable]
		protected override void ClearItems()
		{
			this.CheckReentrancy();
			base.ClearItems();
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionReset();
		}

		// Token: 0x060023E9 RID: 9193 RVA: 0x000A8950 File Offset: 0x000A6B50
		[__DynamicallyInvokable]
		protected override void RemoveItem(int index)
		{
			this.CheckReentrancy();
			T t = base[index];
			base.RemoveItem(index);
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Remove, t, index);
		}

		// Token: 0x060023EA RID: 9194 RVA: 0x000A8996 File Offset: 0x000A6B96
		[__DynamicallyInvokable]
		protected override void InsertItem(int index, T item)
		{
			this.CheckReentrancy();
			base.InsertItem(index, item);
			this.OnPropertyChanged("Count");
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Add, item, index);
		}

		// Token: 0x060023EB RID: 9195 RVA: 0x000A89CC File Offset: 0x000A6BCC
		[__DynamicallyInvokable]
		protected override void SetItem(int index, T item)
		{
			this.CheckReentrancy();
			T t = base[index];
			base.SetItem(index, item);
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Replace, t, item, index);
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x000A8A10 File Offset: 0x000A6C10
		[__DynamicallyInvokable]
		protected virtual void MoveItem(int oldIndex, int newIndex)
		{
			this.CheckReentrancy();
			T t = base[oldIndex];
			base.RemoveItem(oldIndex);
			base.InsertItem(newIndex, t);
			this.OnPropertyChanged("Item[]");
			this.OnCollectionChanged(NotifyCollectionChangedAction.Move, t, newIndex, oldIndex);
		}

		// Token: 0x060023ED RID: 9197 RVA: 0x000A8A54 File Offset: 0x000A6C54
		[__DynamicallyInvokable]
		protected virtual void OnPropertyChanged(PropertyChangedEventArgs e)
		{
			if (this.PropertyChanged != null)
			{
				this.PropertyChanged(this, e);
			}
		}

		// Token: 0x1400002D RID: 45
		// (add) Token: 0x060023EE RID: 9198 RVA: 0x000A8A6C File Offset: 0x000A6C6C
		// (remove) Token: 0x060023EF RID: 9199 RVA: 0x000A8AA4 File Offset: 0x000A6CA4
		[__DynamicallyInvokable]
		[method: __DynamicallyInvokable]
		[NonSerialized]
		protected virtual event PropertyChangedEventHandler PropertyChanged;

		// Token: 0x060023F0 RID: 9200 RVA: 0x000A8ADC File Offset: 0x000A6CDC
		[__DynamicallyInvokable]
		protected virtual void OnCollectionChanged(NotifyCollectionChangedEventArgs e)
		{
			if (this.CollectionChanged != null)
			{
				using (this.BlockReentrancy())
				{
					this.CollectionChanged(this, e);
				}
			}
		}

		// Token: 0x060023F1 RID: 9201 RVA: 0x000A8B24 File Offset: 0x000A6D24
		[__DynamicallyInvokable]
		protected IDisposable BlockReentrancy()
		{
			this._monitor.Enter();
			return this._monitor;
		}

		// Token: 0x060023F2 RID: 9202 RVA: 0x000A8B37 File Offset: 0x000A6D37
		[__DynamicallyInvokable]
		protected void CheckReentrancy()
		{
			if (this._monitor.Busy && this.CollectionChanged != null && this.CollectionChanged.GetInvocationList().Length > 1)
			{
				throw new InvalidOperationException(SR.GetString("ObservableCollectionReentrancyNotAllowed"));
			}
		}

		// Token: 0x060023F3 RID: 9203 RVA: 0x000A8B6E File Offset: 0x000A6D6E
		private void OnPropertyChanged(string propertyName)
		{
			this.OnPropertyChanged(new PropertyChangedEventArgs(propertyName));
		}

		// Token: 0x060023F4 RID: 9204 RVA: 0x000A8B7C File Offset: 0x000A6D7C
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index));
		}

		// Token: 0x060023F5 RID: 9205 RVA: 0x000A8B8C File Offset: 0x000A6D8C
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object item, int index, int oldIndex)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, item, index, oldIndex));
		}

		// Token: 0x060023F6 RID: 9206 RVA: 0x000A8B9E File Offset: 0x000A6D9E
		private void OnCollectionChanged(NotifyCollectionChangedAction action, object oldItem, object newItem, int index)
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(action, newItem, oldItem, index));
		}

		// Token: 0x060023F7 RID: 9207 RVA: 0x000A8BB0 File Offset: 0x000A6DB0
		private void OnCollectionReset()
		{
			this.OnCollectionChanged(new NotifyCollectionChangedEventArgs(NotifyCollectionChangedAction.Reset));
		}

		// Token: 0x04001FDA RID: 8154
		private const string CountString = "Count";

		// Token: 0x04001FDB RID: 8155
		private const string IndexerName = "Item[]";

		// Token: 0x04001FDC RID: 8156
		private ObservableCollection<T>.SimpleMonitor _monitor = new ObservableCollection<T>.SimpleMonitor();

		// Token: 0x020007EF RID: 2031
		[TypeForwardedFrom("WindowsBase, Version=3.0.0.0, Culture=Neutral, PublicKeyToken=31bf3856ad364e35")]
		[Serializable]
		private class SimpleMonitor : IDisposable
		{
			// Token: 0x06004401 RID: 17409 RVA: 0x0011D55C File Offset: 0x0011B75C
			public void Enter()
			{
				this._busyCount++;
			}

			// Token: 0x06004402 RID: 17410 RVA: 0x0011D56C File Offset: 0x0011B76C
			public void Dispose()
			{
				this._busyCount--;
			}

			// Token: 0x17000F69 RID: 3945
			// (get) Token: 0x06004403 RID: 17411 RVA: 0x0011D57C File Offset: 0x0011B77C
			public bool Busy
			{
				get
				{
					return this._busyCount > 0;
				}
			}

			// Token: 0x040034F0 RID: 13552
			private int _busyCount;
		}
	}
}
