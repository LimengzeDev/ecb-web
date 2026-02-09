using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x02000094 RID: 148
	internal class OrderByEnumerable<TElement, TKey> : IOrderedEnumerable<TElement>, IEnumerable<TElement>, IEnumerable
	{
		// Token: 0x06000760 RID: 1888 RVA: 0x0001E26C File Offset: 0x0001C46C
		public OrderByEnumerable(IEnumerable<TElement> source, System.Func<TElement, TKey> keySelector, IComparer<TKey> comparer, bool descending)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (keySelector == null)
			{
				throw new ArgumentNullException("keySelector");
			}
			this.Source = source;
			this.KeySelector = keySelector;
			this.Comparer = (comparer ?? Comparer<TKey>.Default);
			this.Descending = descending;
		}

		// Token: 0x06000761 RID: 1889 RVA: 0x0001E2E4 File Offset: 0x0001C4E4
		public IOrderedEnumerable<TElement> CreateOrderedEnumerable<TNewKey>(System.Func<TElement, TNewKey> keySelector, IComparer<TNewKey> comparer, bool descending)
		{
			return new ThenByEnumerable<TElement, TNewKey, TKey>(this, keySelector, comparer, descending);
		}

		// Token: 0x06000762 RID: 1890 RVA: 0x0001E308 File Offset: 0x0001C508
		internal virtual int CompareElements(TElement e1, TElement e2)
		{
			int num = this.Comparer.Compare(this.KeySelector(e1), this.KeySelector(e2));
			return this.Descending ? (-num) : num;
		}

		// Token: 0x06000763 RID: 1891 RVA: 0x0001E358 File Offset: 0x0001C558
		internal virtual IEnumerable<TElement> GetElementsToSort()
		{
			return this.Source;
		}

		// Token: 0x06000764 RID: 1892 RVA: 0x0001E378 File Offset: 0x0001C578
		public IEnumerator<TElement> GetEnumerator()
		{
			TElement[] array = this.GetElementsToSort().ToArray<TElement>();
			Array.Sort<TElement>(array, new Comparison<TElement>(this.CompareElements));
			foreach (TElement element in array)
			{
				yield return element;
			}
			yield break;
		}

		// Token: 0x06000765 RID: 1893 RVA: 0x0001E3A0 File Offset: 0x0001C5A0
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x0400020D RID: 525
		public readonly IEnumerable<TElement> Source;

		// Token: 0x0400020E RID: 526
		public readonly System.Func<TElement, TKey> KeySelector;

		// Token: 0x0400020F RID: 527
		public readonly IComparer<TKey> Comparer;

		// Token: 0x04000210 RID: 528
		public readonly bool Descending;
	}
}
