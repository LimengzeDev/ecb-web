using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200054F RID: 1359
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public sealed class EventHandlerList : IDisposable
	{
		// Token: 0x06003326 RID: 13094 RVA: 0x000E2F85 File Offset: 0x000E1185
		public EventHandlerList()
		{
		}

		// Token: 0x06003327 RID: 13095 RVA: 0x000E2F8D File Offset: 0x000E118D
		internal EventHandlerList(Component parent)
		{
			this.parent = parent;
		}

		// Token: 0x17000C7D RID: 3197
		public Delegate this[object key]
		{
			get
			{
				EventHandlerList.ListEntry listEntry = null;
				if (this.parent == null || this.parent.CanRaiseEventsInternal)
				{
					listEntry = this.Find(key);
				}
				if (listEntry != null)
				{
					return listEntry.handler;
				}
				return null;
			}
			set
			{
				EventHandlerList.ListEntry listEntry = this.Find(key);
				if (listEntry != null)
				{
					listEntry.handler = value;
					return;
				}
				this.head = new EventHandlerList.ListEntry(key, value, this.head);
			}
		}

		// Token: 0x0600332A RID: 13098 RVA: 0x000E3008 File Offset: 0x000E1208
		public void AddHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry.handler = Delegate.Combine(listEntry.handler, value);
				return;
			}
			this.head = new EventHandlerList.ListEntry(key, value, this.head);
		}

		// Token: 0x0600332B RID: 13099 RVA: 0x000E3048 File Offset: 0x000E1248
		public void AddHandlers(EventHandlerList listToAddFrom)
		{
			for (EventHandlerList.ListEntry next = listToAddFrom.head; next != null; next = next.next)
			{
				this.AddHandler(next.key, next.handler);
			}
		}

		// Token: 0x0600332C RID: 13100 RVA: 0x000E307A File Offset: 0x000E127A
		public void Dispose()
		{
			this.head = null;
		}

		// Token: 0x0600332D RID: 13101 RVA: 0x000E3084 File Offset: 0x000E1284
		private EventHandlerList.ListEntry Find(object key)
		{
			EventHandlerList.ListEntry next = this.head;
			while (next != null && next.key != key)
			{
				next = next.next;
			}
			return next;
		}

		// Token: 0x0600332E RID: 13102 RVA: 0x000E30B0 File Offset: 0x000E12B0
		public void RemoveHandler(object key, Delegate value)
		{
			EventHandlerList.ListEntry listEntry = this.Find(key);
			if (listEntry != null)
			{
				listEntry.handler = Delegate.Remove(listEntry.handler, value);
			}
		}

		// Token: 0x04002995 RID: 10645
		private EventHandlerList.ListEntry head;

		// Token: 0x04002996 RID: 10646
		private Component parent;

		// Token: 0x02000890 RID: 2192
		private sealed class ListEntry
		{
			// Token: 0x0600456E RID: 17774 RVA: 0x001220A9 File Offset: 0x001202A9
			public ListEntry(object key, Delegate handler, EventHandlerList.ListEntry next)
			{
				this.next = next;
				this.key = key;
				this.handler = handler;
			}

			// Token: 0x040037A8 RID: 14248
			internal EventHandlerList.ListEntry next;

			// Token: 0x040037A9 RID: 14249
			internal object key;

			// Token: 0x040037AA RID: 14250
			internal Delegate handler;
		}
	}
}
