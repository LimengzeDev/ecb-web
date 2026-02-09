using System;
using System.Security.Permissions;

namespace System.ComponentModel
{
	// Token: 0x0200052D RID: 1325
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class Container : IContainer, IDisposable
	{
		// Token: 0x06003217 RID: 12823 RVA: 0x000E04E4 File Offset: 0x000DE6E4
		~Container()
		{
			this.Dispose(false);
		}

		// Token: 0x06003218 RID: 12824 RVA: 0x000E0514 File Offset: 0x000DE714
		public virtual void Add(IComponent component)
		{
			this.Add(component, null);
		}

		// Token: 0x06003219 RID: 12825 RVA: 0x000E0520 File Offset: 0x000DE720
		public virtual void Add(IComponent component, string name)
		{
			object obj = this.syncObj;
			lock (obj)
			{
				if (component != null)
				{
					ISite site = component.Site;
					if (site == null || site.Container != this)
					{
						if (this.sites == null)
						{
							this.sites = new ISite[4];
						}
						else
						{
							this.ValidateName(component, name);
							if (this.sites.Length == this.siteCount)
							{
								ISite[] destinationArray = new ISite[this.siteCount * 2];
								Array.Copy(this.sites, 0, destinationArray, 0, this.siteCount);
								this.sites = destinationArray;
							}
						}
						if (site != null)
						{
							site.Container.Remove(component);
						}
						ISite site2 = this.CreateSite(component, name);
						ISite[] array = this.sites;
						int num = this.siteCount;
						this.siteCount = num + 1;
						array[num] = site2;
						component.Site = site2;
						this.components = null;
					}
				}
			}
		}

		// Token: 0x0600321A RID: 12826 RVA: 0x000E0618 File Offset: 0x000DE818
		protected virtual ISite CreateSite(IComponent component, string name)
		{
			return new Container.Site(component, this, name);
		}

		// Token: 0x0600321B RID: 12827 RVA: 0x000E0622 File Offset: 0x000DE822
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x0600321C RID: 12828 RVA: 0x000E0634 File Offset: 0x000DE834
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				object obj = this.syncObj;
				lock (obj)
				{
					while (this.siteCount > 0)
					{
						ISite[] array = this.sites;
						int num = this.siteCount - 1;
						this.siteCount = num;
						ISite site = array[num];
						site.Component.Site = null;
						site.Component.Dispose();
					}
					this.sites = null;
					this.components = null;
				}
			}
		}

		// Token: 0x0600321D RID: 12829 RVA: 0x000E06BC File Offset: 0x000DE8BC
		protected virtual object GetService(Type service)
		{
			if (!(service == typeof(IContainer)))
			{
				return null;
			}
			return this;
		}

		// Token: 0x17000C49 RID: 3145
		// (get) Token: 0x0600321E RID: 12830 RVA: 0x000E06D4 File Offset: 0x000DE8D4
		public virtual ComponentCollection Components
		{
			get
			{
				object obj = this.syncObj;
				ComponentCollection result;
				lock (obj)
				{
					if (this.components == null)
					{
						IComponent[] array = new IComponent[this.siteCount];
						for (int i = 0; i < this.siteCount; i++)
						{
							array[i] = this.sites[i].Component;
						}
						this.components = new ComponentCollection(array);
						if (this.filter == null && this.checkedFilter)
						{
							this.checkedFilter = false;
						}
					}
					if (!this.checkedFilter)
					{
						this.filter = (this.GetService(typeof(ContainerFilterService)) as ContainerFilterService);
						this.checkedFilter = true;
					}
					if (this.filter != null)
					{
						ComponentCollection componentCollection = this.filter.FilterComponents(this.components);
						if (componentCollection != null)
						{
							this.components = componentCollection;
						}
					}
					result = this.components;
				}
				return result;
			}
		}

		// Token: 0x0600321F RID: 12831 RVA: 0x000E07C4 File Offset: 0x000DE9C4
		public virtual void Remove(IComponent component)
		{
			this.Remove(component, false);
		}

		// Token: 0x06003220 RID: 12832 RVA: 0x000E07D0 File Offset: 0x000DE9D0
		private void Remove(IComponent component, bool preserveSite)
		{
			object obj = this.syncObj;
			lock (obj)
			{
				if (component != null)
				{
					ISite site = component.Site;
					if (site != null && site.Container == this)
					{
						if (!preserveSite)
						{
							component.Site = null;
						}
						for (int i = 0; i < this.siteCount; i++)
						{
							if (this.sites[i] == site)
							{
								this.siteCount--;
								Array.Copy(this.sites, i + 1, this.sites, i, this.siteCount - i);
								this.sites[this.siteCount] = null;
								this.components = null;
								break;
							}
						}
					}
				}
			}
		}

		// Token: 0x06003221 RID: 12833 RVA: 0x000E0890 File Offset: 0x000DEA90
		protected void RemoveWithoutUnsiting(IComponent component)
		{
			this.Remove(component, true);
		}

		// Token: 0x06003222 RID: 12834 RVA: 0x000E089C File Offset: 0x000DEA9C
		protected virtual void ValidateName(IComponent component, string name)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (name != null)
			{
				for (int i = 0; i < Math.Min(this.siteCount, this.sites.Length); i++)
				{
					ISite site = this.sites[i];
					if (site != null && site.Name != null && string.Equals(site.Name, name, StringComparison.OrdinalIgnoreCase) && site.Component != component)
					{
						InheritanceAttribute inheritanceAttribute = (InheritanceAttribute)TypeDescriptor.GetAttributes(site.Component)[typeof(InheritanceAttribute)];
						if (inheritanceAttribute.InheritanceLevel != InheritanceLevel.InheritedReadOnly)
						{
							throw new ArgumentException(SR.GetString("DuplicateComponentName", new object[]
							{
								name
							}));
						}
					}
				}
			}
		}

		// Token: 0x04002942 RID: 10562
		private ISite[] sites;

		// Token: 0x04002943 RID: 10563
		private int siteCount;

		// Token: 0x04002944 RID: 10564
		private ComponentCollection components;

		// Token: 0x04002945 RID: 10565
		private ContainerFilterService filter;

		// Token: 0x04002946 RID: 10566
		private bool checkedFilter;

		// Token: 0x04002947 RID: 10567
		private object syncObj = new object();

		// Token: 0x0200088D RID: 2189
		private class Site : ISite, IServiceProvider
		{
			// Token: 0x06004563 RID: 17763 RVA: 0x00120E48 File Offset: 0x0011F048
			internal Site(IComponent component, Container container, string name)
			{
				this.component = component;
				this.container = container;
				this.name = name;
			}

			// Token: 0x17000FAF RID: 4015
			// (get) Token: 0x06004564 RID: 17764 RVA: 0x00120E65 File Offset: 0x0011F065
			public IComponent Component
			{
				get
				{
					return this.component;
				}
			}

			// Token: 0x17000FB0 RID: 4016
			// (get) Token: 0x06004565 RID: 17765 RVA: 0x00120E6D File Offset: 0x0011F06D
			public IContainer Container
			{
				get
				{
					return this.container;
				}
			}

			// Token: 0x06004566 RID: 17766 RVA: 0x00120E75 File Offset: 0x0011F075
			public object GetService(Type service)
			{
				if (!(service == typeof(ISite)))
				{
					return this.container.GetService(service);
				}
				return this;
			}

			// Token: 0x17000FB1 RID: 4017
			// (get) Token: 0x06004567 RID: 17767 RVA: 0x00120E97 File Offset: 0x0011F097
			public bool DesignMode
			{
				get
				{
					return false;
				}
			}

			// Token: 0x17000FB2 RID: 4018
			// (get) Token: 0x06004568 RID: 17768 RVA: 0x00120E9A File Offset: 0x0011F09A
			// (set) Token: 0x06004569 RID: 17769 RVA: 0x00120EA2 File Offset: 0x0011F0A2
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

			// Token: 0x040037A3 RID: 14243
			private IComponent component;

			// Token: 0x040037A4 RID: 14244
			private Container container;

			// Token: 0x040037A5 RID: 14245
			private string name;
		}
	}
}
