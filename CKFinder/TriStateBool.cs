using System;

namespace CKFinder
{
	// Token: 0x02000023 RID: 35
	public class TriStateBool
	{
		// Token: 0x060000AE RID: 174 RVA: 0x00007194 File Offset: 0x00006194
		public static implicit operator TriStateBool(bool value)
		{
			return new TriStateBool
			{
				_Value = (value ? 1 : 0)
			};
		}

		// Token: 0x060000AF RID: 175 RVA: 0x000071BC File Offset: 0x000061BC
		public static implicit operator TriStateBool(int value)
		{
			return new TriStateBool
			{
				_Value = value
			};
		}

		// Token: 0x060000B0 RID: 176 RVA: 0x000071DC File Offset: 0x000061DC
		public static implicit operator int(TriStateBool value)
		{
			return value._Value;
		}

		// Token: 0x04000070 RID: 112
		public const int True = 1;

		// Token: 0x04000071 RID: 113
		public const int False = 0;

		// Token: 0x04000072 RID: 114
		public const int Undefined = 2;

		// Token: 0x04000073 RID: 115
		private int _Value = 0;
	}
}
