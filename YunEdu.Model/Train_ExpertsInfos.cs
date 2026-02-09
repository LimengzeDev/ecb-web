using System;

namespace YunEdu.Model
{
	// Token: 0x02000089 RID: 137
	[Serializable]
	public class Train_ExpertsInfos
	{
		// Token: 0x17000754 RID: 1876
		// (get) Token: 0x06000F2F RID: 3887 RVA: 0x0000A19D File Offset: 0x0000919D
		// (set) Token: 0x06000F30 RID: 3888 RVA: 0x0000A1A5 File Offset: 0x000091A5
		public Guid ProjectId { get; set; }

		// Token: 0x17000755 RID: 1877
		// (get) Token: 0x06000F32 RID: 3890 RVA: 0x0000A1B7 File Offset: 0x000091B7
		// (set) Token: 0x06000F31 RID: 3889 RVA: 0x0000A1AE File Offset: 0x000091AE
		public Guid ExpertInfoID
		{
			get
			{
				return this._expertinfoid;
			}
			set
			{
				this._expertinfoid = value;
			}
		}

		// Token: 0x17000756 RID: 1878
		// (get) Token: 0x06000F34 RID: 3892 RVA: 0x0000A1C8 File Offset: 0x000091C8
		// (set) Token: 0x06000F33 RID: 3891 RVA: 0x0000A1BF File Offset: 0x000091BF
		public int ColumnID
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

		// Token: 0x17000757 RID: 1879
		// (get) Token: 0x06000F36 RID: 3894 RVA: 0x0000A1D9 File Offset: 0x000091D9
		// (set) Token: 0x06000F35 RID: 3893 RVA: 0x0000A1D0 File Offset: 0x000091D0
		public Guid ExpertID
		{
			get
			{
				return this._expertid;
			}
			set
			{
				this._expertid = value;
			}
		}

		// Token: 0x17000758 RID: 1880
		// (get) Token: 0x06000F38 RID: 3896 RVA: 0x0000A1EA File Offset: 0x000091EA
		// (set) Token: 0x06000F37 RID: 3895 RVA: 0x0000A1E1 File Offset: 0x000091E1
		public DateTime? CreateTime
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

		// Token: 0x04000768 RID: 1896
		private Guid _expertinfoid;

		// Token: 0x04000769 RID: 1897
		private int _columnid;

		// Token: 0x0400076A RID: 1898
		private Guid _expertid;

		// Token: 0x0400076B RID: 1899
		private DateTime? _createtime;
	}
}
