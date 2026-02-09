using System;

namespace log4net.Config
{
	// Token: 0x0200004B RID: 75
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public class RepositoryAttribute : Attribute
	{
		// Token: 0x0600027C RID: 636 RVA: 0x0000B043 File Offset: 0x0000A043
		public RepositoryAttribute()
		{
		}

		// Token: 0x0600027D RID: 637 RVA: 0x0000B05C File Offset: 0x0000A05C
		public RepositoryAttribute(string name)
		{
			this.m_name = name;
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x0600027E RID: 638 RVA: 0x0000B07C File Offset: 0x0000A07C
		// (set) Token: 0x0600027F RID: 639 RVA: 0x0000B094 File Offset: 0x0000A094
		public string Name
		{
			get
			{
				return this.m_name;
			}
			set
			{
				this.m_name = value;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x06000280 RID: 640 RVA: 0x0000B0A0 File Offset: 0x0000A0A0
		// (set) Token: 0x06000281 RID: 641 RVA: 0x0000B0B8 File Offset: 0x0000A0B8
		public Type RepositoryType
		{
			get
			{
				return this.m_repositoryType;
			}
			set
			{
				this.m_repositoryType = value;
			}
		}

		// Token: 0x04000145 RID: 325
		private string m_name = null;

		// Token: 0x04000146 RID: 326
		private Type m_repositoryType = null;
	}
}
