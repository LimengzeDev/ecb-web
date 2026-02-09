using System;

namespace ECB.PC.Model
{
	// Token: 0x02000029 RID: 41
	[Serializable]
	public class ecb_reboot_once
	{
		// Token: 0x17000183 RID: 387
		// (get) Token: 0x0600032E RID: 814 RVA: 0x000055F0 File Offset: 0x000037F0
		// (set) Token: 0x0600032D RID: 813 RVA: 0x000055E4 File Offset: 0x000037E4
		public Guid id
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

		// Token: 0x17000184 RID: 388
		// (get) Token: 0x06000330 RID: 816 RVA: 0x00005614 File Offset: 0x00003814
		// (set) Token: 0x0600032F RID: 815 RVA: 0x00005608 File Offset: 0x00003808
		public int? ColumnID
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

		// Token: 0x17000185 RID: 389
		// (get) Token: 0x06000332 RID: 818 RVA: 0x00005638 File Offset: 0x00003838
		// (set) Token: 0x06000331 RID: 817 RVA: 0x0000562C File Offset: 0x0000382C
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

		// Token: 0x17000186 RID: 390
		// (get) Token: 0x06000334 RID: 820 RVA: 0x0000565C File Offset: 0x0000385C
		// (set) Token: 0x06000333 RID: 819 RVA: 0x00005650 File Offset: 0x00003850
		public string RuleName
		{
			get
			{
				return this._rulename;
			}
			set
			{
				this._rulename = value;
			}
		}

		// Token: 0x17000187 RID: 391
		// (get) Token: 0x06000336 RID: 822 RVA: 0x00005680 File Offset: 0x00003880
		// (set) Token: 0x06000335 RID: 821 RVA: 0x00005674 File Offset: 0x00003874
		public DateTime? BeginDate
		{
			get
			{
				return this._begindate;
			}
			set
			{
				this._begindate = value;
			}
		}

		// Token: 0x17000188 RID: 392
		// (get) Token: 0x06000338 RID: 824 RVA: 0x000056A4 File Offset: 0x000038A4
		// (set) Token: 0x06000337 RID: 823 RVA: 0x00005698 File Offset: 0x00003898
		public DateTime? EndDate
		{
			get
			{
				return this._enddate;
			}
			set
			{
				this._enddate = value;
			}
		}

		// Token: 0x17000189 RID: 393
		// (get) Token: 0x0600033A RID: 826 RVA: 0x000056C8 File Offset: 0x000038C8
		// (set) Token: 0x06000339 RID: 825 RVA: 0x000056BC File Offset: 0x000038BC
		public string Ids
		{
			get
			{
				return this._ids;
			}
			set
			{
				this._ids = value;
			}
		}

		// Token: 0x1700018A RID: 394
		// (get) Token: 0x0600033C RID: 828 RVA: 0x000056EC File Offset: 0x000038EC
		// (set) Token: 0x0600033B RID: 827 RVA: 0x000056E0 File Offset: 0x000038E0
		public DateTime? LastEditTime
		{
			get
			{
				return this._lastedittime;
			}
			set
			{
				this._lastedittime = value;
			}
		}

		// Token: 0x1700018B RID: 395
		// (get) Token: 0x0600033E RID: 830 RVA: 0x00005710 File Offset: 0x00003910
		// (set) Token: 0x0600033D RID: 829 RVA: 0x00005704 File Offset: 0x00003904
		public Guid LastEditor
		{
			get
			{
				return this._lasteditor;
			}
			set
			{
				this._lasteditor = value;
			}
		}

		// Token: 0x04000189 RID: 393
		private Guid _id;

		// Token: 0x0400018A RID: 394
		private int? _columnid;

		// Token: 0x0400018B RID: 395
		private string _columnpath;

		// Token: 0x0400018C RID: 396
		private string _rulename;

		// Token: 0x0400018D RID: 397
		private DateTime? _begindate;

		// Token: 0x0400018E RID: 398
		private DateTime? _enddate;

		// Token: 0x0400018F RID: 399
		private string _ids;

		// Token: 0x04000190 RID: 400
		private DateTime? _lastedittime;

		// Token: 0x04000191 RID: 401
		private Guid _lasteditor;
	}
}
