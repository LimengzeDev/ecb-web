using System;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002DF RID: 735
	public sealed class EventHandlerService : IEventHandlerService
	{
		// Token: 0x06001D77 RID: 7543 RVA: 0x000B1E83 File Offset: 0x000B0083
		public EventHandlerService(Control focusWnd)
		{
			this.focusWnd = focusWnd;
		}

		// Token: 0x1400004D RID: 77
		// (add) Token: 0x06001D78 RID: 7544 RVA: 0x000B1E92 File Offset: 0x000B0092
		// (remove) Token: 0x06001D79 RID: 7545 RVA: 0x000B1EAB File Offset: 0x000B00AB
		public event EventHandler EventHandlerChanged
		{
			add
			{
				this.changedEvent = (EventHandler)Delegate.Combine(this.changedEvent, value);
			}
			remove
			{
				this.changedEvent = (EventHandler)Delegate.Remove(this.changedEvent, value);
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001D7A RID: 7546 RVA: 0x000B1EC4 File Offset: 0x000B00C4
		public Control FocusWindow
		{
			get
			{
				return this.focusWnd;
			}
		}

		// Token: 0x06001D7B RID: 7547 RVA: 0x000B1ECC File Offset: 0x000B00CC
		public object GetHandler(Type handlerType)
		{
			if (handlerType == this.lastHandlerType)
			{
				return this.lastHandler;
			}
			for (EventHandlerService.HandlerEntry next = this.handlerHead; next != null; next = next.next)
			{
				if (next.handler != null && handlerType.IsInstanceOfType(next.handler))
				{
					this.lastHandlerType = handlerType;
					this.lastHandler = next.handler;
					return next.handler;
				}
			}
			return null;
		}

		// Token: 0x06001D7C RID: 7548 RVA: 0x000B1F32 File Offset: 0x000B0132
		private void OnEventHandlerChanged(EventArgs e)
		{
			if (this.changedEvent != null)
			{
				this.changedEvent(this, e);
			}
		}

		// Token: 0x06001D7D RID: 7549 RVA: 0x000B1F4C File Offset: 0x000B014C
		public void PopHandler(object handler)
		{
			for (EventHandlerService.HandlerEntry next = this.handlerHead; next != null; next = next.next)
			{
				if (next.handler == handler)
				{
					this.handlerHead = next.next;
					this.lastHandler = null;
					this.lastHandlerType = null;
					this.OnEventHandlerChanged(EventArgs.Empty);
					return;
				}
			}
		}

		// Token: 0x06001D7E RID: 7550 RVA: 0x000B1F9B File Offset: 0x000B019B
		public void PushHandler(object handler)
		{
			this.handlerHead = new EventHandlerService.HandlerEntry(handler, this.handlerHead);
			this.lastHandlerType = handler.GetType();
			this.lastHandler = this.handlerHead.handler;
			this.OnEventHandlerChanged(EventArgs.Empty);
		}

		// Token: 0x0400176F RID: 5999
		private object lastHandler;

		// Token: 0x04001770 RID: 6000
		private Type lastHandlerType;

		// Token: 0x04001771 RID: 6001
		private EventHandlerService.HandlerEntry handlerHead;

		// Token: 0x04001772 RID: 6002
		private EventHandler changedEvent;

		// Token: 0x04001773 RID: 6003
		private readonly Control focusWnd;

		// Token: 0x02000571 RID: 1393
		private sealed class HandlerEntry
		{
			// Token: 0x060031E8 RID: 12776 RVA: 0x0010F75F File Offset: 0x0010D95F
			public HandlerEntry(object handler, EventHandlerService.HandlerEntry next)
			{
				this.handler = handler;
				this.next = next;
			}

			// Token: 0x04002162 RID: 8546
			public object handler;

			// Token: 0x04002163 RID: 8547
			public EventHandlerService.HandlerEntry next;
		}
	}
}
