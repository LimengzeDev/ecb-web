using System;
using log4net.Core;

namespace log4net.Layout
{
	// Token: 0x020000AF RID: 175
	public class RawPropertyLayout : IRawLayout
	{
		// Token: 0x17000113 RID: 275
		// (get) Token: 0x060004F1 RID: 1265 RVA: 0x00014064 File Offset: 0x00013064
		// (set) Token: 0x060004F2 RID: 1266 RVA: 0x0001407C File Offset: 0x0001307C
		public string Key
		{
			get
			{
				return this.m_key;
			}
			set
			{
				this.m_key = value;
			}
		}

		// Token: 0x060004F3 RID: 1267 RVA: 0x00014088 File Offset: 0x00013088
		public virtual object Format(LoggingEvent loggingEvent)
		{
			return loggingEvent.LookupProperty(this.m_key);
		}

		// Token: 0x04000211 RID: 529
		private string m_key;
	}
}
