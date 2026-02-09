using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002BA RID: 698
	internal class DataGridViewCellStyleEditor : UITypeEditor
	{
		// Token: 0x06001BB0 RID: 7088 RVA: 0x000A5DE8 File Offset: 0x000A3FE8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				IUIService iuiservice = (IUIService)provider.GetService(typeof(IUIService));
				IComponent comp = context.Instance as IComponent;
				if (windowsFormsEditorService != null)
				{
					if (this.builderDialog == null)
					{
						this.builderDialog = DpiHelper.CreateInstanceInSystemAwareContext<DataGridViewCellStyleBuilder>(() => new DataGridViewCellStyleBuilder(provider, comp));
					}
					if (iuiservice != null)
					{
						this.builderDialog.Font = (Font)iuiservice.Styles["DialogFont"];
					}
					DataGridViewCellStyle dataGridViewCellStyle = value as DataGridViewCellStyle;
					if (dataGridViewCellStyle != null)
					{
						this.builderDialog.CellStyle = dataGridViewCellStyle;
					}
					this.builderDialog.Context = context;
					if (this.builderDialog.ShowDialog() == DialogResult.OK)
					{
						value = this.builderDialog.CellStyle;
					}
				}
			}
			return value;
		}

		// Token: 0x06001BB1 RID: 7089 RVA: 0x00009D34 File Offset: 0x00007F34
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x04001688 RID: 5768
		private DataGridViewCellStyleBuilder builderDialog;
	}
}
