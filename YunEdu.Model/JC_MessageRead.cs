using System;

namespace YunEdu.Model
{
	// Token: 0x0200002A RID: 42
	[Serializable]
	public class JC_MessageRead
	{
		// Token: 0x17000219 RID: 537
		// (get) Token: 0x0600045B RID: 1115 RVA: 0x00004549 File Offset: 0x00003549
		// (set) Token: 0x0600045A RID: 1114 RVA: 0x00004540 File Offset: 0x00003540
		public Guid MessageId
		{
			get
			{
				return this._messageid;
			}
			set
			{
				this._messageid = value;
			}
		}

		// Token: 0x1700021A RID: 538
		// (get) Token: 0x0600045D RID: 1117 RVA: 0x0000455A File Offset: 0x0000355A
		// (set) Token: 0x0600045C RID: 1116 RVA: 0x00004551 File Offset: 0x00003551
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

		// Token: 0x1700021B RID: 539
		// (get) Token: 0x0600045F RID: 1119 RVA: 0x0000456B File Offset: 0x0000356B
		// (set) Token: 0x0600045E RID: 1118 RVA: 0x00004562 File Offset: 0x00003562
		public bool IsRead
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

		// Token: 0x1700021C RID: 540
		// (get) Token: 0x06000461 RID: 1121 RVA: 0x0000457C File Offset: 0x0000357C
		// (set) Token: 0x06000460 RID: 1120 RVA: 0x00004573 File Offset: 0x00003573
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

		// Token: 0x1700021D RID: 541
		// (get) Token: 0x06000463 RID: 1123 RVA: 0x0000458D File Offset: 0x0000358D
		// (set) Token: 0x06000462 RID: 1122 RVA: 0x00004584 File Offset: 0x00003584
		public Guid RoleId
		{
			get
			{
				return this._roleid;
			}
			set
			{
				this._roleid = value;
			}
		}

		// Token: 0x1700021E RID: 542
		// (get) Token: 0x06000465 RID: 1125 RVA: 0x0000459E File Offset: 0x0000359E
		// (set) Token: 0x06000464 RID: 1124 RVA: 0x00004595 File Offset: 0x00003595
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

		// Token: 0x1700021F RID: 543
		// (get) Token: 0x06000467 RID: 1127 RVA: 0x000045AF File Offset: 0x000035AF
		// (set) Token: 0x06000466 RID: 1126 RVA: 0x000045A6 File Offset: 0x000035A6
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

		// Token: 0x17000220 RID: 544
		// (get) Token: 0x06000468 RID: 1128 RVA: 0x000045B7 File Offset: 0x000035B7
		// (set) Token: 0x06000469 RID: 1129 RVA: 0x000045BF File Offset: 0x000035BF
		public string SchoolYear
		{
			get
			{
				return this._schoolYear;
			}
			set
			{
				this._schoolYear = value;
			}
		}

		// Token: 0x04000221 RID: 545
		private Guid _messageid;

		// Token: 0x04000222 RID: 546
		private Guid _userid;

		// Token: 0x04000223 RID: 547
		private bool _isread;

		// Token: 0x04000224 RID: 548
		private DateTime? _readtime;

		// Token: 0x04000225 RID: 549
		private Guid _roleid;

		// Token: 0x04000226 RID: 550
		private int? _columnid;

		// Token: 0x04000227 RID: 551
		private string _columnpath;

		// Token: 0x04000228 RID: 552
		private string _schoolYear;
	}
}
