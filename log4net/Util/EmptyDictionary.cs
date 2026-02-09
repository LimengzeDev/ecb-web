using System;
using System.Collections;

namespace log4net.Util
{
	// Token: 0x020000E6 RID: 230
	[Serializable]
	public sealed class EmptyDictionary : IDictionary, ICollection, IEnumerable
	{
		// Token: 0x060006C7 RID: 1735 RVA: 0x0001B1D3 File Offset: 0x0001A1D3
		private EmptyDictionary()
		{
		}

		// Token: 0x17000170 RID: 368
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x0001B1E0 File Offset: 0x0001A1E0
		public static EmptyDictionary Instance
		{
			get
			{
				return EmptyDictionary.s_instance;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001B1F7 File Offset: 0x0001A1F7
		public void CopyTo(Array array, int index)
		{
		}

		// Token: 0x17000171 RID: 369
		// (get) Token: 0x060006CA RID: 1738 RVA: 0x0001B1FC File Offset: 0x0001A1FC
		public bool IsSynchronized
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000172 RID: 370
		// (get) Token: 0x060006CB RID: 1739 RVA: 0x0001B210 File Offset: 0x0001A210
		public int Count
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x060006CC RID: 1740 RVA: 0x0001B224 File Offset: 0x0001A224
		public object SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001B238 File Offset: 0x0001A238
		IEnumerator IEnumerable.GetEnumerator()
		{
			return NullEnumerator.Instance;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001B24F File Offset: 0x0001A24F
		public void Add(object key, object value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001B257 File Offset: 0x0001A257
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001B260 File Offset: 0x0001A260
		public bool Contains(object key)
		{
			return false;
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001B274 File Offset: 0x0001A274
		public IDictionaryEnumerator GetEnumerator()
		{
			return NullDictionaryEnumerator.Instance;
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001B28B File Offset: 0x0001A28B
		public void Remove(object key)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x060006D3 RID: 1747 RVA: 0x0001B294 File Offset: 0x0001A294
		public bool IsFixedSize
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060006D4 RID: 1748 RVA: 0x0001B2A8 File Offset: 0x0001A2A8
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060006D5 RID: 1749 RVA: 0x0001B2BC File Offset: 0x0001A2BC
		public ICollection Keys
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060006D6 RID: 1750 RVA: 0x0001B2D4 File Offset: 0x0001A2D4
		public ICollection Values
		{
			get
			{
				return EmptyCollection.Instance;
			}
		}

		// Token: 0x17000178 RID: 376
		public object this[object key]
		{
			get
			{
				return null;
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x0400029F RID: 671
		private static readonly EmptyDictionary s_instance = new EmptyDictionary();
	}
}
