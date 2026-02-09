using System;

namespace TCSBM.Model
{
	// Token: 0x02000007 RID: 7
	[Serializable]
	public class TCSBM_TestScore
	{
		// Token: 0x17000044 RID: 68
		// (get) Token: 0x0600008E RID: 142 RVA: 0x00002A0C File Offset: 0x00000C0C
		// (set) Token: 0x0600008D RID: 141 RVA: 0x000029FF File Offset: 0x00000BFF
		public Guid Id
		{
			get
			{
				return this._id;
			}
			set
			{
				this._id = value;
			}
		}

		// Token: 0x17000045 RID: 69
		// (get) Token: 0x06000090 RID: 144 RVA: 0x00002A30 File Offset: 0x00000C30
		// (set) Token: 0x0600008F RID: 143 RVA: 0x00002A24 File Offset: 0x00000C24
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x17000046 RID: 70
		// (get) Token: 0x06000092 RID: 146 RVA: 0x00002A54 File Offset: 0x00000C54
		// (set) Token: 0x06000091 RID: 145 RVA: 0x00002A48 File Offset: 0x00000C48
		public int? ItemId
		{
			get
			{
				return this._itemid;
			}
			set
			{
				this._itemid = value;
			}
		}

		// Token: 0x17000047 RID: 71
		// (get) Token: 0x06000094 RID: 148 RVA: 0x00002A78 File Offset: 0x00000C78
		// (set) Token: 0x06000093 RID: 147 RVA: 0x00002A6C File Offset: 0x00000C6C
		public decimal? ItemScore
		{
			get
			{
				return this._itemscore;
			}
			set
			{
				this._itemscore = value;
			}
		}

		// Token: 0x04000045 RID: 69
		private Guid _id;

		// Token: 0x04000046 RID: 70
		private Guid _studentid;

		// Token: 0x04000047 RID: 71
		private int? _itemid;

		// Token: 0x04000048 RID: 72
		private decimal? _itemscore;
	}
}
