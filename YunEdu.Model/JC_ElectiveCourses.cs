using System;

namespace YunEdu.Model
{
	// Token: 0x0200001F RID: 31
	[Serializable]
	public class JC_ElectiveCourses
	{
		// Token: 0x1700019A RID: 410
		// (get) Token: 0x06000351 RID: 849 RVA: 0x00003C79 File Offset: 0x00002C79
		// (set) Token: 0x06000352 RID: 850 RVA: 0x00003C81 File Offset: 0x00002C81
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

		// Token: 0x1700019B RID: 411
		// (get) Token: 0x06000354 RID: 852 RVA: 0x00003C93 File Offset: 0x00002C93
		// (set) Token: 0x06000353 RID: 851 RVA: 0x00003C8A File Offset: 0x00002C8A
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

		// Token: 0x1700019C RID: 412
		// (get) Token: 0x06000356 RID: 854 RVA: 0x00003CA4 File Offset: 0x00002CA4
		// (set) Token: 0x06000355 RID: 853 RVA: 0x00003C9B File Offset: 0x00002C9B
		public int? SchoolColumnID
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

		// Token: 0x1700019D RID: 413
		// (get) Token: 0x06000358 RID: 856 RVA: 0x00003CB5 File Offset: 0x00002CB5
		// (set) Token: 0x06000357 RID: 855 RVA: 0x00003CAC File Offset: 0x00002CAC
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

		// Token: 0x1700019E RID: 414
		// (get) Token: 0x0600035A RID: 858 RVA: 0x00003CC6 File Offset: 0x00002CC6
		// (set) Token: 0x06000359 RID: 857 RVA: 0x00003CBD File Offset: 0x00002CBD
		public Guid TermId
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

		// Token: 0x1700019F RID: 415
		// (get) Token: 0x0600035C RID: 860 RVA: 0x00003CD7 File Offset: 0x00002CD7
		// (set) Token: 0x0600035B RID: 859 RVA: 0x00003CCE File Offset: 0x00002CCE
		public string CourseName
		{
			get
			{
				return this._coursename;
			}
			set
			{
				this._coursename = value;
			}
		}

		// Token: 0x170001A0 RID: 416
		// (get) Token: 0x0600035E RID: 862 RVA: 0x00003CE8 File Offset: 0x00002CE8
		// (set) Token: 0x0600035D RID: 861 RVA: 0x00003CDF File Offset: 0x00002CDF
		public string CourseType
		{
			get
			{
				return this._coursetype;
			}
			set
			{
				this._coursetype = value;
			}
		}

		// Token: 0x170001A1 RID: 417
		// (get) Token: 0x06000360 RID: 864 RVA: 0x00003CF9 File Offset: 0x00002CF9
		// (set) Token: 0x0600035F RID: 863 RVA: 0x00003CF0 File Offset: 0x00002CF0
		public string TeacherId
		{
			get
			{
				return this._teacherid;
			}
			set
			{
				this._teacherid = value;
			}
		}

		// Token: 0x170001A2 RID: 418
		// (get) Token: 0x06000362 RID: 866 RVA: 0x00003D0A File Offset: 0x00002D0A
		// (set) Token: 0x06000361 RID: 865 RVA: 0x00003D01 File Offset: 0x00002D01
		public string GradeId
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

		// Token: 0x170001A3 RID: 419
		// (get) Token: 0x06000364 RID: 868 RVA: 0x00003D1B File Offset: 0x00002D1B
		// (set) Token: 0x06000363 RID: 867 RVA: 0x00003D12 File Offset: 0x00002D12
		public int? MaxQuantity
		{
			get
			{
				return this._maxquantity;
			}
			set
			{
				this._maxquantity = value;
			}
		}

		// Token: 0x170001A4 RID: 420
		// (get) Token: 0x06000366 RID: 870 RVA: 0x00003D2C File Offset: 0x00002D2C
		// (set) Token: 0x06000365 RID: 869 RVA: 0x00003D23 File Offset: 0x00002D23
		public int? MinQuantity
		{
			get
			{
				return this._minquantity;
			}
			set
			{
				this._minquantity = value;
			}
		}

