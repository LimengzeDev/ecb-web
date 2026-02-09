using System;
using System.Reflection;
using log4net.Repository;

namespace log4net.Config
{
	// Token: 0x0200004A RID: 74
	[AttributeUsage(AttributeTargets.Assembly)]
	public abstract class ConfiguratorAttribute : Attribute, IComparable
	{
		// Token: 0x06000279 RID: 633 RVA: 0x0000AFD3 File Offset: 0x00009FD3
		protected ConfiguratorAttribute(int priority)
		{
			this.m_priority = priority;
		}

		// Token: 0x0600027A RID: 634
		public abstract void Configure(Assembly sourceAssembly, ILoggerRepository targetRepository);

		// Token: 0x0600027B RID: 635 RVA: 0x0000AFEC File Offset: 0x00009FEC
		public int CompareTo(object obj)
		{
			int result;
			if (this == obj)
			{
				result = 0;
			}
			else
			{
				int num = -1;
				ConfiguratorAttribute configuratorAttribute = obj as ConfiguratorAttribute;
				if (configuratorAttribute != null)
				{
					num = configuratorAttribute.m_priority.CompareTo(this.m_priority);
					if (num == 0)
					{
						num = -1;
					}
				}
				result = num;
			}
			return result;
		}

		// Token: 0x04000144 RID: 324
		private int m_priority = 0;
	}
}
