using System;
using System.Collections;

namespace NPOI.Util
{
	// Token: 0x02000378 RID: 888
	public class Arrays
	{
		// Token: 0x060020DB RID: 8411 RVA: 0x0005F41C File Offset: 0x0005D61C
		public static void Fill(byte[] array, byte defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultValue;
			}
		}

		// Token: 0x060020DC RID: 8412 RVA: 0x0005F43C File Offset: 0x0005D63C
		public static void Fill(char[] array, char defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = defaultValue;
			}
		}

		// Token: 0x060020DD RID: 8413 RVA: 0x0005F45C File Offset: 0x0005D65C
		public static ArrayList AsList(Array arr)
		{
			if (arr.Length <= 0)
			{
				return new ArrayList();
			}
			ArrayList arrayList = new ArrayList(arr.Length);
			for (int i = 0; i < arr.Length; i++)
			{
				arrayList.Add(arr.GetValue(i));
			}
			return arrayList;
		}

		// Token: 0x060020DE RID: 8414 RVA: 0x0005F4A4 File Offset: 0x0005D6A4
		public static void Fill(int[] array, byte defaultValue)
		{
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = (int)defaultValue;
			}
		}

		// Token: 0x060020DF RID: 8415 RVA: 0x0005F4C4 File Offset: 0x0005D6C4
		public new static bool Equals(object a1, object b1)
		{
			Array array = a1 as Array;
			Array array2 = b1 as Array;
			if (array.Length != array2.Length)
			{
				return false;
			}
			for (int i = 0; i < array.Length; i++)
			{
				if (!array.GetValue(i).Equals(array2.GetValue(i)))
				{
					return false;
				}
			}
			return true;
		}
	}
}
