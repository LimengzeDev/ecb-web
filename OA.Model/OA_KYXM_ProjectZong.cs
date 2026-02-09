using System;

namespace OA.Model
{
	// Token: 0x02000045 RID: 69
	[Serializable]
	public class OA_KYXM_ProjectZong
	{
		// Token: 0x170002E3 RID: 739
		// (get) Token: 0x0600060A RID: 1546 RVA: 0x00005416 File Offset: 0x00003616
		// (set) Token: 0x06000609 RID: 1545 RVA: 0x0000540D File Offset: 0x0000360D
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

		// Token: 0x170002E4 RID: 740
		// (get) Token: 0x0600060C RID: 1548 RVA: 0x00005427 File Offset: 0x00003627
		// (set) Token: 0x0600060B RID: 1547 RVA: 0x0000541E File Offset: 0x0000361E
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

		// Token: 0x170002E5 RID: 741
		// (get) Token: 0x0600060E RID: 1550 RVA: 0x00005438 File Offset: 0x00003638
		// (set) Token: 0x0600060D RID: 1549 RVA: 0x0000542F File Offset: 0x0000362F
		public string ComeFrom
		{
			get
			{
				return this._comefrom;
			}
			set
			{
				this._comefrom = value;
			}
		}

		// Token: 0x170002E6 RID: 742
		// (get) Token: 0x06000610 RID: 1552 RVA: 0x00005449 File Offset: 0x00003649
		// (set) Token: 0x0600060F RID: 1551 RVA: 0x00005440 File Offset: 0x00003640
		public string WenHao
		{
			get
			{
				return this._wenhao;
			}
			set
			{
				this._wenhao = value;
			}
		}

		// Token: 0x040002E3 RID: 739
		private Guid _id;

		// Token: 0x040002E4 RID: 740
		private Guid _projectid;

		// Token: 0x040002E5 RID: 741
		private string _comefrom;

		// Token: 0x040002E6 RID: 742
		private string _wenhao;
	}
}
