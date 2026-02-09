using System;

namespace YunEdu.Model
{
	// Token: 0x0200003B RID: 59
	[Serializable]
	public class JC_StudentFamily
	{
		// Token: 0x170002EE RID: 750
		// (get) Token: 0x06000616 RID: 1558 RVA: 0x000053F6 File Offset: 0x000043F6
		// (set) Token: 0x06000615 RID: 1557 RVA: 0x000053ED File Offset: 0x000043ED
		public Guid FamilyId
		{
			get
			{
				return this._familyid;
			}
			set
			{
				this._familyid = value;
			}
		}

		// Token: 0x170002EF RID: 751
		// (get) Token: 0x06000618 RID: 1560 RVA: 0x00005407 File Offset: 0x00004407
		// (set) Token: 0x06000617 RID: 1559 RVA: 0x000053FE File Offset: 0x000043FE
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

		// Token: 0x170002F0 RID: 752
		// (get) Token: 0x0600061A RID: 1562 RVA: 0x00005418 File Offset: 0x00004418
		// (set) Token: 0x06000619 RID: 1561 RVA: 0x0000540F File Offset: 0x0000440F
		public string RelationCode
		{
			get
			{
				return this._relationcode;
			}
			set
			{
				this._relationcode = value;
			}
		}

		// Token: 0x040002FF RID: 767
		private Guid _familyid;

		// Token: 0x04000300 RID: 768
		private Guid _studentid;

		// Token: 0x04000301 RID: 769
		private string _relationcode;
	}
}
