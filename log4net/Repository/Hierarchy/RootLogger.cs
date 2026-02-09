using System;
using log4net.Core;
using log4net.Util;

namespace log4net.Repository.Hierarchy
{
	// Token: 0x020000D6 RID: 214
	public class RootLogger : Logger
	{
		// Token: 0x0600065C RID: 1628 RVA: 0x000183CF File Offset: 0x000173CF
		public RootLogger(Level level) : base("root")
		{
			this.Level = level;
		}

		// Token: 0x17000157 RID: 343
		// (get) Token: 0x0600065D RID: 1629 RVA: 0x000183E8 File Offset: 0x000173E8
		public override Level EffectiveLevel
		{
			get
			{
				return base.Level;
			}
		}

		// Token: 0x17000158 RID: 344
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x00018400 File Offset: 0x00017400
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x00018418 File Offset: 0x00017418
		public override Level Level
		{
			get
			{
				return base.Level;
			}
			set
			{
				if (value == null)
				{
					LogLog.Error(RootLogger.declaringType, "You have tried to set a null level to root.", new LogException());
				}
				else
				{
					base.Level = value;
				}
			}
		}

		// Token: 0x0400026D RID: 621
		private static readonly Type declaringType = typeof(RootLogger);
	}
}
