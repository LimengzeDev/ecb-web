using System;

namespace YunEdu.Model
{
	// Token: 0x0200004B RID: 75
	[Serializable]
	public class JC_Tests
	{
		// Token: 0x17000421 RID: 1057
		// (get) Token: 0x0600088B RID: 2187 RVA: 0x000068D0 File Offset: 0x000058D0
		// (set) Token: 0x0600088C RID: 2188 RVA: 0x000068D8 File Offset: 0x000058D8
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

		// Token: 0x17000422 RID: 1058
		// (get) Token: 0x0600088E RID: 2190 RVA: 0x000068EA File Offset: 0x000058EA
		// (set) Token: 0x0600088D RID: 2189 RVA: 0x000068E1 File Offset: 0x000058E1
		public Guid PkcTestId
		{
			get
			{
				return this._pkctestid;
			}
			set
			{
				this._pkctestid = value;
			}
		}

		// Token: 0x17000423 RID: 1059
		// (get) Token: 0x0600088F RID: 2191 RVA: 0x000068F2 File Offset: 0x000058F2
		// (set) Token: 0x06000890 RID: 2192 RVA: 0x000068FA File Offset: 0x000058FA
		public string TypeCode
		{
			get
			{
				return this._typecode;
			}
			set
			{
				this._typecode = value;
			}
		}

		// Token: 0x17000424 RID: 1060
		// (get) Token: 0x06000891 RID: 2193 RVA: 0x00006903 File Offset: 0x00005903
		// (set) Token: 0x06000892 RID: 2194 RVA: 0x0000690B File Offset: 0x0000590B
		public bool IsJoinEnrollment
		{
			get
			{
				return this._isJoinEnrollment;
			}
			set
			{
				this._isJoinEnrollment = value;
			}
		}

		// Token: 0x17000425 RID: 1061
		// (get) Token: 0x06000893 RID: 2195 RVA: 0x00006914 File Offset: 0x00005914
		// (set) Token: 0x06000894 RID: 2196 RVA: 0x0000691C File Offset: 0x0000591C
		public string TestSubjectCode
		{
			get
			{
				return this._testSubjectCode;
			}
			set
			{
				this._testSubjectCode = value;
			}
		}

		// Token: 0x17000426 RID: 1062
		// (get) Token: 0x06000895 RID: 2197 RVA: 0x00006925 File Offset: 0x00005925
		// (set) Token: 0x06000896 RID: 2198 RVA: 0x0000692D File Offset: 0x0000592D
		public DateTime? CreateDate
		{
			get
			{
				return this._createDate;
			}
			set
			{
				this._createDate = value;
			}
		}

		// Token: 0x17000427 RID: 1063
		// (get) Token: 0x06000898 RID: 2200 RVA: 0x0000693F File Offset: 0x0000593F
		// (set) Token: 0x06000897 RID: 2199 RVA: 0x00006936 File Offset: 0x00005936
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

		// Token: 0x17000428 RID: 1064
		// (get) Token: 0x0600089A RID: 2202 RVA: 0x00006950 File Offset: 0x00005950
		// (set) Token: 0x06000899 RID: 2201 RVA: 0x00006947 File Offset: 0x00005947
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

		// Token: 0x17000429 RID: 1065
		// (get) Token: 0x0600089C RID: 2204 RVA: 0x00006961 File Offset: 0x00005961
		// (set) Token: 0x0600089B RID: 2203 RVA: 0x00006958 File Offset: 0x00005958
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

		// Token: 0x1700042A RID: 1066
		// (get) Token: 0x0600089E RID: 2206 RVA: 0x00006972 File Offset: 0x00005972
		// (set) Token: 0x0600089D RID: 2205 RVA: 0x00006969 File Offset: 0x00005969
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

		// Token: 0x1700042B RID: 1067
		// (get) Token: 0x060008A0 RID: 2208 RVA: 0x00006983 File Offset: 0x00005983
		// (set) Token: 0x0600089F RID: 2207 RVA: 0x0000697A File Offset: 0x0000597A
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

		// Token: 0x1700042C RID: 1068
		// (get) Token: 0x060008A2 RID: 2210 RVA: 0x00006994 File Offset: 0x00005994
		// (set) Token: 0x060008A1 RID: 2209 RVA: 0x0000698B File Offset: 0x0000598B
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

		// Token: 0x1700042D RID: 1069
		// (get) Token: 0x060008A4 RID: 2212 RVA: 0x000069A5 File Offset: 0x000059A5
		// (set) Token: 0x060008A3 RID: 2211 RVA: 0x0000699C File Offset: 0x0000599C
		public string PropertyCode
		{
			get
			{
				return this._propertycode;
			}
			set
			{
				this._propertycode = value;
			}
		}

		// Token: 0x1700042E RID: 1070
		// (get) Token: 0x060008A6 RID: 2214 RVA: 0x000069B6 File Offset: 0x000059B6
		// (set) Token: 0x060008A5 RID: 2213 RVA: 0x000069AD File Offset: 0x000059AD
		public string TestName
		{
			get
			{
				return this._testname;
			}
			set
			{
				this._testname = value;
			}
		}

		// Token: 0x1700042F RID: 1071
		// (get) Token: 0x060008A8 RID: 2216 RVA: 0x000069C7 File Offset: 0x000059C7
		// (set) Token: 0x060008A7 RID: 2215 RVA: 0x000069BE File Offset: 0x000059BE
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

		// Token: 0x17000430 RID: 1072
		// (get) Token: 0x060008AA RID: 2218 RVA: 0x000069D8 File Offset: 0x000059D8
		// (set) Token: 0x060008A9 RID: 2217 RVA: 0x000069CF File Offset: 0x000059CF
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

		// Token: 0x17000431 RID: 1073
		// (get) Token: 0x060008AC RID: 2220 RVA: 0x000069E9 File Offset: 0x000059E9
		// (set) Token: 0x060008AB RID: 2219 RVA: 0x000069E0 File Offset: 0x000059E0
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

		// Token: 0x04000434 RID: 1076
		private Guid _id;

		// Token: 0x04000435 RID: 1077
		private int? _schoolcolumnid;

		// Token: 0x04000436 RID: 1078
		private string _schoolcolumnpath;

		// Token: 0x04000437 RID: 1079
		private Guid _gradeid;

		// Token: 0x04000438 RID: 1080
		private Guid _classid;

		// Token: 0x04000439 RID: 1081
		private Guid _termid;

		// Token: 0x0400043A RID: 1082
		private string _propertycode;

		// Token: 0x0400043B RID: 1083
		private string _testname;

		// Token: 0x0400043C RID: 1084
		private DateTime? _begindate;

		// Token: 0x0400043D RID: 1085
		private DateTime? _enddate;

		// Token: 0x0400043E RID: 1086
		private string _remark;

		// Token: 0x0400043F RID: 1087
		private DateTime? _createDate;

		// Token: 0x04000440 RID: 1088
		private string _testSubjectCode;

		// Token: 0x04000441 RID: 1089
		private bool _isJoinEnrollment;

		// Token: 0x04000442 RID: 1090
		private string _typecode;

		// Token: 0x04000443 RID: 1091
		private Guid _pkctestid;

		// Token: 0x04000444 RID: 1092
		private string _schoolYear;
	}
}
