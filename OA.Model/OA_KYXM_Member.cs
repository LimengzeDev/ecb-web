using System;

namespace OA.Model
{
	// Token: 0x02000041 RID: 65
	[Serializable]
	public class OA_KYXM_Member
	{
		// Token: 0x170002B3 RID: 691
		// (get) Token: 0x060005A6 RID: 1446 RVA: 0x000050C6 File Offset: 0x000032C6
		// (set) Token: 0x060005A5 RID: 1445 RVA: 0x000050BD File Offset: 0x000032BD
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

		// Token: 0x170002B4 RID: 692
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x000050D7 File Offset: 0x000032D7
		// (set) Token: 0x060005A7 RID: 1447 RVA: 0x000050CE File Offset: 0x000032CE
		public Guid ProjectID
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

		// Token: 0x170002B5 RID: 693
		// (get) Token: 0x060005AA RID: 1450 RVA: 0x000050E8 File Offset: 0x000032E8
		// (set) Token: 0x060005A9 RID: 1449 RVA: 0x000050DF File Offset: 0x000032DF
		public Guid UserID
		{
			get
			{
				return this._userid;
			}
			set
			{
				this._userid = value;
			}
		}

		// Token: 0x040002B3 RID: 691
		private Guid _id;

		// Token: 0x040002B4 RID: 692
		private Guid _projectid;

		// Token: 0x040002B5 RID: 693
		private Guid _userid;
	}
}
