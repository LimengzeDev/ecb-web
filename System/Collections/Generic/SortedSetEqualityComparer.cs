using System;

namespace System.Collections.Generic
{
	// Token: 0x020003CB RID: 971
	internal class SortedSetEqualityComparer<T> : IEqualityComparer<SortedSet<T>>
	{
		// Token: 0x06002529 RID: 9513 RVA: 0x000AD2BF File Offset: 0x000AB4BF
		public SortedSetEqualityComparer() : this(null, null)
		{
		}

		// Token: 0x0600252A RID: 9514 RVA: 0x000AD2C9 File Offset: 0x000AB4C9
		public SortedSetEqualityComparer(IComparer<T> comparer) : this(comparer, null)
		{
		}

		// Token: 0x0600252B RID: 9515 RVA: 0x000AD2D3 File Offset: 0x000AB4D3
		public SortedSetEqualityComparer(IEqualityComparer<T> memberEqualityComparer) : this(null, memberEqualityComparer)
		{
		}

		// Token: 0x0600252C RID: 9516 RVA: 0x000AD2DD File Offset: 0x000AB4DD
		public SortedSetEqualityComparer(IComparer<T> comparer, IEqualityComparer<T> memberEqualityComparer)
		{
			if (comparer == null)
			{
				this.comparer = Comparer<T>.Default;
			}
			else
			{
				this.comparer = comparer;
			}
			if (memberEqualityComparer == null)
			{
				this.e_comparer = EqualityComparer<T>.Default;
				return;
			}
			this.e_comparer = memberEqualityComparer;
		}

		// Token: 0x0600252D RID: 9517 RVA: 0x000AD312 File Offset: 0x000AB512
		public bool Equals(SortedSet<T> x, SortedSet<T> y)
		{
			return SortedSet<T>.SortedSetEquals(x, y, this.comparer);
		}

		// Token: 0x0600252E RID: 9518 RVA: 0x000AD324 File Offset: 0x000AB524
		public int GetHashCode(SortedSet<T> obj)
		{
			int num = 0;
			if (obj != null)
			{
				foreach (T obj2 in obj)
				{
					num ^= (this.e_comparer.GetHashCode(obj2) & int.MaxValue);
				}
			}
			return num;
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x000AD388 File Offset: 0x000AB588
		public override bool Equals(object obj)
		{
			SortedSetEqualityComparer<T> sortedSetEqualityComparer = obj as SortedSetEqualityComparer<T>;
			return sortedSetEqualityComparer != null && this.comparer == sortedSetEqualityComparer.comparer;
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x000AD3AF File Offset: 0x000AB5AF
		public override int GetHashCode()
		{
			return this.comparer.GetHashCode() ^ this.e_comparer.GetHashCode();
		}

		// Token: 0x0400202A RID: 8234
		private IComparer<T> comparer;

		// Token: 0x0400202B RID: 8235
		private IEqualityComparer<T> e_comparer;
	}
}
