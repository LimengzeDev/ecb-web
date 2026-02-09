using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.ComponentModel.Design.Data;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200029D RID: 669
	internal class BindingSourceDesigner : ComponentDesigner
	{
		// Token: 0x170005B7 RID: 1463
		// (set) Token: 0x060019DA RID: 6618 RVA: 0x00093BA0 File Offset: 0x00091DA0
		public bool BindingUpdatedByUser
		{
			set
			{
				this.bindingUpdatedByUser = value;
			}
		}

		// Token: 0x060019DB RID: 6619 RVA: 0x00093BAC File Offset: 0x00091DAC
		public override void Initialize(IComponent component)
		{
			base.Initialize(component);
			IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
			if (componentChangeService != null)
			{
				componentChangeService.ComponentChanged += this.OnComponentChanged;
				componentChangeService.ComponentRemoving += this.OnComponentRemoving;
			}
		}

		// Token: 0x060019DC RID: 6620 RVA: 0x00093C00 File Offset: 0x00091E00
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.ComponentChanged -= this.OnComponentChanged;
					componentChangeService.ComponentRemoving -= this.OnComponentRemoving;
				}
			}
			base.Dispose(disposing);
		}

		// Token: 0x060019DD RID: 6621 RVA: 0x00093C54 File Offset: 0x00091E54
		private void OnComponentChanged(object sender, ComponentChangedEventArgs e)
		{
			if (this.bindingUpdatedByUser && e.Component == base.Component && e.Member != null && (e.Member.Name == "DataSource" || e.Member.Name == "DataMember"))
			{
				this.bindingUpdatedByUser = false;
				DataSourceProviderService dataSourceProviderService = (DataSourceProviderService)this.GetService(typeof(DataSourceProviderService));
				if (dataSourceProviderService != null)
				{
					dataSourceProviderService.NotifyDataSourceComponentAdded(base.Component);
				}
			}
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x00093CDC File Offset: 0x00091EDC
		private void OnComponentRemoving(object sender, ComponentEventArgs e)
		{
			BindingSource bindingSource = base.Component as BindingSource;
			if (bindingSource != null && bindingSource.DataSource == e.Component)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)this.GetService(typeof(IComponentChangeService));
				string dataMember = bindingSource.DataMember;
				PropertyDescriptorCollection properties = TypeDescriptor.GetProperties(bindingSource);
				PropertyDescriptor propertyDescriptor = (properties != null) ? properties["DataMember"] : null;
				if (componentChangeService != null && propertyDescriptor != null)
				{
					componentChangeService.OnComponentChanging(bindingSource, propertyDescriptor);
				}
				bindingSource.DataSource = null;
				if (componentChangeService != null && propertyDescriptor != null)
				{
					componentChangeService.OnComponentChanged(bindingSource, propertyDescriptor, dataMember, "");
				}
			}
		}

		// Token: 0x040015BD RID: 5565
		private bool bindingUpdatedByUser;
	}
}
