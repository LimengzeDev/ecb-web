using System;
using System.Globalization;

namespace System.ComponentModel.Design
{
	// Token: 0x020001C4 RID: 452
	internal sealed class SiteNestedContainer : NestedContainer
	{
		// Token: 0x060010B2 RID: 4274 RVA: 0x0005D9D2 File Offset: 0x0005BBD2
		internal SiteNestedContainer(IComponent owner, string containerName, DesignerHost host) : base(owner)
		{
			this._containerName = containerName;
			this._host = host;
			this._safeToCallOwner = true;
		}

		// Token: 0x170003DA RID: 986
		// (get) Token: 0x060010B3 RID: 4275 RVA: 0x0005D9F0 File Offset: 0x0005BBF0
		protected override string OwnerName
		{
			get
			{
				string text = base.OwnerName;
				if (this._containerName != null && this._containerName.Length > 0)
				{
					text = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
					{
						text,
						this._containerName
					});
				}
				return text;
			}
		}

		// Token: 0x060010B4 RID: 4276 RVA: 0x0005DA40 File Offset: 0x0005BC40
		public override void Add(IComponent component, string name)
		{
			if (this._host.AddToContainerPreProcess(component, name, this))
			{
				base.Add(component, name);
				try
				{
					this._host.AddToContainerPostProcess(component, name, this);
				}
				catch (Exception ex)
				{
					if (ex != CheckoutException.Canceled)
					{
						this.Remove(component);
					}
					throw;
				}
			}
		}

		// Token: 0x060010B5 RID: 4277 RVA: 0x0005DA98 File Offset: 0x0005BC98
		protected override ISite CreateSite(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return new SiteNestedContainer.NestedSite(component, this._host, name, this);
		}

		// Token: 0x060010B6 RID: 4278 RVA: 0x0005DAB8 File Offset: 0x0005BCB8
		public override void Remove(IComponent component)
		{
			if (this._host.RemoveFromContainerPreProcess(component, this))
			{
				ISite site = component.Site;
				base.RemoveWithoutUnsiting(component);
				this._host.RemoveFromContainerPostProcess(component, this);
			}
		}

		// Token: 0x060010B7 RID: 4279 RVA: 0x0005DAF0 File Offset: 0x0005BCF0
		protected override object GetService(Type serviceType)
		{
			object service = base.GetService(serviceType);
			if (service != null)
			{
				return service;
			}
			if (serviceType == typeof(IServiceContainer))
			{
				if (this._services == null)
				{
					this._services = new ServiceContainer(this._host);
				}
				return this._services;
			}
			if (this._services != null)
			{
				return this._services.GetService(serviceType);
			}
			if (base.Owner.Site != null && this._safeToCallOwner)
			{
				try
				{
					this._safeToCallOwner = false;
					return base.Owner.Site.GetService(serviceType);
				}
				finally
				{
					this._safeToCallOwner = true;
				}
			}
			return null;
		}

		// Token: 0x060010B8 RID: 4280 RVA: 0x0005D8BD File Offset: 0x0005BABD
		internal object GetServiceInternal(Type serviceType)
		{
			return this.GetService(serviceType);
		}

		// Token: 0x04000991 RID: 2449
		private DesignerHost _host;

		// Token: 0x04000992 RID: 2450
		private IServiceContainer _services;

		// Token: 0x04000993 RID: 2451
		private string _containerName;

		// Token: 0x04000994 RID: 2452
		private bool _safeToCallOwner;

		// Token: 0x0200049A RID: 1178
		private sealed class NestedSite : DesignerHost.Site, INestedSite, ISite, IServiceProvider
		{
			// Token: 0x06002B70 RID: 11120 RVA: 0x001038D1 File Offset: 0x00101AD1
			internal NestedSite(IComponent component, DesignerHost host, string name, Container container) : base(component, host, name, container)
			{
				this._container = (container as SiteNestedContainer);
				this._name = name;
			}

			// Token: 0x17000928 RID: 2344
			// (get) Token: 0x06002B71 RID: 11121 RVA: 0x001038F4 File Offset: 0x00101AF4
			public string FullName
			{
				get
				{
					if (this._name != null)
					{
						string ownerName = this._container.OwnerName;
						string text = ((ISite)this).Name;
						if (ownerName != null)
						{
							text = string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
							{
								ownerName,
								text
							});
						}
						return text;
					}
					return this._name;
				}
			}

			// Token: 0x04001E23 RID: 7715
			private SiteNestedContainer _container;

			// Token: 0x04001E24 RID: 7716
			private string _name;
		}
	}
}
