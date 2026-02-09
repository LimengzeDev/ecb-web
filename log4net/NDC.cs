using System;
using System.Collections;
using log4net.Util;

namespace log4net
{
	// Token: 0x020000B9 RID: 185
	public sealed class NDC
	{
		// Token: 0x06000545 RID: 1349 RVA: 0x00015105 File Offset: 0x00014105
		private NDC()
		{
		}

		// Token: 0x1700011D RID: 285
		// (get) Token: 0x06000546 RID: 1350 RVA: 0x00015110 File Offset: 0x00014110
		public static int Depth
		{
			get
			{
				return ThreadContext.Stacks["NDC"].Count;
			}
		}

		// Token: 0x06000547 RID: 1351 RVA: 0x00015136 File Offset: 0x00014136
		public static void Clear()
		{
			ThreadContext.Stacks["NDC"].Clear();
		}

		// Token: 0x06000548 RID: 1352 RVA: 0x00015150 File Offset: 0x00014150
		public static Stack CloneStack()
		{
			return ThreadContext.Stacks["NDC"].InternalStack;
		}

		// Token: 0x06000549 RID: 1353 RVA: 0x00015176 File Offset: 0x00014176
		public static void Inherit(Stack stack)
		{
			ThreadContext.Stacks["NDC"].InternalStack = stack;
		}

		// Token: 0x0600054A RID: 1354 RVA: 0x00015190 File Offset: 0x00014190
		public static string Pop()
		{
			return ThreadContext.Stacks["NDC"].Pop();
		}

		// Token: 0x0600054B RID: 1355 RVA: 0x000151B8 File Offset: 0x000141B8
		public static IDisposable Push(string message)
		{
			return ThreadContext.Stacks["NDC"].Push(message);
		}

		// Token: 0x0600054C RID: 1356 RVA: 0x000151DF File Offset: 0x000141DF
		public static void Remove()
		{
		}

		// Token: 0x0600054D RID: 1357 RVA: 0x000151E4 File Offset: 0x000141E4
		public static void SetMaxDepth(int maxDepth)
		{
			if (maxDepth >= 0)
			{
				ThreadContextStack threadContextStack = ThreadContext.Stacks["NDC"];
				if (maxDepth == 0)
				{
					threadContextStack.Clear();
				}
				else
				{
					while (threadContextStack.Count > maxDepth)
					{
						threadContextStack.Pop();
					}
				}
			}
		}
	}
}
