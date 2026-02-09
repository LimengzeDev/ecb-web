using System;
using System.ComponentModel.Design;
using System.Runtime.InteropServices;

namespace System.ComponentModel
{
	// Token: 0x0200058B RID: 1419
	[ComVisible(true)]
	[Designer("System.Windows.Forms.Design.ComponentDocumentDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(IRootDesigner))]
	[DesignerCategory("Component")]
	[TypeConverter(typeof(ComponentConverter))]
	public class MarshalByValueComponent : IComponent, IDisposable, IServiceProvider
	{
		// Token: 0x06003454 RID: 13396 RVA: 0x000E441C File Offset: 0x000E261C
		~MarshalByValueComponent()
		{
			this.Dispose(false);
		}

		// Token: 0x14000051 RID: 81
		// (add) Token: 0x06003455 RID: 13397 RVA: 0x000E444C File Offset: 0x000E264C
		// (remove) Token: 0x06003456 RID: 13398 RVA: 0x000E445F File Offset: 0x000E265F
		public event EventHandler Disposed
		{
			add
			{
				this.Events.AddHandler(MarshalByValueComponent.EventDisposed, value);
			}
			remove
			{
				this.Events.RemoveHandler(MarshalByValueComponent.EventDisposed, value);
			}
		}

		// Token: 0x17000CC8 RID: 3272
		// (get) Token: 0x06003457 RID: 13399 RVA: 0x000E4472 File Offset: 0x000E2672
		protected EventHandlerList Events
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

		// Token: 0x17000CC9 RID: 3273
		// (get) Token: 0x06003458 RID: 13400 RVA: 0x000E448D File Offset: 0x000E268D
		// (set) Token: 0x06003459 RID: 13401 RVA: 0x000E4495 File Offset: 0x000E2695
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

		// Token: 0x0600345A RID: 13402 RVA: 0x000E449E File Offset: 0x000E269E
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600345B RID: 13403 RVA: 0x000E44B0 File Offset: 0x000E26B0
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
						EventHandler eventHandler = (EventHandler)this.events[MarshalByValueComponent.EventDisposed];
						if (eventHandler != null)
						{
							eventHandler(this, EventArgs.Empty);
						}
					}
				}
			}
		}

		// Token: 0x17000CCA RID: 3274
		// (get) Token: 0x0600345C RID: 13404 RVA: 0x000E453C File Offset: 0x000E273C
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual IContainer Container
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

		// Token: 0x0600345D RID: 13405 RVA: 0x000E455B File Offset: 0x000E275B
		public virtual object GetService(Type service)
		{
			if (this.site != null)
			{
				return this.site.GetService(service);
			}
			return null;
		}

		// Token: 0x17000CCB RID: 3275
		// (get) Token: 0x0600345E RID: 13406 RVA: 0x000E4574 File Offset: 0x000E2774
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public virtual bool DesignMode
		{
			get
			{
				ISite site = this.site;
				return site != null && site.DesignMode;
			}
		}

		// Token: 0x0600345F RID: 13407 RVA: 0x000E4594 File Offset: 0x000E2794
		public override string ToString()
		{
			ISite site = this.site;
			if (site != null)
			{
				return site.Name + " [" + base.GetType().FullName + "]";
			}
			return base.GetType().FullName;
		}

		// Token: 0x040029D4 RID: 10708
		private static readonly object EventDisposed = new object();

		// Token: 0x040029D5 RID: 10709
		private ISite site;

		// Token: 0x040029D6 RID: 10710
		private EventHandlerList events;
	}
}
