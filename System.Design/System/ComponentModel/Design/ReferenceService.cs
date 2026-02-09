using System;
using System.Collections;
using System.Globalization;

namespace System.ComponentModel.Design
{
	// Token: 0x020001D1 RID: 465
	internal sealed class ReferenceService : IReferenceService, IDisposable
	{
		// Token: 0x0600113C RID: 4412 RVA: 0x0005F137 File Offset: 0x0005D337
		internal ReferenceService(IServiceProvider provider)
		{
			this._provider = provider;
		}

		// Token: 0x0600113D RID: 4413 RVA: 0x0005F146 File Offset: 0x0005D346
		private void CreateReferences(IComponent component)
		{
			this.CreateReferences(string.Empty, component, component);
		}

		// Token: 0x0600113E RID: 4414 RVA: 0x0005F158 File Offset: 0x0005D358
		private void CreateReferences(string trailingName, object reference, IComponent sitedComponent)
		{
			if (reference == null)
			{
				return;
			}
			this._references.Add(new ReferenceService.ReferenceHolder(trailingName, reference, sitedComponent));
			foreach (object obj in TypeDescriptor.GetProperties(reference, ReferenceService._attributes))
			{
				PropertyDescriptor propertyDescriptor = (PropertyDescriptor)obj;
				if (propertyDescriptor.IsReadOnly)
				{
					this.CreateReferences(string.Format(CultureInfo.CurrentCulture, "{0}.{1}", new object[]
					{
						trailingName,
						propertyDescriptor.Name
					}), propertyDescriptor.GetValue(reference), sitedComponent);
				}
			}
		}

		// Token: 0x0600113F RID: 4415 RVA: 0x0005F200 File Offset: 0x0005D400
		private void EnsureReferences()
		{
			if (this._references == null)
			{
				if (this._provider == null)
				{
					throw new ObjectDisposedException("IReferenceService");
				}
				IComponentChangeService componentChangeService = this._provider.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				if (componentChangeService != null)
				{
					componentChangeService.ComponentAdded += this.OnComponentAdded;
					componentChangeService.ComponentRemoved += this.OnComponentRemoved;
					componentChangeService.ComponentRename += this.OnComponentRename;
				}
				IContainer container = this._provider.GetService(typeof(IContainer)) as IContainer;
				if (container == null)
				{
					throw new InvalidOperationException();
				}
				this._references = new ArrayList(container.Components.Count);
				using (IEnumerator enumerator = container.Components.GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						object obj = enumerator.Current;
						IComponent component = (IComponent)obj;
						this.CreateReferences(component);
					}
					return;
				}
			}
			if (!this._populating)
			{
				this._populating = true;
				try
				{
					if (this._addedComponents != null && this._addedComponents.Count > 0)
					{
						foreach (object obj2 in this._addedComponents)
						{
							IComponent component2 = (IComponent)obj2;
							this.RemoveReferences(component2);
							this.CreateReferences(component2);
						}
						this._addedComponents.Clear();
					}
					if (this._removedComponents != null && this._removedComponents.Count > 0)
					{
						foreach (object obj3 in this._removedComponents)
						{
							IComponent component3 = (IComponent)obj3;
							this.RemoveReferences(component3);
						}
						this._removedComponents.Clear();
					}
				}
				finally
				{
					this._populating = false;
				}
			}
		}

		// Token: 0x06001140 RID: 4416 RVA: 0x0005F420 File Offset: 0x0005D620
		private void OnComponentAdded(object sender, ComponentEventArgs cevent)
		{
			if (this._addedComponents == null)
			{
				this._addedComponents = new ArrayList();
			}
			IComponent component = cevent.Component;
			if (!(component.Site is INestedSite))
			{
				this._addedComponents.Add(component);
				if (this._removedComponents != null)
				{
					this._removedComponents.Remove(component);
				}
			}
		}

		// Token: 0x06001141 RID: 4417 RVA: 0x0005F478 File Offset: 0x0005D678
		private void OnComponentRemoved(object sender, ComponentEventArgs cevent)
		{
			if (this._removedComponents == null)
			{
				this._removedComponents = new ArrayList();
			}
			IComponent component = cevent.Component;
			if (!(component.Site is INestedSite))
			{
				this._removedComponents.Add(component);
				if (this._addedComponents != null)
				{
					this._addedComponents.Remove(component);
				}
			}
		}

		// Token: 0x06001142 RID: 4418 RVA: 0x0005F4D0 File Offset: 0x0005D6D0
		private void OnComponentRename(object sender, ComponentRenameEventArgs cevent)
		{
			foreach (object obj in this._references)
			{
				ReferenceService.ReferenceHolder referenceHolder = (ReferenceService.ReferenceHolder)obj;
				if (referenceHolder.SitedComponent == cevent.Component)
				{
					referenceHolder.ResetName();
					break;
				}
			}
		}

		// Token: 0x06001143 RID: 4419 RVA: 0x0005F538 File Offset: 0x0005D738
		private void RemoveReferences(IComponent component)
		{
			if (this._references != null)
			{
				int count = this._references.Count;
				for (int i = count - 1; i >= 0; i--)
				{
					if (((ReferenceService.ReferenceHolder)this._references[i]).SitedComponent == component)
					{
						this._references.RemoveAt(i);
					}
				}
			}
		}

