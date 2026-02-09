using System;
using System.Collections.Generic;

namespace ZBPK.BLL
{
	// Token: 0x02000004 RID: 4
	public class PermutationAndCombination<T>
	{
		// Token: 0x0600002B RID: 43 RVA: 0x000040F4 File Offset: 0x000022F4
		public static void Swap(ref T a, ref T b)
		{
			T t = a;
			a = b;
			b = t;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x0000411C File Offset: 0x0000231C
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

		// Token: 0x0600002D RID: 45 RVA: 0x000041BC File Offset: 0x000023BC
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

		// Token: 0x0600002E RID: 46 RVA: 0x00004254 File Offset: 0x00002454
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

		// Token: 0x0600002F RID: 47 RVA: 0x00004294 File Offset: 0x00002494
		public static List<T[]> GetPermutation(T[] t)
		{
			return PermutationAndCombination<T>.GetPermutation(t, 0, t.Length - 1);
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000042B4 File Offset: 0x000024B4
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

		// Token: 0x06000031 RID: 49 RVA: 0x00004328 File Offset: 0x00002528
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
