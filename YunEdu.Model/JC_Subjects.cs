using System;

namespace YunEdu.Model
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class JC_Subjects
	{
		// Token: 0x17000384 RID: 900
		// (get) Token: 0x06000748 RID: 1864 RVA: 0x00005E1C File Offset: 0x00004E1C
		// (set) Token: 0x06000747 RID: 1863 RVA: 0x00005E13 File Offset: 0x00004E13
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

		// Token: 0x17000385 RID: 901
		// (get) Token: 0x0600074A RID: 1866 RVA: 0x00005E2D File Offset: 0x00004E2D
		// (set) Token: 0x06000749 RID: 1865 RVA: 0x00005E24 File Offset: 0x00004E24
		public string TeacherNo
		{
			get
			{
				return this._teacherno;
			}
			set
			{
				this._teacherno = value;
			}
		}

		// Token: 0x17000386 RID: 902
		// (get) Token: 0x0600074C RID: 1868 RVA: 0x00005E3E File Offset: 0x00004E3E
		// (set) Token: 0x0600074B RID: 1867 RVA: 0x00005E35 File Offset: 0x00004E35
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

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x0600074E RID: 1870 RVA: 0x00005E4F File Offset: 0x00004E4F
		// (set) Token: 0x0600074D RID: 1869 RVA: 0x00005E46 File Offset: 0x00004E46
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

		// Token: 0x17000388 RID: 904
		// (get) Token: 0x06000750 RID: 1872 RVA: 0x00005E60 File Offset: 0x00004E60
		// (set) Token: 0x0600074F RID: 1871 RVA: 0x00005E57 File Offset: 0x00004E57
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

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000752 RID: 1874 RVA: 0x00005E71 File Offset: 0x00004E71
		// (set) Token: 0x06000751 RID: 1873 RVA: 0x00005E68 File Offset: 0x00004E68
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

		// Token: 0x1700038A RID: 906
		// (get) Token: 0x06000754 RID: 1876 RVA: 0x00005E82 File Offset: 0x00004E82
		// (set) Token: 0x06000753 RID: 1875 RVA: 0x00005E79 File Offset: 0x00004E79
		public Guid ClassID
		{
			get
			{
				return this._classid;
			}
			set
			{
				this._classid = value;
			}
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x06000756 RID: 1878 RVA: 0x00005E93 File Offset: 0x00004E93
		// (set) Token: 0x06000755 RID: 1877 RVA: 0x00005E8A File Offset: 0x00004E8A
		public string SubjectCode
		{
			get
			{
				return this._subjectcode;
			}
			set
			{
				this._subjectcode = value;
			}
		}

		// Token: 0x1700038C RID: 908
		// (get) Token: 0x06000758 RID: 1880 RVA: 0x00005EA4 File Offset: 0x00004EA4
		// (set) Token: 0x06000757 RID: 1879 RVA: 0x00005E9B File Offset: 0x00004E9B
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

		// Token: 0x1700038D RID: 909
		// (get) Token: 0x0600075A RID: 1882 RVA: 0x00005EB5 File Offset: 0x00004EB5
		// (set) Token: 0x06000759 RID: 1881 RVA: 0x00005EAC File Offset: 0x00004EAC
		public DateTime? CreateDate
		{
			get
			{
				return this._createdate;
			}
			set
			{
				this._createdate = value;
			}
		}

		// Token: 0x1700038E RID: 910
		// (get) Token: 0x0600075C RID: 1884 RVA: 0x00005EC6 File Offset: 0x00004EC6
		// (set) Token: 0x0600075B RID: 1883 RVA: 0x00005EBD File Offset: 0x00004EBD
		public DateTime? LastEditDate
		{
			get
			{
				return this._lasteditdate;
			}
			set
			{
				this._lasteditdate = value;
			}
		}

		// Token: 0x1700038F RID: 911
		// (get) Token: 0x0600075E RID: 1886 RVA: 0x00005ED7 File Offset: 0x00004ED7
		// (set) Token: 0x0600075D RID: 1885 RVA: 0x00005ECE File Offset: 0x00004ECE
		public Guid LastEditBy
		{
			get
			{
				return this._lasteditby;
			}
			set
			{
				this._lasteditby = value;
			}
		}

		// Token: 0x17000390 RID: 912
		// (get) Token: 0x06000760 RID: 1888 RVA: 0x00005EE8 File Offset: 0x00004EE8
		// (set) Token: 0x0600075F RID: 1887 RVA: 0x00005EDF File Offset: 0x00004EDF
		public string TName
		{
			get
			{
				return this._tname;
			}
			set
			{
				this._tname = value;
			}
		}

		// Token: 0x17000391 RID: 913
		// (get) Token: 0x06000761 RID: 1889 RVA: 0x00005EF0 File Offset: 0x00004EF0
		// (set) Token: 0x06000762 RID: 1890 RVA: 0x00005EF8 File Offset: 0x00004EF8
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

		// Token: 0x04000397 RID: 919
		private Guid _id;

		// Token: 0x04000398 RID: 920
		private string _teacherno;

		// Token: 0x04000399 RID: 921
		private int? _columnid;

		// Token: 0x0400039A RID: 922
		private string _columnpath;

		// Token: 0x0400039B RID: 923
		private Guid _termid;

		// Token: 0x0400039C RID: 924
		private Guid _gradeid;

		// Token: 0x0400039D RID: 925
		private Guid _classid;

		// Token: 0x0400039E RID: 926
		private string _subjectcode;

		// Token: 0x0400039F RID: 927
		private string _statuscode;

		// Token: 0x040003A0 RID: 928
		private DateTime? _createdate;

		// Token: 0x040003A1 RID: 929
		private DateTime? _lasteditdate;

		// Token: 0x040003A2 RID: 930
		private Guid _lasteditby;

		// Token: 0x040003A3 RID: 931
		private string _tname;

		// Token: 0x040003A4 RID: 932
		private string _schoolYear;
	}
}
