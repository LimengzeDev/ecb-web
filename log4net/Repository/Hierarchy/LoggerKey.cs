using System;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000D4 RID: 212
	internal sealed class LoggerKey
	{
		// Token: 0x06000658 RID: 1624 RVA: 0x0001833D File Offset: 0x0001733D
		internal LoggerKey(string name)
		{
			this.m_name = string.Intern(name);
			this.m_hashCache = name.GetHashCode();
		}

		// Token: 0x06000659 RID: 1625 RVA: 0x00018360 File Offset: 0x00017360
		public override int GetHashCode()
		{
			return this.m_hashCache;
		}

		// Token: 0x0600065A RID: 1626 RVA: 0x00018378 File Offset: 0x00017378
		public override bool Equals(object obj)
		{
			bool result;
			if (this == obj)
			{
				result = true;
			}
			else
			{
				LoggerKey loggerKey = obj as LoggerKey;
				result = (loggerKey != null && this.m_name == loggerKey.m_name);
			}
			return result;
		}

		// Token: 0x0400026B RID: 619
		private readonly string m_name;

		// Token: 0x0400026C RID: 620
		private readonly int m_hashCache;
	}
}
