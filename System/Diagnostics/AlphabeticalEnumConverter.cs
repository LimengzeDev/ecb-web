using System;
using System.Collections;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004BB RID: 1211
	internal class AlphabeticalEnumConverter : EnumConverter
	{
		// Token: 0x06002D46 RID: 11590 RVA: 0x000CBB9B File Offset: 0x000C9D9B
		public AlphabeticalEnumConverter(Type type) : base(type)
		{
		}

		// Token: 0x06002D47 RID: 11591 RVA: 0x000CBBA4 File Offset: 0x000C9DA4
		public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
		{
			if (base.Values == null)
			{
				Array values = Enum.GetValues(base.EnumType);
				object[] array = new object[values.Length];
				for (int i = 0; i < array.Length; i++)
				{
					array[i] = this.ConvertTo(context, null, values.GetValue(i), typeof(string));
				}
				Array.Sort(array, values, 0, values.Length, System.Collections.Comparer.Default);
				base.Values = new TypeConverter.StandardValuesCollection(values);
			}
			return base.Values;
		}
	}
}
