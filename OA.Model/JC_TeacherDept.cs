using System;

namespace OA.Model
{
	// Token: 0x02000036 RID: 54
	[Serializable]
	public class JC_TeacherDept
	{
		// Token: 0x1700024F RID: 591
		// (get) Token: 0x060004D2 RID: 1234 RVA: 0x00004991 File Offset: 0x00002B91
		// (set) Token: 0x060004D3 RID: 1235 RVA: 0x00004999 File Offset: 0x00002B99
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

		// Token: 0x17000250 RID: 592
		// (get) Token: 0x060004D5 RID: 1237 RVA: 0x000049AB File Offset: 0x00002BAB
		// (set) Token: 0x060004D4 RID: 1236 RVA: 0x000049A2 File Offset: 0x00002BA2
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

		// Token: 0x17000251 RID: 593
		// (get) Token: 0x060004D7 RID: 1239 RVA: 0x000049BC File Offset: 0x00002BBC
		// (set) Token: 0x060004D6 RID: 1238 RVA: 0x000049B3 File Offset: 0x00002BB3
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

		// Token: 0x17000252 RID: 594
		// (get) Token: 0x060004D9 RID: 1241 RVA: 0x000049CD File Offset: 0x00002BCD
		// (set) Token: 0x060004D8 RID: 1240 RVA: 0x000049C4 File Offset: 0x00002BC4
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

		// Token: 0x17000253 RID: 595
		// (get) Token: 0x060004DB RID: 1243 RVA: 0x000049DE File Offset: 0x00002BDE
		// (set) Token: 0x060004DA RID: 1242 RVA: 0x000049D5 File Offset: 0x00002BD5
		public string FirstRoleCode
		{
			get
			{
				return this._firstrolecode;
			}
			set
			{
				this._firstrolecode = value;
			}
		}

		// Token: 0x17000254 RID: 596
		// (get) Token: 0x060004DD RID: 1245 RVA: 0x000049EF File Offset: 0x00002BEF
		// (set) Token: 0x060004DC RID: 1244 RVA: 0x000049E6 File Offset: 0x00002BE6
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

		// Token: 0x17000255 RID: 597
		// (get) Token: 0x060004DF RID: 1247 RVA: 0x00004A00 File Offset: 0x00002C00
		// (set) Token: 0x060004DE RID: 1246 RVA: 0x000049F7 File Offset: 0x00002BF7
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

		// Token: 0x0400024F RID: 591
		private Guid _id;

		// Token: 0x04000250 RID: 592
		private string _teacherno;

		// Token: 0x04000251 RID: 593
		private int? _deptid;

		// Token: 0x04000252 RID: 594
		private string _firstrolecode;

		// Token: 0x04000253 RID: 595
		private DateTime? _lasteditdate;

		// Token: 0x04000254 RID: 596
		private Guid _lasteditby;

		// Token: 0x04000255 RID: 597
		private string _deptpath;
	}
}
