using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200053B RID: 1339
	public class FontScheme
	{
		// Token: 0x06002D50 RID: 11600 RVA: 0x0009094F File Offset: 0x0008EB4F
		private FontScheme(int val)
		{
			this.value = val;
		}

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x06002D51 RID: 11601 RVA: 0x0009095E File Offset: 0x0008EB5E
		public int Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06002D52 RID: 11602 RVA: 0x00090968 File Offset: 0x0008EB68
		public static FontScheme ValueOf(int value)
		{
			switch (value)
			{
			case 1:
				return FontScheme.NONE;
			case 2:
				return FontScheme.MAJOR;
			case 3:
				return FontScheme.MINOR;
			default:
				return FontScheme.NONE;
			}
		}

		// Token: 0x04001595 RID: 5525
		public static readonly FontScheme NONE = new FontScheme(1);

		// Token: 0x04001596 RID: 5526
		public static readonly FontScheme MAJOR = new FontScheme(2);

		// Token: 0x04001597 RID: 5527
		public static readonly FontScheme MINOR = new FontScheme(3);

		// Token: 0x04001598 RID: 5528
		private int value;
	}
}
