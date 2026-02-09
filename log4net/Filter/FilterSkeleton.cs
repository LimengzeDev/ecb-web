using System;
using log4net.Core;

namespace log4net.Filter
{
	// Token: 0x0200007F RID: 127
	public abstract class FilterSkeleton : IFilter, IOptionHandler
	{
		// Token: 0x06000443 RID: 1091 RVA: 0x00011EE4 File Offset: 0x00010EE4
		public virtual void ActivateOptions()
		{
		}

		// Token: 0x06000444 RID: 1092
		public abstract FilterDecision Decide(LoggingEvent loggingEvent);

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x06000445 RID: 1093 RVA: 0x00011EE8 File Offset: 0x00010EE8
		// (set) Token: 0x06000446 RID: 1094 RVA: 0x00011F00 File Offset: 0x00010F00
		public IFilter Next
		{
			get
			{
				return this.m_next;
			}
			set
			{
				this.m_next = value;
			}
		}

		// Token: 0x040001DF RID: 479
		private IFilter m_next;
	}
}
