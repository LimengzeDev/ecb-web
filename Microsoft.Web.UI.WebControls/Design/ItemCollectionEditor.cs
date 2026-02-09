using System;
using System.Collections;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Windows.Forms;

namespace Microsoft.Web.UI.WebControls.Design
{
	// Token: 0x0200003A RID: 58
	public class ItemCollectionEditor : CollectionEditor
	{
		// Token: 0x060003C9 RID: 969 RVA: 0x00011D50 File Offset: 0x00010D50
		public ItemCollectionEditor(Type type) : base(type)
		{
			this._EditValue = null;
		}

		// Token: 0x060003CA RID: 970 RVA: 0x00011D6C File Offset: 0x00010D6C
		protected override CollectionEditor.CollectionForm CreateCollectionForm()
		{
			CollectionEditor.CollectionForm collectionForm = base.CreateCollectionForm();
			this.InitializeForm(collectionForm);
			return collectionForm;
		}

		// Token: 0x060003CB RID: 971 RVA: 0x00011D88 File Offset: 0x00010D88
		protected virtual void InitializeForm(CollectionEditor.CollectionForm form)
		{
			foreach (object obj in form.Controls)
			{
				Control control = (Control)obj;
				if (control is PropertyGrid)
				{
					this.InitializePropertyGrid((PropertyGrid)control);
					break;
				}
			}
		}

		// Token: 0x060003CC RID: 972 RVA: 0x00011DFC File Offset: 0x00010DFC
		protected virtual void InitializePropertyGrid(PropertyGrid propGrid)
		{
			propGrid.BackColor = SystemColors.Control;
			propGrid.HelpVisible = true;
			propGrid.ToolbarVisible = true;
		}

		// Token: 0x060003CD RID: 973 RVA: 0x00011E24 File Offset: 0x00010E24
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			this._EditValue = value;
			return base.EditValue(context, provider, value);
		}

		// Token: 0x060003CE RID: 974 RVA: 0x00011E44 File Offset: 0x00010E44
		protected override void DestroyInstance(object instance)
		{
			if (this._EditValue is IList && ((IList)this._EditValue).IndexOf(instance) < 0)
			{
				return;
			}
			base.DestroyInstance(instance);
		}

		// Token: 0x0400009B RID: 155
		private object _EditValue;
	}
}
