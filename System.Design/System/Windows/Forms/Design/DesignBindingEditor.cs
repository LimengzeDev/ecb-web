using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x020002CD RID: 717
	internal class DesignBindingEditor : UITypeEditor
	{
		// Token: 0x1700061F RID: 1567
		// (get) Token: 0x06001C52 RID: 7250 RVA: 0x00003B0F File Offset: 0x00001D0F
		public override bool IsDropDownResizable
		{
			get
			{
				return true;
			}
		}

		// Token: 0x06001C53 RID: 7251 RVA: 0x000AA688 File Offset: 0x000A8888
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (provider != null)
			{
				if (this.designBindingPicker == null)
				{
					this.designBindingPicker = new DesignBindingPicker();
				}
				value = this.designBindingPicker.Pick(context, provider, true, true, false, null, string.Empty, (DesignBinding)value);
			}
			return value;
		}

		// Token: 0x06001C54 RID: 7252 RVA: 0x0003DFB6 File Offset: 0x0003C1B6
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			return UITypeEditorEditStyle.DropDown;
		}

		// Token: 0x040016D1 RID: 5841
		private DesignBindingPicker designBindingPicker;
	}
}
