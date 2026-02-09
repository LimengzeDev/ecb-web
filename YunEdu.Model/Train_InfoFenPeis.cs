using System;

namespace YunEdu.Model
{
	// Token: 0x0200008A RID: 138
	[Serializable]
	public class Train_InfoFenPeis
	{
		// Token: 0x17000759 RID: 1881
		// (get) Token: 0x06000F3A RID: 3898 RVA: 0x0000A1FA File Offset: 0x000091FA
		// (set) Token: 0x06000F3B RID: 3899 RVA: 0x0000A202 File Offset: 0x00009202
		public Guid ToUserId { get; set; }

		// Token: 0x1700075A RID: 1882
		// (get) Token: 0x06000F3C RID: 3900 RVA: 0x0000A20B File Offset: 0x0000920B
		// (set) Token: 0x06000F3D RID: 3901 RVA: 0x0000A213 File Offset: 0x00009213
		public Guid FromUserId { get; set; }

		// Token: 0x1700075B RID: 1883
		// (get) Token: 0x06000F3E RID: 3902 RVA: 0x0000A21C File Offset: 0x0000921C
		// (set) Token: 0x06000F3F RID: 3903 RVA: 0x0000A224 File Offset: 0x00009224
		public string ColumnPath { get; set; }

		// Token: 0x1700075C RID: 1884
		// (get) Token: 0x06000F40 RID: 3904 RVA: 0x0000A22D File Offset: 0x0000922D
		// (set) Token: 0x06000F41 RID: 3905 RVA: 0x0000A235 File Offset: 0x00009235
		public string Summary { get; set; }

		// Token: 0x1700075D RID: 1885
		// (get) Token: 0x06000F42 RID: 3906 RVA: 0x0000A23E File Offset: 0x0000923E
		// (set) Token: 0x06000F43 RID: 3907 RVA: 0x0000A246 File Offset: 0x00009246
		public Guid ParentProjectId { get; set; }

		// Token: 0x1700075E RID: 1886
		// (get) Token: 0x06000F45 RID: 3909 RVA: 0x0000A258 File Offset: 0x00009258
		// (set) Token: 0x06000F44 RID: 3908 RVA: 0x0000A24F File Offset: 0x0000924F
		public int FenPeiId
		{
			get
			{
				return this._fenpeiid;
			}
			set
			{
				this._fenpeiid = value;
			}
		}

		// Token: 0x1700075F RID: 1887
		// (get) Token: 0x06000F47 RID: 3911 RVA: 0x0000A269 File Offset: 0x00009269
		// (set) Token: 0x06000F46 RID: 3910 RVA: 0x0000A260 File Offset: 0x00009260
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

		// Token: 0x17000760 RID: 1888
		// (get) Token: 0x06000F49 RID: 3913 RVA: 0x0000A27A File Offset: 0x0000927A
		// (set) Token: 0x06000F48 RID: 3912 RVA: 0x0000A271 File Offset: 0x00009271
		public Guid ProjectId
		{
			get
			{
				return this._projectid;
			}
			set
			{
				this._projectid = value;
			}
		}

		// Token: 0x17000761 RID: 1889
		// (get) Token: 0x06000F4B RID: 3915 RVA: 0x0000A28B File Offset: 0x0000928B
		// (set) Token: 0x06000F4A RID: 3914 RVA: 0x0000A282 File Offset: 0x00009282
		public int? FenPeiNum
		{
			get
			{
				return this._fenpeinum;
			}
			set
			{
				this._fenpeinum = value;
			}
		}

		// Token: 0x17000762 RID: 1890
		// (get) Token: 0x06000F4D RID: 3917 RVA: 0x0000A29C File Offset: 0x0000929C
		// (set) Token: 0x06000F4C RID: 3916 RVA: 0x0000A293 File Offset: 0x00009293
		public int? FenPeiStyle
		{
			get
			{
				return this._fenpeistyle;
			}
			set
			{
				this._fenpeistyle = value;
			}
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x06000F4F RID: 3919 RVA: 0x0000A2AD File Offset: 0x000092AD
		// (set) Token: 0x06000F4E RID: 3918 RVA: 0x0000A2A4 File Offset: 0x000092A4
		public DateTime? FenPeiCreateDate
		{
			get
			{
				return this._fenpeicreatedate;
			}
			set
			{
				this._fenpeicreatedate = value;
			}
		}

		// Token: 0x0400076D RID: 1901
		private int _fenpeiid;

		// Token: 0x0400076E RID: 1902
		private int? _columnid;

		// Token: 0x0400076F RID: 1903
		private Guid _projectid;

		// Token: 0x04000770 RID: 1904
		private int? _fenpeinum;

		// Token: 0x04000771 RID: 1905
		private int? _fenpeistyle;

		// Token: 0x04000772 RID: 1906
		private DateTime? _fenpeicreatedate;
	}
}
