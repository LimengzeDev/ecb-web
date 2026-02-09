using System;

namespace ECB.PC.Model
{
	// Token: 0x02000027 RID: 39
	[Serializable]
	public class ecb_PushUser
	{
		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600030C RID: 780 RVA: 0x000053B0 File Offset: 0x000035B0
		// (set) Token: 0x0600030B RID: 779 RVA: 0x000053A4 File Offset: 0x000035A4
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

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600030E RID: 782 RVA: 0x000053D4 File Offset: 0x000035D4
		// (set) Token: 0x0600030D RID: 781 RVA: 0x000053C8 File Offset: 0x000035C8
		public int ColumnId
		{
			get
			{
				return this._columnid;
			}
			set
			{
				this._columnid = value;
			}
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x06000310 RID: 784 RVA: 0x000053F8 File Offset: 0x000035F8
		// (set) Token: 0x0600030F RID: 783 RVA: 0x000053EC File Offset: 0x000035EC
		public string ColumnPath
		{
			get
			{
				return this._columnpath;
			}
			set
			{
				this._columnpath = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000312 RID: 786 RVA: 0x0000541C File Offset: 0x0000361C
		// (set) Token: 0x06000311 RID: 785 RVA: 0x00005410 File Offset: 0x00003610
		public string UserId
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

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000314 RID: 788 RVA: 0x00005440 File Offset: 0x00003640
		// (set) Token: 0x06000313 RID: 787 RVA: 0x00005434 File Offset: 0x00003634
		public int? TypeId
		{
			get
			{
				return this._typeid;
			}
			set
			{
				this._typeid = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000316 RID: 790 RVA: 0x00005464 File Offset: 0x00003664
		// (set) Token: 0x06000315 RID: 789 RVA: 0x00005458 File Offset: 0x00003658
		public string GradeCode
		{
			get
			{
				return this._gradecode;
			}
			set
			{
				this._gradecode = value;
			}
		}

		// Token: 0x04000179 RID: 377
		private Guid _id;

		// Token: 0x0400017A RID: 378
		private int _columnid;

		// Token: 0x0400017B RID: 379
		private string _columnpath;

		// Token: 0x0400017C RID: 380
		private string _userid;

		// Token: 0x0400017D RID: 381
		private int? _typeid;

		// Token: 0x0400017E RID: 382
		private string _gradecode;
	}
}
