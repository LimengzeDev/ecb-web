using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200009F RID: 159
	internal class Lookup<TKey, TElement> : ILookup<TKey, TElement>, IEnumerable<IGrouping<TKey, TElement>>, IEnumerable
	{
		// Token: 0x0600078E RID: 1934 RVA: 0x0001E45C File Offset: 0x0001C65C
		internal static Lookup<TKey, TElement> Create<TSource>(IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (keySelector == null)
			{
				throw new ArgumentNullException("keySelector");
			}
			if (elementSelector == null)
			{
				throw new ArgumentNullException("elementSelector");
			}
			Lookup<TKey, TElement> lookup = new Lookup<TKey, TElement>(comparer ?? EqualityComparer<TKey>.Default);
			foreach (TSource arg in source)
			{
				TKey key = keySelector(arg);
				Grouping<TKey, TElement> grouping;
				if (!lookup._groupings.TryGetValue(key, out grouping))
				{
					lookup._groupings.Add(key, grouping = new Grouping<TKey, TElement>(key));
				}
				grouping.InnerList.Add(elementSelector(arg));
			}
			return lookup;
		}

		// Token: 0x0600078F RID: 1935 RVA: 0x0001E568 File Offset: 0x0001C768
		private Lookup(IEqualityComparer<TKey> comparer)
		{
			this._groupings = new Dictionary<TKey, Grouping<TKey, TElement>>(comparer);
		}

		// Token: 0x1700012C RID: 300
		// (get) Token: 0x06000790 RID: 1936 RVA: 0x0001E580 File Offset: 0x0001C780
		public int Count
		{
			get
			{
				return this._groupings.Count;
			}
		}

		// Token: 0x1700012D RID: 301
		public IEnumerable<TElement> this[TKey key]
		{
			get
			{
				Grouping<TKey, TElement> grouping;
				IEnumerable<TElement> result;
				if (this._groupings.TryGetValue(key, out grouping))
				{
					result = grouping;
				}
				else
				{
					result = Enumerable.Empty<TElement>();
				}
				return result;
			}
		}

		// Token: 0x06000792 RID: 1938 RVA: 0x0001E5E4 File Offset: 0x0001C7E4
		public bool Contains(TKey key)
		{
			return this._groupings.ContainsKey(key);
		}

		// Token: 0x06000793 RID: 1939 RVA: 0x0001E60C File Offset: 0x0001C80C
		public IEnumerator<IGrouping<TKey, TElement>> GetEnumerator()
		{
			foreach (Grouping<TKey, TElement> grouping in this._groupings.Values)
			{
				yield return grouping;
			}
			yield break;
		}

		// Token: 0x06000794 RID: 1940 RVA: 0x0001E634 File Offset: 0x0001C834
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x04000211 RID: 529
		private Dictionary<TKey, Grouping<TKey, TElement>> _groupings;
	}
}
