using System;

namespace YunEdu.Model
{
	// Token: 0x02000021 RID: 33
	[Serializable]
	public class JC_GradeInfos
	{
		// Token: 0x170001BE RID: 446
		// (get) Token: 0x0600039C RID: 924 RVA: 0x00003EF6 File Offset: 0x00002EF6
		// (set) Token: 0x0600039B RID: 923 RVA: 0x00003EED File Offset: 0x00002EED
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

		// Token: 0x170001BF RID: 447
		// (get) Token: 0x0600039E RID: 926 RVA: 0x00003F07 File Offset: 0x00002F07
		// (set) Token: 0x0600039D RID: 925 RVA: 0x00003EFE File Offset: 0x00002EFE
		public int? SchoolColumnId
		{
			get
			{
				return this._schoolcolumnid;
			}
			set
			{
				this._schoolcolumnid = value;
			}
		}

		// Token: 0x170001C0 RID: 448
		// (get) Token: 0x060003A0 RID: 928 RVA: 0x00003F18 File Offset: 0x00002F18
		// (set) Token: 0x0600039F RID: 927 RVA: 0x00003F0F File Offset: 0x00002F0F
		public string GradeName
		{
			get
			{
				return this._gradename;
			}
			set
			{
				this._gradename = value;
			}
		}

		// Token: 0x170001C1 RID: 449
		// (get) Token: 0x060003A2 RID: 930 RVA: 0x00003F29 File Offset: 0x00002F29
		// (set) Token: 0x060003A1 RID: 929 RVA: 0x00003F20 File Offset: 0x00002F20
		public Guid TermID
		{
			get
			{
				return this._termid;
			}
			set
			{
				this._termid = value;
			}
		}

		// Token: 0x170001C2 RID: 450
		// (get) Token: 0x060003A4 RID: 932 RVA: 0x00003F3A File Offset: 0x00002F3A
		// (set) Token: 0x060003A3 RID: 931 RVA: 0x00003F31 File Offset: 0x00002F31
		public string EduStageCode
		{
			get
			{
				return this._edustagecode;
			}
			set
			{
				this._edustagecode = value;
			}
		}

		// Token: 0x170001C3 RID: 451
		// (get) Token: 0x060003A6 RID: 934 RVA: 0x00003F4B File Offset: 0x00002F4B
		// (set) Token: 0x060003A5 RID: 933 RVA: 0x00003F42 File Offset: 0x00002F42
		public string GradeCode
		{
			get
			{
				return this._gradecode;
			}
			set
			{
				this._gradecode = value;
			}
		}

		// Token: 0x170001C4 RID: 452
		// (get) Token: 0x060003A8 RID: 936 RVA: 0x00003F5C File Offset: 0x00002F5C
		// (set) Token: 0x060003A7 RID: 935 RVA: 0x00003F53 File Offset: 0x00002F53
		public string GradeDesc
		{
			get
			{
				return this._gradedesc;
			}
			set
			{
				this._gradedesc = value;
			}
		}

		// Token: 0x170001C5 RID: 453
		// (get) Token: 0x060003AA RID: 938 RVA: 0x00003F6D File Offset: 0x00002F6D
		// (set) Token: 0x060003A9 RID: 937 RVA: 0x00003F64 File Offset: 0x00002F64
		public int? OrderId
		{
			get
			{
				return this._orderid;
			}
			set
			{
				this._orderid = value;
			}
		}

		// Token: 0x170001C6 RID: 454
		// (get) Token: 0x060003AC RID: 940 RVA: 0x00003F7E File Offset: 0x00002F7E
		// (set) Token: 0x060003AB RID: 939 RVA: 0x00003F75 File Offset: 0x00002F75
		public int? ClassNum
		{
			get
			{
				return this._classnum;
			}
			set
			{
				this._classnum = value;
			}
		}

		// Token: 0x170001C7 RID: 455
		// (get) Token: 0x060003AE RID: 942 RVA: 0x00003F8F File Offset: 0x00002F8F
		// (set) Token: 0x060003AD RID: 941 RVA: 0x00003F86 File Offset: 0x00002F86
		public string SchoolColumnPath
		{
			get
			{
				return this._schoolcolumnpath;
			}
			set
			{
				this._schoolcolumnpath = value;
			}
		}

		// Token: 0x170001C8 RID: 456
		// (get) Token: 0x060003B0 RID: 944 RVA: 0x00003FA0 File Offset: 0x00002FA0
		// (set) Token: 0x060003AF RID: 943 RVA: 0x00003F97 File Offset: 0x00002F97
		public string SchoolYear
		{
			get
			{
				return this._schoolyear;
			}
			set
			{
				this._schoolyear = value;
			}
		}

		// Token: 0x040001C2 RID: 450
		private Guid _id;

		// Token: 0x040001C3 RID: 451
		private int? _schoolcolumnid;

		// Token: 0x040001C4 RID: 452
		private string _gradename;

		// Token: 0x040001C5 RID: 453
		private Guid _termid;

		// Token: 0x040001C6 RID: 454
		private string _edustagecode;

		// Token: 0x040001C7 RID: 455
		private string _gradecode;

		// Token: 0x040001C8 RID: 456
		private string _gradedesc;

		// Token: 0x040001C9 RID: 457
		private int? _orderid;

		// Token: 0x040001CA RID: 458
		private int? _classnum;

		// Token: 0x040001CB RID: 459
		private string _schoolcolumnpath;

		// Token: 0x040001CC RID: 460
		private string _schoolyear;

		// Token: 0x040001CD RID: 461
		public int EnterSchoolYear;
	}
}
