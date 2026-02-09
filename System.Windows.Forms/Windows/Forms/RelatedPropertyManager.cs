using System;
using System.Collections;
using System.ComponentModel;

namespace System.Windows.Forms
{
	// Token: 0x02000330 RID: 816
	internal class RelatedPropertyManager : PropertyManager
	{
		// Token: 0x06003274 RID: 12916 RVA: 0x000EB06B File Offset: 0x000E926B
		internal RelatedPropertyManager(BindingManagerBase parentManager, string dataField) : base(RelatedPropertyManager.GetCurrentOrNull(parentManager), dataField)
		{
			this.Bind(parentManager, dataField);
		}

		// Token: 0x06003275 RID: 12917 RVA: 0x000EB084 File Offset: 0x000E9284
		private void Bind(BindingManagerBase parentManager, string dataField)
		{
			this.parentManager = parentManager;
			this.dataField = dataField;
			this.fieldInfo = parentManager.GetItemProperties().Find(dataField, true);
			if (this.fieldInfo == null)
			{
				throw new ArgumentException(SR.GetString("RelatedListManagerChild", new object[]
				{
					dataField
				}));
			}
			parentManager.CurrentItemChanged += this.ParentManager_CurrentItemChanged;
			this.Refresh();
		}

		// Token: 0x06003276 RID: 12918 RVA: 0x000EB0EC File Offset: 0x000E92EC
		internal override string GetListName()
		{
			string listName = this.GetListName(new ArrayList());
			if (listName.Length > 0)
			{
				return listName;
			}
			return base.GetListName();
		}

		// Token: 0x06003277 RID: 12919 RVA: 0x000EB116 File Offset: 0x000E9316
		protected internal override string GetListName(ArrayList listAccessors)
		{
			listAccessors.Insert(0, this.fieldInfo);
			return this.parentManager.GetListName(listAccessors);
		}

		// Token: 0x06003278 RID: 12920 RVA: 0x000EB134 File Offset: 0x000E9334
		internal override PropertyDescriptorCollection GetItemProperties(PropertyDescriptor[] listAccessors)
		{
			PropertyDescriptor[] array;
			if (listAccessors != null && listAccessors.Length != 0)
			{
				array = new PropertyDescriptor[listAccessors.Length + 1];
				listAccessors.CopyTo(array, 1);
			}
			else
			{
				array = new PropertyDescriptor[1];
			}
			array[0] = this.fieldInfo;
			return this.parentManager.GetItemProperties(array);
		}

		// Token: 0x06003279 RID: 12921 RVA: 0x000EB179 File Offset: 0x000E9379
		private void ParentManager_CurrentItemChanged(object sender, EventArgs e)
		{
			this.Refresh();
		}

		// Token: 0x0600327A RID: 12922 RVA: 0x000EB181 File Offset: 0x000E9381
		private void Refresh()
		{
			this.EndCurrentEdit();
			this.SetDataSource(RelatedPropertyManager.GetCurrentOrNull(this.parentManager));
			this.OnCurrentChanged(EventArgs.Empty);
		}

		// Token: 0x17000C7E RID: 3198
		// (get) Token: 0x0600327B RID: 12923 RVA: 0x000EB1A5 File Offset: 0x000E93A5
		internal override Type BindType
		{
			get
			{
				return this.fieldInfo.PropertyType;
			}
		}

		// Token: 0x17000C7F RID: 3199
		// (get) Token: 0x0600327C RID: 12924 RVA: 0x000EB1B2 File Offset: 0x000E93B2
		public override object Current
		{
			get
			{
				if (this.DataSource == null)
				{
					return null;
				}
				return this.fieldInfo.GetValue(this.DataSource);
			}
		}

		// Token: 0x0600327D RID: 12925 RVA: 0x000EB1D0 File Offset: 0x000E93D0
		private static object GetCurrentOrNull(BindingManagerBase parentManager)
		{
			if (parentManager.Position < 0 || parentManager.Position >= parentManager.Count)
			{
				return null;
			}
			return parentManager.Current;
		}

		// Token: 0x04001E4E RID: 7758
		private BindingManagerBase parentManager;

		// Token: 0x04001E4F RID: 7759
		private string dataField;

		// Token: 0x04001E50 RID: 7760
		private PropertyDescriptor fieldInfo;
	}
}
