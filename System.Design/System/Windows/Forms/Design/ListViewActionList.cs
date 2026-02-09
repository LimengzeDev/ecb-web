using System;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Design;

namespace System.Windows.Forms.Design
{
	// Token: 0x0200030B RID: 779
	internal class ListViewActionList : DesignerActionList
	{
		// Token: 0x06001ED3 RID: 7891 RVA: 0x000B874C File Offset: 0x000B694C
		public ListViewActionList(ComponentDesigner designer) : base(designer.Component)
		{
			this._designer = designer;
		}

		// Token: 0x06001ED4 RID: 7892 RVA: 0x000B8761 File Offset: 0x000B6961
		public void InvokeItemsDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Items");
		}

		// Token: 0x06001ED5 RID: 7893 RVA: 0x000B877A File Offset: 0x000B697A
		public void InvokeColumnsDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Columns");
		}

		// Token: 0x06001ED6 RID: 7894 RVA: 0x000B8793 File Offset: 0x000B6993
		public void InvokeGroupsDialog()
		{
			EditorServiceContext.EditValue(this._designer, base.Component, "Groups");
		}

		// Token: 0x1700069B RID: 1691
		// (get) Token: 0x06001ED7 RID: 7895 RVA: 0x000B87AC File Offset: 0x000B69AC
		// (set) Token: 0x06001ED8 RID: 7896 RVA: 0x000B87BE File Offset: 0x000B69BE
		public View View
		{
			get
			{
				return ((ListView)base.Component).View;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["View"].SetValue(base.Component, value);
			}
		}

		// Token: 0x1700069C RID: 1692
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000B87E6 File Offset: 0x000B69E6
		// (set) Token: 0x06001EDA RID: 7898 RVA: 0x000B87F8 File Offset: 0x000B69F8
		public ImageList LargeImageList
		{
			get
			{
				return ((ListView)base.Component).LargeImageList;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["LargeImageList"].SetValue(base.Component, value);
			}
		}

		// Token: 0x1700069D RID: 1693
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000B881B File Offset: 0x000B6A1B
		// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000B882D File Offset: 0x000B6A2D
		public ImageList SmallImageList
		{
			get
			{
				return ((ListView)base.Component).SmallImageList;
			}
			set
			{
				TypeDescriptor.GetProperties(base.Component)["SmallImageList"].SetValue(base.Component, value);
			}
		}

		// Token: 0x06001EDD RID: 7901 RVA: 0x000B8850 File Offset: 0x000B6A50
		public override DesignerActionItemCollection GetSortedActionItems()
		{
			return new DesignerActionItemCollection
			{
				new DesignerActionMethodItem(this, "InvokeItemsDialog", SR.GetString("ListViewActionListEditItemsDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListEditItemsDescription"), true),
				new DesignerActionMethodItem(this, "InvokeColumnsDialog", SR.GetString("ListViewActionListEditColumnsDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListEditColumnsDescription"), true),
				new DesignerActionMethodItem(this, "InvokeGroupsDialog", SR.GetString("ListViewActionListEditGroupsDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListEditGroupsDescription"), true),
				new DesignerActionPropertyItem("View", SR.GetString("ListViewActionListViewDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListViewDescription")),
				new DesignerActionPropertyItem("SmallImageList", SR.GetString("ListViewActionListSmallImagesDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListSmallImagesDescription")),
				new DesignerActionPropertyItem("LargeImageList", SR.GetString("ListViewActionListLargeImagesDisplayName"), SR.GetString("PropertiesCategoryName"), SR.GetString("ListViewActionListLargeImagesDescription"))
			};
		}

		// Token: 0x040017DC RID: 6108
		private ComponentDesigner _designer;
	}
}
