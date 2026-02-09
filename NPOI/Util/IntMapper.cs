using System;
using System.Collections.Generic;

namespace NPOI.Util
{
	// Token: 0x02000584 RID: 1412
	public class IntMapper<T>
	{
		// Token: 0x06002FF0 RID: 12272 RVA: 0x0009C3B2 File Offset: 0x0009A5B2
		public IntMapper() : this(IntMapper<T>._default_size)
		{
		}

		// Token: 0x06002FF1 RID: 12273 RVA: 0x0009C3BF File Offset: 0x0009A5BF
		public IntMapper(int InitialCapacity)
		{
			this.elements = new List<T>(InitialCapacity);
			this.valueKeyMap = new Dictionary<T, int>(InitialCapacity);
		}

		// Token: 0x06002FF2 RID: 12274 RVA: 0x0009C3E0 File Offset: 0x0009A5E0
		public bool Add(T value)
		{
			int count = this.elements.Count;
			this.elements.Add(value);
			if (this.valueKeyMap.ContainsKey(value))
			{
				this.valueKeyMap[value] = count;
			}
			else
			{
				this.valueKeyMap.Add(value, count);
			}
			return true;
		}

		// Token: 0x17000CF6 RID: 3318
		// (get) Token: 0x06002FF3 RID: 12275 RVA: 0x0009C430 File Offset: 0x0009A630
		public int Size
		{
			get
			{
				return this.elements.Count;
			}
		}

		// Token: 0x17000CF7 RID: 3319
		public T this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x06002FF5 RID: 12277 RVA: 0x0009C44B File Offset: 0x0009A64B
		public int GetIndex(T o)
		{
			if (!this.valueKeyMap.ContainsKey(o))
			{
				return -1;
			}
			return this.valueKeyMap[o];
		}

		// Token: 0x06002FF6 RID: 12278 RVA: 0x0009C469 File Offset: 0x0009A669
		public IEnumerator<T> GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x06002FF7 RID: 12279 RVA: 0x0009C47B File Offset: 0x0009A67B
		public void Clear()
		{
			this.elements.Clear();
			this.valueKeyMap.Clear();
		}

		// Token: 0x040017E2 RID: 6114
		private List<T> elements;

		// Token: 0x040017E3 RID: 6115
		private Dictionary<T, int> valueKeyMap;

		// Token: 0x040017E4 RID: 6116
		private static int _default_size = 10;
	}
}
