using System;

namespace YunEdu.Model
{
	// Token: 0x0200002F RID: 47
	[Serializable]
	public class JC_SchoolConfig
	{
		// Token: 0x17000242 RID: 578
		// (get) Token: 0x060004B2 RID: 1202 RVA: 0x0000482A File Offset: 0x0000382A
		// (set) Token: 0x060004B1 RID: 1201 RVA: 0x00004821 File Offset: 0x00003821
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

		// Token: 0x17000243 RID: 579
		// (get) Token: 0x060004B4 RID: 1204 RVA: 0x0000483B File Offset: 0x0000383B
		// (set) Token: 0x060004B3 RID: 1203 RVA: 0x00004832 File Offset: 0x00003832
		public string ColumnID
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

		// Token: 0x17000244 RID: 580
		// (get) Token: 0x060004B6 RID: 1206 RVA: 0x0000484C File Offset: 0x0000384C
		// (set) Token: 0x060004B5 RID: 1205 RVA: 0x00004843 File Offset: 0x00003843
		public string DisplayField
		{
			get
			{
				return this._displayfield;
			}
			set
			{
				this._displayfield = value;
			}
		}

		// Token: 0x17000245 RID: 581
		// (get) Token: 0x060004B8 RID: 1208 RVA: 0x0000485D File Offset: 0x0000385D
		// (set) Token: 0x060004B7 RID: 1207 RVA: 0x00004854 File Offset: 0x00003854
		public string EnterSchoolYear
		{
			get
			{
				return this._enterschoolyear;
			}
			set
			{
				this._enterschoolyear = value;
			}
		}

		// Token: 0x17000246 RID: 582
		// (get) Token: 0x060004BA RID: 1210 RVA: 0x0000486E File Offset: 0x0000386E
		// (set) Token: 0x060004B9 RID: 1209 RVA: 0x00004865 File Offset: 0x00003865
		public int? MaxStudentNum
		{
			get
			{
				return this._maxstudentnum;
			}
			set
			{
				this._maxstudentnum = value;
			}
		}

		// Token: 0x0400024A RID: 586
		private Guid _id;

		// Token: 0x0400024B RID: 587
		private string _columnid;

		// Token: 0x0400024C RID: 588
		private string _displayfield;

		// Token: 0x0400024D RID: 589
		private string _enterschoolyear;

		// Token: 0x0400024E RID: 590
		private int? _maxstudentnum;
	}
}
