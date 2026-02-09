using System;
using System.Collections.Generic;

namespace ZBPK.Common
{
	// Token: 0x02000006 RID: 6
	public class PermutationAndCombination<T>
	{
		// Token: 0x06000005 RID: 5 RVA: 0x00002114 File Offset: 0x00000314
		public static void Swap(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000213C File Offset: 0x0000033C
		private static void GetCombination(ref List<T[]> list, T[] t, int n, int m, int[] b, int M)
		{
			for (int i = n; i >= m; i--)
			{
				b[m - 1] = i - 1;
				if (m > 1)
				{
					PermutationAndCombination<T>.GetCombination(ref list, t, i - 1, m - 1, b, M);
				}
				else
				{
					if (list == null)
					{
						list = new List<T[]>();
					}
					T[] array = new T[M];
					for (int j = 0; j < b.Length; j++)
					{
						array[j] = t[b[j]];
					}
					list.Add(array);
				}
			}
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000021DC File Offset: 0x000003DC
		private static void GetPermutation(ref List<T[]> list, T[] t, int startIndex, int endIndex)
		{
			if (startIndex == endIndex)
			{
				if (list == null)
				{
					list = new List<T[]>();
				}
				T[] array = new T[t.Length];
				t.CopyTo(array, 0);
				list.Add(array);
			}
			else
			{
				for (int i = startIndex; i <= endIndex; i++)
				{
					PermutationAndCombination<T>.Swap(ref t[startIndex], ref t[i]);
					PermutationAndCombination<T>.GetPermutation(ref list, t, startIndex + 1, endIndex);
					PermutationAndCombination<T>.Swap(ref t[startIndex], ref t[i]);
				}
			}
		}

		// Token: 0x06000008 RID: 8 RVA: 0x00002274 File Offset: 0x00000474
		public static List<T[]> GetPermutation(T[] t, int startIndex, int endIndex)
		{
			List<T[]> result;
			if (startIndex < 0 || endIndex > t.Length - 1)
			{
				result = null;
			}
			else
			{
				List<T[]> list = new List<T[]>();
				PermutationAndCombination<T>.GetPermutation(ref list, t, startIndex, endIndex);
				result = list;
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022B4 File Offset: 0x000004B4
		public static List<T[]> GetPermutation(T[] t)
		{
			return PermutationAndCombination<T>.GetPermutation(t, 0, t.Length - 1);
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022D4 File Offset: 0x000004D4
		public static List<T[]> GetPermutation(T[] t, int n)
		{
			List<T[]> result;
			if (n > t.Length)
			{
				result = null;
			}
			else
			{
				List<T[]> list = new List<T[]>();
				List<T[]> combination = PermutationAndCombination<T>.GetCombination(t, n);
				for (int i = 0; i < combination.Count; i++)
				{
					List<T[]> collection = new List<T[]>();
					PermutationAndCombination<T>.GetPermutation(ref collection, combination[i], 0, n - 1);
					list.AddRange(collection);
				}
				result = list;
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002348 File Offset: 0x00000548
		public static List<T[]> GetCombination(T[] t, int n)
		{
			List<T[]> result;
			if (t.Length < n)
			{
				result = null;
			}
			else
			{
				int[] b = new int[n];
				List<T[]> list = new List<T[]>();
				PermutationAndCombination<T>.GetCombination(ref list, t, t.Length, n, b, n);
				result = list;
			}
			return result;
		}
	}
}
