using System;
using System.Collections;
using System.Collections.Generic;

namespace NPOI.Util.Collections
{
	// Token: 0x0200057C RID: 1404
	public class HashSet<T> : ICollection<T>, IEnumerable<T>, IEnumerable
	{
		// Token: 0x06002F86 RID: 12166 RVA: 0x0009A817 File Offset: 0x00098A17
		public void Add(T o)
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException("this hashset is readonly");
			}
			this.impl[o] = null;
		}

		// Token: 0x06002F87 RID: 12167 RVA: 0x0009A839 File Offset: 0x00098A39
		public bool Contains(T o)
		{
			return o != null && this.impl.ContainsKey(o);
		}

		// Token: 0x06002F88 RID: 12168 RVA: 0x0009A851 File Offset: 0x00098A51
		public void CopyTo(T[] array, int index)
		{
			this.impl.Keys.CopyTo(array, index);
		}

		// Token: 0x17000CEF RID: 3311
		// (get) Token: 0x06002F89 RID: 12169 RVA: 0x0009A865 File Offset: 0x00098A65
		public int Count
		{
			get
			{
				return this.impl.Count;
			}
		}

		// Token: 0x06002F8A RID: 12170 RVA: 0x0009A872 File Offset: 0x00098A72
		public IEnumerator<T> GetEnumerator()
		{
			return this.impl.Keys.GetEnumerator();
		}

		// Token: 0x17000CF0 RID: 3312
		// (get) Token: 0x06002F8B RID: 12171 RVA: 0x0009A889 File Offset: 0x00098A89
		// (set) Token: 0x06002F8C RID: 12172 RVA: 0x0009A891 File Offset: 0x00098A91
		public bool IsReadOnly { get; set; }

		// Token: 0x06002F8D RID: 12173 RVA: 0x0009A89A File Offset: 0x00098A9A
		public bool Remove(T o)
		{
			if (this.IsReadOnly)
			{
				throw new InvalidOperationException("this hashset is readonly");
			}
			this.impl.Remove(o);
			return true;
		}

		// Token: 0x06002F8E RID: 12174 RVA: 0x0009A8BD File Offset: 0x00098ABD
		public void Clear()
		{
			this.impl.Clear();
		}

		// Token: 0x06002F8F RID: 12175 RVA: 0x0009A8CA File Offset: 0x00098ACA
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.impl.GetEnumerator();
		}

		// Token: 0x040017CD RID: 6093
		private readonly Dictionary<T, object> impl = new Dictionary<T, object>();
	}
}
