using System;
using System.ComponentModel;
using System.Drawing.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000315 RID: 789
	internal class MaskedTextBoxTextEditor : UITypeEditor
	{
		// Token: 0x06001F31 RID: 7985 RVA: 0x000BB554 File Offset: 0x000B9754
		public override object EditValue(ITypeDescriptorContext context, IServiceProvider provider, object value)
		{
			if (context != null && context.Instance != null && provider != null)
			{
				IWindowsFormsEditorService windowsFormsEditorService = provider.GetService(typeof(IWindowsFormsEditorService)) as IWindowsFormsEditorService;
				if (windowsFormsEditorService != null && context.Instance != null)
				{
					MaskedTextBox maskedTextBox = context.Instance as MaskedTextBox;
					if (maskedTextBox == null)
					{
						maskedTextBox = new MaskedTextBox();
						maskedTextBox.Text = (value as string);
					}
					MaskedTextBoxTextEditorDropDown maskedTextBoxTextEditorDropDown = new MaskedTextBoxTextEditorDropDown(maskedTextBox);
					windowsFormsEditorService.DropDownControl(maskedTextBoxTextEditorDropDown);
					if (maskedTextBoxTextEditorDropDown.Value != null)
					{
						value = maskedTextBoxTextEditorDropDown.Value;
					}
				}
			}
			return value;
		}

		// Token: 0x06001F32 RID: 7986 RVA: 0x000BB5D2 File Offset: 0x000B97D2
		public override UITypeEditorEditStyle GetEditStyle(ITypeDescriptorContext context)
		{
			if (context != null && context.Instance != null)
			{
				return UITypeEditorEditStyle.DropDown;
			}
			return base.GetEditStyle(context);
		}

		// Token: 0x06001F33 RID: 7987 RVA: 0x000BB5E8 File Offset: 0x000B97E8
		public override bool GetPaintValueSupported(ITypeDescriptorContext context)
		{
			return (context == null || context.Instance == null) && base.GetPaintValueSupported(context);
		}

		// Token: 0x170006B1 RID: 1713
		// (get) Token: 0x06001F34 RID: 7988 RVA: 0x00004443 File Offset: 0x00002643
		public override bool IsDropDownResizable
		{
			get
			{
				return false;
			}
		}
	}
}
