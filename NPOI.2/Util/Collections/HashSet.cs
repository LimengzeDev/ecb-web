using System;
using System.Collections;

namespace NPOI.Util.Collections
{
	// Token: 0x02000376 RID: 886
	public class HashSet : ISet, ICollection, IEnumerable
	{
		// Token: 0x060020BE RID: 8382 RVA: 0x0005F1F7 File Offset: 0x0005D3F7
		public HashSet()
		{
		}

		// Token: 0x060020BF RID: 8383 RVA: 0x0005F20C File Offset: 0x0005D40C
		public HashSet(ISet s)
		{
			foreach (object o in s)
			{
				this.Add(o);
			}
		}

		// Token: 0x060020C0 RID: 8384 RVA: 0x0005F26C File Offset: 0x0005D46C
		public void Add(object o)
		{
			this.impl[o] = null;
		}

		// Token: 0x060020C1 RID: 8385 RVA: 0x0005F27B File Offset: 0x0005D47B
		public bool Contains(object o)
		{
			return this.impl.ContainsKey(o);
		}

		// Token: 0x060020C2 RID: 8386 RVA: 0x0005F289 File Offset: 0x0005D489
		public void CopyTo(Array array, int index)
		{
			this.impl.Keys.CopyTo(array, index);
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x060020C3 RID: 8387 RVA: 0x0005F29D File Offset: 0x0005D49D
		public int Count
		{
			get
			{
				return this.impl.Count;
			}
		}

		// Token: 0x060020C4 RID: 8388 RVA: 0x0005F2AA File Offset: 0x0005D4AA
		public IEnumerator GetEnumerator()
		{
			return this.impl.Keys.GetEnumerator();
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x060020C5 RID: 8389 RVA: 0x0005F2BC File Offset: 0x0005D4BC
		public bool IsSynchronized
		{
			get
			{
				return this.impl.IsSynchronized;
			}
		}

		// Token: 0x060020C6 RID: 8390 RVA: 0x0005F2C9 File Offset: 0x0005D4C9
		public void Remove(object o)
		{
			this.impl.Remove(o);
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x060020C7 RID: 8391 RVA: 0x0005F2D7 File Offset: 0x0005D4D7
		public object SyncRoot
		{
			get
			{
				return this.impl.SyncRoot;
			}
		}

		// Token: 0x04000FB4 RID: 4020
		private readonly Hashtable impl = new Hashtable();
	}
}
