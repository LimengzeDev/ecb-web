using System;
using System.Collections;

namespace System.Net
{
	// Token: 0x020000CE RID: 206
	internal sealed class InterlockedStack
	{
		// Token: 0x060006DE RID: 1758 RVA: 0x00025F45 File Offset: 0x00024145
		internal InterlockedStack()
		{
		}

		// Token: 0x060006DF RID: 1759 RVA: 0x00025F58 File Offset: 0x00024158
		internal void Push(object pooledStream)
		{
			if (pooledStream == null)
			{
				throw new ArgumentNullException("pooledStream");
			}
			object syncRoot = this._stack.SyncRoot;
			lock (syncRoot)
			{
				this._stack.Push(pooledStream);
				this._count = this._stack.Count;
			}
		}

		// Token: 0x060006E0 RID: 1760 RVA: 0x00025FC4 File Offset: 0x000241C4
		internal object Pop()
		{
			object syncRoot = this._stack.SyncRoot;
			object result;
			lock (syncRoot)
			{
				object obj = null;
				if (0 < this._stack.Count)
				{
					obj = this._stack.Pop();
					this._count = this._stack.Count;
				}
				result = obj;
			}
			return result;
		}

		// Token: 0x04000CAC RID: 3244
		private readonly Stack _stack = new Stack();

		// Token: 0x04000CAD RID: 3245
		private int _count;
	}
}
