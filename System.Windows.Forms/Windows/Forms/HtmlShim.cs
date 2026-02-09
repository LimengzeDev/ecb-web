using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000273 RID: 627
	internal abstract class HtmlShim : IDisposable
	{
		// Token: 0x060025DC RID: 9692 RVA: 0x000B4D54 File Offset: 0x000B2F54
		~HtmlShim()
		{
			this.Dispose(false);
		}

		// Token: 0x17000931 RID: 2353
		// (get) Token: 0x060025DD RID: 9693 RVA: 0x000B4D84 File Offset: 0x000B2F84
		private EventHandlerList Events
		{
			get
			{
				if (this.events == null)
				{
					this.events = new EventHandlerList();
				}
				return this.events;
			}
		}

		// Token: 0x060025DE RID: 9694
		public abstract void AttachEventHandler(string eventName, EventHandler eventHandler);

		// Token: 0x060025DF RID: 9695 RVA: 0x000B4D9F File Offset: 0x000B2F9F
		public void AddHandler(object key, Delegate value)
		{
			this.eventCount++;
			this.Events.AddHandler(key, value);
			this.OnEventHandlerAdded();
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000B4DC4 File Offset: 0x000B2FC4
		protected HtmlToClrEventProxy AddEventProxy(string eventName, EventHandler eventHandler)
		{
			if (this.attachedEventList == null)
			{
				this.attachedEventList = new Dictionary<EventHandler, HtmlToClrEventProxy>();
			}
			HtmlToClrEventProxy htmlToClrEventProxy = new HtmlToClrEventProxy(this, eventName, eventHandler);
			this.attachedEventList[eventHandler] = htmlToClrEventProxy;
			return htmlToClrEventProxy;
		}

		// Token: 0x17000932 RID: 2354
		// (get) Token: 0x060025E1 RID: 9697
		public abstract UnsafeNativeMethods.IHTMLWindow2 AssociatedWindow { get; }

		// Token: 0x060025E2 RID: 9698
		public abstract void ConnectToEvents();

		// Token: 0x060025E3 RID: 9699
		public abstract void DetachEventHandler(string eventName, EventHandler eventHandler);

		// Token: 0x060025E4 RID: 9700 RVA: 0x000B4DFC File Offset: 0x000B2FFC
		public virtual void DisconnectFromEvents()
		{
			if (this.attachedEventList != null)
			{
				EventHandler[] array = new EventHandler[this.attachedEventList.Count];
				this.attachedEventList.Keys.CopyTo(array, 0);
				foreach (EventHandler eventHandler in array)
				{
					HtmlToClrEventProxy htmlToClrEventProxy = this.attachedEventList[eventHandler];
					this.DetachEventHandler(htmlToClrEventProxy.EventName, eventHandler);
				}
			}
		}

		// Token: 0x060025E5 RID: 9701
		protected abstract object GetEventSender();

		// Token: 0x060025E6 RID: 9702 RVA: 0x000B4E64 File Offset: 0x000B3064
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060025E7 RID: 9703 RVA: 0x000B4E73 File Offset: 0x000B3073
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.DisconnectFromEvents();
				if (this.events != null)
				{
					this.events.Dispose();
					this.events = null;
				}
			}
		}

		// Token: 0x060025E8 RID: 9704 RVA: 0x000B4E98 File Offset: 0x000B3098
		public void FireEvent(object key, EventArgs e)
		{
			Delegate @delegate = this.Events[key];
			if (@delegate != null)
			{
				try
				{
					@delegate.DynamicInvoke(new object[]
					{
						this.GetEventSender(),
						e
					});
				}
				catch (Exception t)
				{
					if (NativeWindow.WndProcShouldBeDebuggable)
					{
						throw;
					}
					Application.OnThreadException(t);
				}
			}
		}

		// Token: 0x060025E9 RID: 9705 RVA: 0x000B4EF4 File Offset: 0x000B30F4
		protected virtual void OnEventHandlerAdded()
		{
			this.ConnectToEvents();
		}

		// Token: 0x060025EA RID: 9706 RVA: 0x000B4EFC File Offset: 0x000B30FC
		protected virtual void OnEventHandlerRemoved()
		{
			if (this.eventCount <= 0)
			{
				this.DisconnectFromEvents();
				this.eventCount = 0;
			}
		}

		// Token: 0x060025EB RID: 9707 RVA: 0x000B4F14 File Offset: 0x000B3114
		public void RemoveHandler(object key, Delegate value)
		{
			this.eventCount--;
			this.Events.RemoveHandler(key, value);
			this.OnEventHandlerRemoved();
		}

		// Token: 0x060025EC RID: 9708 RVA: 0x000B4F38 File Offset: 0x000B3138
		protected HtmlToClrEventProxy RemoveEventProxy(EventHandler eventHandler)
		{
			if (this.attachedEventList == null)
			{
				return null;
			}
			if (this.attachedEventList.ContainsKey(eventHandler))
			{
				HtmlToClrEventProxy result = this.attachedEventList[eventHandler];
				this.attachedEventList.Remove(eventHandler);
				return result;
			}
			return null;
		}

		// Token: 0x04001024 RID: 4132
		private EventHandlerList events;

		// Token: 0x04001025 RID: 4133
		private int eventCount;

		// Token: 0x04001026 RID: 4134
		private Dictionary<EventHandler, HtmlToClrEventProxy> attachedEventList;
	}
}
