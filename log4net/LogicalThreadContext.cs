using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x020000B6 RID: 182
	public sealed class LogicalThreadContext
	{
		// Token: 0x06000515 RID: 1301 RVA: 0x00014C47 File Offset: 0x00013C47
		private LogicalThreadContext()
		{
		}

		// Token: 0x1700011B RID: 283
		// (get) Token: 0x06000516 RID: 1302 RVA: 0x00014C54 File Offset: 0x00013C54
		public static LogicalThreadContextProperties Properties
		{
			get
			{
				return LogicalThreadContext.s_properties;
			}
		}

		// Token: 0x1700011C RID: 284
		// (get) Token: 0x06000517 RID: 1303 RVA: 0x00014C6C File Offset: 0x00013C6C
		public static ThreadContextStacks Stacks
		{
			get
			{
				return LogicalThreadContext.s_stacks;
			}
		}

		// Token: 0x04000233 RID: 563
		private static readonly LogicalThreadContextProperties s_properties = new LogicalThreadContextProperties();

		// Token: 0x04000234 RID: 564
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(LogicalThreadContext.s_properties);
	}
}
