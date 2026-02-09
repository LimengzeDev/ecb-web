using System;

namespace ECB.PC.Model
{
	// Token: 0x0200003A RID: 58
	[Serializable]
	public class ecb_kq_class_config
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600046B RID: 1131 RVA: 0x00006B08 File Offset: 0x00004D08
		// (set) Token: 0x0600046A RID: 1130 RVA: 0x00006AFC File Offset: 0x00004CFC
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

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600046D RID: 1133 RVA: 0x00006B2C File Offset: 0x00004D2C
		// (set) Token: 0x0600046C RID: 1132 RVA: 0x00006B20 File Offset: 0x00004D20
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

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600046F RID: 1135 RVA: 0x00006B50 File Offset: 0x00004D50
		// (set) Token: 0x0600046E RID: 1134 RVA: 0x00006B44 File Offset: 0x00004D44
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

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000471 RID: 1137 RVA: 0x00006B74 File Offset: 0x00004D74
		// (set) Token: 0x06000470 RID: 1136 RVA: 0x00006B68 File Offset: 0x00004D68
		public int StartPoint
		{
			get
			{
				return this._startpoint;
			}
			set
			{
				this._startpoint = value;
			}
		}

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000473 RID: 1139 RVA: 0x00006B98 File Offset: 0x00004D98
		// (set) Token: 0x06000472 RID: 1138 RVA: 0x00006B8C File Offset: 0x00004D8C
		public int IsContinuousSignOnce
		{
			get
			{
				return this._iscontinuoussignonce;
			}
			set
			{
				this._iscontinuoussignonce = value;
			}
		}

		// Token: 0x04000221 RID: 545
		private Guid _id;

		// Token: 0x04000222 RID: 546
		private int _columnid;

		// Token: 0x04000223 RID: 547
		private string _columnpath;

		// Token: 0x04000224 RID: 548
		private int _startpoint;

		// Token: 0x04000225 RID: 549
		private int _iscontinuoussignonce;
	}
}
