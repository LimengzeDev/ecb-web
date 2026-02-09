using System;
using System.Collections;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200054E RID: 1358
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class EventDescriptorCollection : ICollection, IEnumerable, IList
	{
		// Token: 0x060032FE RID: 13054 RVA: 0x000E2954 File Offset: 0x000E0B54
		public EventDescriptorCollection(EventDescriptor[] events)
		{
			this.events = events;
			if (events == null)
			{
				this.events = new EventDescriptor[0];
				this.eventCount = 0;
			}
			else
			{
				this.eventCount = this.events.Length;
			}
			this.eventsOwned = true;
		}

		// Token: 0x060032FF RID: 13055 RVA: 0x000E29A2 File Offset: 0x000E0BA2
		public EventDescriptorCollection(EventDescriptor[] events, bool readOnly) : this(events)
		{
			this.readOnly = readOnly;
		}

		// Token: 0x06003300 RID: 13056 RVA: 0x000E29B4 File Offset: 0x000E0BB4
		private EventDescriptorCollection(EventDescriptor[] events, int eventCount, string[] namedSort, IComparer comparer)
		{
			this.eventsOwned = false;
			if (namedSort != null)
			{
				this.namedSort = (string[])namedSort.Clone();
			}
			this.comparer = comparer;
			this.events = events;
			this.eventCount = eventCount;
			this.needSort = true;
		}

		// Token: 0x17000C74 RID: 3188
		// (get) Token: 0x06003301 RID: 13057 RVA: 0x000E2A06 File Offset: 0x000E0C06
		public int Count
		{
			get
			{
				return this.eventCount;
			}
		}

		// Token: 0x17000C75 RID: 3189
		public virtual EventDescriptor this[int index]
		{
			get
			{
				if (index >= this.eventCount)
				{
					throw new IndexOutOfRangeException();
				}
				this.EnsureEventsOwned();
				return this.events[index];
			}
		}

		// Token: 0x17000C76 RID: 3190
		public virtual EventDescriptor this[string name]
		{
			get
			{
				return this.Find(name, false);
			}
		}

		// Token: 0x06003304 RID: 13060 RVA: 0x000E2A38 File Offset: 0x000E0C38
		public int Add(EventDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.eventCount + 1);
			EventDescriptor[] array = this.events;
			int num = this.eventCount;
			this.eventCount = num + 1;
			array[num] = value;
			return this.eventCount - 1;
		}

		// Token: 0x06003305 RID: 13061 RVA: 0x000E2A82 File Offset: 0x000E0C82
		public void Clear()
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.eventCount = 0;
		}

		// Token: 0x06003306 RID: 13062 RVA: 0x000E2A99 File Offset: 0x000E0C99
		public bool Contains(EventDescriptor value)
		{
			return this.IndexOf(value) >= 0;
		}

		// Token: 0x06003307 RID: 13063 RVA: 0x000E2AA8 File Offset: 0x000E0CA8
		void ICollection.CopyTo(Array array, int index)
		{
			this.EnsureEventsOwned();
			Array.Copy(this.events, 0, array, index, this.Count);
		}

		// Token: 0x06003308 RID: 13064 RVA: 0x000E2AC4 File Offset: 0x000E0CC4
		private void EnsureEventsOwned()
		{
			if (!this.eventsOwned)
			{
				this.eventsOwned = true;
				if (this.events != null)
				{
					EventDescriptor[] destinationArray = new EventDescriptor[this.Count];
					Array.Copy(this.events, 0, destinationArray, 0, this.Count);
					this.events = destinationArray;
				}
			}
			if (this.needSort)
			{
				this.needSort = false;
				this.InternalSort(this.namedSort);
			}
		}

		// Token: 0x06003309 RID: 13065 RVA: 0x000E2B2C File Offset: 0x000E0D2C
		private void EnsureSize(int sizeNeeded)
		{
			if (sizeNeeded <= this.events.Length)
			{
				return;
			}
			if (this.events == null || this.events.Length == 0)
			{
				this.eventCount = 0;
				this.events = new EventDescriptor[sizeNeeded];
				return;
			}
			this.EnsureEventsOwned();
			int num = Math.Max(sizeNeeded, this.events.Length * 2);
			EventDescriptor[] destinationArray = new EventDescriptor[num];
			Array.Copy(this.events, 0, destinationArray, 0, this.eventCount);
			this.events = destinationArray;
		}

		// Token: 0x0600330A RID: 13066 RVA: 0x000E2BA4 File Offset: 0x000E0DA4
		public virtual EventDescriptor Find(string name, bool ignoreCase)
		{
			EventDescriptor result = null;
			if (ignoreCase)
			{
				for (int i = 0; i < this.Count; i++)
				{
					if (string.Equals(this.events[i].Name, name, StringComparison.OrdinalIgnoreCase))
					{
						result = this.events[i];
						break;
					}
				}
			}
			else
			{
				for (int j = 0; j < this.Count; j++)
				{
					if (string.Equals(this.events[j].Name, name, StringComparison.Ordinal))
					{
						result = this.events[j];
						break;
					}
				}
			}
			return result;
		}

		// Token: 0x0600330B RID: 13067 RVA: 0x000E2C1D File Offset: 0x000E0E1D
		public int IndexOf(EventDescriptor value)
		{
			return Array.IndexOf<EventDescriptor>(this.events, value, 0, this.eventCount);
		}

		// Token: 0x0600330C RID: 13068 RVA: 0x000E2C34 File Offset: 0x000E0E34
		public void Insert(int index, EventDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			this.EnsureSize(this.eventCount + 1);
			if (index < this.eventCount)
			{
				Array.Copy(this.events, index, this.events, index + 1, this.eventCount - index);
			}
			this.events[index] = value;
			this.eventCount++;
		}

		// Token: 0x0600330D RID: 13069 RVA: 0x000E2C9C File Offset: 0x000E0E9C
		public void Remove(EventDescriptor value)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			int num = this.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x0600330E RID: 13070 RVA: 0x000E2CCC File Offset: 0x000E0ECC
		public void RemoveAt(int index)
		{
			if (this.readOnly)
			{
				throw new NotSupportedException();
			}
			if (index < this.eventCount - 1)
			{
				Array.Copy(this.events, index + 1, this.events, index, this.eventCount - index - 1);
			}
			this.events[this.eventCount - 1] = null;
			this.eventCount--;
		}

		// Token: 0x0600330F RID: 13071 RVA: 0x000E2D2F File Offset: 0x000E0F2F
		public IEnumerator GetEnumerator()
		{
			if (this.events.Length == this.eventCount)
			{
				return this.events.GetEnumerator();
			}
			return new ArraySubsetEnumerator(this.events, this.eventCount);
		}

		// Token: 0x06003310 RID: 13072 RVA: 0x000E2D5E File Offset: 0x000E0F5E
		public virtual EventDescriptorCollection Sort()
		{
			return new EventDescriptorCollection(this.events, this.eventCount, this.namedSort, this.comparer);
		}

		// Token: 0x06003311 RID: 13073 RVA: 0x000E2D7D File Offset: 0x000E0F7D
		public virtual EventDescriptorCollection Sort(string[] names)
		{
			return new EventDescriptorCollection(this.events, this.eventCount, names, this.comparer);
		}

		// Token: 0x06003312 RID: 13074 RVA: 0x000E2D97 File Offset: 0x000E0F97
		public virtual EventDescriptorCollection Sort(string[] names, IComparer comparer)
		{
			return new EventDescriptorCollection(this.events, this.eventCount, names, comparer);
		}

		// Token: 0x06003313 RID: 13075 RVA: 0x000E2DAC File Offset: 0x000E0FAC
		public virtual EventDescriptorCollection Sort(IComparer comparer)
		{
			return new EventDescriptorCollection(this.events, this.eventCount, this.namedSort, comparer);
		}

		// Token: 0x06003314 RID: 13076 RVA: 0x000E2DC8 File Offset: 0x000E0FC8
		protected void InternalSort(string[] names)
		{
			if (this.events == null || this.events.Length == 0)
			{
				return;
			}
			this.InternalSort(this.comparer);
			if (names != null && names.Length != 0)
			{
				ArrayList arrayList = new ArrayList(this.events);
				int num = 0;
				int num2 = this.events.Length;
				for (int i = 0; i < names.Length; i++)
				{
					for (int j = 0; j < num2; j++)
					{
						EventDescriptor eventDescriptor = (EventDescriptor)arrayList[j];
						if (eventDescriptor != null && eventDescriptor.Name.Equals(names[i]))
						{
							this.events[num++] = eventDescriptor;
							arrayList[j] = null;
							break;
						}
					}
				}
				for (int k = 0; k < num2; k++)
				{
					if (arrayList[k] != null)
					{
						this.events[num++] = (EventDescriptor)arrayList[k];
					}
				}
			}
		}

		// Token: 0x06003315 RID: 13077 RVA: 0x000E2EA5 File Offset: 0x000E10A5
		protected void InternalSort(IComparer sorter)
		{
			if (sorter == null)
			{
				TypeDescriptor.SortDescriptorArray(this);
				return;
			}
			Array.Sort(this.events, sorter);
		}

		// Token: 0x17000C77 RID: 3191
		// (get) Token: 0x06003316 RID: 13078 RVA: 0x000E2EBD File Offset: 0x000E10BD
		int ICollection.Count
		{
			get
			{
				return this.Count;
			}
		}

		// Token: 0x17000C78 RID: 3192
		// (get) Token: 0x06003317 RID: 13079 RVA: 0x000E2EC5 File Offset: 0x000E10C5
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000C79 RID: 3193
		// (get) Token: 0x06003318 RID: 13080 RVA: 0x000E2EC8 File Offset: 0x000E10C8
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x06003319 RID: 13081 RVA: 0x000E2ECB File Offset: 0x000E10CB
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x17000C7A RID: 3194
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (this.readOnly)
				{
					throw new NotSupportedException();
				}
				if (index >= this.eventCount)
				{
					throw new IndexOutOfRangeException();
				}
				this.EnsureEventsOwned();
				this.events[index] = (EventDescriptor)value;
			}
		}

		// Token: 0x0600331C RID: 13084 RVA: 0x000E2F0F File Offset: 0x000E110F
		int IList.Add(object value)
		{
			return this.Add((EventDescriptor)value);
		}

		// Token: 0x0600331D RID: 13085 RVA: 0x000E2F1D File Offset: 0x000E111D
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x0600331E RID: 13086 RVA: 0x000E2F25 File Offset: 0x000E1125
		bool IList.Contains(object value)
		{
			return this.Contains((EventDescriptor)value);
		}

		// Token: 0x0600331F RID: 13087 RVA: 0x000E2F33 File Offset: 0x000E1133
		int IList.IndexOf(object value)
		{
			return this.IndexOf((EventDescriptor)value);
		}

		// Token: 0x06003320 RID: 13088 RVA: 0x000E2F41 File Offset: 0x000E1141
		void IList.Insert(int index, object value)
		{
			this.Insert(index, (EventDescriptor)value);
		}

		// Token: 0x06003321 RID: 13089 RVA: 0x000E2F50 File Offset: 0x000E1150
		void IList.Remove(object value)
		{
			this.Remove((EventDescriptor)value);
		}

		// Token: 0x06003322 RID: 13090 RVA: 0x000E2F5E File Offset: 0x000E115E
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x17000C7B RID: 3195
		// (get) Token: 0x06003323 RID: 13091 RVA: 0x000E2F67 File Offset: 0x000E1167
		bool IList.IsReadOnly
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x17000C7C RID: 3196
		// (get) Token: 0x06003324 RID: 13092 RVA: 0x000E2F6F File Offset: 0x000E116F
		bool IList.IsFixedSize
		{
			get
			{
				return this.readOnly;
			}
		}

		// Token: 0x0400298D RID: 10637
		private EventDescriptor[] events;

		// Token: 0x0400298E RID: 10638
		private string[] namedSort;

		// Token: 0x0400298F RID: 10639
		private IComparer comparer;

		// Token: 0x04002990 RID: 10640
		private bool eventsOwned = true;

		// Token: 0x04002991 RID: 10641
		private bool needSort;

		// Token: 0x04002992 RID: 10642
		private int eventCount;

		// Token: 0x04002993 RID: 10643
		private bool readOnly;

		// Token: 0x04002994 RID: 10644
		public static readonly EventDescriptorCollection Empty = new EventDescriptorCollection(null, true);
	}
}
