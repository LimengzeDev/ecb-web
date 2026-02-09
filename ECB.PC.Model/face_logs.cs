using System;

namespace ECB.PC.Model
{
	// Token: 0x02000040 RID: 64
	[Serializable]
	public class face_logs
	{
		// Token: 0x17000249 RID: 585
		// (get) Token: 0x060004D1 RID: 1233 RVA: 0x000071AC File Offset: 0x000053AC
		// (set) Token: 0x060004D0 RID: 1232 RVA: 0x000071A0 File Offset: 0x000053A0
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

		// Token: 0x1700024A RID: 586
		// (get) Token: 0x060004D3 RID: 1235 RVA: 0x000071D0 File Offset: 0x000053D0
		// (set) Token: 0x060004D2 RID: 1234 RVA: 0x000071C4 File Offset: 0x000053C4
		public int? ColumnId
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

		// Token: 0x1700024B RID: 587
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x000071F4 File Offset: 0x000053F4
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x000071E8 File Offset: 0x000053E8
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

		// Token: 0x1700024C RID: 588
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x00007218 File Offset: 0x00005418
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x0000720C File Offset: 0x0000540C
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700024D RID: 589
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x0000723C File Offset: 0x0000543C
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x00007230 File Offset: 0x00005430
		public int? TotalNum
		{
			get
			{
				return this._totalnum;
			}
			set
			{
				this._totalnum = value;
			}
		}

		// Token: 0x1700024E RID: 590
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x00007260 File Offset: 0x00005460
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x00007254 File Offset: 0x00005454
		public int? SucessNum
		{
			get
			{
				return this._sucessnum;
			}
			set
			{
				this._sucessnum = value;
			}
		}

		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x00007284 File Offset: 0x00005484
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x00007278 File Offset: 0x00005478
		public int? FailedNum
		{
			get
			{
				return this._failednum;
			}
			set
			{
				this._failednum = value;
			}
		}

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x000072A8 File Offset: 0x000054A8
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x0000729C File Offset: 0x0000549C
		public string Comment
		{
			get
			{
				return this._comment;
			}
			set
			{
				this._comment = value;
			}
		}

		// Token: 0x04000253 RID: 595
		private Guid _id;

		// Token: 0x04000254 RID: 596
		private int? _columnid;

		// Token: 0x04000255 RID: 597
		private string _columnpath;

		// Token: 0x04000256 RID: 598
		private DateTime? _createdate;

		// Token: 0x04000257 RID: 599
		private int? _totalnum;

		// Token: 0x04000258 RID: 600
		private int? _sucessnum;

		// Token: 0x04000259 RID: 601
		private int? _failednum;

		// Token: 0x0400025A RID: 602
		private string _comment;
	}
}
