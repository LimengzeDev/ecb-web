using System;

namespace ECB.PC.Model
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class ecb_WebSorket
	{
		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000449 RID: 1097 RVA: 0x000068C8 File Offset: 0x00004AC8
		// (set) Token: 0x06000448 RID: 1096 RVA: 0x000068BC File Offset: 0x00004ABC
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

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600044B RID: 1099 RVA: 0x000068EC File Offset: 0x00004AEC
		// (set) Token: 0x0600044A RID: 1098 RVA: 0x000068E0 File Offset: 0x00004AE0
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

		// Token: 0x1700020B RID: 523
		// (get) Token: 0x0600044D RID: 1101 RVA: 0x00006910 File Offset: 0x00004B10
		// (set) Token: 0x0600044C RID: 1100 RVA: 0x00006904 File Offset: 0x00004B04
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

		// Token: 0x1700020C RID: 524
		// (get) Token: 0x0600044F RID: 1103 RVA: 0x00006934 File Offset: 0x00004B34
		// (set) Token: 0x0600044E RID: 1102 RVA: 0x00006928 File Offset: 0x00004B28
		public string WebSorket
		{
			get
			{
				return this._websorket;
			}
			set
			{
				this._websorket = value;
			}
		}

		// Token: 0x1700020D RID: 525
		// (get) Token: 0x06000451 RID: 1105 RVA: 0x00006958 File Offset: 0x00004B58
		// (set) Token: 0x06000450 RID: 1104 RVA: 0x0000694C File Offset: 0x00004B4C
		public int? Port
		{
			get
			{
				return this._port;
			}
			set
			{
				this._port = value;
			}
		}

		// Token: 0x1700020E RID: 526
		// (get) Token: 0x06000453 RID: 1107 RVA: 0x0000697C File Offset: 0x00004B7C
		// (set) Token: 0x06000452 RID: 1106 RVA: 0x00006970 File Offset: 0x00004B70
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

		// Token: 0x04000211 RID: 529
		private Guid _id;

		// Token: 0x04000212 RID: 530
		private int? _columnid;

		// Token: 0x04000213 RID: 531
		private string _columnpath;

		// Token: 0x04000214 RID: 532
		private string _websorket;

		// Token: 0x04000215 RID: 533
		private int? _port;

		// Token: 0x04000216 RID: 534
		private int? _isenable;
	}
}