		// Token: 0x06001144 RID: 4420 RVA: 0x0005F58C File Offset: 0x0005D78C
		void IDisposable.Dispose()
		{
			if (this._references != null && this._provider != null)
			{
				IComponentChangeService componentChangeService = this._provider.GetService(typeof(IComponentChangeService)) as IComponentChangeService;
				if (componentChangeService != null)
				{
					componentChangeService.ComponentAdded -= this.OnComponentAdded;
					componentChangeService.ComponentRemoved -= this.OnComponentRemoved;
					componentChangeService.ComponentRename -= this.OnComponentRename;
				}
				this._references = null;
				this._provider = null;
			}
		}

		// Token: 0x06001145 RID: 4421 RVA: 0x0005F60C File Offset: 0x0005D80C
		IComponent IReferenceService.GetComponent(object reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			this.EnsureReferences();
			foreach (object obj in this._references)
			{
				ReferenceService.ReferenceHolder referenceHolder = (ReferenceService.ReferenceHolder)obj;
				if (referenceHolder.Reference == reference)
				{
					return referenceHolder.SitedComponent;
				}
			}
			return null;
		}

		// Token: 0x06001146 RID: 4422 RVA: 0x0005F688 File Offset: 0x0005D888
		string IReferenceService.GetName(object reference)
		{
			if (reference == null)
			{
				throw new ArgumentNullException("reference");
			}
			this.EnsureReferences();
			foreach (object obj in this._references)
			{
				ReferenceService.ReferenceHolder referenceHolder = (ReferenceService.ReferenceHolder)obj;
				if (referenceHolder.Reference == reference)
				{
					return referenceHolder.Name;
				}
			}
			return null;
		}

		// Token: 0x06001147 RID: 4423 RVA: 0x0005F704 File Offset: 0x0005D904
		object IReferenceService.GetReference(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			this.EnsureReferences();
			foreach (object obj in this._references)
			{
				ReferenceService.ReferenceHolder referenceHolder = (ReferenceService.ReferenceHolder)obj;
				if (string.Equals(referenceHolder.Name, name, StringComparison.OrdinalIgnoreCase))
				{
					return referenceHolder.Reference;
				}
			}
			return null;
		}

		// Token: 0x06001148 RID: 4424 RVA: 0x0005F788 File Offset: 0x0005D988
		object[] IReferenceService.GetReferences()
		{
			this.EnsureReferences();
			object[] array = new object[this._references.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = ((ReferenceService.ReferenceHolder)this._references[i]).Reference;
			}
			return array;
		}

		// Token: 0x06001149 RID: 4425 RVA: 0x0005F7D4 File Offset: 0x0005D9D4
		object[] IReferenceService.GetReferences(Type baseType)
		{
			if (baseType == null)
			{
				throw new ArgumentNullException("baseType");
			}
			this.EnsureReferences();
			ArrayList arrayList = new ArrayList(this._references.Count);
			foreach (object obj in this._references)
			{
				ReferenceService.ReferenceHolder referenceHolder = (ReferenceService.ReferenceHolder)obj;
				object reference = referenceHolder.Reference;
				if (baseType.IsAssignableFrom(reference.GetType()))
				{
					arrayList.Add(reference);
				}
			}
			object[] array = new object[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x040009B5 RID: 2485
		private static readonly Attribute[] _attributes = new Attribute[]
		{
			DesignerSerializationVisibilityAttribute.Content
		};

		// Token: 0x040009B6 RID: 2486
		private IServiceProvider _provider;

		// Token: 0x040009B7 RID: 2487
		private ArrayList _addedComponents;

		// Token: 0x040009B8 RID: 2488
		private ArrayList _removedComponents;

		// Token: 0x040009B9 RID: 2489
		private ArrayList _references;

		// Token: 0x040009BA RID: 2490
		private bool _populating;

		// Token: 0x0200049F RID: 1183
		private sealed class ReferenceHolder
		{
			// Token: 0x06002B87 RID: 11143 RVA: 0x00103EC9 File Offset: 0x001020C9
			internal ReferenceHolder(string trailingName, object reference, IComponent sitedComponent)
			{
				this._trailingName = trailingName;
				this._reference = reference;
				this._sitedComponent = sitedComponent;
			}

			// Token: 0x06002B88 RID: 11144 RVA: 0x00103EE6 File Offset: 0x001020E6
			internal void ResetName()
			{
				this._fullName = null;
			}

			// Token: 0x1700092F RID: 2351
			// (get) Token: 0x06002B89 RID: 11145 RVA: 0x00103EF0 File Offset: 0x001020F0
			internal string Name
			{
				get
				{
					if (this._fullName == null)
					{
						if (this._sitedComponent != null)
						{
							string componentName = TypeDescriptor.GetComponentName(this._sitedComponent);
							if (componentName != null)
							{
								this._fullName = string.Format(CultureInfo.CurrentCulture, "{0}{1}", new object[]
								{
									componentName,
									this._trailingName
								});
							}
						}
						if (this._fullName == null)
						{
							this._fullName = string.Empty;
						}
					}
					return this._fullName;
				}
			}

			// Token: 0x17000930 RID: 2352
			// (get) Token: 0x06002B8A RID: 11146 RVA: 0x00103F5D File Offset: 0x0010215D
			internal object Reference
			{
				get
				{
					return this._reference;
				}
			}

			// Token: 0x17000931 RID: 2353
			// (get) Token: 0x06002B8B RID: 11147 RVA: 0x00103F65 File Offset: 0x00102165
			internal IComponent SitedComponent
			{
				get
				{
					return this._sitedComponent;
				}
			}

			// Token: 0x04001E2D RID: 7725
			private string _trailingName;

			// Token: 0x04001E2E RID: 7726
			private object _reference;

			// Token: 0x04001E2F RID: 7727
			private IComponent _sitedComponent;

			// Token: 0x04001E30 RID: 7728
			private string _fullName;
		}
	}
}
