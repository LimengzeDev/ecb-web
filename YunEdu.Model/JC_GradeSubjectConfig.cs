using System;

namespace YunEdu.Model
{
	// Token: 0x02000023 RID: 35
	[Serializable]
	public class JC_GradeSubjectConfig
	{
		// Token: 0x170001D0 RID: 464
		// (get) Token: 0x060003C2 RID: 962 RVA: 0x00004038 File Offset: 0x00003038
		// (set) Token: 0x060003C1 RID: 961 RVA: 0x0000402F File Offset: 0x0000302F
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

		// Token: 0x170001D1 RID: 465
		// (get) Token: 0x060003C4 RID: 964 RVA: 0x00004049 File Offset: 0x00003049
		// (set) Token: 0x060003C3 RID: 963 RVA: 0x00004040 File Offset: 0x00003040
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

		// Token: 0x170001D2 RID: 466
		// (get) Token: 0x060003C6 RID: 966 RVA: 0x0000405A File Offset: 0x0000305A
		// (set) Token: 0x060003C5 RID: 965 RVA: 0x00004051 File Offset: 0x00003051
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

		// Token: 0x170001D3 RID: 467
		// (get) Token: 0x060003C8 RID: 968 RVA: 0x0000406B File Offset: 0x0000306B
		// (set) Token: 0x060003C7 RID: 967 RVA: 0x00004062 File Offset: 0x00003062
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

		// Token: 0x170001D4 RID: 468
		// (get) Token: 0x060003CA RID: 970 RVA: 0x0000407C File Offset: 0x0000307C
		// (set) Token: 0x060003C9 RID: 969 RVA: 0x00004073 File Offset: 0x00003073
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

		// Token: 0x170001D5 RID: 469
		// (get) Token: 0x060003CC RID: 972 RVA: 0x0000408D File Offset: 0x0000308D
		// (set) Token: 0x060003CB RID: 971 RVA: 0x00004084 File Offset: 0x00003084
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

		// Token: 0x040001D6 RID: 470
		private Guid _id;

		// Token: 0x040001D7 RID: 471
		private int? _columnid;

		// Token: 0x040001D8 RID: 472
		private string _columnpath;

		// Token: 0x040001D9 RID: 473
		private string _gradecode;

		// Token: 0x040001DA RID: 474
		private string _subjectcode;

		// Token: 0x040001DB RID: 475
		private string _propertycode;
	}
}
