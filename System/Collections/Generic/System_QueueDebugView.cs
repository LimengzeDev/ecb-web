using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BC RID: 956
	internal sealed class System_QueueDebugView<T>
	{
		// Token: 0x06002407 RID: 9223 RVA: 0x000A8D98 File Offset: 0x000A6F98
		public System_QueueDebugView(Queue<T> queue)
		{
			if (queue == null)
			{
				throw new ArgumentNullException("queue");
			}
			this.queue = queue;
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x06002408 RID: 9224 RVA: 0x000A8DB5 File Offset: 0x000A6FB5
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.queue.ToArray();
			}
		}

		// Token: 0x04001FE0 RID: 8160
		private Queue<T> queue;
	}
}
