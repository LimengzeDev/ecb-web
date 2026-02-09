using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003F RID: 63
	[Serializable]
	public class face_lib
	{
		// Token: 0x17000241 RID: 577
		// (get) Token: 0x060004C0 RID: 1216 RVA: 0x0000708C File Offset: 0x0000528C
		// (set) Token: 0x060004BF RID: 1215 RVA: 0x00007080 File Offset: 0x00005280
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

		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060004C2 RID: 1218 RVA: 0x000070B0 File Offset: 0x000052B0
		// (set) Token: 0x060004C1 RID: 1217 RVA: 0x000070A4 File Offset: 0x000052A4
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

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060004C4 RID: 1220 RVA: 0x000070D4 File Offset: 0x000052D4
		// (set) Token: 0x060004C3 RID: 1219 RVA: 0x000070C8 File Offset: 0x000052C8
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

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060004C6 RID: 1222 RVA: 0x000070F8 File Offset: 0x000052F8
		// (set) Token: 0x060004C5 RID: 1221 RVA: 0x000070EC File Offset: 0x000052EC
		public string PicPath
		{
			get
			{
				return this._picpath;
			}
			set
			{
				this._picpath = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060004C8 RID: 1224 RVA: 0x0000711C File Offset: 0x0000531C
		// (set) Token: 0x060004C7 RID: 1223 RVA: 0x00007110 File Offset: 0x00005310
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

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060004CA RID: 1226 RVA: 0x00007140 File Offset: 0x00005340
		// (set) Token: 0x060004C9 RID: 1225 RVA: 0x00007134 File Offset: 0x00005334
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x17000247 RID: 583
		// (get) Token: 0x060004CC RID: 1228 RVA: 0x00007164 File Offset: 0x00005364
		// (set) Token: 0x060004CB RID: 1227 RVA: 0x00007158 File Offset: 0x00005358
		public long? timestamp
		{
			get
			{
				return this._timestamp;
			}
			set
			{
				this._timestamp = value;
			}
		}

		// Token: 0x17000248 RID: 584
		// (get) Token: 0x060004CE RID: 1230 RVA: 0x00007188 File Offset: 0x00005388
		// (set) Token: 0x060004CD RID: 1229 RVA: 0x0000717C File Offset: 0x0000537C
		public int? status
		{
			get
			{
				return this._status;
			}
			set
			{
				this._status = value;
			}
		}

		// Token: 0x0400024B RID: 587
		private Guid _userid;

		// Token: 0x0400024C RID: 588
		private int? _columnid;

		// Token: 0x0400024D RID: 589
		private string _columnpath;

		// Token: 0x0400024E RID: 590
		private string _picpath;

		// Token: 0x0400024F RID: 591
		private DateTime? _createdate;

		// Token: 0x04000250 RID: 592
		private DateTime? _lasteditdate;

		// Token: 0x04000251 RID: 593
		private long? _timestamp;

		// Token: 0x04000252 RID: 594
		private int? _status;
	}
}
