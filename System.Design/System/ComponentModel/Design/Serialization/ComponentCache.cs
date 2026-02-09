using System;
using System.CodeDom;
using System.Collections.Generic;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x020001DB RID: 475
	internal class ComponentCache : IDisposable
	{
		// Token: 0x060011F5 RID: 4597 RVA: 0x00066790 File Offset: 0x00064990
		internal ComponentCache(IDesignerSerializationManager manager)
		{
			this.serManager = manager;
			IComponentChangeService componentChangeService = (IComponentChangeService)manager.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentChanging += this.OnComponentChanging;
				componentChangeService.ComponentChanged += this.OnComponentChanged;
				componentChangeService.ComponentRemoving += this.OnComponentRemove;
				componentChangeService.ComponentRemoved += this.OnComponentRemove;
				componentChangeService.ComponentRename += this.OnComponentRename;
			}
			DesignerOptionService designerOptionService = manager.GetService(typeof(DesignerOptionService)) as DesignerOptionService;
			object obj = null;
			if (designerOptionService != null)
			{
				PropertyDescriptor propertyDescriptor = designerOptionService.Options.Properties["UseOptimizedCodeGeneration"];
				if (propertyDescriptor != null)
				{
					obj = propertyDescriptor.GetValue(null);
				}
				if (obj != null && obj is bool)
				{
					this.enabled = (bool)obj;
				}
			}
		}

		// Token: 0x170003FF RID: 1023
		// (get) Token: 0x060011F6 RID: 4598 RVA: 0x00066877 File Offset: 0x00064A77
		internal bool Enabled
		{
			get
			{
				return this.enabled;
			}
		}

		// Token: 0x17000400 RID: 1024
		internal ComponentCache.Entry this[object component]
		{
			get
			{
				if (component == null)
				{
					throw new ArgumentNullException("component");
				}
				ComponentCache.Entry entry;
				if (this.cache != null && this.cache.TryGetValue(component, out entry) && entry != null && entry.Valid && this.Enabled)
				{
					return entry;
				}
				return null;
			}
			set
			{
				if (this.cache == null && this.Enabled)
				{
					this.cache = new Dictionary<object, ComponentCache.Entry>();
				}
				if (this.cache != null && component is IComponent)
				{
					if (value != null && value.Component == null)
					{
						value.Component = component;
					}
					this.cache[component] = value;
				}
			}
		}

		// Token: 0x060011F9 RID: 4601 RVA: 0x00066924 File Offset: 0x00064B24
		internal ComponentCache.Entry GetEntryAll(object component)
		{
			ComponentCache.Entry result = null;
			if (this.cache != null && this.cache.TryGetValue(component, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x060011FA RID: 4602 RVA: 0x00066950 File Offset: 0x00064B50
		internal bool ContainsLocalName(string name)
		{
			if (this.cache == null)
			{
				return false;
			}
			foreach (KeyValuePair<object, ComponentCache.Entry> keyValuePair in this.cache)
			{
				List<string> localNames = keyValuePair.Value.LocalNames;
				if (localNames != null && localNames.Contains(name))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x060011FB RID: 4603 RVA: 0x000669C8 File Offset: 0x00064BC8
		public void Dispose()
		{
			if (this.serManager != null)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.serManager.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentChanging -= this.OnComponentChanging;
					componentChangeService.ComponentChanged -= this.OnComponentChanged;
					componentChangeService.ComponentRemoving -= this.OnComponentRemove;
					componentChangeService.ComponentRemoved -= this.OnComponentRemove;
					componentChangeService.ComponentRename -= this.OnComponentRename;
				}
			}
		}

		// Token: 0x060011FC RID: 4604 RVA: 0x00066A55 File Offset: 0x00064C55
		private void OnComponentRename(object source, ComponentRenameEventArgs args)
		{
			if (this.cache != null)
			{
				this.cache.Clear();
			}
		}

		// Token: 0x060011FD RID: 4605 RVA: 0x00066A6C File Offset: 0x00064C6C
		private void OnComponentChanging(object source, ComponentChangingEventArgs ce)
		{
			if (this.cache != null)
			{
				if (ce.Component != null)
				{
					this.RemoveEntry(ce.Component);
					if (!(ce.Component is IComponent) && this.serManager != null)
					{
						IReferenceService referenceService = this.serManager.GetService(typeof(IReferenceService)) as IReferenceService;
						if (referenceService != null)
						{
							IComponent component = referenceService.GetComponent(ce.Component);
							if (component != null)
							{
								this.RemoveEntry(component);
								return;
							}
							this.cache.Clear();
							return;
						}
					}
				}
				else
				{
					this.cache.Clear();
				}
			}
		}

		// Token: 0x060011FE RID: 4606 RVA: 0x00066AF8 File Offset: 0x00064CF8
		private void OnComponentChanged(object source, ComponentChangedEventArgs ce)
		{
			if (this.cache != null)
			{
				if (ce.Component != null)
				{
					this.RemoveEntry(ce.Component);
					if (!(ce.Component is IComponent) && this.serManager != null)
					{
						IReferenceService referenceService = this.serManager.GetService(typeof(IReferenceService)) as IReferenceService;
						if (referenceService != null)
						{
							IComponent component = referenceService.GetComponent(ce.Component);
							if (component != null)
							{
								this.RemoveEntry(component);
								return;
							}
							this.cache.Clear();
							return;
						}
					}
				}
				else
				{
					this.cache.Clear();
				}
			}
		}

		// Token: 0x060011FF RID: 4607 RVA: 0x00066B83 File Offset: 0x00064D83
		private void OnComponentRemove(object source, ComponentEventArgs ce)
		{
			if (this.cache != null)
			{
				if (ce.Component != null && !(ce.Component is IExtenderProvider))
				{
					this.RemoveEntry(ce.Component);
					return;
				}
				this.cache.Clear();
			}
		}

		// Token: 0x06001200 RID: 4608 RVA: 0x00066BBC File Offset: 0x00064DBC
		internal void RemoveEntry(object component)
		{
			ComponentCache.Entry entry = null;
			if (this.cache != null && this.cache.TryGetValue(component, out entry))
			{
				if (entry.Tracking)
				{
					this.cache.Clear();
					return;
				}
				this.cache.Remove(component);
				if (entry.Dependencies != null)
				{
					foreach (object component2 in entry.Dependencies)
					{
						this.RemoveEntry(component2);
					}
				}
			}
		}

		// Token: 0x040009E5 RID: 2533
		private Dictionary<object, ComponentCache.Entry> cache;

		// Token: 0x040009E6 RID: 2534
		private IDesignerSerializationManager serManager;

		// Token: 0x040009E7 RID: 2535
		private bool enabled = true;

		// Token: 0x020004A6 RID: 1190
		internal struct ResourceEntry
		{
			// Token: 0x04001E42 RID: 7746
			public bool ForceInvariant;

			// Token: 0x04001E43 RID: 7747
			public bool EnsureInvariant;

			// Token: 0x04001E44 RID: 7748
			public bool ShouldSerializeValue;

			// Token: 0x04001E45 RID: 7749
			public string Name;

			// Token: 0x04001E46 RID: 7750
			public object Value;

			// Token: 0x04001E47 RID: 7751
			public PropertyDescriptor PropertyDescriptor;

			// Token: 0x04001E48 RID: 7752
			public ExpressionContext ExpressionContext;
		}

		// Token: 0x020004A7 RID: 1191
		internal sealed class Entry
		{
			// Token: 0x06002BA3 RID: 11171 RVA: 0x001049F2 File Offset: 0x00102BF2
			internal Entry(ComponentCache cache)
			{
				this.cache = cache;
				this.valid = true;
			}

			// Token: 0x17000935 RID: 2357
			// (get) Token: 0x06002BA4 RID: 11172 RVA: 0x00104A08 File Offset: 0x00102C08
			public ICollection<ComponentCache.ResourceEntry> Metadata
			{
				get
				{
					return this.metadata;
				}
			}

			// Token: 0x17000936 RID: 2358
			// (get) Token: 0x06002BA5 RID: 11173 RVA: 0x00104A10 File Offset: 0x00102C10
			public ICollection<ComponentCache.ResourceEntry> Resources
			{
				get
				{
					return this.resources;
				}
			}

			// Token: 0x17000937 RID: 2359
			// (get) Token: 0x06002BA6 RID: 11174 RVA: 0x00104A18 File Offset: 0x00102C18
			public List<object> Dependencies
			{
				get
				{
					return this.dependencies;
				}
			}

			// Token: 0x17000938 RID: 2360
			// (get) Token: 0x06002BA7 RID: 11175 RVA: 0x00104A20 File Offset: 0x00102C20
			internal List<string> LocalNames
			{
				get
				{
					return this.localNames;
				}
			}

			// Token: 0x17000939 RID: 2361
			// (get) Token: 0x06002BA8 RID: 11176 RVA: 0x00104A28 File Offset: 0x00102C28
			// (set) Token: 0x06002BA9 RID: 11177 RVA: 0x00104A30 File Offset: 0x00102C30
			internal bool Valid
			{
				get
				{
					return this.valid;
				}
				set
				{
					this.valid = value;
				}
			}

			// Token: 0x1700093A RID: 2362
			// (get) Token: 0x06002BAA RID: 11178 RVA: 0x00104A39 File Offset: 0x00102C39
			// (set) Token: 0x06002BAB RID: 11179 RVA: 0x00104A41 File Offset: 0x00102C41
			internal bool Tracking
			{
				get
				{
					return this.tracking;
				}
				set
				{
					this.tracking = value;
				}
			}

			// Token: 0x06002BAC RID: 11180 RVA: 0x00104A4A File Offset: 0x00102C4A
			internal void AddLocalName(string name)
			{
				if (this.localNames == null)
				{
					this.localNames = new List<string>();
				}
				this.localNames.Add(name);
			}

			// Token: 0x06002BAD RID: 11181 RVA: 0x00104A6B File Offset: 0x00102C6B
			public void AddDependency(object dep)
			{
				if (this.dependencies == null)
				{
					this.dependencies = new List<object>();
				}
				if (!this.dependencies.Contains(dep))
				{
					this.dependencies.Add(dep);
				}
			}

			// Token: 0x06002BAE RID: 11182 RVA: 0x00104A9A File Offset: 0x00102C9A
			public void AddMetadata(ComponentCache.ResourceEntry re)
			{
				if (this.metadata == null)
				{
					this.metadata = new List<ComponentCache.ResourceEntry>();
				}
				this.metadata.Add(re);
			}

			// Token: 0x06002BAF RID: 11183 RVA: 0x00104ABB File Offset: 0x00102CBB
			public void AddResource(ComponentCache.ResourceEntry re)
			{
				if (this.resources == null)
				{
					this.resources = new List<ComponentCache.ResourceEntry>();
				}
				this.resources.Add(re);
			}

			// Token: 0x04001E49 RID: 7753
			private ComponentCache cache;

			// Token: 0x04001E4A RID: 7754
			private List<object> dependencies;

			// Token: 0x04001E4B RID: 7755
			private List<string> localNames;

			// Token: 0x04001E4C RID: 7756
			private List<ComponentCache.ResourceEntry> resources;

			// Token: 0x04001E4D RID: 7757
			private List<ComponentCache.ResourceEntry> metadata;

			// Token: 0x04001E4E RID: 7758
			private bool valid;

			// Token: 0x04001E4F RID: 7759
			private bool tracking;

			// Token: 0x04001E50 RID: 7760
			public object Component;

			// Token: 0x04001E51 RID: 7761
			public CodeStatementCollection Statements;
		}
	}
}
