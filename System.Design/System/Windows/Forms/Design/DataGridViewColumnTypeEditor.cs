using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002BF RID: 703
	internal class DataGridViewColumnTypeEditor : UITypeEditor
	{
		// Token: 0x06001BEF RID: 7151 RVA: 0x00003939 File Offset: 0x00001B39
		private DataGridViewColumnTypeEditor()
		{
		}

		// Token: 0x17000606 RID: 1542
		// (get) Token: 0x06001BF0 RID: 7152 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool IsDropDownResizable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001BF1 RID: 7153 RVA: 0x000A89F0 File Offset: 0x000A6BF0
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = (IWindowsFormsEditorService)provider.GetService(typeof(IWindowsFormsEditorService));
				if (windowsFormsEditorService != null && context.Instance != null)
				{
					if (this.columnTypePicker == null)
					{
						this.columnTypePicker = new DataGridViewColumnTypePicker();
					}
					DataGridViewColumnCollectionDialog.ListBoxItem listBoxItem = (DataGridViewColumnCollectionDialog.ListBoxItem)context.Instance;
					IDesignerHost designerHost = (IDesignerHost)provider.GetService(typeof(IDesignerHost));
					ITypeDiscoveryService discoveryService = null;
					if (designerHost != null)
					{
						discoveryService = (ITypeDiscoveryService)designerHost.GetService(typeof(ITypeDiscoveryService));
					}
					this.columnTypePicker.Start(windowsFormsEditorService, discoveryService, listBoxItem.DataGridViewColumn.GetType());
					windowsFormsEditorService.DropDownControl(this.columnTypePicker);
					if (this.columnTypePicker.SelectedType != null)
					{
						value = this.columnTypePicker.SelectedType;
					}
				}
			}
			return value;
		}

		// Token: 0x06001BF2 RID: 7154 RVA: 0x0003DFB6 File Offset: 0x0003C1B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040016B7 RID: 5815
		private DataGridViewColumnTypePicker columnTypePicker;
	}
}
