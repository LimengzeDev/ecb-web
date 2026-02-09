using System;
using System.Collections;
using System.Collections.Generic;

namespace Google.ProtocolBuffers.Collections
{
	// Token: 0x02000036 RID: 54
	public sealed class ReadOnlyDictionary<TKey, TValue> : IDictionary<TKey, TValue>, ICollection<KeyValuePair<TKey, TValue>>, IEnumerable<KeyValuePair<TKey, TValue>>, IEnumerable
	{
		// Token: 0x0600033D RID: 829 RVA: 0x00008E0F File Offset: 0x0000700F
		public ReadOnlyDictionary(IDictionary<TKey, TValue> wrapped)
		{
			this.wrapped = wrapped;
		}

		// Token: 0x0600033E RID: 830 RVA: 0x00008E1E File Offset: 0x0000701E
		public void Add(TKey key, TValue value)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600033F RID: 831 RVA: 0x00008E25 File Offset: 0x00007025
		public bool ContainsKey(TKey key)
		{
			return this.wrapped.ContainsKey(key);
		}

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000340 RID: 832 RVA: 0x00008E33 File Offset: 0x00007033
		public ICollection<TKey> Keys
		{
			get
			{
				return this.wrapped.Keys;
			}
		}

		// Token: 0x06000341 RID: 833 RVA: 0x00008E40 File Offset: 0x00007040
		public bool Remove(TKey key)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000342 RID: 834 RVA: 0x00008E47 File Offset: 0x00007047
		public bool TryGetValue(TKey key, out TValue value)
		{
			return this.wrapped.TryGetValue(key, out value);
		}

		// Token: 0x17000073 RID: 115
		// (get) Token: 0x06000343 RID: 835 RVA: 0x00008E56 File Offset: 0x00007056
		public ICollection<TValue> Values
		{
			get
			{
				return this.wrapped.Values;
			}
		}

		// Token: 0x17000074 RID: 116
		public TValue this[TKey key]
		{
			get
			{
				return this.wrapped[key];
			}
			set
			{
				throw new InvalidOperationException();
			}
		}

		// Token: 0x06000346 RID: 838 RVA: 0x00008E78 File Offset: 0x00007078
		public void Add(KeyValuePair<TKey, TValue> item)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000347 RID: 839 RVA: 0x00008E7F File Offset: 0x0000707F
		public void Clear()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06000348 RID: 840 RVA: 0x00008E86 File Offset: 0x00007086
		public bool Contains(KeyValuePair<TKey, TValue> item)
		{
			return this.wrapped.Contains(item);
		}

		// Token: 0x06000349 RID: 841 RVA: 0x00008E94 File Offset: 0x00007094
		public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
		{
			this.wrapped.CopyTo(array, arrayIndex);
		}

		// Token: 0x17000075 RID: 117
		// (get) Token: 0x0600034A RID: 842 RVA: 0x00008EA3 File Offset: 0x000070A3
		public int Count
		{
			get
			{
				return this.wrapped.Count;
			}
		}

		// Token: 0x17000076 RID: 118
		// (get) Token: 0x0600034B RID: 843 RVA: 0x00008EB0 File Offset: 0x000070B0
		public bool IsReadOnly
		{
			get
			{
				return true;
			}
		}

		// Token: 0x0600034C RID: 844 RVA: 0x00008EB3 File Offset: 0x000070B3
		public bool Remove(KeyValuePair<TKey, TValue> item)
		{
			throw new InvalidOperationException();
		}

		// Token: 0x0600034D RID: 845 RVA: 0x00008EBA File Offset: 0x000070BA
		public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
		{
			return this.wrapped.GetEnumerator();
		}

		// Token: 0x0600034E RID: 846 RVA: 0x00008EC7 File Offset: 0x000070C7
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.wrapped.GetEnumerator();
		}

		// Token: 0x0600034F RID: 847 RVA: 0x00008ED4 File Offset: 0x000070D4
		public override bool Equals(object obj)
		{
			return this.wrapped.Equals(obj);
		}

		// Token: 0x06000350 RID: 848 RVA: 0x00008EE2 File Offset: 0x000070E2
		public override int GetHashCode()
		{
			return this.wrapped.GetHashCode();
		}

		// Token: 0x06000351 RID: 849 RVA: 0x00008EEF File Offset: 0x000070EF
		public override string ToString()
		{
			return this.wrapped.ToString();
		}

		// Token: 0x0400003A RID: 58
		private readonly IDictionary<TKey, TValue> wrapped;
	}
}
