using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200053A RID: 1338
	public class FontFamily
	{
		// Token: 0x06002D4C RID: 11596 RVA: 0x0009088E File Offset: 0x0008EA8E
		private FontFamily(int value)
		{
			this.family = value;
		}

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x06002D4D RID: 11597 RVA: 0x0009089D File Offset: 0x0008EA9D
		public int Value
		{
			get
			{
				return this.family;
			}
		}

		// Token: 0x06002D4E RID: 11598 RVA: 0x000908A8 File Offset: 0x0008EAA8
		public static FontFamily ValueOf(int family)
		{
			switch (family)
			{
			case 0:
				return FontFamily.NOT_APPLICABLE;
			case 1:
				return FontFamily.ROMAN;
			case 2:
				return FontFamily.SWISS;
			case 3:
				return FontFamily.MODERN;
			case 4:
				return FontFamily.SCRIPT;
			case 5:
				return FontFamily.DECORATIVE;
			default:
				return FontFamily.NOT_APPLICABLE;
			}
		}

		// Token: 0x0400158E RID: 5518
		public static readonly FontFamily NOT_APPLICABLE = new FontFamily(0);

		// Token: 0x0400158F RID: 5519
		public static readonly FontFamily ROMAN = new FontFamily(1);

		// Token: 0x04001590 RID: 5520
		public static readonly FontFamily SWISS = new FontFamily(2);

		// Token: 0x04001591 RID: 5521
		public static readonly FontFamily MODERN = new FontFamily(3);

		// Token: 0x04001592 RID: 5522
		public static readonly FontFamily SCRIPT = new FontFamily(4);

		// Token: 0x04001593 RID: 5523
		public static readonly FontFamily DECORATIVE = new FontFamily(5);

		// Token: 0x04001594 RID: 5524
		private int family;
	}
}
