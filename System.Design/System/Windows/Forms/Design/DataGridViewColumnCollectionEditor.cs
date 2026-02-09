using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002BC RID: 700
	internal class DataGridViewColumnCollectionEditor : UITypeEditor
	{
		// Token: 0x06001BD7 RID: 7127 RVA: 0x00003939 File Offset: 0x00001B39
		private DataGridViewColumnCollectionEditor()
		{
		}

		// Token: 0x06001BD8 RID: 7128 RVA: 0x000A82FC File Offset: 0x000A64FC
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null && context.Instance != null)
				{
					IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
					if (designerHost == null)
					{
						return value;
					}
					if (this.dataGridViewColumnCollectionDialog == null)
					{
						this.dataGridViewColumnCollectionDialog = DpiHelper.CreateInstanceInSystemAwareContext<DataGridViewColumnCollectionDialog>(() => new DataGridViewColumnCollectionDialog(((DataGridView)context.Instance).Site));
					}
					this.dataGridViewColumnCollectionDialog.SetLiveDataGridView((DataGridView)context.Instance);
					using (DesignerTransaction designerTransaction = designerHost.CreateTransaction(SR.GetString("DataGridViewColumnCollectionTransaction")))
					{
						if (windowsFormsEditorService.ShowDialog(this.dataGridViewColumnCollectionDialog) == DialogResult.OK)
						{
							designerTransaction.Commit();
						}
						else
						{
							designerTransaction.Cancel();
						}
					}
				}
			}
			return value;
		}

		// Token: 0x06001BD9 RID: 7129 RVA: 0x00009D34 File Offset: 0x00007F34
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x040016AD RID: 5805
		private DataGridViewColumnCollectionDialog dataGridViewColumnCollectionDialog;
	}
}
