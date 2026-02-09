using System;

namespace YunEdu.Model
{
	// Token: 0x02000028 RID: 40
	[Serializable]
	public class JC_HomeworkUser
	{
		// Token: 0x17000201 RID: 513
		// (get) Token: 0x06000429 RID: 1065 RVA: 0x000043A1 File Offset: 0x000033A1
		// (set) Token: 0x06000428 RID: 1064 RVA: 0x00004398 File Offset: 0x00003398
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

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x0600042B RID: 1067 RVA: 0x000043B2 File Offset: 0x000033B2
		// (set) Token: 0x0600042A RID: 1066 RVA: 0x000043A9 File Offset: 0x000033A9
		public Guid HomeworkID
		{
			get
			{
				return this._homeworkid;
			}
			set
			{
				this._homeworkid = value;
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600042D RID: 1069 RVA: 0x000043C3 File Offset: 0x000033C3
		// (set) Token: 0x0600042C RID: 1068 RVA: 0x000043BA File Offset: 0x000033BA
		public Guid UserID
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

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600042F RID: 1071 RVA: 0x000043D4 File Offset: 0x000033D4
		// (set) Token: 0x0600042E RID: 1070 RVA: 0x000043CB File Offset: 0x000033CB
		public string Status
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

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x06000431 RID: 1073 RVA: 0x000043E5 File Offset: 0x000033E5
		// (set) Token: 0x06000430 RID: 1072 RVA: 0x000043DC File Offset: 0x000033DC
		public string Remark
		{
			get
			{
				return this._remark;
			}
			set
			{
				this._remark = value;
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x06000433 RID: 1075 RVA: 0x000043F6 File Offset: 0x000033F6
		// (set) Token: 0x06000432 RID: 1074 RVA: 0x000043ED File Offset: 0x000033ED
		public DateTime? FinishDate
		{
			get
			{
				return this._finishdate;
			}
			set
			{
				this._finishdate = value;
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000434 RID: 1076 RVA: 0x000043FE File Offset: 0x000033FE
		// (set) Token: 0x06000435 RID: 1077 RVA: 0x00004406 File Offset: 0x00003406
		public int? SchoolColumnID
		{
			get
			{
				return this._schoolColumnID;
			}
			set
			{
				this._schoolColumnID = value;
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000436 RID: 1078 RVA: 0x0000440F File Offset: 0x0000340F
		// (set) Token: 0x06000437 RID: 1079 RVA: 0x00004417 File Offset: 0x00003417
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolColumnPath;
			}
			set
			{
				this._schoolColumnPath = value;
			}
		}

		// Token: 0x04000208 RID: 520
		private Guid _id;

		// Token: 0x04000209 RID: 521
		private Guid _homeworkid;

		// Token: 0x0400020A RID: 522
		private Guid _userid;

		// Token: 0x0400020B RID: 523
		private string _status;

		// Token: 0x0400020C RID: 524
		private string _remark;

		// Token: 0x0400020D RID: 525
		private DateTime? _finishdate;

		// Token: 0x0400020E RID: 526
		private int? _schoolColumnID;

		// Token: 0x0400020F RID: 527
		private string _schoolColumnPath;

		// Token: 0x04000210 RID: 528
		public string SchoolYear;
	}
}
