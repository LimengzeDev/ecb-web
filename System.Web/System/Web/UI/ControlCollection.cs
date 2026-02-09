using System;
using System.Collections;

namespace System.Web.UI
{
	// Token: 0x02000262 RID: 610
	public class ControlCollection : ICollection, IEnumerable
	{
		// Token: 0x06001D24 RID: 7460 RVA: 0x0005EBDF File Offset: 0x0005CDDF
		public ControlCollection(Control owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
		}

		// Token: 0x06001D25 RID: 7461 RVA: 0x0005EC0A File Offset: 0x0005CE0A
		internal ControlCollection(Control owner, int defaultCapacity, int growthFactor)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._defaultCapacity = defaultCapacity;
			this._growthFactor = growthFactor;
		}

		// Token: 0x06001D26 RID: 7462 RVA: 0x0005EC44 File Offset: 0x0005CE44
		public virtual void Add(Control child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			if (this._controls == null)
			{
				this._controls = new Control[this._defaultCapacity];
			}
			else if (this._size >= this._controls.Length)
			{
				Control[] array = new Control[this._controls.Length * this._growthFactor];
				Array.Copy(this._controls, array, this._controls.Length);
				this._controls = array;
			}
			int size = this._size;
			this._controls[size] = child;
			this._size++;
			this._version++;
			this._owner.AddedControl(child, size);
		}

		// Token: 0x06001D27 RID: 7463 RVA: 0x0005ED0C File Offset: 0x0005CF0C
		public virtual void AddAt(int index, Control child)
		{
			if (index == -1)
			{
				this.Add(child);
				return;
			}
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (index < 0 || index > this._size)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			if (this._controls == null)
			{
				this._controls = new Control[this._defaultCapacity];
			}
			else if (this._size >= this._controls.Length)
			{
				Control[] array = new Control[this._controls.Length * this._growthFactor];
				Array.Copy(this._controls, array, index);
				array[index] = child;
				Array.Copy(this._controls, index, array, index + 1, this._size - index);
				this._controls = array;
			}
			else if (index < this._size)
			{
				Array.Copy(this._controls, index, this._controls, index + 1, this._size - index);
			}
			this._controls[index] = child;
			this._size++;
			this._version++;
			this._owner.AddedControl(child, index);
		}

		// Token: 0x06001D28 RID: 7464 RVA: 0x0005EE30 File Offset: 0x0005D030
		public virtual void Clear()
		{
			if (this._controls != null)
			{
				for (int i = this._size - 1; i >= 0; i--)
				{
					this.RemoveAt(i);
				}
				if (this._owner is INamingContainer)
				{
					this._owner.ClearNamingContainer();
				}
			}
		}

