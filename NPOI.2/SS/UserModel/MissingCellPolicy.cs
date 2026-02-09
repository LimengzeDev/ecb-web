using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x0200015C RID: 348
	public class MissingCellPolicy
	{
		// Token: 0x06000D1A RID: 3354 RVA: 0x000210C1 File Offset: 0x0001F2C1
		public MissingCellPolicy()
		{
			this.id = MissingCellPolicy.NEXT_ID++;
		}

		// Token: 0x040004DC RID: 1244
		private static int NEXT_ID = 1;

		// Token: 0x040004DD RID: 1245
		public int id;

		// Token: 0x040004DE RID: 1246
		public static MissingCellPolicy RETURN_NULL_AND_BLANK = new MissingCellPolicy();

		// Token: 0x040004DF RID: 1247
		public static MissingCellPolicy RETURN_BLANK_AS_NULL = new MissingCellPolicy();

		// Token: 0x040004E0 RID: 1248
		public static MissingCellPolicy CREATE_NULL_AS_BLANK = new MissingCellPolicy();
	}
}
