using System;
using log4net.Util;

namespace log4net
{
	// Token: 0x020000DC RID: 220
	public sealed class ThreadContext
	{
		// Token: 0x0600067F RID: 1663 RVA: 0x0001A0DD File Offset: 0x000190DD
		private ThreadContext()
		{
		}

		// Token: 0x1700015A RID: 346
		// (get) Token: 0x06000680 RID: 1664 RVA: 0x0001A0E8 File Offset: 0x000190E8
		public static ThreadContextProperties Properties
		{
			get
			{
				return ThreadContext.s_properties;
			}
		}

		// Token: 0x1700015B RID: 347
		// (get) Token: 0x06000681 RID: 1665 RVA: 0x0001A100 File Offset: 0x00019100
		public static ThreadContextStacks Stacks
		{
			get
			{
				return ThreadContext.s_stacks;
			}
		}

		// Token: 0x0400028B RID: 651
		private static readonly ThreadContextProperties s_properties = new ThreadContextProperties();

		// Token: 0x0400028C RID: 652
		private static readonly ThreadContextStacks s_stacks = new ThreadContextStacks(ThreadContext.s_properties);
	}
}
