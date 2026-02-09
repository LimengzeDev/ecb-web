using System;

namespace YunEdu.Model
{
	// Token: 0x02000025 RID: 37
	[Serializable]
	public class JC_HoliDay
	{
		// Token: 0x170001DE RID: 478
		// (get) Token: 0x060003E0 RID: 992 RVA: 0x00004136 File Offset: 0x00003136
		// (set) Token: 0x060003DF RID: 991 RVA: 0x0000412D File Offset: 0x0000312D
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

		// Token: 0x170001DF RID: 479
		// (get) Token: 0x060003E2 RID: 994 RVA: 0x00004147 File Offset: 0x00003147
		// (set) Token: 0x060003E1 RID: 993 RVA: 0x0000413E File Offset: 0x0000313E
		public int ColumnId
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

		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x060003E4 RID: 996 RVA: 0x00004158 File Offset: 0x00003158
		// (set) Token: 0x060003E3 RID: 995 RVA: 0x0000414F File Offset: 0x0000314F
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

		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x060003E6 RID: 998 RVA: 0x00004169 File Offset: 0x00003169
		// (set) Token: 0x060003E5 RID: 997 RVA: 0x00004160 File Offset: 0x00003160
		public DateTime Holiday
		{
			get
			{
				return this._holiday;
			}
			set
			{
				this._holiday = value;
			}
		}

		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x060003E8 RID: 1000 RVA: 0x0000417A File Offset: 0x0000317A
		// (set) Token: 0x060003E7 RID: 999 RVA: 0x00004171 File Offset: 0x00003171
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

		// Token: 0x040001E4 RID: 484
		private Guid _id;

		// Token: 0x040001E5 RID: 485
		private int _columnid;

		// Token: 0x040001E6 RID: 486
		private string _columnpath;

		// Token: 0x040001E7 RID: 487
		private DateTime _holiday;

		// Token: 0x040001E8 RID: 488
		private Guid _gradeid;
	}
}
