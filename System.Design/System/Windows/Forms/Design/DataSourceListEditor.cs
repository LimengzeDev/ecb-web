using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002C9 RID: 713
	internal class DataSourceListEditor : UITypeEditor
	{
		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x06001C3F RID: 7231 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool IsDropDownResizable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C40 RID: 7232 RVA: 0x000AA33C File Offset: 0x000A853C
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null && context.Instance != null)
			{
				if (this.designBindingPicker == null)
				{
					this.designBindingPicker = new DesignBindingPicker();
				}
				DesignBinding initialSelectedItem = new DesignBinding(value, "");
				DesignBinding designBinding = this.designBindingPicker.Pick(context, provider, true, false, false, null, string.Empty, initialSelectedItem);
				if (designBinding != null)
				{
					value = designBinding.DataSource;
				}
			}
			return value;
		}

		// Token: 0x06001C41 RID: 7233 RVA: 0x0003DFB6 File Offset: 0x0003C1B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040016CD RID: 5837
		private DesignBindingPicker designBindingPicker;
	}
}
