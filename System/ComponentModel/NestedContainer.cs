using System;
using System.Globalization;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x02000591 RID: 1425
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class NestedContainer : Container, INestedContainer, IContainer, IDisposable
	{
		// Token: 0x060034F4 RID: 13556 RVA: 0x000E6BED File Offset: 0x000E4DED
		public NestedContainer(IComponent owner)
		{
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this._owner = owner;
			this._owner.Disposed += this.OnOwnerDisposed;
		}

		// Token: 0x17000CED RID: 3309
		// (get) Token: 0x060034F5 RID: 13557 RVA: 0x000E6C21 File Offset: 0x000E4E21
		public IComponent Owner
		{
			get
			{
				return this._owner;
			}
		}

		// Token: 0x17000CEE RID: 3310
		// (get) Token: 0x060034F6 RID: 13558 RVA: 0x000E6C2C File Offset: 0x000E4E2C
		protected virtual string OwnerName
		{
			get
			{
				string result = null;
				if (this._owner != null && this._owner.Site != null)
				{
					INestedSite nestedSite = this._owner.Site as INestedSite;
					if (nestedSite != null)
					{
						result = nestedSite.FullName;
					}
					else
					{
						result = this._owner.Site.Name;
					}
				}
				return result;
			}
		}

		// Token: 0x060034F7 RID: 13559 RVA: 0x000E6C7F File Offset: 0x000E4E7F
		protected override ISite CreateSite(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			return new NestedContainer.Site(component, this, name);
		}

		// Token: 0x060034F8 RID: 13560 RVA: 0x000E6C97 File Offset: 0x000E4E97
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this._owner.Disposed -= this.OnOwnerDisposed;
			}
			base.Dispose(disposing);
		}

		// Token: 0x060034F9 RID: 13561 RVA: 0x000E6CBA File Offset: 0x000E4EBA
		protected override object GetService(Type service)
		{
			if (service == typeof(INestedContainer))
			{
				return this;
			}
			return base.GetService(service);
		}

		// Token: 0x060034FA RID: 13562 RVA: 0x000E6CD7 File Offset: 0x000E4ED7
		private void OnOwnerDisposed(object sender, EventArgs e)
		{
			base.Dispose();
		}

		// Token: 0x04002A14 RID: 10772
		private IComponent _owner;

		// Token: 0x02000896 RID: 2198
		private class Site : INestedSite, ISite, IServiceProvider
		{
			// Token: 0x0600457A RID: 17786 RVA: 0x00122322 File Offset: 0x00120522
			internal Site(IComponent component, NestedContainer container, string name)
			{
				this.component = component;
				this.container = container;
				this.name = name;
			}

			// Token: 0x17000FB4 RID: 4020
			// (get) Token: 0x0600457B RID: 17787 RVA: 0x0012233F File Offset: 0x0012053F
			public IComponent Component
			{
				get
				{
					return this.component;
				}
			}

			// Token: 0x17000FB5 RID: 4021
			// (get) Token: 0x0600457C RID: 17788 RVA: 0x00122347 File Offset: 0x00120547
			public IContainer Container
			{
				get
				{
					return this.container;
				}
			}

			// Token: 0x0600457D RID: 17789 RVA: 0x0012234F File Offset: 0x0012054F
			public object GetService(Type service)
			{
				if (!(service == typeof(ISite)))
				{
					return this.container.GetService(service);
				}
				return this;
			}

			// Token: 0x17000FB6 RID: 4022
			// (get) Token: 0x0600457E RID: 17790 RVA: 0x00122374 File Offset: 0x00120574
			public bool DesignMode
			{
				get
				{
					IComponent owner = this.container.Owner;
					return owner != null && owner.Site != null && owner.Site.DesignMode;
				}
			}

			// Token: 0x17000FB7 RID: 4023
			// (get) Token: 0x0600457F RID: 17791 RVA: 0x001223A8 File Offset: 0x001205A8
			public string FullName
			{
				get
				{
					if (this.name != null)
					{
						string ownerName = this.container.OwnerName;
						string text = this.name;
						if (ownerName != null)
						{
							text = string.Format(CultureInfo.InvariantCulture, "{0}.{1}", new object[]
							{
								ownerName,
								text
							});
						}
						return text;
					}
					return this.name;
				}
			}

			// Token: 0x17000FB8 RID: 4024
			// (get) Token: 0x06004580 RID: 17792 RVA: 0x001223F9 File Offset: 0x001205F9
			// (set) Token: 0x06004581 RID: 17793 RVA: 0x00122401 File Offset: 0x00120601
			public string Name
			{
				get
				{
					return this.name;
				}
				set
				{
					if (value == null || this.name == null || !value.Equals(this.name))
					{
						this.container.ValidateName(this.component, value);
						this.name = value;
					}
				}
			}

			// Token: 0x040037C2 RID: 14274
			private IComponent component;

			// Token: 0x040037C3 RID: 14275
			private NestedContainer container;

			// Token: 0x040037C4 RID: 14276
			private string name;
		}
	}
}
