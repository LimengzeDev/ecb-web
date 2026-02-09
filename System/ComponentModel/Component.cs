using System;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x02000529 RID: 1321
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DesignerCategory("Component")]
	public class Component : MarshalByRefObject, IComponent, IDisposable
	{
		// Token: 0x060031FA RID: 12794 RVA: 0x000DFE50 File Offset: 0x000DE050
		~Component()
		{
			this.Dispose(false);
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x060031FB RID: 12795 RVA: 0x000DFE80 File Offset: 0x000DE080
		protected virtual bool CanRaiseEvents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x060031FC RID: 12796 RVA: 0x000DFE83 File Offset: 0x000DE083
		internal bool CanRaiseEventsInternal
		{
			get
			{
				return this.CanRaiseEvents;
			}
		}

		// Token: 0x1400004A RID: 74
		// (add) Token: 0x060031FD RID: 12797 RVA: 0x000DFE8B File Offset: 0x000DE08B
		// (remove) Token: 0x060031FE RID: 12798 RVA: 0x000DFE9E File Offset: 0x000DE09E
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public event EventHandler Disposed
		{
			add
			{
				this.Events.AddHandler(Component.EventDisposed, value);
			}
			remove
			{
				this.Events.RemoveHandler(Component.EventDisposed, value);
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x060031FF RID: 12799 RVA: 0x000DFEB1 File Offset: 0x000DE0B1
		protected EventHandlerList Events
		{
			get
			{
				if (this.events == null)
				{
					this.events = new EventHandlerList(this);
				}
				return this.events;
			}
		}

		// Token: 0x17000C43 RID: 3139
		// (get) Token: 0x06003200 RID: 12800 RVA: 0x000DFECD File Offset: 0x000DE0CD
		// (set) Token: 0x06003201 RID: 12801 RVA: 0x000DFED5 File Offset: 0x000DE0D5
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual ISite Site
		{
			get
			{
				return this.site;
			}
			set
			{
				this.site = value;
			}
		}

		// Token: 0x06003202 RID: 12802 RVA: 0x000DFEDE File Offset: 0x000DE0DE
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003203 RID: 12803 RVA: 0x000DFEF0 File Offset: 0x000DE0F0
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				lock (this)
				{
					if (this.site != null && this.site.Container != null)
					{
						this.site.Container.Remove(this);
					}
					if (this.events != null)
					{
						EventHandler eventHandler = (EventHandler)this.events[Component.EventDisposed];
						if (eventHandler != null)
						{
							eventHandler(this, EventArgs.Empty);
						}
					}
				}
			}
		}

		// Token: 0x17000C44 RID: 3140
		// (get) Token: 0x06003204 RID: 12804 RVA: 0x000DFF7C File Offset: 0x000DE17C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IContainer Container
		{
			get
			{
				ISite site = this.site;
				if (site != null)
				{
					return site.Container;
				}
				return null;
			}
		}

		// Token: 0x06003205 RID: 12805 RVA: 0x000DFF9C File Offset: 0x000DE19C
		protected virtual object GetService(Type service)
		{
			ISite site = this.site;
			if (site != null)
			{
				return site.GetService(service);
			}
			return null;
		}

		// Token: 0x17000C45 RID: 3141
		// (get) Token: 0x06003206 RID: 12806 RVA: 0x000DFFBC File Offset: 0x000DE1BC
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		protected bool DesignMode
		{
			get
			{
				ISite site = this.site;
				return site != null && site.DesignMode;
			}
		}

		// Token: 0x06003207 RID: 12807 RVA: 0x000DFFDC File Offset: 0x000DE1DC
		public override string ToString()
		{
			ISite site = this.site;
			if (site != null)
			{
				return site.Name + " [" + base.GetType().FullName + "]";
			}
			return base.GetType().FullName;
		}

		// Token: 0x0400293D RID: 10557
		private static readonly object EventDisposed = new object();

		// Token: 0x0400293E RID: 10558
		private ISite site;

		// Token: 0x0400293F RID: 10559
		private EventHandlerList events;
	}
}