		// Token: 0x06001D29 RID: 7465 RVA: 0x0005EE78 File Offset: 0x0005D078
		public virtual bool Contains(Control c)
		{
			if (this._controls == null || c == null)
			{
				return false;
			}
			for (int i = 0; i < this._size; i++)
			{
				if (c == this._controls[i])
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x06001D2A RID: 7466 RVA: 0x0005EEB1 File Offset: 0x0005D0B1
		public virtual int Count
		{
			get
			{
				return this._size;
			}
		}

		// Token: 0x17000839 RID: 2105
		// (get) Token: 0x06001D2B RID: 7467 RVA: 0x0005EEB9 File Offset: 0x0005D0B9
		protected Control Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x06001D2C RID: 7468 RVA: 0x0005EEC1 File Offset: 0x0005D0C1
		public virtual int IndexOf(Control value)
		{
			if (this._controls == null)
			{
				return -1;
			}
			return Array.IndexOf<Control>(this._controls, value, 0, this._size);
		}

		// Token: 0x06001D2D RID: 7469 RVA: 0x0005EEE0 File Offset: 0x0005D0E0
		public virtual IEnumerator GetEnumerator()
		{
			return new ControlCollection.ControlCollectionEnumerator(this);
		}

		// Token: 0x06001D2E RID: 7470 RVA: 0x0005EEE8 File Offset: 0x0005D0E8
		public virtual void CopyTo(Array array, int index)
		{
			if (this._controls == null)
			{
				return;
			}
			if (array != null && array.Rank != 1)
			{
				throw new HttpException(SR.GetString("InvalidArgumentValue", new object[]
				{
					"array"
				}));
			}
			Array.Copy(this._controls, 0, array, index, this._size);
		}

		// Token: 0x1700083A RID: 2106
		// (get) Token: 0x06001D2F RID: 7471 RVA: 0x00004441 File Offset: 0x00002641
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x1700083B RID: 2107
		// (get) Token: 0x06001D30 RID: 7472 RVA: 0x0005EF3C File Offset: 0x0005D13C
		public bool IsReadOnly
		{
			get
			{
				return this._readOnlyErrorMsg != null;
			}
		}

		// Token: 0x06001D31 RID: 7473 RVA: 0x0005EF48 File Offset: 0x0005D148
		internal string SetCollectionReadOnly(string errorMsg)
		{
			string readOnlyErrorMsg = this._readOnlyErrorMsg;
			this._readOnlyErrorMsg = errorMsg;
			return readOnlyErrorMsg;
		}

		// Token: 0x1700083C RID: 2108
		// (get) Token: 0x06001D32 RID: 7474 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x1700083D RID: 2109
		public virtual Control this[int index]
		{
			get
			{
				if (index < 0 || index >= this._size)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this._controls[index];
			}
		}

		// Token: 0x06001D34 RID: 7476 RVA: 0x0005EF88 File Offset: 0x0005D188
		public virtual void RemoveAt(int index)
		{
			if (this._readOnlyErrorMsg != null)
			{
				throw new HttpException(SR.GetString(this._readOnlyErrorMsg));
			}
			Control control = this[index];
			this._size--;
			if (index < this._size)
			{
				Array.Copy(this._controls, index + 1, this._controls, index, this._size - index);
			}
			this._controls[this._size] = null;
			this._version++;
			this._owner.RemovedControl(control);
		}

		// Token: 0x06001D35 RID: 7477 RVA: 0x0005F014 File Offset: 0x0005D214
		public virtual void Remove(Control value)
		{
			int num = this.IndexOf(value);
			if (num >= 0)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x0400193C RID: 6460
		private Control _owner;

		// Token: 0x0400193D RID: 6461
		private Control[] _controls;

		// Token: 0x0400193E RID: 6462
		private int _size;

		// Token: 0x0400193F RID: 6463
		private int _version;

		// Token: 0x04001940 RID: 6464
		private string _readOnlyErrorMsg;

		// Token: 0x04001941 RID: 6465
		private int _defaultCapacity = 5;

		// Token: 0x04001942 RID: 6466
		private int _growthFactor = 4;

		// Token: 0x02000966 RID: 2406
		private class ControlCollectionEnumerator : IEnumerator
		{
			// Token: 0x060069F0 RID: 27120 RVA: 0x001787F9 File Offset: 0x001769F9
			internal ControlCollectionEnumerator(ControlCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x060069F1 RID: 27121 RVA: 0x0017881C File Offset: 0x00176A1C
			public bool MoveNext()
			{
				if (this.index >= this.list.Count - 1)
				{
					this.index = this.list.Count;
					return false;
				}
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.index++;
				this.currentElement = this.list[this.index];
				return true;
			}

			// Token: 0x17001D2F RID: 7471
			// (get) Token: 0x060069F2 RID: 27122 RVA: 0x0017889A File Offset: 0x00176A9A
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001D30 RID: 7472
			// (get) Token: 0x060069F3 RID: 27123 RVA: 0x001788A4 File Offset: 0x00176AA4
			public Control Current
			{
				get
				{
					if (this.index == -1)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					if (this.index >= this.list.Count)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x060069F4 RID: 27124 RVA: 0x001788F3 File Offset: 0x00176AF3
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x0400383A RID: 14394
			private ControlCollection list;

			// Token: 0x0400383B RID: 14395
			private int index;

			// Token: 0x0400383C RID: 14396
			private int version;

			// Token: 0x0400383D RID: 14397
			private Control currentElement;
		}
	}
}
