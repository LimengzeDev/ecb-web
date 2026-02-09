using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000287 RID: 647
	public sealed class ExpressionBindingCollection : ICollection, IEnumerable
	{
		// Token: 0x06001E81 RID: 7809 RVA: 0x00061CE6 File Offset: 0x0005FEE6
		public ExpressionBindingCollection()
		{
			this.bindings = new Hashtable(StringComparer.OrdinalIgnoreCase);
		}

		// Token: 0x1700088B RID: 2187
		// (get) Token: 0x06001E82 RID: 7810 RVA: 0x00061CFE File Offset: 0x0005FEFE
		public int Count
		{
			get
			{
				return this.bindings.Count;
			}
		}

		// Token: 0x1700088C RID: 2188
		// (get) Token: 0x06001E83 RID: 7811 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088D RID: 2189
		// (get) Token: 0x06001E84 RID: 7812 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700088E RID: 2190
		// (get) Token: 0x06001E85 RID: 7813 RVA: 0x00061D0C File Offset: 0x0005FF0C
		public ICollection RemovedBindings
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

		// Token: 0x1700088F RID: 2191
		// (get) Token: 0x06001E86 RID: 7814 RVA: 0x00061DA8 File Offset: 0x0005FFA8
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

		// Token: 0x17000890 RID: 2192
		// (get) Token: 0x06001E87 RID: 7815 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000891 RID: 2193
		public ExpressionBinding this[string propertyName]
		{
			get
			{
				object obj = this.bindings[propertyName];
				if (obj != null)
				{
					return (ExpressionBinding)obj;
				}
				return null;
			}
		}

		// Token: 0x1400002F RID: 47
		// (add) Token: 0x06001E89 RID: 7817 RVA: 0x00061DED File Offset: 0x0005FFED
		// (remove) Token: 0x06001E8A RID: 7818 RVA: 0x00061E06 File Offset: 0x00060006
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

		// Token: 0x06001E8B RID: 7819 RVA: 0x00061E1F File Offset: 0x0006001F
		public void Add(ExpressionBinding binding)
		{
			this.bindings[binding.PropertyName] = binding;
			this.RemovedBindingsTable.Remove(binding.PropertyName);
			this.OnChanged();
		}

		// Token: 0x06001E8C RID: 7820 RVA: 0x00061E4A File Offset: 0x0006004A
		public bool Contains(string propName)
		{
			return this.bindings.Contains(propName);
		}

		// Token: 0x06001E8D RID: 7821 RVA: 0x00061E58 File Offset: 0x00060058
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

		// Token: 0x06001E8E RID: 7822 RVA: 0x00061EF0 File Offset: 0x000600F0
		public void CopyTo(Array array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06001E8F RID: 7823 RVA: 0x00061F20 File Offset: 0x00060120
		public void CopyTo(ExpressionBinding[] array, int index)
		{
			foreach (object value in this)
			{
				array.SetValue(value, index++);
			}
		}

		// Token: 0x06001E90 RID: 7824 RVA: 0x00061F50 File Offset: 0x00060150
		public IEnumerator GetEnumerator()
		{
			return this.bindings.Values.GetEnumerator();
		}

		// Token: 0x06001E91 RID: 7825 RVA: 0x00061F62 File Offset: 0x00060162
		private void OnChanged()
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, EventArgs.Empty);
			}
		}

		// Token: 0x06001E92 RID: 7826 RVA: 0x00061F7D File Offset: 0x0006017D
		public void Remove(string propertyName)
		{
			this.Remove(propertyName, true);
		}

		// Token: 0x06001E93 RID: 7827 RVA: 0x00061F87 File Offset: 0x00060187
		public void Remove(ExpressionBinding binding)
		{
			this.Remove(binding.PropertyName, true);
		}

		// Token: 0x06001E94 RID: 7828 RVA: 0x00061F96 File Offset: 0x00060196
		public void Remove(string propertyName, bool addToRemovedList)
		{
			if (this.Contains(propertyName))
			{
				if (addToRemovedList && this.bindings.Contains(propertyName))
				{
					this.RemovedBindingsTable[propertyName] = string.Empty;
				}
				this.bindings.Remove(propertyName);
				this.OnChanged();
			}
		}

		// Token: 0x0400199A RID: 6554
		private EventHandler changedEvent;

		// Token: 0x0400199B RID: 6555
		private Hashtable bindings;

		// Token: 0x0400199C RID: 6556
		private Hashtable removedBindings;
	}
}
