using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000348 RID: 840
	internal class TextBoxActionList : DesignerActionList
	{
		// Token: 0x06002149 RID: 8521 RVA: 0x000CB4AF File Offset: 0x000C96AF
		public TextBoxActionList(TextBoxDesigner designer) : base(designer.Component)
		{
		}

		// Token: 0x17000702 RID: 1794
		// (get) Token: 0x0600214A RID: 8522 RVA: 0x000CB4BD File Offset: 0x000C96BD
		// (set) Token: 0x0600214B RID: 8523 RVA: 0x000CB4CF File Offset: 0x000C96CF
		public bool Multiline
		{
			get
			{
				return ((TextBox)base.Component).Multiline;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["Multiline"].SetValue(base.Component, value);
			}
		}

		// Token: 0x0600214C RID: 8524 RVA: 0x000CB4F8 File Offset: 0x000C96F8
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionPropertyItem("Multiline", SR.GetString("MultiLineDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("MultiLineDescription"))
			};
		}
	}
}
