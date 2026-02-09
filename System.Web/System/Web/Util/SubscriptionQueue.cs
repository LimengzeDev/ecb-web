using System;
using System.Collections.Generic;

namespace System.Web.Util
{
	// Token: 0x020001D8 RID: 472
	internal struct SubscriptionQueue<T>
	{
		// Token: 0x1700070A RID: 1802
		// (get) Token: 0x06001797 RID: 6039 RVA: 0x00049F1F File Offset: 0x0004811F
		public bool IsEmpty
		{
			get
			{
				return this._list == null || this._list.Count == 0;
			}
		}

		// Token: 0x06001798 RID: 6040 RVA: 0x00049F3C File Offset: 0x0004813C
		public ISubscriptionToken Enqueue(T value)
		{
			if (this._list == null)
			{
				this._list = new LinkedList<T>();
			}
			LinkedListNode<T> node = this._list.AddLast(value);
			return new SubscriptionQueue<T>.SubscriptionToken(node);
		}

		// Token: 0x06001799 RID: 6041 RVA: 0x00049F70 File Offset: 0x00048170
		public void FireAndComplete(Action<T> action)
		{
			try
			{
				T obj;
				while (this.TryDequeue(out obj))
				{
					action(obj);
				}
			}
			finally
			{
				this._list = null;
			}
		}

		// Token: 0x0600179A RID: 6042 RVA: 0x00049FAC File Offset: 0x000481AC
		private bool TryDequeue(out T result)
		{
			if (this._list != null && this._list.First != null)
			{
				LinkedListNode<T> first = this._list.First;
				this._list.RemoveFirst();
				result = first.Value;
				first.Value = default(T);
				return true;
			}
			result = default(T);
			return false;
		}

		// Token: 0x0400171C RID: 5916
		private LinkedList<T> _list;

		// Token: 0x0200093B RID: 2363
		private sealed class SubscriptionToken : ISubscriptionToken
		{
			// Token: 0x0600696A RID: 26986 RVA: 0x001771C0 File Offset: 0x001753C0
			public SubscriptionToken(LinkedListNode<T> node)
			{
				this._node = node;
			}

			// Token: 0x17001D20 RID: 7456
			// (get) Token: 0x0600696B RID: 26987 RVA: 0x001771CF File Offset: 0x001753CF
			public bool IsActive
			{
				get
				{
					return this._node.List != null;
				}
			}

			// Token: 0x0600696C RID: 26988 RVA: 0x001771E0 File Offset: 0x001753E0
			public void Unsubscribe()
			{
				if (this.IsActive)
				{
					this._node.List.Remove(this._node);
					this._node.Value = default(T);
				}
			}

			// Token: 0x0400379B RID: 14235
			private readonly LinkedListNode<T> _node;
		}
	}
}
