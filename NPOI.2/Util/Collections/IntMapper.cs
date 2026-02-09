using System;
using System.Collections;

namespace NPOI.Util.Collections
{
	// Token: 0x02000285 RID: 645
	public class IntMapper
	{
		// Token: 0x06001762 RID: 5986 RVA: 0x0004180E File Offset: 0x0003FA0E
		public IntMapper() : this(10)
		{
		}

		// Token: 0x06001763 RID: 5987 RVA: 0x00041818 File Offset: 0x0003FA18
		public IntMapper(int initialCapacity)
		{
			this.elements = new ArrayList(initialCapacity);
			this.valueKeyMap = new Hashtable(initialCapacity);
		}

		// Token: 0x06001764 RID: 5988 RVA: 0x00041838 File Offset: 0x0003FA38
		public bool Add(object value)
		{
			int count = this.elements.Count;
			this.elements.Add(value);
			this.valueKeyMap[value] = count;
			return true;
		}

		// Token: 0x170006A2 RID: 1698
		// (get) Token: 0x06001765 RID: 5989 RVA: 0x00041871 File Offset: 0x0003FA71
		public int Size
		{
			get
			{
				return this.elements.Count;
			}
		}

		// Token: 0x170006A3 RID: 1699
		public virtual object this[int index]
		{
			get
			{
				return this.elements[index];
			}
		}

		// Token: 0x06001767 RID: 5991 RVA: 0x0004188C File Offset: 0x0003FA8C
		public int GetIndex(object o)
		{
			object obj = this.valueKeyMap[o];
			if (obj == null)
			{
				return -1;
			}
			return (int)obj;
		}

		// Token: 0x06001768 RID: 5992 RVA: 0x000418B1 File Offset: 0x0003FAB1
		public IEnumerator GetEnumerator()
		{
			return this.elements.GetEnumerator();
		}

		// Token: 0x04000B3E RID: 2878
		private const int _default_size = 10;

		// Token: 0x04000B3F RID: 2879
		private ArrayList elements;

		// Token: 0x04000B40 RID: 2880
		private Hashtable valueKeyMap;
	}
}
