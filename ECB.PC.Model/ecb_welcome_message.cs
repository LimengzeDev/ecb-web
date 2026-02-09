using System;

namespace ECB.PC.Model
{
	// Token: 0x02000039 RID: 57
	[Serializable]
	public class ecb_welcome_message
	{
		// Token: 0x1700020F RID: 527
		// (get) Token: 0x06000456 RID: 1110 RVA: 0x000069A0 File Offset: 0x00004BA0
		// (set) Token: 0x06000455 RID: 1109 RVA: 0x00006994 File Offset: 0x00004B94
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

		// Token: 0x17000210 RID: 528
		// (get) Token: 0x06000458 RID: 1112 RVA: 0x000069C4 File Offset: 0x00004BC4
		// (set) Token: 0x06000457 RID: 1111 RVA: 0x000069B8 File Offset: 0x00004BB8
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

		// Token: 0x17000211 RID: 529
		// (get) Token: 0x0600045A RID: 1114 RVA: 0x000069E8 File Offset: 0x00004BE8
		// (set) Token: 0x06000459 RID: 1113 RVA: 0x000069DC File Offset: 0x00004BDC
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

		// Token: 0x17000212 RID: 530
		// (get) Token: 0x0600045C RID: 1116 RVA: 0x00006A0C File Offset: 0x00004C0C
		// (set) Token: 0x0600045B RID: 1115 RVA: 0x00006A00 File Offset: 0x00004C00
		public string MessageContent
		{
			get
			{
				return this._messagecontent;
			}
			set
			{
				this._messagecontent = value;
			}
		}

		// Token: 0x17000213 RID: 531
		// (get) Token: 0x0600045E RID: 1118 RVA: 0x00006A30 File Offset: 0x00004C30
		// (set) Token: 0x0600045D RID: 1117 RVA: 0x00006A24 File Offset: 0x00004C24
		public int? IsEnable
		{
			get
			{
				return this._isenable;
			}
			set
			{
				this._isenable = value;
			}
		}

		// Token: 0x17000214 RID: 532
		// (get) Token: 0x06000460 RID: 1120 RVA: 0x00006A54 File Offset: 0x00004C54
		// (set) Token: 0x0600045F RID: 1119 RVA: 0x00006A48 File Offset: 0x00004C48
		public DateTime? StarTime
		{
			get
			{
				return this._startime;
			}
			set
			{
				this._startime = value;
			}
		}

		// Token: 0x17000215 RID: 533
		// (get) Token: 0x06000462 RID: 1122 RVA: 0x00006A78 File Offset: 0x00004C78
		// (set) Token: 0x06000461 RID: 1121 RVA: 0x00006A6C File Offset: 0x00004C6C
		public DateTime? EndTime
		{
			get
			{
				return this._endtime;
			}
			set
			{
				this._endtime = value;
			}
		}

		// Token: 0x17000216 RID: 534
		// (get) Token: 0x06000464 RID: 1124 RVA: 0x00006A9C File Offset: 0x00004C9C
		// (set) Token: 0x06000463 RID: 1123 RVA: 0x00006A90 File Offset: 0x00004C90
		public int? Type
		{
			get
			{
				return this._type;
			}
			set
			{
				this._type = value;
			}
		}

		// Token: 0x17000217 RID: 535
		// (get) Token: 0x06000466 RID: 1126 RVA: 0x00006AC0 File Offset: 0x00004CC0
		// (set) Token: 0x06000465 RID: 1125 RVA: 0x00006AB4 File Offset: 0x00004CB4
		public int? SendType
		{
			get
			{
				return this._sendtype;
			}
			set
			{
				this._sendtype = value;
			}
		}

		// Token: 0x17000218 RID: 536
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x00006AE4 File Offset: 0x00004CE4
		// (set) Token: 0x06000467 RID: 1127 RVA: 0x00006AD8 File Offset: 0x00004CD8
		public string Ids
		{
			get
			{
				return this._Ids;
			}
			set
			{
				this._Ids = value;
			}
		}

		// Token: 0x04000217 RID: 535
		private Guid _id;

		// Token: 0x04000218 RID: 536
		private int? _columnid;

		// Token: 0x04000219 RID: 537
		private string _columnpath;

		// Token: 0x0400021A RID: 538
		private string _messagecontent;

		// Token: 0x0400021B RID: 539
		private int? _isenable;

		// Token: 0x0400021C RID: 540
		private DateTime? _startime;

		// Token: 0x0400021D RID: 541
		private DateTime? _endtime;

		// Token: 0x0400021E RID: 542
		private int? _type;

		// Token: 0x0400021F RID: 543
		private int? _sendtype;

		// Token: 0x04000220 RID: 544
		private string _Ids;
	}
}
