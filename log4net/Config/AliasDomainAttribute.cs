using System;

namespace log4net.Config
{
	// Token: 0x02000048 RID: 72
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	[Obsolete("Use AliasRepositoryAttribute instead of AliasDomainAttribute")]
	[Serializable]
	public sealed class AliasDomainAttribute : AliasRepositoryAttribute
	{
		// Token: 0x0600026F RID: 623 RVA: 0x0000ADA2 File Offset: 0x00009DA2
		public AliasDomainAttribute(string name) : base(name)
		{
		}
	}
}
