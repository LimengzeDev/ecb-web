using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x02000320 RID: 800
	internal class PictureBoxActionList : DesignerActionList
	{
		// Token: 0x06001FC8 RID: 8136 RVA: 0x000C0C68 File Offset: 0x000BEE68
		public PictureBoxActionList(PictureBoxDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x170006CF RID: 1743
		// (get) Token: 0x06001FC9 RID: 8137 RVA: 0x000C0C7D File Offset: 0x000BEE7D
		// (set) Token: 0x06001FCA RID: 8138 RVA: 0x000C0C8F File Offset: 0x000BEE8F
		public PictureBoxSizeMode SizeMode
		{
			get
			{
				return ((PictureBox)base.Component).SizeMode;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["SizeMode"].SetValue(base.Component, value);
			}
		}

		// Token: 0x06001FCB RID: 8139 RVA: 0x000C0CB7 File Offset: 0x000BEEB7
		public void ChooseImage()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Image");
		}

		// Token: 0x06001FCC RID: 8140 RVA: 0x000C0CD0 File Offset: 0x000BEED0
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "ChooseImage", SR.GetString("ChooseImageDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ChooseImageDescription"), true),
				new DesignerActionPropertyItem("SizeMode", SR.GetString("SizeModeDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("SizeModeDescription"))
			};
		}

		// Token: 0x0400188F RID: 6287
		private PictureBoxDesigner _designer;
	}
}
