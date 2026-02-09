using System;
using System.Collections;
using System.Collections.Specialized;

namespace System.Web.Util
{
	// Token: 0x0200020B RID: 523
	internal class ObjectSet : ICollection, IEnumerable
	{
		// Token: 0x0600199D RID: 6557 RVA: 0x000031C1 File Offset: 0x000013C1
		internal ObjectSet()
		{
		}

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x0600199E RID: 6558 RVA: 0x0000782E File Offset: 0x00005A2E
		protected virtual bool CaseInsensitive
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600199F RID: 6559 RVA: 0x0004FF9B File Offset: 0x0004E19B
		public void Add(object o)
		{
			if (this._objects == null)
			{
				this._objects = new HybridDictionary(this.CaseInsensitive);
			}
			this._objects[o] = null;
		}

		// Token: 0x060019A0 RID: 6560 RVA: 0x0004FFC4 File Offset: 0x0004E1C4
		public void AddCollection(ICollection c)
		{
			foreach (object o in c)
			{
				this.Add(o);
			}
		}

		// Token: 0x060019A1 RID: 6561 RVA: 0x00050014 File Offset: 0x0004E214
		public void Remove(object o)
		{
			if (this._objects == null)
			{
				return;
			}
			this._objects.Remove(o);
		}

		// Token: 0x060019A2 RID: 6562 RVA: 0x0005002B File Offset: 0x0004E22B
		public bool Contains(object o)
		{
			return this._objects != null && this._objects.Contains(o);
		}

		// Token: 0x060019A3 RID: 6563 RVA: 0x00050043 File Offset: 0x0004E243
		IEnumerator IEnumerable.GetEnumerator()
		{
			if (this._objects == null)
			{
				return ObjectSet._emptyEnumerator;
			}
			return this._objects.Keys.GetEnumerator();
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x060019A4 RID: 6564 RVA: 0x00050063 File Offset: 0x0004E263
		public int Count
		{
			get
			{
				if (this._objects == null)
				{
					return 0;
				}
				return this._objects.Keys.Count;
			}
		}

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x060019A5 RID: 6565 RVA: 0x0005007F File Offset: 0x0004E27F
		bool ICollection.IsSynchronized
		{
			get
			{
				return this._objects == null || this._objects.Keys.IsSynchronized;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x060019A6 RID: 6566 RVA: 0x0005009B File Offset: 0x0004E29B
		object ICollection.SyncRoot
		{
			get
			{
				if (this._objects == null)
				{
					return this;
				}
				return this._objects.Keys.SyncRoot;
			}
		}

		// Token: 0x060019A7 RID: 6567 RVA: 0x000500B7 File Offset: 0x0004E2B7
		public void CopyTo(Array array, int index)
		{
			if (this._objects != null)
			{
				this._objects.Keys.CopyTo(array, index);
			}
		}

		// Token: 0x040017DD RID: 6109
		private static ObjectSet.EmptyEnumerator _emptyEnumerator = new ObjectSet.EmptyEnumerator();

		// Token: 0x040017DE RID: 6110
		private IDictionary _objects;

		// Token: 0x0200094C RID: 2380
		private class EmptyEnumerator : IEnumerator
		{
			// Token: 0x17001D21 RID: 7457
			// (get) Token: 0x06006996 RID: 27030 RVA: 0x00002AA3 File Offset: 0x00000CA3
			public object Current
			{
				get
				{
					return null;
				}
			}

			// Token: 0x06006997 RID: 27031 RVA: 0x0000782E File Offset: 0x00005A2E
			public bool MoveNext()
			{
				return false;
			}

			// Token: 0x06006998 RID: 27032 RVA: 0x00003A85 File Offset: 0x00001C85
			public void Reset()
			{
			}
		}
	}
}
