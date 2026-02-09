using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000314 RID: 788
	internal class MaskedTextBoxDesignerActionList : DesignerActionList
	{
		// Token: 0x06001F2D RID: 7981 RVA: 0x000BB444 File Offset: 0x000B9644
		public MaskedTextBoxDesignerActionList(MaskedTextBoxDesigner designer) : base(designer.Component)
		{
			this.maskedTextBox = (MaskedTextBox)designer.Component;
			this.discoverySvc = (base.GetService(typeof(ITypeDiscoveryService)) as ITypeDiscoveryService);
			this.uiSvc = (base.GetService(typeof(IUIService)) as IUIService);
			this.helpService = (base.GetService(typeof(IHelpService)) as IHelpService);
			if (this.discoverySvc != null)
			{
				IUIService iuiservice = this.uiSvc;
			}
		}

		// Token: 0x06001F2E RID: 7982 RVA: 0x000BB4D0 File Offset: 0x000B96D0
		public void SetMask()
		{
			string text = MaskPropertyEditor.EditMask(this.discoverySvc, this.uiSvc, this.maskedTextBox, this.helpService);
			if (text != null)
			{
				PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this.maskedTextBox)["Mask"];
				if (propertyDescriptor != null)
				{
					propertyDescriptor.SetValue(this.maskedTextBox, text);
				}
			}
		}

		// Token: 0x06001F2F RID: 7983 RVA: 0x000BB524 File Offset: 0x000B9724
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "SetMask", SR.GetString("MaskedTextBoxDesignerVerbsSetMaskDesc"))
			};
		}

		// Token: 0x040017FF RID: 6143
		private MaskedTextBox maskedTextBox;

		// Token: 0x04001800 RID: 6144
		private ITypeDiscoveryService discoverySvc;

		// Token: 0x04001801 RID: 6145
		private IUIService uiSvc;

		// Token: 0x04001802 RID: 6146
		private IHelpService helpService;
	}
}
