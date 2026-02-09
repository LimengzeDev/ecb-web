using System;
using System.Collections;

namespace System.Diagnostics
{
	// Token: 0x020004B2 RID: 1202
	public class TraceListenerCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x06002CD4 RID: 11476 RVA: 0x000C967D File Offset: 0x000C787D
		internal TraceListenerCollection()
		{
			this.list = new ArrayList(1);
		}

		// Token: 0x17000AD4 RID: 2772
		public TraceListener this[int i]
		{
			get
			{
				return (TraceListener)this.list[i];
			}
			set
			{
				this.InitializeListener(value);
				this.list[i] = value;
			}
		}

		// Token: 0x17000AD5 RID: 2773
		public TraceListener this[string name]
		{
			get
			{
				foreach (object obj in this)
				{
					TraceListener traceListener = (TraceListener)obj;
					if (traceListener.Name == name)
					{
						return traceListener;
					}
				}
				return null;
			}
		}

		// Token: 0x17000AD6 RID: 2774
		// (get) Token: 0x06002CD8 RID: 11480 RVA: 0x000C9720 File Offset: 0x000C7920
		public int Count
		{
			get
			{
				return this.list.Count;
			}
		}

		// Token: 0x06002CD9 RID: 11481 RVA: 0x000C9730 File Offset: 0x000C7930
		public int Add(TraceListener listener)
		{
			this.InitializeListener(listener);
			object critSec = TraceInternal.critSec;
			int result;
			lock (critSec)
			{
				result = this.list.Add(listener);
			}
			return result;
		}

		// Token: 0x06002CDA RID: 11482 RVA: 0x000C9780 File Offset: 0x000C7980
		public void AddRange(TraceListener[] value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			for (int i = 0; i < value.Length; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002CDB RID: 11483 RVA: 0x000C97B4 File Offset: 0x000C79B4
		public void AddRange(TraceListenerCollection value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int count = value.Count;
			for (int i = 0; i < count; i++)
			{
				this.Add(value[i]);
			}
		}

		// Token: 0x06002CDC RID: 11484 RVA: 0x000C97F0 File Offset: 0x000C79F0
		public void Clear()
		{
			this.list = new ArrayList();
		}

		// Token: 0x06002CDD RID: 11485 RVA: 0x000C97FD File Offset: 0x000C79FD
		public bool Contains(TraceListener listener)
		{
			return ((IList)this).Contains(listener);
		}

		// Token: 0x06002CDE RID: 11486 RVA: 0x000C9806 File Offset: 0x000C7A06
		public void CopyTo(TraceListener[] listeners, int index)
		{
			((ICollection)this).CopyTo(listeners, index);
		}

		// Token: 0x06002CDF RID: 11487 RVA: 0x000C9810 File Offset: 0x000C7A10
		public IEnumerator GetEnumerator()
		{
			return this.list.GetEnumerator();
		}

		// Token: 0x06002CE0 RID: 11488 RVA: 0x000C981D File Offset: 0x000C7A1D
		internal void InitializeListener(TraceListener listener)
		{
			if (listener == null)
			{
				throw new ArgumentNullException("listener");
			}
			listener.IndentSize = TraceInternal.IndentSize;
			listener.IndentLevel = TraceInternal.IndentLevel;
		}

		// Token: 0x06002CE1 RID: 11489 RVA: 0x000C9843 File Offset: 0x000C7A43
		public int IndexOf(TraceListener listener)
		{
			return ((IList)this).IndexOf(listener);
		}

		// Token: 0x06002CE2 RID: 11490 RVA: 0x000C984C File Offset: 0x000C7A4C
		public void Insert(int index, TraceListener listener)
		{
			this.InitializeListener(listener);
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Insert(index, listener);
			}
		}

		// Token: 0x06002CE3 RID: 11491 RVA: 0x000C989C File Offset: 0x000C7A9C
		public void Remove(TraceListener listener)
		{
			((IList)this).Remove(listener);
		}

		// Token: 0x06002CE4 RID: 11492 RVA: 0x000C98A8 File Offset: 0x000C7AA8
		public void Remove(string name)
		{
			TraceListener traceListener = this[name];
			if (traceListener != null)
			{
				((IList)this).Remove(traceListener);
			}
		}

		// Token: 0x06002CE5 RID: 11493 RVA: 0x000C98C8 File Offset: 0x000C7AC8
		public void RemoveAt(int index)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.RemoveAt(index);
			}
		}

		// Token: 0x17000AD7 RID: 2775
		object IList.this[int index]
		{
			get
			{
				return this.list[index];
			}
			set
			{
				TraceListener traceListener = value as TraceListener;
				if (traceListener == null)
				{
					throw new ArgumentException(SR.GetString("MustAddListener"), "value");
				}
				this.InitializeListener(traceListener);
				this.list[index] = traceListener;
			}
		}

		// Token: 0x17000AD8 RID: 2776
		// (get) Token: 0x06002CE8 RID: 11496 RVA: 0x000C9960 File Offset: 0x000C7B60
		bool IList.IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000AD9 RID: 2777
		// (get) Token: 0x06002CE9 RID: 11497 RVA: 0x000C9963 File Offset: 0x000C7B63
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002CEA RID: 11498 RVA: 0x000C9968 File Offset: 0x000C7B68
		int IList.Add(object value)
		{
			TraceListener traceListener = value as TraceListener;
			if (traceListener == null)
			{
				throw new ArgumentException(SR.GetString("MustAddListener"), "value");
			}
			this.InitializeListener(traceListener);
			object critSec = TraceInternal.critSec;
			int result;
			lock (critSec)
			{
				result = this.list.Add(value);
			}
			return result;
		}

		// Token: 0x06002CEB RID: 11499 RVA: 0x000C99D8 File Offset: 0x000C7BD8
		bool IList.Contains(object value)
		{
			return this.list.Contains(value);
		}

		// Token: 0x06002CEC RID: 11500 RVA: 0x000C99E6 File Offset: 0x000C7BE6
		int IList.IndexOf(object value)
		{
			return this.list.IndexOf(value);
		}

		// Token: 0x06002CED RID: 11501 RVA: 0x000C99F4 File Offset: 0x000C7BF4
		void IList.Insert(int index, object value)
		{
			TraceListener traceListener = value as TraceListener;
			if (traceListener == null)
			{
				throw new ArgumentException(SR.GetString("MustAddListener"), "value");
			}
			this.InitializeListener(traceListener);
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Insert(index, value);
			}
		}

		// Token: 0x06002CEE RID: 11502 RVA: 0x000C9A60 File Offset: 0x000C7C60
		void IList.Remove(object value)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.Remove(value);
			}
		}

		// Token: 0x17000ADA RID: 2778
		// (get) Token: 0x06002CEF RID: 11503 RVA: 0x000C9AA8 File Offset: 0x000C7CA8
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x17000ADB RID: 2779
		// (get) Token: 0x06002CF0 RID: 11504 RVA: 0x000C9AAB File Offset: 0x000C7CAB
		bool ICollection.IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06002CF1 RID: 11505 RVA: 0x000C9AB0 File Offset: 0x000C7CB0
		void ICollection.CopyTo(Array array, int index)
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.list.CopyTo(array, index);
			}
		}

		// Token: 0x040026D5 RID: 9941
		private ArrayList list;
	}
}
