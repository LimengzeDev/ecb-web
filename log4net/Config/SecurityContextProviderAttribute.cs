using System;
using System.Reflection;
using log4net.Core;
using log4net.Repository;
using log4net.Util;

namespace log4net.Config
{
	// Token: 0x02000053 RID: 83
	[AttributeUsage(AttributeTargets.Assembly)]
	[Serializable]
	public sealed class SecurityContextProviderAttribute : ConfiguratorAttribute
	{
		// Token: 0x060002A7 RID: 679 RVA: 0x0000B840 File Offset: 0x0000A840
		public SecurityContextProviderAttribute(Type providerType) : base(100)
		{
			this.m_providerType = providerType;
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002A8 RID: 680 RVA: 0x0000B85C File Offset: 0x0000A85C
		// (set) Token: 0x060002A9 RID: 681 RVA: 0x0000B874 File Offset: 0x0000A874
		public Type ProviderType
		{
			get
			{
				return this.m_providerType;
			}
			set
			{
				this.m_providerType = value;
			}
		}

		// Token: 0x060002AA RID: 682 RVA: 0x0000B880 File Offset: 0x0000A880
		public override void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository)
		{
			if (this.m_providerType == null)
			{
				LogLog.Error(SecurityContextProviderAttribute.declaringType, "Attribute specified on assembly [" + sourceAssembly.FullName + "] with null ProviderType.");
			}
			else
			{
				LogLog.Debug(SecurityContextProviderAttribute.declaringType, "Creating provider of type [" + this.m_providerType.FullName + "]");
				SecurityContextProvider securityContextProvider = Activator.CreateInstance(this.m_providerType) as SecurityContextProvider;
				if (securityContextProvider == null)
				{
					LogLog.Error(SecurityContextProviderAttribute.declaringType, "Failed to create SecurityContextProvider instance of type [" + this.m_providerType.Name + "].");
				}
				else
				{
					SecurityContextProvider.DefaultProvider = securityContextProvider;
				}
			}
		}

		// Token: 0x0400014D RID: 333
		private Type m_providerType = null;

		// Token: 0x0400014E RID: 334
		private static readonly Type declaringType = typeof(SecurityContextProviderAttribute);
	}
}
