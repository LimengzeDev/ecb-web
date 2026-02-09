using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003E RID: 62
	[Serializable]
	public class face_delete_log
	{
		// Token: 0x1700023D RID: 573
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x00007004 File Offset: 0x00005204
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x0000700C File Offset: 0x0000520C
		public int ColumnId { get; set; }

		// Token: 0x1700023E RID: 574
		// (get) Token: 0x060004B9 RID: 1209 RVA: 0x00007020 File Offset: 0x00005220
		// (set) Token: 0x060004B8 RID: 1208 RVA: 0x00007015 File Offset: 0x00005215
		public Guid ID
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

		// Token: 0x1700023F RID: 575
		// (get) Token: 0x060004BB RID: 1211 RVA: 0x00007044 File Offset: 0x00005244
		// (set) Token: 0x060004BA RID: 1210 RVA: 0x00007038 File Offset: 0x00005238
		public Guid UserId
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x17000240 RID: 576
		// (get) Token: 0x060004BD RID: 1213 RVA: 0x00007068 File Offset: 0x00005268
		// (set) Token: 0x060004BC RID: 1212 RVA: 0x0000705C File Offset: 0x0000525C
		public DateTime? CreateTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x04000247 RID: 583
		private Guid _id;

		// Token: 0x04000248 RID: 584
		private Guid _userid;

		// Token: 0x04000249 RID: 585
		private DateTime? _createtime;
	}
}
