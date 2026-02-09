using System;

namespace OA.Model
{
	// Token: 0x02000024 RID: 36
	[Serializable]
	public class OA_GongWen_Outer_NoAudit_View
	{
		// Token: 0x17000158 RID: 344
		// (get) Token: 0x060002D3 RID: 723 RVA: 0x0000386F File Offset: 0x00001A6F
		// (set) Token: 0x060002D2 RID: 722 RVA: 0x00003866 File Offset: 0x00001A66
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

		// Token: 0x17000159 RID: 345
		// (get) Token: 0x060002D5 RID: 725 RVA: 0x00003880 File Offset: 0x00001A80
		// (set) Token: 0x060002D4 RID: 724 RVA: 0x00003877 File Offset: 0x00001A77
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

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x060002D7 RID: 727 RVA: 0x00003891 File Offset: 0x00001A91
		// (set) Token: 0x060002D6 RID: 726 RVA: 0x00003888 File Offset: 0x00001A88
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

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x060002D9 RID: 729 RVA: 0x000038A2 File Offset: 0x00001AA2
		// (set) Token: 0x060002D8 RID: 728 RVA: 0x00003899 File Offset: 0x00001A99
		public Guid GongWenId
		{
			get
			{
				return this._gongwenid;
			}
			set
			{
				this._gongwenid = value;
			}
		}

		// Token: 0x1700015C RID: 348
		// (get) Token: 0x060002DB RID: 731 RVA: 0x000038B3 File Offset: 0x00001AB3
		// (set) Token: 0x060002DA RID: 730 RVA: 0x000038AA File Offset: 0x00001AAA
		public Guid Viewer
		{
			get
			{
				return this._viewer;
			}
			set
			{
				this._viewer = value;
			}
		}

		// Token: 0x1700015D RID: 349
		// (get) Token: 0x060002DD RID: 733 RVA: 0x000038C4 File Offset: 0x00001AC4
		// (set) Token: 0x060002DC RID: 732 RVA: 0x000038BB File Offset: 0x00001ABB
		public string Mark
		{
			get
			{
				return this._mark;
			}
			set
			{
				this._mark = value;
			}
		}

		// Token: 0x1700015E RID: 350
		// (get) Token: 0x060002DF RID: 735 RVA: 0x000038D5 File Offset: 0x00001AD5
		// (set) Token: 0x060002DE RID: 734 RVA: 0x000038CC File Offset: 0x00001ACC
		public DateTime? UpdateTime
		{
			get
			{
				return this._updatetime;
			}
			set
			{
				this._updatetime = value;
			}
		}

		// Token: 0x1700015F RID: 351
		// (get) Token: 0x060002E1 RID: 737 RVA: 0x000038E6 File Offset: 0x00001AE6
		// (set) Token: 0x060002E0 RID: 736 RVA: 0x000038DD File Offset: 0x00001ADD
		public DateTime CreatTime
		{
			get
			{
				return this._creattime;
			}
			set
			{
				this._creattime = value;
			}
		}

		// Token: 0x17000160 RID: 352
		// (get) Token: 0x060002E3 RID: 739 RVA: 0x000038F7 File Offset: 0x00001AF7
		// (set) Token: 0x060002E2 RID: 738 RVA: 0x000038EE File Offset: 0x00001AEE
		public Guid Creator
		{
			get
			{
				return this._creator;
			}
			set
			{
				this._creator = value;
			}
		}

		// Token: 0x17000161 RID: 353
		// (get) Token: 0x060002E5 RID: 741 RVA: 0x00003908 File Offset: 0x00001B08
		// (set) Token: 0x060002E4 RID: 740 RVA: 0x000038FF File Offset: 0x00001AFF
		public int IsRead
		{
			get
			{
				return this._isread;
			}
			set
			{
				this._isread = value;
			}
		}

		// Token: 0x17000162 RID: 354
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x00003919 File Offset: 0x00001B19
		// (set) Token: 0x060002E6 RID: 742 RVA: 0x00003910 File Offset: 0x00001B10
		public DateTime? ReadTime
		{
			get
			{
				return this._readtime;
			}
			set
			{
				this._readtime = value;
			}
		}

		// Token: 0x04000158 RID: 344
		private Guid _id;

		// Token: 0x04000159 RID: 345
		private int _columnid;

		// Token: 0x0400015A RID: 346
		private string _columnpath;

		// Token: 0x0400015B RID: 347
		private Guid _gongwenid;

		// Token: 0x0400015C RID: 348
		private Guid _viewer;

		// Token: 0x0400015D RID: 349
		private string _mark;

		// Token: 0x0400015E RID: 350
		private DateTime? _updatetime;

		// Token: 0x0400015F RID: 351
		private DateTime _creattime;

		// Token: 0x04000160 RID: 352
		private Guid _creator;

		// Token: 0x04000161 RID: 353
		private int _isread;

		// Token: 0x04000162 RID: 354
		private DateTime? _readtime;
	}
}
