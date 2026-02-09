using System;

namespace NPOI.Util
{
	// Token: 0x02000592 RID: 1426
	public class Number
	{
		// Token: 0x060030AD RID: 12461 RVA: 0x0009E140 File Offset: 0x0009C340
		public static bool IsNumber(object value)
		{
			if (value == null)
			{
				return false;
			}
			Type type = value.GetType();
			return (type.IsPrimitive || type == Number.DecimalType) && (type != Number.BoolType && type != Number.CharType && type != Number.IntPtrType) && type != Number.UIntPtrType;
		}

		// Token: 0x060030AE RID: 12462 RVA: 0x0009E1A4 File Offset: 0x0009C3A4
		public static bool IsInteger(object value)
		{
			return value != null && (value is int || value is uint || value is long || value is ulong || value is sbyte || value is byte || value is short || value is ushort);
		}

		// Token: 0x040017FE RID: 6142
		private static Type BoolType = typeof(bool);

		// Token: 0x040017FF RID: 6143
		private static Type CharType = typeof(char);

		// Token: 0x04001800 RID: 6144
		private static Type IntPtrType = typeof(IntPtr);

		// Token: 0x04001801 RID: 6145
		private static Type UIntPtrType = typeof(UIntPtr);

		// Token: 0x04001802 RID: 6146
		private static Type DecimalType = typeof(decimal);
	}
}
