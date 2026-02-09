using System;
using System.Collections.Generic;

namespace Google.ProtocolBuffers
{
	// Token: 0x0200008E RID: 142
	public class EnumLiteMap<TEnum> : IEnumLiteMap<IEnumLite>, IEnumLiteMap where TEnum : struct, IComparable, IFormattable
	{
		// Token: 0x06000AC5 RID: 2757 RVA: 0x000197A0 File Offset: 0x000179A0
		public EnumLiteMap()
		{
			this.items = new SortedList<int, IEnumLite>();
			foreach (object obj in Enum.GetValues(typeof(TEnum)))
			{
				TEnum tenum = (TEnum)((object)obj);
				this.items.Add(Convert.ToInt32(tenum), new EnumLiteMap<TEnum>.EnumValue(tenum));
			}
		}

		// Token: 0x06000AC6 RID: 2758 RVA: 0x00019830 File Offset: 0x00017A30
		IEnumLite IEnumLiteMap.FindValueByNumber(int number)
		{
			return this.FindValueByNumber(number);
		}

		// Token: 0x06000AC7 RID: 2759 RVA: 0x0001983C File Offset: 0x00017A3C
		public IEnumLite FindValueByNumber(int number)
		{
			IEnumLite result;
			if (!this.items.TryGetValue(number, out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x06000AC8 RID: 2760 RVA: 0x0001985C File Offset: 0x00017A5C
		public IEnumLite FindValueByName(string name)
		{
			if (!Enum.IsDefined(typeof(TEnum), name))
			{
				return null;
			}
			IEnumLite result;
			if (!this.items.TryGetValue((int)Enum.Parse(typeof(TEnum), name, false), out result))
			{
				return null;
			}
			return result;
		}

		// Token: 0x06000AC9 RID: 2761 RVA: 0x000198A5 File Offset: 0x00017AA5
		public bool IsValidValue(IEnumLite value)
		{
			return this.items.ContainsKey(value.Number);
		}

		// Token: 0x0400027A RID: 634
		private readonly SortedList<int, IEnumLite> items;

		// Token: 0x0200008F RID: 143
		private struct EnumValue : IEnumLite
		{
			// Token: 0x06000ACA RID: 2762 RVA: 0x000198B8 File Offset: 0x00017AB8
			public EnumValue(TEnum value)
			{
				this.value = value;
			}

			// Token: 0x17000358 RID: 856
			// (get) Token: 0x06000ACB RID: 2763 RVA: 0x000198C1 File Offset: 0x00017AC1
			int IEnumLite.Number
			{
				get
				{
					return Convert.ToInt32(this.value);
				}
			}

			// Token: 0x17000359 RID: 857
			// (get) Token: 0x06000ACC RID: 2764 RVA: 0x000198D4 File Offset: 0x00017AD4
			string IEnumLite.Name
			{
				get
				{
					TEnum tenum = this.value;
					return tenum.ToString();
				}
			}

			// Token: 0x0400027B RID: 635
			private readonly TEnum value;
		}
	}
}
