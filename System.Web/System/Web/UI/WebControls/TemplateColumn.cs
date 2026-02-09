using System;
using System.ComponentModel;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004F1 RID: 1265
	public class TemplateColumn : DataGridColumn
	{
		// Token: 0x1700125E RID: 4702
		// (get) Token: 0x06003F06 RID: 16134 RVA: 0x000CA95D File Offset: 0x000C8B5D
		// (set) Token: 0x06003F07 RID: 16135 RVA: 0x000CA965 File Offset: 0x000C8B65
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_EditItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate EditItemTemplate
		{
			get
			{
				return this.editItemTemplate;
			}
			set
			{
				this.editItemTemplate = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x1700125F RID: 4703
		// (get) Token: 0x06003F08 RID: 16136 RVA: 0x000CA974 File Offset: 0x000C8B74
		// (set) Token: 0x06003F09 RID: 16137 RVA: 0x000CA97C File Offset: 0x000C8B7C
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_FooterTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate FooterTemplate
		{
			get
			{
				return this.footerTemplate;
			}
			set
			{
				this.footerTemplate = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17001260 RID: 4704
		// (get) Token: 0x06003F0A RID: 16138 RVA: 0x000CA98B File Offset: 0x000C8B8B
		// (set) Token: 0x06003F0B RID: 16139 RVA: 0x000CA993 File Offset: 0x000C8B93
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_HeaderTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate HeaderTemplate
		{
			get
			{
				return this.headerTemplate;
			}
			set
			{
				this.headerTemplate = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x17001261 RID: 4705
		// (get) Token: 0x06003F0C RID: 16140 RVA: 0x000CA9A2 File Offset: 0x000C8BA2
		// (set) Token: 0x06003F0D RID: 16141 RVA: 0x000CA9AA File Offset: 0x000C8BAA
		[Browsable(false)]
		[DefaultValue(null)]
		[WebSysDescription("TemplateColumn_ItemTemplate")]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(DataGridItem))]
		public virtual ITemplate ItemTemplate
		{
			get
			{
				return this.itemTemplate;
			}
			set
			{
				this.itemTemplate = value;
				this.OnColumnChanged();
			}
		}

		// Token: 0x06003F0E RID: 16142 RVA: 0x000CA9BC File Offset: 0x000C8BBC
		public override void InitializeCell(TableCell cell, int columnIndex, ListItemType itemType)
		{
			base.InitializeCell(cell, columnIndex, itemType);
			ITemplate template = null;
			switch (itemType)
			{
			case ListItemType.Header:
				template = this.headerTemplate;
				goto IL_55;
			case ListItemType.Footer:
				template = this.footerTemplate;
				goto IL_55;
			case ListItemType.Item:
			case ListItemType.AlternatingItem:
			case ListItemType.SelectedItem:
				break;
			case ListItemType.EditItem:
				if (this.editItemTemplate != null)
				{
					template = this.editItemTemplate;
					goto IL_55;
				}
				break;
			default:
				goto IL_55;
			}
			template = this.itemTemplate;
			IL_55:
			if (template != null)
			{
				cell.Text = string.Empty;
				template.InstantiateIn(cell);
				return;
			}
			if (itemType == ListItemType.Item || itemType == ListItemType.AlternatingItem || itemType == ListItemType.SelectedItem || itemType == ListItemType.EditItem)
			{
				cell.Text = "&nbsp;";
			}
		}

		// Token: 0x04002425 RID: 9253
		private ITemplate headerTemplate;

		// Token: 0x04002426 RID: 9254
		private ITemplate footerTemplate;

		// Token: 0x04002427 RID: 9255
		private ITemplate itemTemplate;

		// Token: 0x04002428 RID: 9256
		private ITemplate editItemTemplate;
	}
}
