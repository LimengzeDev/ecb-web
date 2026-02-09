using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Linq
{
	// Token: 0x0200008F RID: 143
	internal static class Enumerable
	{
		// Token: 0x060006C6 RID: 1734 RVA: 0x0001B8E8 File Offset: 0x00019AE8
		public static IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			Dictionary<TSource, object> visitedElements = new Dictionary<TSource, object>();
			foreach (TSource element in source)
			{
				if (!visitedElements.ContainsKey(element))
				{
					visitedElements.Add(element, null);
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006C7 RID: 1735 RVA: 0x0001B910 File Offset: 0x00019B10
		public static IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			foreach (TSource element in source)
			{
				int num;
				count = (num = count) - 1;
				if (num <= 0)
				{
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006C8 RID: 1736 RVA: 0x0001B940 File Offset: 0x00019B40
		public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			bool unsatisfied = true;
			foreach (TSource element in source)
			{
				if (unsatisfied)
				{
					unsatisfied = predicate(element);
				}
				if (!unsatisfied)
				{
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x0001B970 File Offset: 0x00019B70
		public static IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			bool unsatisfied = true;
			int i = 0;
			foreach (TSource element in source)
			{
				if (unsatisfied)
				{
					TSource arg = element;
					int arg2;
					i = (arg2 = i) + 1;
					unsatisfied = predicate(arg, arg2);
				}
				if (!unsatisfied)
				{
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x0001B9A0 File Offset: 0x00019BA0
		public static IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (count > 0)
			{
				foreach (TSource element in source)
				{
					int num;
					count = (num = count) - 1;
					if (num == 0)
					{
						break;
					}
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x0001B9D0 File Offset: 0x00019BD0
		public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			foreach (TSource element in source)
			{
				if (!predicate(element))
				{
					break;
				}
				yield return element;
			}
			yield break;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x0001BA00 File Offset: 0x00019C00
		public static IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			int i = 0;
			foreach (TSource element in source)
			{
				TSource arg = element;
				int arg2;
				i = (arg2 = i) + 1;
				if (!predicate(arg, arg2))
				{
					break;
				}
				yield return element;
			}
			yield break;
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x0001BA30 File Offset: 0x00019C30
		public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			foreach (TSource element in source)
			{
				if (predicate(element))
				{
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x0001BA60 File Offset: 0x00019C60
		public static IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			int i = 0;
			foreach (TSource element in source)
			{
				TSource arg = element;
				int arg2;
				i = (arg2 = i) + 1;
				if (predicate(arg, arg2))
				{
					yield return element;
				}
			}
			yield break;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x0001BA90 File Offset: 0x00019C90
		public static TSource Single<TSource>(this IEnumerable<TSource> source)
		{
			return source.Single((TSource x) => true, false);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x0001BABC File Offset: 0x00019CBC
		public static TSource Single<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.Single(predicate, false);
		}

		// Token: 0x060006D1 RID: 1745 RVA: 0x0001BAE0 File Offset: 0x00019CE0
		public static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			return source.Single((TSource x) => true, true);
		}

		// Token: 0x060006D2 RID: 1746 RVA: 0x0001BB0C File Offset: 0x00019D0C
		public static TSource SingleOrDefault<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.Single(predicate, true);
		}

		// Token: 0x060006D3 RID: 1747 RVA: 0x0001BB30 File Offset: 0x00019D30
		private static TSource Single<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate, bool orDefault)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			TSource result = default(TSource);
			bool flag = false;
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					if (flag)
					{
						throw new InvalidOperationException("Enumerable contains more than one matching element");
					}
					flag = true;
					result = tsource;
				}
			}
			if (!flag && !orDefault)
			{
				Enumerable.ThrowNoMatches();
			}
			return result;
		}

		// Token: 0x060006D4 RID: 1748 RVA: 0x0001BC18 File Offset: 0x00019E18
		public static TSource First<TSource>(this IEnumerable<TSource> source)
		{
			return source.First((TSource x) => true, false);
		}

		// Token: 0x060006D5 RID: 1749 RVA: 0x0001BC44 File Offset: 0x00019E44
		public static TSource First<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.First(predicate, false);
		}

		// Token: 0x060006D6 RID: 1750 RVA: 0x0001BC68 File Offset: 0x00019E68
		public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			return source.First((TSource x) => true, true);
		}

		// Token: 0x060006D7 RID: 1751 RVA: 0x0001BC94 File Offset: 0x00019E94
		public static TSource FirstOrDefault<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.First(predicate, true);
		}

		// Token: 0x060006D8 RID: 1752 RVA: 0x0001BCB8 File Offset: 0x00019EB8
		private static TSource First<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate, bool orDefault)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					return tsource;
				}
			}
			if (!orDefault)
			{
				Enumerable.ThrowNoMatches();
			}
			return default(TSource);
		}

		// Token: 0x060006D9 RID: 1753 RVA: 0x0001BD78 File Offset: 0x00019F78
		public static TSource Last<TSource>(this IEnumerable<TSource> source)
		{
			return source.Last((TSource x) => true, false);
		}

		// Token: 0x060006DA RID: 1754 RVA: 0x0001BDA4 File Offset: 0x00019FA4
		public static TSource Last<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.Last(predicate, false);
		}

		// Token: 0x060006DB RID: 1755 RVA: 0x0001BDC8 File Offset: 0x00019FC8
		public static TSource LastOrDefault<TSource>(this IEnumerable<TSource> source)
		{
			return source.Last((TSource x) => true, true);
		}

		// Token: 0x060006DC RID: 1756 RVA: 0x0001BDF4 File Offset: 0x00019FF4
		public static TSource LastOrDefault<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			return source.Last(predicate, true);
		}

		// Token: 0x060006DD RID: 1757 RVA: 0x0001BE18 File Offset: 0x0001A018
		private static TSource Last<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate, bool orDefault)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			TSource result = default(TSource);
			bool flag = false;
			foreach (TSource tsource in source)
			{
				if (predicate(tsource))
				{
					flag = true;
					result = tsource;
				}
			}
			if (!flag && !orDefault)
			{
				Enumerable.ThrowNoMatches();
			}
			return result;
		}

		// Token: 0x060006DE RID: 1758 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
		public static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
		{
			return source.ElementAt(index, false);
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x0001BF0C File Offset: 0x0001A10C
		public static TSource ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index)
		{
			return source.ElementAt(index, true);
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x0001BF30 File Offset: 0x0001A130
		private static TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index, bool orDefault)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (index < 0)
			{
				throw new ArgumentOutOfRangeException("index");
			}
			TSource result;
			if (source is IList<TSource>)
			{
				result = ((IList<TSource>)source)[index];
			}
			else if (source is IList)
			{
				result = (TSource)((object)((IList)source)[index]);
			}
			else
			{
				foreach (TSource result2 in source)
				{
					if (index-- == 0)
					{
						return result2;
					}
				}
				if (!orDefault)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				result = default(TSource);
			}
			return result;
		}

		// Token: 0x060006E1 RID: 1761 RVA: 0x0001C048 File Offset: 0x0001A248
		private static void ThrowNoElements()
		{
			throw new InvalidOperationException("Enumerable contains no elements");
		}

		// Token: 0x060006E2 RID: 1762 RVA: 0x0001C058 File Offset: 0x0001A258
		private static void ThrowNoMatches()
		{
			throw new InvalidOperationException("Enumerable contains no matching element");
		}

		// Token: 0x060006E3 RID: 1763 RVA: 0x0001C068 File Offset: 0x0001A268
		public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.OrderBy(keySelector, null);
		}

		// Token: 0x060006E4 RID: 1764 RVA: 0x0001C08C File Offset: 0x0001A28C
		public static IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
		{
			return new OrderByEnumerable<TSource, TKey>(source, keySelector, null, false);
		}

		// Token: 0x060006E5 RID: 1765 RVA: 0x0001C0B0 File Offset: 0x0001A2B0
		public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.OrderByDescending(keySelector, null);
		}

		// Token: 0x060006E6 RID: 1766 RVA: 0x0001C0D4 File Offset: 0x0001A2D4
		public static IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
		{
			return new OrderByEnumerable<TSource, TKey>(source, keySelector, null, true);
		}

		// Token: 0x060006E7 RID: 1767 RVA: 0x0001C0F8 File Offset: 0x0001A2F8
		public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.ThenBy(keySelector, null);
		}

		// Token: 0x060006E8 RID: 1768 RVA: 0x0001C11C File Offset: 0x0001A31C
		public static IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
		{
			return source.CreateOrderedEnumerable<TKey>(keySelector, comparer, false);
		}

		// Token: 0x060006E9 RID: 1769 RVA: 0x0001C140 File Offset: 0x0001A340
		public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.ThenByDescending(keySelector, null);
		}

		// Token: 0x060006EA RID: 1770 RVA: 0x0001C164 File Offset: 0x0001A364
		public static IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
		{
			return source.CreateOrderedEnumerable<TKey>(keySelector, comparer, true);
		}

		// Token: 0x060006EB RID: 1771 RVA: 0x0001C188 File Offset: 0x0001A388
		public static IEnumerable<TSource> Reverse<TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			List<TSource> list = source.ToList<TSource>();
			for (int i = list.Count - 1; i >= 0; i--)
			{
				yield return list[i];
			}
			yield break;
		}

		// Token: 0x060006EC RID: 1772 RVA: 0x0001C1B0 File Offset: 0x0001A3B0
		public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source)
		{
			return source.DefaultIfEmpty(default(TSource));
		}

		// Token: 0x060006ED RID: 1773 RVA: 0x0001C1D8 File Offset: 0x0001A3D8
		public static IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			bool empty = true;
			foreach (TSource element in source)
			{
				empty = false;
				yield return element;
			}
			if (empty)
			{
				yield return defaultValue;
			}
			yield break;
		}

		// Token: 0x060006EE RID: 1774 RVA: 0x0001C208 File Offset: 0x0001A408
		public static void ForEach<TSource>(this IEnumerable<TSource> source, Action<TSource> action)
		{
			foreach (TSource obj in source)
			{
				action(obj);
			}
		}

		// Token: 0x060006EF RID: 1775 RVA: 0x0001C268 File Offset: 0x0001A468
		public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.GroupBy(keySelector, (TSource x) => x, null);
		}

		// Token: 0x060006F0 RID: 1776 RVA: 0x0001C298 File Offset: 0x0001A498
		public static IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			return source.GroupBy(keySelector, (TSource x) => x, comparer);
		}

		// Token: 0x060006F1 RID: 1777 RVA: 0x0001C2C8 File Offset: 0x0001A4C8
		public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector)
		{
			return source.GroupBy(keySelector, elementSelector, null);
		}

		// Token: 0x060006F2 RID: 1778 RVA: 0x0001C2EC File Offset: 0x0001A4EC
		public static IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			return Lookup<TKey, TElement>.Create<TSource>(source, keySelector, elementSelector, comparer);
		}

		// Token: 0x060006F3 RID: 1779 RVA: 0x0001C310 File Offset: 0x0001A510
		public static IEnumerable<int> Range(int start, int count)
		{
			for (int i = 0; i < count; i++)
			{
				yield return i + start;
			}
			yield break;
		}

		// Token: 0x060006F4 RID: 1780 RVA: 0x0001C340 File Offset: 0x0001A540
		public static IEnumerable<TResult> Repeat<TResult>(TResult element, int count)
		{
			for (int i = 0; i < count; i++)
			{
				yield return element;
			}
			yield break;
		}

		// Token: 0x060006F5 RID: 1781 RVA: 0x0001C370 File Offset: 0x0001A570
		public static IEnumerable<TResult> Empty<TResult>()
		{
			yield break;
		}

		// Token: 0x060006F6 RID: 1782 RVA: 0x0001C394 File Offset: 0x0001A594
		public static double Average(this IEnumerable<int> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return (double)source.Sum() / (double)source.Count<int>();
		}

		// Token: 0x060006F7 RID: 1783 RVA: 0x0001C3D8 File Offset: 0x0001A5D8
		public static double? Average(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<int?>();
			double? result;
			if (num == 0)
			{
				result = null;
			}
			else
			{
				result = new double?((double)source.Sum().Value / (double)num);
			}
			return result;
		}

		// Token: 0x060006F8 RID: 1784 RVA: 0x0001C448 File Offset: 0x0001A648
		public static double Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x060006F9 RID: 1785 RVA: 0x0001C470 File Offset: 0x0001A670
		public static double? Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int?> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x060006FA RID: 1786 RVA: 0x0001C498 File Offset: 0x0001A698
		public static double Average(this IEnumerable<long> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return (double)source.Sum() / (double)source.Count<long>();
		}

		// Token: 0x060006FB RID: 1787 RVA: 0x0001C4DC File Offset: 0x0001A6DC
		public static double? Average(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<long?>();
			double? result;
			if (num == 0)
			{
				result = null;
			}
			else
			{
				result = new double?((double)source.Sum().Value / (double)num);
			}
			return result;
		}

		// Token: 0x060006FC RID: 1788 RVA: 0x0001C54C File Offset: 0x0001A74C
		public static double Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, long> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x060006FD RID: 1789 RVA: 0x0001C574 File Offset: 0x0001A774
		public static double? Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, long?> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x060006FE RID: 1790 RVA: 0x0001C59C File Offset: 0x0001A79C
		public static float Average(this IEnumerable<float> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return source.Sum() / (float)source.Count<float>();
		}

		// Token: 0x060006FF RID: 1791 RVA: 0x0001C5DC File Offset: 0x0001A7DC
		public static float? Average(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<float?>();
			float? result;
			if (num == 0)
			{
				result = null;
			}
			else
			{
				float? num2 = source.Sum();
				float num3 = (float)num;
				result = ((num2 != null) ? new float?(num2.GetValueOrDefault() / num3) : null);
			}
			return result;
		}

		// Token: 0x06000700 RID: 1792 RVA: 0x0001C668 File Offset: 0x0001A868
		public static float Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, float> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x06000701 RID: 1793 RVA: 0x0001C690 File Offset: 0x0001A890
		public static float? Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, float?> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x06000702 RID: 1794 RVA: 0x0001C6B8 File Offset: 0x0001A8B8
		public static double Average(this IEnumerable<double> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return source.Sum() / (double)source.Count<double>();
		}

		// Token: 0x06000703 RID: 1795 RVA: 0x0001C6F8 File Offset: 0x0001A8F8
		public static double? Average(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<double?>();
			double? result;
			if (num == 0)
			{
				result = null;
			}
			else
			{
				double? num2 = source.Sum();
				double num3 = (double)num;
				result = ((num2 != null) ? new double?(num2.GetValueOrDefault() / num3) : null);
			}
			return result;
		}

		// Token: 0x06000704 RID: 1796 RVA: 0x0001C784 File Offset: 0x0001A984
		public static double Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, double> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x06000705 RID: 1797 RVA: 0x0001C7AC File Offset: 0x0001A9AC
		public static double? Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, double?> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x06000706 RID: 1798 RVA: 0x0001C7D4 File Offset: 0x0001A9D4
		public static decimal Average(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<decimal>();
			if (num == 0)
			{
				Enumerable.ThrowNoElements();
			}
			return source.Sum() / num;
		}

		// Token: 0x06000707 RID: 1799 RVA: 0x0001C834 File Offset: 0x0001AA34
		public static decimal? Average(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = source.Count<decimal?>();
			decimal? result;
			if (num == 0)
			{
				result = null;
			}
			else
			{
				result = source.Sum() / num;
			}
			return result;
		}

		// Token: 0x06000708 RID: 1800 RVA: 0x0001C8C8 File Offset: 0x0001AAC8
		public static decimal Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, decimal> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x06000709 RID: 1801 RVA: 0x0001C8F0 File Offset: 0x0001AAF0
		public static decimal? Average<TSource>(this IEnumerable<TSource> source, System.Func<TSource, decimal?> selector)
		{
			return source.Select(selector).Average();
		}

		// Token: 0x0600070A RID: 1802 RVA: 0x0001C918 File Offset: 0x0001AB18
		public static int Sum(this IEnumerable<int> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = 0;
			checked
			{
				foreach (int num2 in source)
				{
					num += num2;
				}
				return num;
			}
		}

		// Token: 0x0600070B RID: 1803 RVA: 0x0001C998 File Offset: 0x0001AB98
		public static int? Sum(this IEnumerable<int?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			int num = 0;
			checked
			{
				foreach (int? num2 in source)
				{
					num += (num2 ?? 0);
				}
				return new int?(num);
			}
		}

		// Token: 0x0600070C RID: 1804 RVA: 0x0001CA38 File Offset: 0x0001AC38
		public static int Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x0600070D RID: 1805 RVA: 0x0001CA60 File Offset: 0x0001AC60
		public static int? Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, int?> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x0600070E RID: 1806 RVA: 0x0001CA88 File Offset: 0x0001AC88
		public static long Sum(this IEnumerable<long> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			long num = 0L;
			checked
			{
				foreach (long num2 in source)
				{
					num += num2;
				}
				return num;
			}
		}

		// Token: 0x0600070F RID: 1807 RVA: 0x0001CB0C File Offset: 0x0001AD0C
		public static long? Sum(this IEnumerable<long?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			long num = 0L;
			checked
			{
				foreach (long? num2 in source)
				{
					num += (num2 ?? 0L);
				}
				return new long?(num);
			}
		}

		// Token: 0x06000710 RID: 1808 RVA: 0x0001CBB0 File Offset: 0x0001ADB0
		public static long Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, long> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x06000711 RID: 1809 RVA: 0x0001CBD8 File Offset: 0x0001ADD8
		public static long? Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, long?> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x06000712 RID: 1810 RVA: 0x0001CC00 File Offset: 0x0001AE00
		public static float Sum(this IEnumerable<float> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			float num = 0f;
			foreach (float num2 in source)
			{
				float num3 = num2;
				num += num3;
			}
			return num;
		}

		// Token: 0x06000713 RID: 1811 RVA: 0x0001CC84 File Offset: 0x0001AE84
		public static float? Sum(this IEnumerable<float?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			float num = 0f;
			foreach (float? num2 in source)
			{
				float num3 = num;
				float? num4 = num2;
				num = num3 + ((num4 != null) ? num4.GetValueOrDefault() : 0f);
			}
			return new float?(num);
		}

		// Token: 0x06000714 RID: 1812 RVA: 0x0001CD2C File Offset: 0x0001AF2C
		public static float Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, float> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x06000715 RID: 1813 RVA: 0x0001CD54 File Offset: 0x0001AF54
		public static float? Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, float?> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x06000716 RID: 1814 RVA: 0x0001CD7C File Offset: 0x0001AF7C
		public static double Sum(this IEnumerable<double> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			double num = 0.0;
			foreach (double num2 in source)
			{
				double num3 = num2;
				num += num3;
			}
			return num;
		}

		// Token: 0x06000717 RID: 1815 RVA: 0x0001CE04 File Offset: 0x0001B004
		public static double? Sum(this IEnumerable<double?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			double num = 0.0;
			foreach (double? num2 in source)
			{
				double num3 = num;
				double? num4 = num2;
				num = num3 + ((num4 != null) ? num4.GetValueOrDefault() : 0.0);
			}
			return new double?(num);
		}

		// Token: 0x06000718 RID: 1816 RVA: 0x0001CEB4 File Offset: 0x0001B0B4
		public static double Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, double> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x06000719 RID: 1817 RVA: 0x0001CEDC File Offset: 0x0001B0DC
		public static double? Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, double?> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x0600071A RID: 1818 RVA: 0x0001CF04 File Offset: 0x0001B104
		public static decimal Sum(this IEnumerable<decimal> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			decimal num = 0m;
			foreach (decimal d in source)
			{
				num += d;
			}
			return num;
		}

		// Token: 0x0600071B RID: 1819 RVA: 0x0001CF8C File Offset: 0x0001B18C
		public static decimal? Sum(this IEnumerable<decimal?> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			decimal num = 0m;
			foreach (decimal? num2 in source)
			{
				num += (num2 ?? 0m);
			}
			return new decimal?(num);
		}

		// Token: 0x0600071C RID: 1820 RVA: 0x0001D038 File Offset: 0x0001B238
		public static decimal Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, decimal> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x0600071D RID: 1821 RVA: 0x0001D060 File Offset: 0x0001B260
		public static decimal? Sum<TSource>(this IEnumerable<TSource> source, System.Func<TSource, decimal?> selector)
		{
			return source.Select(selector).Sum();
		}

		// Token: 0x0600071E RID: 1822 RVA: 0x0001D088 File Offset: 0x0001B288
		public static int Count<TSource>(this IEnumerable<TSource> source)
		{
			int result;
			if (source is ICollection<TSource>)
			{
				result = ((ICollection<TSource>)source).Count;
			}
			else if (source is ICollection)
			{
				result = ((ICollection)source).Count;
			}
			else
			{
				int num = 0;
				foreach (TSource tsource in source)
				{
					num++;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x0600071F RID: 1823 RVA: 0x0001D134 File Offset: 0x0001B334
		public static int Count<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			int num = 0;
			foreach (TSource arg in source)
			{
				if (predicate(arg))
				{
					num++;
				}
			}
			return num;
		}

		// Token: 0x06000720 RID: 1824 RVA: 0x0001D1DC File Offset: 0x0001B3DC
		public static long LongCount<TSource>(this IEnumerable<TSource> source)
		{
			long result;
			if (source is ICollection<TSource>)
			{
				result = (long)((ICollection<TSource>)source).Count;
			}
			else if (source is ICollection)
			{
				result = (long)((ICollection)source).Count;
			}
			else
			{
				long num = 0L;
				foreach (TSource tsource in source)
				{
					num += 1L;
				}
				result = num;
			}
			return result;
		}

		// Token: 0x06000721 RID: 1825 RVA: 0x0001D28C File Offset: 0x0001B48C
		public static long LongCount<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			long num = 0L;
			foreach (TSource arg in source)
			{
				if (predicate(arg))
				{
					num += 1L;
				}
			}
			return num;
		}

		// Token: 0x06000722 RID: 1826 RVA: 0x0001D338 File Offset: 0x0001B538
		public static TSource Min<TSource>(this IEnumerable<TSource> source)
		{
			TSource result;
			if (!source.Any<TSource>() && default(TSource) == null)
			{
				result = default(TSource);
			}
			else
			{
				result = source.Aggregate((TSource accum, TSource element) => (Comparer<TSource>.Default.Compare(accum, element) < 0) ? accum : element);
			}
			return result;
		}

		// Token: 0x06000723 RID: 1827 RVA: 0x0001D3A0 File Offset: 0x0001B5A0
		public static TSource? Min<TSource>(this IEnumerable<TSource?> source) where TSource : struct
		{
			TSource? result;
			if (!source.Any<TSource?>())
			{
				result = null;
			}
			else
			{
				result = source.Aggregate((TSource? accum, TSource? element) => (Comparer<TSource?>.Default.Compare(accum, element) < 0) ? accum : element);
			}
			return result;
		}

		// Token: 0x06000724 RID: 1828 RVA: 0x0001D3E8 File Offset: 0x0001B5E8
		public static TResult Min<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, TResult> selector)
		{
			return source.Select(selector).Min<TResult>();
		}

		// Token: 0x06000725 RID: 1829 RVA: 0x0001D410 File Offset: 0x0001B610
		public static TSource Max<TSource>(this IEnumerable<TSource> source)
		{
			TSource result;
			if (!source.Any<TSource>() && default(TSource) == null)
			{
				result = default(TSource);
			}
			else
			{
				result = source.Aggregate((TSource accum, TSource element) => (Comparer<TSource>.Default.Compare(accum, element) > 0) ? accum : element);
			}
			return result;
		}

		// Token: 0x06000726 RID: 1830 RVA: 0x0001D478 File Offset: 0x0001B678
		public static TSource? Max<TSource>(this IEnumerable<TSource?> source) where TSource : struct
		{
			TSource? result;
			if (!source.Any<TSource?>())
			{
				result = null;
			}
			else
			{
				result = source.Aggregate((TSource? accum, TSource? element) => (Comparer<TSource?>.Default.Compare(accum, element) > 0) ? accum : element);
			}
			return result;
		}

		// Token: 0x06000727 RID: 1831 RVA: 0x0001D4C0 File Offset: 0x0001B6C0
		public static TResult Max<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, TResult> selector)
		{
			return source.Select(selector).Max<TResult>();
		}

		// Token: 0x06000728 RID: 1832 RVA: 0x0001D4E8 File Offset: 0x0001B6E8
		public static TSource Aggregate<TSource>(this IEnumerable<TSource> source, System.Func<TSource, TSource, TSource> func)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (func == null)
			{
				throw new ArgumentNullException("func");
			}
			bool flag = true;
			TSource tsource = default(TSource);
			foreach (TSource tsource2 in source)
			{
				if (flag)
				{
					flag = false;
					tsource = tsource2;
				}
				else
				{
					tsource = func(tsource, tsource2);
				}
			}
			if (flag)
			{
				Enumerable.ThrowNoElements();
			}
			return tsource;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x0001D5B8 File Offset: 0x0001B7B8
		public static TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, System.Func<TAccumulate, TSource, TAccumulate> func)
		{
			return source.Aggregate(seed, func, (TAccumulate x) => x);
		}

		// Token: 0x0600072A RID: 1834 RVA: 0x0001D5E8 File Offset: 0x0001B7E8
		public static TResult Aggregate<TSource, TAccumulate, TResult>(this IEnumerable<TSource> source, TAccumulate seed, System.Func<TAccumulate, TSource, TAccumulate> func, System.Func<TAccumulate, TResult> resultSelector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (func == null)
			{
				throw new ArgumentNullException("func");
			}
			if (resultSelector == null)
			{
				throw new ArgumentNullException("resultSelector");
			}
			TAccumulate taccumulate = seed;
			foreach (TSource arg in source)
			{
				taccumulate = func(taccumulate, arg);
			}
			return resultSelector(taccumulate);
		}

		// Token: 0x0600072B RID: 1835 RVA: 0x0001D6A4 File Offset: 0x0001B8A4
		public static IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				throw new ArgumentException("first");
			}
			if (second == null)
			{
				throw new ArgumentException("second");
			}
			foreach (TSource element in first)
			{
				yield return element;
			}
			foreach (TSource element2 in second)
			{
				yield return element2;
			}
			yield break;
		}

		// Token: 0x0600072C RID: 1836 RVA: 0x0001D6D4 File Offset: 0x0001B8D4
		public static IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			return first.Concat(second).Distinct<TSource>();
		}

		// Token: 0x0600072D RID: 1837 RVA: 0x0001D6FC File Offset: 0x0001B8FC
		public static IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				throw new ArgumentException("first");
			}
			if (second == null)
			{
				throw new ArgumentException("second");
			}
			Dictionary<TSource, bool> firstDict = new Dictionary<TSource, bool>();
			foreach (TSource key in first)
			{
				firstDict[key] = false;
			}
			foreach (TSource key in second)
			{
				if (firstDict.ContainsKey(key))
				{
					firstDict[key] = true;
				}
			}
			foreach (KeyValuePair<TSource, bool> keyValue in firstDict)
			{
				KeyValuePair<TSource, bool> keyValuePair = keyValue;
				if (keyValuePair.Value)
				{
					keyValuePair = keyValue;
					yield return keyValuePair.Key;
				}
			}
			yield break;
		}

		// Token: 0x0600072E RID: 1838 RVA: 0x0001D72C File Offset: 0x0001B92C
		public static IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				throw new ArgumentException("first");
			}
			if (second == null)
			{
				throw new ArgumentException("second");
			}
			Dictionary<TSource, object> firstDict = new Dictionary<TSource, object>();
			foreach (TSource key in first)
			{
				firstDict[key] = null;
			}
			foreach (TSource key in second)
			{
				firstDict.Remove(key);
			}
			foreach (TSource element in firstDict.Keys)
			{
				yield return element;
			}
			yield break;
		}

		// Token: 0x0600072F RID: 1839 RVA: 0x0001D75C File Offset: 0x0001B95C
		public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, TResult> selector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			foreach (TSource element in source)
			{
				yield return selector(element);
			}
			yield break;
		}

		// Token: 0x06000730 RID: 1840 RVA: 0x0001D78C File Offset: 0x0001B98C
		public static IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, int, TResult> selector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			int i = 0;
			foreach (TSource element in source)
			{
				TSource arg = element;
				int arg2;
				i = (arg2 = i) + 1;
				yield return selector(arg, arg2);
			}
			yield break;
		}

		// Token: 0x06000731 RID: 1841 RVA: 0x0001D7BC File Offset: 0x0001B9BC
		public static IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, IEnumerable<TResult>> selector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			foreach (TSource element in source)
			{
				foreach (TResult childElement in selector(element))
				{
					yield return childElement;
				}
			}
			yield break;
		}

		// Token: 0x06000732 RID: 1842 RVA: 0x0001D7EC File Offset: 0x0001B9EC
		public static IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, System.Func<TSource, int, IEnumerable<TResult>> selector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (selector == null)
			{
				throw new ArgumentNullException("selector");
			}
			int i = 0;
			foreach (TSource element in source)
			{
				foreach (TResult innerElement in selector(element, i))
				{
					yield return innerElement;
				}
				i++;
			}
			yield break;
		}

		// Token: 0x06000733 RID: 1843 RVA: 0x0001D81C File Offset: 0x0001BA1C
		public static IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this IEnumerable<TSource> source, System.Func<TSource, IEnumerable<TCollection>> collectionSelector, System.Func<TSource, TCollection, TResult> resultSelector)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (collectionSelector == null)
			{
				throw new ArgumentNullException("collectionSelector");
			}
			if (resultSelector == null)
			{
				throw new ArgumentNullException("resultSelector");
			}
			foreach (TSource element in source)
			{
				foreach (TCollection innerElement in collectionSelector(element))
				{
					yield return resultSelector(element, innerElement);
				}
			}
			yield break;
		}

		// Token: 0x06000734 RID: 1844 RVA: 0x0001D854 File Offset: 0x0001BA54
		public static bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			foreach (TSource tsource in source)
			{
				if (object.Equals(tsource, value))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000735 RID: 1845 RVA: 0x0001D8F0 File Offset: 0x0001BAF0
		public static bool Any<TSource>(this IEnumerable<TSource> source)
		{
			return source.Any((TSource x) => true);
		}

		// Token: 0x06000736 RID: 1846 RVA: 0x0001D91C File Offset: 0x0001BB1C
		public static bool Any<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			foreach (TSource arg in source)
			{
				if (predicate(arg))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06000737 RID: 1847 RVA: 0x0001D9C4 File Offset: 0x0001BBC4
		public static bool All<TSource>(this IEnumerable<TSource> source, System.Func<TSource, bool> predicate)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			if (predicate == null)
			{
				throw new ArgumentNullException("predicate");
			}
			foreach (TSource arg in source)
			{
				if (!predicate(arg))
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000738 RID: 1848 RVA: 0x0001DA6C File Offset: 0x0001BC6C
		public static bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
		{
			if (first == null)
			{
				throw new ArgumentNullException("first");
			}
			if (second == null)
			{
				throw new ArgumentNullException("second");
			}
			using (IEnumerator<TSource> enumerator = second.GetEnumerator())
			{
				foreach (TSource tsource in first)
				{
					if (!enumerator.MoveNext())
					{
						return false;
					}
					if (!object.Equals(enumerator.Current, tsource))
					{
						return false;
					}
				}
				if (enumerator.MoveNext())
				{
					return false;
				}
			}
			return true;
		}

		// Token: 0x06000739 RID: 1849 RVA: 0x0001DB80 File Offset: 0x0001BD80
		public static IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, System.Func<TOuter, TKey> outerKeySelector, System.Func<TInner, TKey> innerKeySelector, System.Func<TOuter, TInner, TResult> resultSelector)
		{
			if (outer == null)
			{
				throw new ArgumentNullException("outer");
			}
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			if (outerKeySelector == null)
			{
				throw new ArgumentNullException("outerKeySelector");
			}
			if (innerKeySelector == null)
			{
				throw new ArgumentNullException("innerKeySelector");
			}
			if (resultSelector == null)
			{
				throw new ArgumentNullException("resultSelector");
			}
			ILookup<TKey, TInner> lookup = inner.ToLookup(innerKeySelector);
			return from outerItem in outer
			from innerItem in lookup[outerKeySelector(outerItem)]
			select resultSelector(outerItem, innerItem);
		}

		// Token: 0x0600073A RID: 1850 RVA: 0x0001DC60 File Offset: 0x0001BE60
		public static IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, System.Func<TOuter, TKey> outerKeySelector, System.Func<TInner, TKey> innerKeySelector, System.Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
		{
			if (outer == null)
			{
				throw new ArgumentNullException("outer");
			}
			if (inner == null)
			{
				throw new ArgumentNullException("inner");
			}
			if (outerKeySelector == null)
			{
				throw new ArgumentNullException("outerKeySelector");
			}
			if (innerKeySelector == null)
			{
				throw new ArgumentNullException("innerKeySelector");
			}
			if (resultSelector == null)
			{
				throw new ArgumentNullException("resultSelector");
			}
			ILookup<TKey, TInner> lookup = inner.ToLookup(innerKeySelector);
			return from outerItem in outer
			select resultSelector(outerItem, lookup[outerKeySelector(outerItem)]);
		}

		// Token: 0x0600073B RID: 1851 RVA: 0x0001DD34 File Offset: 0x0001BF34
		public static List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return new List<TSource>(source);
		}

		// Token: 0x0600073C RID: 1852 RVA: 0x0001DD6C File Offset: 0x0001BF6C
		public static TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return source.ToList<TSource>().ToArray();
		}

		// Token: 0x0600073D RID: 1853 RVA: 0x0001DDAC File Offset: 0x0001BFAC
		public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return source.ToDictionary(keySelector, (TSource x) => x, null);
		}

		// Token: 0x0600073E RID: 1854 RVA: 0x0001DDDC File Offset: 0x0001BFDC
		public static Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			return source.ToDictionary(keySelector, (TSource x) => x, comparer);
		}

		// Token: 0x0600073F RID: 1855 RVA: 0x0001DE0C File Offset: 0x0001C00C
		public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector)
		{
			return source.ToDictionary(keySelector, elementSelector, null);
		}

		// Token: 0x06000740 RID: 1856 RVA: 0x0001DE30 File Offset: 0x0001C030
		public static Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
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
			Dictionary<TKey, TElement> dictionary = new Dictionary<TKey, TElement>(comparer);
			foreach (TSource arg in source)
			{
				dictionary.Add(keySelector(arg), elementSelector(arg));
			}
			return dictionary;
		}

		// Token: 0x06000741 RID: 1857 RVA: 0x0001DEF8 File Offset: 0x0001C0F8
		public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector)
		{
			return Lookup<TKey, TSource>.Create<TSource>(source, keySelector, (TSource x) => x, null);
		}

		// Token: 0x06000742 RID: 1858 RVA: 0x0001DF28 File Offset: 0x0001C128
		public static ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
		{
			return Lookup<TKey, TSource>.Create<TSource>(source, keySelector, (TSource x) => x, comparer);
		}

		// Token: 0x06000743 RID: 1859 RVA: 0x0001DF58 File Offset: 0x0001C158
		public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector)
		{
			return Lookup<TKey, TElement>.Create<TSource>(source, keySelector, elementSelector, null);
		}

		// Token: 0x06000744 RID: 1860 RVA: 0x0001DF7C File Offset: 0x0001C17C
		public static ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, System.Func<TSource, TKey> keySelector, System.Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
		{
			return Lookup<TKey, TElement>.Create<TSource>(source, keySelector, elementSelector, comparer);
		}

		// Token: 0x06000745 RID: 1861 RVA: 0x0001DFA0 File Offset: 0x0001C1A0
		public static IEnumerable<TSource> AsEnumerable<TSource>(this IEnumerable<TSource> source)
		{
			return source;
		}

		// Token: 0x06000746 RID: 1862 RVA: 0x0001DFBC File Offset: 0x0001C1BC
		public static IEnumerable<TResult> OfType<TResult>(this IEnumerable source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			foreach (object obj in source)
			{
				if (obj is TResult)
				{
					yield return (TResult)((object)obj);
				}
			}
			yield break;
		}

		// Token: 0x06000747 RID: 1863 RVA: 0x0001DFE4 File Offset: 0x0001C1E4
		public static IEnumerable<TResult> Cast<TResult>(this IEnumerable source)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			foreach (object obj in source)
			{
				yield return (TResult)((object)obj);
			}
			yield break;
		}
	}
}
