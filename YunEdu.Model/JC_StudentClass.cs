using System;

namespace YunEdu.Model
{
	// Token: 0x02000038 RID: 56
	[Serializable]
	public class JC_StudentClass
	{
		// Token: 0x170002D3 RID: 723
		// (get) Token: 0x060005DD RID: 1501 RVA: 0x00005213 File Offset: 0x00004213
		// (set) Token: 0x060005DC RID: 1500 RVA: 0x0000520A File Offset: 0x0000420A
		public Guid StudentId
		{
			get
			{
				return this._studentid;
			}
			set
			{
				this._studentid = value;
			}
		}

		// Token: 0x170002D4 RID: 724
		// (get) Token: 0x060005DF RID: 1503 RVA: 0x00005224 File Offset: 0x00004224
		// (set) Token: 0x060005DE RID: 1502 RVA: 0x0000521B File Offset: 0x0000421B
		public Guid GradeId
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

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x060005E1 RID: 1505 RVA: 0x00005235 File Offset: 0x00004235
		// (set) Token: 0x060005E0 RID: 1504 RVA: 0x0000522C File Offset: 0x0000422C
		public Guid ClassId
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

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x060005E3 RID: 1507 RVA: 0x00005246 File Offset: 0x00004246
		// (set) Token: 0x060005E2 RID: 1506 RVA: 0x0000523D File Offset: 0x0000423D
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

		// Token: 0x040002E4 RID: 740
		private Guid _studentid;

		// Token: 0x040002E5 RID: 741
		private Guid _gradeid;

		// Token: 0x040002E6 RID: 742
		private Guid _classid;

		// Token: 0x040002E7 RID: 743
		private string _schoolyear;
	}
}
