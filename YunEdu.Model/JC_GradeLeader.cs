using System;

namespace YunEdu.Model
{
	// Token: 0x02000022 RID: 34
	[Serializable]
	public class JC_GradeLeader
	{
		// Token: 0x170001C9 RID: 457
		// (get) Token: 0x060003B3 RID: 947 RVA: 0x00003FB9 File Offset: 0x00002FB9
		// (set) Token: 0x060003B2 RID: 946 RVA: 0x00003FB0 File Offset: 0x00002FB0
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

		// Token: 0x170001CA RID: 458
		// (get) Token: 0x060003B5 RID: 949 RVA: 0x00003FCA File Offset: 0x00002FCA
		// (set) Token: 0x060003B4 RID: 948 RVA: 0x00003FC1 File Offset: 0x00002FC1
		public Guid GradeID
		{
			get
			{
				return this._gradeid;
			}
			set
			{
				this._gradeid = value;
			}
		}

		// Token: 0x170001CB RID: 459
		// (get) Token: 0x060003B7 RID: 951 RVA: 0x00003FDB File Offset: 0x00002FDB
		// (set) Token: 0x060003B6 RID: 950 RVA: 0x00003FD2 File Offset: 0x00002FD2
		public Guid GradeLeaderId
		{
			get
			{
				return this._gradeleaderid;
			}
			set
			{
				this._gradeleaderid = value;
			}
		}

		// Token: 0x170001CC RID: 460
		// (get) Token: 0x060003B9 RID: 953 RVA: 0x00003FEC File Offset: 0x00002FEC
		// (set) Token: 0x060003B8 RID: 952 RVA: 0x00003FE3 File Offset: 0x00002FE3
		public string DutyTypeCode
		{
			get
			{
				return this._dutytypecode;
			}
			set
			{
				this._dutytypecode = value;
			}
		}

		// Token: 0x170001CD RID: 461
		// (get) Token: 0x060003BB RID: 955 RVA: 0x00003FFD File Offset: 0x00002FFD
		// (set) Token: 0x060003BA RID: 954 RVA: 0x00003FF4 File Offset: 0x00002FF4
		public string StatusCode
		{
			get
			{
				return this._statuscode;
			}
			set
			{
				this._statuscode = value;
			}
		}

		// Token: 0x170001CE RID: 462
		// (get) Token: 0x060003BC RID: 956 RVA: 0x00004005 File Offset: 0x00003005
		// (set) Token: 0x060003BD RID: 957 RVA: 0x0000400D File Offset: 0x0000300D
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

		// Token: 0x170001CF RID: 463
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00004016 File Offset: 0x00003016
		// (set) Token: 0x060003BF RID: 959 RVA: 0x0000401E File Offset: 0x0000301E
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

		// Token: 0x040001CE RID: 462
		private Guid _id;

		// Token: 0x040001CF RID: 463
		private Guid _gradeid;

		// Token: 0x040001D0 RID: 464
		private Guid _gradeleaderid;

		// Token: 0x040001D1 RID: 465
		private string _dutytypecode;

		// Token: 0x040001D2 RID: 466
		private string _statuscode;

		// Token: 0x040001D3 RID: 467
		private int? _schoolColumnID;

		// Token: 0x040001D4 RID: 468
		private string _schoolColumnPath;

		// Token: 0x040001D5 RID: 469
		public string SchoolYear;
	}
}
