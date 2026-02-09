using System;

namespace NPOI.SS.UserModel
{
	// Token: 0x02000546 RID: 1350
	public class MissingCellPolicy
	{
		// Token: 0x06002D69 RID: 11625 RVA: 0x00090D5A File Offset: 0x0008EF5A
		public MissingCellPolicy()
		{
			this.id = MissingCellPolicy.NEXT_ID++;
		}

		// Token: 0x0400160C RID: 5644
		private static int NEXT_ID = 1;

		// Token: 0x0400160D RID: 5645
		public int id;

		// Token: 0x0400160E RID: 5646
		public static readonly MissingCellPolicy RETURN_NULL_AND_BLANK = new MissingCellPolicy();

		// Token: 0x0400160F RID: 5647
		public static readonly MissingCellPolicy RETURN_BLANK_AS_NULL = new MissingCellPolicy();

		// Token: 0x04001610 RID: 5648
		public static readonly MissingCellPolicy CREATE_NULL_AS_BLANK = new MissingCellPolicy();
	}
}
