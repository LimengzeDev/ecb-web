using System;
using System.ComponentModel;
using System.Design;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002E0 RID: 736
	public class FileNameEditor : UITypeEditor
	{
		// Token: 0x06001D7F RID: 7551 RVA: 0x000B1FD8 File Offset: 0x000B01D8
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null)
				{
					if (this.openFileDialog == null)
					{
						this.openFileDialog = new OpenFileDialog();
						this.InitializeDialog(this.openFileDialog);
					}
					if (value is string)
					{
						this.openFileDialog.FileName = (string)value;
					}
					if (this.openFileDialog.ShowDialog() == DialogResult.OK)
					{
						value = this.openFileDialog.FileName;
					}
				}
			}
			return value;
		}

		// Token: 0x06001D80 RID: 7552 RVA: 0x00009D34 File Offset: 0x00007F34
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.Modal;
		}

		// Token: 0x06001D81 RID: 7553 RVA: 0x000B2055 File Offset: 0x000B0255
		protected virtual void InitializeDialog(OpenFileDialog openFileDialog)
		{
			openFileDialog.Filter = SR.GetString("GenericFileFilter");
			openFileDialog.Title = SR.GetString("GenericOpenFile");
		}

		// Token: 0x04001774 RID: 6004
		private OpenFileDialog openFileDialog;
	}
}
