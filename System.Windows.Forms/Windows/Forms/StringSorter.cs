using System;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x0200036E RID: 878
	internal sealed class StringSorter
	{
		// Token: 0x0600371F RID: 14111 RVA: 0x000F9B8C File Offset: 0x000F7D8C
		private StringSorter(CultureInfo culture, string[] keys, object[] items, int options)
		{
			if (keys == null)
			{
				if (items is string[])
				{
					keys = (string[])items;
					items = null;
				}
				else
				{
					keys = new string[items.Length];
					for (int i = 0; i < items.Length; i++)
					{
						object obj = items[i];
						if (obj != null)
						{
							keys[i] = obj.ToString();
						}
					}
				}
			}
			this.keys = keys;
			this.items = items;
			this.lcid = ((culture == null) ? SafeNativeMethods.GetThreadLocale() : culture.LCID);
			this.options = (options & 200711);
			this.descending = ((options & int.MinValue) != 0);
		}

		// Token: 0x06003720 RID: 14112 RVA: 0x000F9C22 File Offset: 0x000F7E22
		internal static int ArrayLength(object[] array)
		{
			if (array == null)
			{
				return 0;
			}
			return array.Length;
		}

		// Token: 0x06003721 RID: 14113 RVA: 0x000F9C2C File Offset: 0x000F7E2C
		public static int Compare(string s1, string s2)
		{
			return StringSorter.Compare(SafeNativeMethods.GetThreadLocale(), s1, s2, 0);
		}

		// Token: 0x06003722 RID: 14114 RVA: 0x000F9C3B File Offset: 0x000F7E3B
		public static int Compare(string s1, string s2, int options)
		{
			return StringSorter.Compare(SafeNativeMethods.GetThreadLocale(), s1, s2, options);
		}

		// Token: 0x06003723 RID: 14115 RVA: 0x000F9C4A File Offset: 0x000F7E4A
		public static int Compare(CultureInfo culture, string s1, string s2, int options)
		{
			return StringSorter.Compare(culture.LCID, s1, s2, options);
		}

		// Token: 0x06003724 RID: 14116 RVA: 0x000F9C5A File Offset: 0x000F7E5A
		private static int Compare(int lcid, string s1, string s2, int options)
		{
			if (s1 == null)
			{
				if (s2 != null)
				{
					return -1;
				}
				return 0;
			}
			else
			{
				if (s2 == null)
				{
					return 1;
				}
				return string.Compare(s1, s2, false, CultureInfo.CurrentCulture);
			}
		}

		// Token: 0x06003725 RID: 14117 RVA: 0x000F9C78 File Offset: 0x000F7E78
		private int CompareKeys(string s1, string s2)
		{
			int num = StringSorter.Compare(this.lcid, s1, s2, this.options);
			if (!this.descending)
			{
				return num;
			}
			return -num;
		}

		// Token: 0x06003726 RID: 14118 RVA: 0x000F9CA8 File Offset: 0x000F7EA8
		private void QuickSort(int left, int right)
		{
			do
			{
				int num = left;
				int num2 = right;
				string text = this.keys[num + num2 >> 1];
				for (;;)
				{
					if (this.CompareKeys(this.keys[num], text) >= 0)
					{
						while (this.CompareKeys(text, this.keys[num2]) < 0)
						{
							num2--;
						}
						if (num > num2)
						{
							break;
						}
						if (num < num2)
						{
							string text2 = this.keys[num];
							this.keys[num] = this.keys[num2];
							this.keys[num2] = text2;
							if (this.items != null)
							{
								object obj = this.items[num];
								this.items[num] = this.items[num2];
								this.items[num2] = obj;
							}
						}
						num++;
						num2--;
						if (num > num2)
						{
							break;
						}
					}
					else
					{
						num++;
					}
				}
				if (num2 - left <= right - num)
				{
					if (left < num2)
					{
						this.QuickSort(left, num2);
					}
					left = num;
				}
				else
				{
					if (num < right)
					{
						this.QuickSort(num, right);
					}
					right = num2;
				}
			}
			while (left < right);
		}

		// Token: 0x06003727 RID: 14119 RVA: 0x000F9D8A File Offset: 0x000F7F8A
		public static void Sort(object[] items)
		{
			StringSorter.Sort(null, null, items, 0, StringSorter.ArrayLength(items), 0);
		}

		// Token: 0x06003728 RID: 14120 RVA: 0x000F9D9C File Offset: 0x000F7F9C
		public static void Sort(object[] items, int index, int count)
		{
			StringSorter.Sort(null, null, items, index, count, 0);
		}

		// Token: 0x06003729 RID: 14121 RVA: 0x000F9DA9 File Offset: 0x000F7FA9
		public static void Sort(string[] keys, object[] items)
		{
			StringSorter.Sort(null, keys, items, 0, StringSorter.ArrayLength(items), 0);
		}

		// Token: 0x0600372A RID: 14122 RVA: 0x000F9DBB File Offset: 0x000F7FBB
		public static void Sort(string[] keys, object[] items, int index, int count)
		{
			StringSorter.Sort(null, keys, items, index, count, 0);
		}

		// Token: 0x0600372B RID: 14123 RVA: 0x000F9DC8 File Offset: 0x000F7FC8
		public static void Sort(object[] items, int options)
		{
			StringSorter.Sort(null, null, items, 0, StringSorter.ArrayLength(items), options);
		}

		// Token: 0x0600372C RID: 14124 RVA: 0x000F9DDA File Offset: 0x000F7FDA
		public static void Sort(object[] items, int index, int count, int options)
		{
			StringSorter.Sort(null, null, items, index, count, options);
		}

		// Token: 0x0600372D RID: 14125 RVA: 0x000F9DE7 File Offset: 0x000F7FE7
		public static void Sort(string[] keys, object[] items, int options)
		{
			StringSorter.Sort(null, keys, items, 0, StringSorter.ArrayLength(items), options);
		}

		// Token: 0x0600372E RID: 14126 RVA: 0x000F9DF9 File Offset: 0x000F7FF9
		public static void Sort(string[] keys, object[] items, int index, int count, int options)
		{
			StringSorter.Sort(null, keys, items, index, count, options);
		}

		// Token: 0x0600372F RID: 14127 RVA: 0x000F9E07 File Offset: 0x000F8007
		public static void Sort(CultureInfo culture, object[] items, int options)
		{
			StringSorter.Sort(culture, null, items, 0, StringSorter.ArrayLength(items), options);
		}

		// Token: 0x06003730 RID: 14128 RVA: 0x000F9E19 File Offset: 0x000F8019
		public static void Sort(CultureInfo culture, object[] items, int index, int count, int options)
		{
			StringSorter.Sort(culture, null, items, index, count, options);
		}

		// Token: 0x06003731 RID: 14129 RVA: 0x000F9E27 File Offset: 0x000F8027
		public static void Sort(CultureInfo culture, string[] keys, object[] items, int options)
		{
			StringSorter.Sort(culture, keys, items, 0, StringSorter.ArrayLength(items), options);
		}

		// Token: 0x06003732 RID: 14130 RVA: 0x000F9E3C File Offset: 0x000F803C
		public static void Sort(CultureInfo culture, string[] keys, object[] items, int index, int count, int options)
		{
			if (items == null || (keys != null && keys.Length != items.Length))
			{
				throw new ArgumentException(SR.GetString("ArraysNotSameSize", new object[]
				{
					"keys",
					"items"
				}));
			}
			if (count > 1)
			{
				StringSorter stringSorter = new StringSorter(culture, keys, items, options);
				stringSorter.QuickSort(index, index + count - 1);
			}
		}

		// Token: 0x040021F5 RID: 8693
		public const int IgnoreCase = 1;

		// Token: 0x040021F6 RID: 8694
		public const int IgnoreKanaType = 65536;

		// Token: 0x040021F7 RID: 8695
		public const int IgnoreNonSpace = 2;

		// Token: 0x040021F8 RID: 8696
		public const int IgnoreSymbols = 4;

		// Token: 0x040021F9 RID: 8697
		public const int IgnoreWidth = 131072;

		// Token: 0x040021FA RID: 8698
		public const int StringSort = 4096;

		// Token: 0x040021FB RID: 8699
		public const int Descending = -2147483648;

		// Token: 0x040021FC RID: 8700
		private const int CompareOptions = 200711;

		// Token: 0x040021FD RID: 8701
		private string[] keys;

		// Token: 0x040021FE RID: 8702
		private object[] items;

		// Token: 0x040021FF RID: 8703
		private int lcid;

		// Token: 0x04002200 RID: 8704
		private int options;

		// Token: 0x04002201 RID: 8705
		private bool descending;
	}
}
