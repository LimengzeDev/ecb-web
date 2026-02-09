using System;

namespace OA.Model
{
	// Token: 0x02000026 RID: 38
	[Serializable]
	public class OA_GongWen_View_Record
	{
		// Token: 0x17000172 RID: 370
		// (get) Token: 0x06000309 RID: 777 RVA: 0x00003A39 File Offset: 0x00001C39
		// (set) Token: 0x06000308 RID: 776 RVA: 0x00003A30 File Offset: 0x00001C30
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

		// Token: 0x17000173 RID: 371
		// (get) Token: 0x0600030B RID: 779 RVA: 0x00003A4A File Offset: 0x00001C4A
		// (set) Token: 0x0600030A RID: 778 RVA: 0x00003A41 File Offset: 0x00001C41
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

		// Token: 0x17000174 RID: 372
		// (get) Token: 0x0600030D RID: 781 RVA: 0x00003A5B File Offset: 0x00001C5B
		// (set) Token: 0x0600030C RID: 780 RVA: 0x00003A52 File Offset: 0x00001C52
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

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x0600030F RID: 783 RVA: 0x00003A6C File Offset: 0x00001C6C
		// (set) Token: 0x0600030E RID: 782 RVA: 0x00003A63 File Offset: 0x00001C63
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

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x06000311 RID: 785 RVA: 0x00003A7D File Offset: 0x00001C7D
		// (set) Token: 0x06000310 RID: 784 RVA: 0x00003A74 File Offset: 0x00001C74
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

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x06000313 RID: 787 RVA: 0x00003A8E File Offset: 0x00001C8E
		// (set) Token: 0x06000312 RID: 786 RVA: 0x00003A85 File Offset: 0x00001C85
		public string ViewerType
		{
			get
			{
				return this._viewertype;
			}
			set
			{
				this._viewertype = value;
			}
		}

		// Token: 0x17000178 RID: 376
		// (get) Token: 0x06000315 RID: 789 RVA: 0x00003A9F File Offset: 0x00001C9F
		// (set) Token: 0x06000314 RID: 788 RVA: 0x00003A96 File Offset: 0x00001C96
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

		// Token: 0x17000179 RID: 377
		// (get) Token: 0x06000317 RID: 791 RVA: 0x00003AB0 File Offset: 0x00001CB0
		// (set) Token: 0x06000316 RID: 790 RVA: 0x00003AA7 File Offset: 0x00001CA7
		public int? CheckResult
		{
			get
			{
				return this._checkresult;
			}
			set
			{
				this._checkresult = value;
			}
		}

		// Token: 0x1700017A RID: 378
		// (get) Token: 0x06000319 RID: 793 RVA: 0x00003AC1 File Offset: 0x00001CC1
		// (set) Token: 0x06000318 RID: 792 RVA: 0x00003AB8 File Offset: 0x00001CB8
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

		// Token: 0x1700017B RID: 379
		// (get) Token: 0x0600031B RID: 795 RVA: 0x00003AD2 File Offset: 0x00001CD2
		// (set) Token: 0x0600031A RID: 794 RVA: 0x00003AC9 File Offset: 0x00001CC9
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

		// Token: 0x1700017C RID: 380
		// (get) Token: 0x0600031D RID: 797 RVA: 0x00003AE3 File Offset: 0x00001CE3
		// (set) Token: 0x0600031C RID: 796 RVA: 0x00003ADA File Offset: 0x00001CDA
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

		// Token: 0x1700017D RID: 381
		// (get) Token: 0x0600031F RID: 799 RVA: 0x00003AF4 File Offset: 0x00001CF4
		// (set) Token: 0x0600031E RID: 798 RVA: 0x00003AEB File Offset: 0x00001CEB
		public int? IsOver
		{
			get
			{
				return this._isover;
			}
			set
			{
				this._isover = value;
			}
		}

		// Token: 0x1700017E RID: 382
		// (get) Token: 0x06000321 RID: 801 RVA: 0x00003B05 File Offset: 0x00001D05
		// (set) Token: 0x06000320 RID: 800 RVA: 0x00003AFC File Offset: 0x00001CFC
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

		// Token: 0x1700017F RID: 383
		// (get) Token: 0x06000323 RID: 803 RVA: 0x00003B16 File Offset: 0x00001D16
		// (set) Token: 0x06000322 RID: 802 RVA: 0x00003B0D File Offset: 0x00001D0D
		public int LevelIssued
		{
			get
			{
				return this._levelissued;
			}
			set
			{
				this._levelissued = value;
			}
		}

		// Token: 0x17000180 RID: 384
		// (get) Token: 0x06000325 RID: 805 RVA: 0x00003B27 File Offset: 0x00001D27
		// (set) Token: 0x06000324 RID: 804 RVA: 0x00003B1E File Offset: 0x00001D1E
		public int LevelInside
		{
			get
			{
				return this._levelinside;
			}
			set
			{
				this._levelinside = value;
			}
		}

		// Token: 0x04000172 RID: 370
		private Guid _id;

		// Token: 0x04000173 RID: 371
		private int _columnid;

		// Token: 0x04000174 RID: 372
		private string _columnpath;

		// Token: 0x04000175 RID: 373
		private Guid _gongwenid;

		// Token: 0x04000176 RID: 374
		private Guid _viewer;

		// Token: 0x04000177 RID: 375
		private string _viewertype;

		// Token: 0x04000178 RID: 376
		private string _mark;

		// Token: 0x04000179 RID: 377
		private int? _checkresult;

		// Token: 0x0400017A RID: 378
		private DateTime? _updatetime;

		// Token: 0x0400017B RID: 379
		private DateTime _creattime;

		// Token: 0x0400017C RID: 380
		private Guid _creator;

		// Token: 0x0400017D RID: 381
		private int? _isover;

		// Token: 0x0400017E RID: 382
		private int _isread;

		// Token: 0x0400017F RID: 383
		private int _levelissued;

		// Token: 0x04000180 RID: 384
		private int _levelinside;
	}
}