		// Token: 0x170001A5 RID: 421
		// (get) Token: 0x06000368 RID: 872 RVA: 0x00003D3D File Offset: 0x00002D3D
		// (set) Token: 0x06000367 RID: 871 RVA: 0x00003D34 File Offset: 0x00002D34
		public string CourseAddress
		{
			get
			{
				return this._courseaddress;
			}
			set
			{
				this._courseaddress = value;
			}
		}

		// Token: 0x170001A6 RID: 422
		// (get) Token: 0x0600036A RID: 874 RVA: 0x00003D4E File Offset: 0x00002D4E
		// (set) Token: 0x06000369 RID: 873 RVA: 0x00003D45 File Offset: 0x00002D45
		public string CourseTime
		{
			get
			{
				return this._coursetime;
			}
			set
			{
				this._coursetime = value;
			}
		}

		// Token: 0x170001A7 RID: 423
		// (get) Token: 0x0600036C RID: 876 RVA: 0x00003D5F File Offset: 0x00002D5F
		// (set) Token: 0x0600036B RID: 875 RVA: 0x00003D56 File Offset: 0x00002D56
		public bool IsEnroll
		{
			get
			{
				return this._isenroll;
			}
			set
			{
				this._isenroll = value;
			}
		}

		// Token: 0x170001A8 RID: 424
		// (get) Token: 0x0600036E RID: 878 RVA: 0x00003D70 File Offset: 0x00002D70
		// (set) Token: 0x0600036D RID: 877 RVA: 0x00003D67 File Offset: 0x00002D67
		public string Remarks
		{
			get
			{
				return this._remarks;
			}
			set
			{
				this._remarks = value;
			}
		}

		// Token: 0x170001A9 RID: 425
		// (get) Token: 0x06000370 RID: 880 RVA: 0x00003D81 File Offset: 0x00002D81
		// (set) Token: 0x0600036F RID: 879 RVA: 0x00003D78 File Offset: 0x00002D78
		public DateTime? createTime
		{
			get
			{
				return this._createtime;
			}
			set
			{
				this._createtime = value;
			}
		}

		// Token: 0x170001AA RID: 426
		// (get) Token: 0x06000372 RID: 882 RVA: 0x00003D92 File Offset: 0x00002D92
		// (set) Token: 0x06000371 RID: 881 RVA: 0x00003D89 File Offset: 0x00002D89
		public bool IsRequired
		{
			get
			{
				return this._isrequired;
			}
			set
			{
				this._isrequired = value;
			}
		}

		// Token: 0x0400019E RID: 414
		private Guid _id;

		// Token: 0x0400019F RID: 415
		private int? _schoolcolumnid;

		// Token: 0x040001A0 RID: 416
		private string _schoolcolumnpath;

		// Token: 0x040001A1 RID: 417
		private Guid _termid;

		// Token: 0x040001A2 RID: 418
		private string _coursename;

		// Token: 0x040001A3 RID: 419
		private string _coursetype;

		// Token: 0x040001A4 RID: 420
		private string _teacherid;

		// Token: 0x040001A5 RID: 421
		private string _gradeid;

		// Token: 0x040001A6 RID: 422
		private int? _maxquantity;

		// Token: 0x040001A7 RID: 423
		private int? _minquantity;

		// Token: 0x040001A8 RID: 424
		private string _courseaddress;

		// Token: 0x040001A9 RID: 425
		private string _coursetime;

		// Token: 0x040001AA RID: 426
		private bool _isenroll;

		// Token: 0x040001AB RID: 427
		private string _remarks;

		// Token: 0x040001AC RID: 428
		private DateTime? _createtime;

		// Token: 0x040001AD RID: 429
		private bool _isrequired;

		// Token: 0x040001AE RID: 430
		private string _schoolYear;
	}
}
