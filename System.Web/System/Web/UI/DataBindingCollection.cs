using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x0200026F RID: 623
	public sealed class DataBindingCollection : ICollection, IEnumerable
	{
		// Token: 0x06001DAA RID: 7594 RVA: 0x00060526 File Offset: 0x0005E726
		public DataBindingCollection()
		{
			this.bindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x17000854 RID: 2132
		// (get) Token: 0x06001DAB RID: 7595 RVA: 0x0006053E File Offset: 0x0005E73E
		public int Count
		{
			get
			{
				return this.bindings.Count;
			}
		}

		// Token: 0x17000855 RID: 2133
		// (get) Token: 0x06001DAC RID: 7596 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000856 RID: 2134
		// (get) Token: 0x06001DAD RID: 7597 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000857 RID: 2135
		// (get) Token: 0x06001DAE RID: 7598 RVA: 0x0006054C File Offset: 0x0005E74C
		public string[] RemovedBindings
		{
			get
			{
				if (this.removedBindings != null)
				{
					ICollection keys = this.removedBindings.Keys;
					int count = keys.Count;
					string[] array = new string[count];
					int num = 0;
					foreach (object obj in keys)
					{
						string text = (string)obj;
						array[num++] = text;
					}
					this.removedBindings.Clear();
					return array;
				}
				return new string[0];
			}
		}

		// Token: 0x17000858 RID: 2136
		// (get) Token: 0x06001DAF RID: 7599 RVA: 0x000605E8 File Offset: 0x0005E7E8
		private Hashtable RemovedBindingsTable
		{
			get
			{
				if (this.removedBindings == null)
				{
					this.removedBindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
				}
				return this.removedBindings;
			}
		}

		// Token: 0x17000859 RID: 2137
		// (get) Token: 0x06001DB0 RID: 7600 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700085A RID: 2138
		public DataBinding this[string propertyName]
		{
			get
			{
				object obj = this.bindings[propertyName];
				if (obj != null)
				{
					return (DataBinding)obj;
				}
				return null;
			}
		}

		// Token: 0x1400002B RID: 43
		// (add) Token: 0x06001DB2 RID: 7602 RVA: 0x0006062D File Offset: 0x0005E82D
		// (remove) Token: 0x06001DB3 RID: 7603 RVA: 0x00060646 File Offset: 0x0005E846
		public event EventHandler Changed
		{
			add
			{
				this.changedEvent = (EventHandler)Delegate.Combine(this.changedEvent, value);
			}
			remove
			{
				this.changedEvent = (EventHandler)Delegate.Remove(this.changedEvent, value);
			}
		}

		// Token: 0x06001DB4 RID: 7604 RVA: 0x0006065F File Offset: 0x0005E85F
		public void Add(DataBinding binding)
		{
			this.bindings[binding.PropertyName] = binding;
			this.RemovedBindingsTable.Remove(binding.PropertyName);
			this.OnChanged();
		}

		// Token: 0x06001DB5 RID: 7605 RVA: 0x0006068A File Offset: 0x0005E88A
		public bool Contains(string propertyName)
		{
			return this.bindings.Contains(propertyName);
		}

		// Token: 0x06001DB6 RID: 7606 RVA: 0x00060698 File Offset: 0x0005E898
		public void Clear()
		{
			ICollection keys = this.bindings.Keys;
			if (keys.Count != 0 && this.removedBindings == null)
			{
				Hashtable removedBindingsTable = this.RemovedBindingsTable;
			}
			foreach (object obj in keys)
			{
				string key = (string)obj;
				this.removedBindings[key] = string.Empty;
			}
			this.bindings.Clear();
			this.OnChanged();
		}

		// Token: 0x06001DB7 RID: 7607 RVA: 0x00060730 File Offset: 0x0005E930
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06001DB8 RID: 7608 RVA: 0x00060760 File Offset: 0x0005E960
		public IEnumerator GetEnumerator()
		{
			return this.bindings.Values.GetEnumerator();
		}

		// Token: 0x06001DB9 RID: 7609 RVA: 0x00060772 File Offset: 0x0005E972
		private void OnChanged()
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001DBA RID: 7610 RVA: 0x0006078D File Offset: 0x0005E98D
		public void Remove(string propertyName)
		{
			this.Remove(propertyName, true);
		}

		// Token: 0x06001DBB RID: 7611 RVA: 0x00060797 File Offset: 0x0005E997
		public void Remove(DataBinding binding)
		{
			this.Remove(binding.PropertyName, true);
		}

		// Token: 0x06001DBC RID: 7612 RVA: 0x000607A6 File Offset: 0x0005E9A6
		public void Remove(string propertyName, bool addToRemovedList)
		{
			if (this.Contains(propertyName))
			{
				this.bindings.Remove(propertyName);
				if (addToRemovedList)
				{
					this.RemovedBindingsTable[propertyName] = string.Empty;
				}
				this.OnChanged();
			}
		}

		// Token: 0x04001962 RID: 6498
		private EventHandler changedEvent;

		// Token: 0x04001963 RID: 6499
		private Hashtable bindings;

		// Token: 0x04001964 RID: 6500
		private Hashtable removedBindings;
	}
}
