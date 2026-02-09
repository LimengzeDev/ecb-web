using System;
using System.Diagnostics;

namespace System.Collections.Generic
{
	// Token: 0x020003BD RID: 957
	internal sealed class System_StackDebugView<T>
	{
		// Token: 0x06002409 RID: 9225 RVA: 0x000A8DC2 File Offset: 0x000A6FC2
		public System_StackDebugView(Stack<T> stack)
		{
			if (stack == null)
			{
				throw new ArgumentNullException("stack");
			}
			this.stack = stack;
		}

		// Token: 0x17000914 RID: 2324
		// (get) Token: 0x0600240A RID: 9226 RVA: 0x000A8DDF File Offset: 0x000A6FDF
		[DebuggerBrowsable(DebuggerBrowsableState.RootHidden)]
		public T[] Items
		{
			get
			{
				return this.stack.ToArray();
			}
		}

		// Token: 0x04001FE1 RID: 8161
		private Stack<T> stack;
	}
}
