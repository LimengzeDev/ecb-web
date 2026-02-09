using System;

namespace YunEdu.Model
{
	// Token: 0x0200002D RID: 45
	[Serializable]
	public class JC_Salarys
	{
		// Token: 0x1700022E RID: 558
		// (get) Token: 0x06000488 RID: 1160 RVA: 0x000046C6 File Offset: 0x000036C6
		// (set) Token: 0x06000487 RID: 1159 RVA: 0x000046BD File Offset: 0x000036BD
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

		// Token: 0x1700022F RID: 559
		// (get) Token: 0x0600048A RID: 1162 RVA: 0x000046D7 File Offset: 0x000036D7
		// (set) Token: 0x06000489 RID: 1161 RVA: 0x000046CE File Offset: 0x000036CE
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

		// Token: 0x17000230 RID: 560
		// (get) Token: 0x0600048C RID: 1164 RVA: 0x000046E8 File Offset: 0x000036E8
		// (set) Token: 0x0600048B RID: 1163 RVA: 0x000046DF File Offset: 0x000036DF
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

		// Token: 0x17000231 RID: 561
		// (get) Token: 0x0600048E RID: 1166 RVA: 0x000046F9 File Offset: 0x000036F9
		// (set) Token: 0x0600048D RID: 1165 RVA: 0x000046F0 File Offset: 0x000036F0
		public int? DeptId
		{
			get
			{
				return this._deptid;
			}
			set
			{
				this._deptid = value;
			}
		}

		// Token: 0x17000232 RID: 562
		// (get) Token: 0x06000490 RID: 1168 RVA: 0x0000470A File Offset: 0x0000370A
		// (set) Token: 0x0600048F RID: 1167 RVA: 0x00004701 File Offset: 0x00003701
		public string DeptPath
		{
			get
			{
				return this._deptpath;
			}
			set
			{
				this._deptpath = value;
			}
		}

		// Token: 0x17000233 RID: 563
		// (get) Token: 0x06000492 RID: 1170 RVA: 0x0000471B File Offset: 0x0000371B
		// (set) Token: 0x06000491 RID: 1169 RVA: 0x00004712 File Offset: 0x00003712
		public string SalaryYear
		{
			get
			{
				return this._salaryyear;
			}
			set
			{
				this._salaryyear = value;
			}
		}

		// Token: 0x17000234 RID: 564
		// (get) Token: 0x06000494 RID: 1172 RVA: 0x0000472C File Offset: 0x0000372C
		// (set) Token: 0x06000493 RID: 1171 RVA: 0x00004723 File Offset: 0x00003723
		public string SalaryMonth
		{
			get
			{
				return this._salarymonth;
			}
			set
			{
				this._salarymonth = value;
			}
		}

		// Token: 0x17000235 RID: 565
		// (get) Token: 0x06000496 RID: 1174 RVA: 0x0000473D File Offset: 0x0000373D
		// (set) Token: 0x06000495 RID: 1173 RVA: 0x00004734 File Offset: 0x00003734
		public string SalaryTitle
		{
			get
			{
				return this._salarytitle;
			}
			set
			{
				this._salarytitle = value;
			}
		}

		// Token: 0x17000236 RID: 566
		// (get) Token: 0x06000498 RID: 1176 RVA: 0x0000474E File Offset: 0x0000374E
		// (set) Token: 0x06000497 RID: 1175 RVA: 0x00004745 File Offset: 0x00003745
		public string SalaryContent
		{
			get
			{
				return this._salarycontent;
			}
			set
			{
				this._salarycontent = value;
			}
		}

		// Token: 0x17000237 RID: 567
		// (get) Token: 0x0600049A RID: 1178 RVA: 0x0000475F File Offset: 0x0000375F
		// (set) Token: 0x06000499 RID: 1177 RVA: 0x00004756 File Offset: 0x00003756
		public DateTime? CreatDate
		{
			get
			{
				return this._creatdate;
			}
			set
			{
				this._creatdate = value;
			}
		}

		// Token: 0x17000238 RID: 568
		// (get) Token: 0x0600049C RID: 1180 RVA: 0x00004770 File Offset: 0x00003770
		// (set) Token: 0x0600049B RID: 1179 RVA: 0x00004767 File Offset: 0x00003767
		public Guid CreatByUserId
		{
			get
			{
				return this._creatbyuserid;
			}
			set
			{
				this._creatbyuserid = value;
			}
		}

		// Token: 0x17000239 RID: 569
		// (get) Token: 0x0600049E RID: 1182 RVA: 0x00004781 File Offset: 0x00003781
		// (set) Token: 0x0600049D RID: 1181 RVA: 0x00004778 File Offset: 0x00003778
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

		// Token: 0x1700023A RID: 570
		// (get) Token: 0x060004A0 RID: 1184 RVA: 0x00004792 File Offset: 0x00003792
		// (set) Token: 0x0600049F RID: 1183 RVA: 0x00004789 File Offset: 0x00003789
		public Guid LastEditByUserId
		{
			get
			{
				return this._lasteditbyuserid;
			}
			set
			{
				this._lasteditbyuserid = value;
			}
		}

		// Token: 0x1700023B RID: 571
		// (get) Token: 0x060004A1 RID: 1185 RVA: 0x0000479A File Offset: 0x0000379A
		// (set) Token: 0x060004A2 RID: 1186 RVA: 0x000047A2 File Offset: 0x000037A2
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

		// Token: 0x04000236 RID: 566
		private Guid _id;

		// Token: 0x04000237 RID: 567
		private int? _schoolcolumnid;

		// Token: 0x04000238 RID: 568
		private string _schoolcolumnpath;

		// Token: 0x04000239 RID: 569
		private int? _deptid;

		// Token: 0x0400023A RID: 570
		private string _deptpath;

		// Token: 0x0400023B RID: 571
		private string _salaryyear;

		// Token: 0x0400023C RID: 572
		private string _salarymonth;

		// Token: 0x0400023D RID: 573
		private string _salarytitle;

		// Token: 0x0400023E RID: 574
		private string _salarycontent;

		// Token: 0x0400023F RID: 575
		private DateTime? _creatdate;

		// Token: 0x04000240 RID: 576
		private Guid _creatbyuserid;

		// Token: 0x04000241 RID: 577
		private DateTime? _lasteditdate;

		// Token: 0x04000242 RID: 578
		private Guid _lasteditbyuserid;

		// Token: 0x04000243 RID: 579
		private string _schoolYear;
	}
}
