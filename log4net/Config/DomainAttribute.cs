using System;

namespace log4net.Config
{
	// Token: 0x0200004C RID: 76
	[Obsolete("Use RepositoryAttribute instead of DomainAttribute")]
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class DomainAttribute : RepositoryAttribute
	{
		// Token: 0x06000282 RID: 642 RVA: 0x0000B0C2 File Offset: 0x0000A0C2
		public DomainAttribute()
		{
		}

		// Token: 0x06000283 RID: 643 RVA: 0x0000B0CD File Offset: 0x0000A0CD
		public DomainAttribute(string name) : base(name)
		{
		}
	}
}
