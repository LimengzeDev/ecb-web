using System;
using System.ComponentModel;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x020002DE RID: 734
	[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
	internal sealed partial class MdiWindowDialog : Form
	{
		// Token: 0x06002C3D RID: 11325 RVA: 0x000CE7C4 File Offset: 0x000CC9C4
		public MdiWindowDialog()
		{
			this.InitializeComponent();
		}

		// Token: 0x17000ABB RID: 2747
		// (get) Token: 0x06002C3E RID: 11326 RVA: 0x000CE7D2 File Offset: 0x000CC9D2
		public Form ActiveChildForm
		{
			get
			{
				return this.active;
			}
		}

		// Token: 0x06002C3F RID: 11327 RVA: 0x000CE7DC File Offset: 0x000CC9DC
		public void SetItems(Form active, Form[] all)
		{
			int selectedIndex = 0;
			for (int i = 0; i < all.Length; i++)
			{
				if (all[i].Visible)
				{
					int num = this.itemList.Items.Add(new MdiWindowDialog.ListItem(all[i]));
					if (all[i].Equals(active))
					{
						selectedIndex = num;
					}
				}
			}
			this.active = active;
			this.itemList.SelectedIndex = selectedIndex;
		}

		// Token: 0x06002C40 RID: 11328 RVA: 0x000CE83C File Offset: 0x000CCA3C
		private void ItemList_doubleClick(object source, EventArgs e)
		{
			this.okButton.PerformClick();
		}

		// Token: 0x06002C41 RID: 11329 RVA: 0x000CE84C File Offset: 0x000CCA4C
		private void ItemList_selectedIndexChanged(object source, EventArgs e)
		{
			MdiWindowDialog.ListItem listItem = (MdiWindowDialog.ListItem)this.itemList.SelectedItem;
			if (listItem != null)
			{
				this.active = listItem.form;
			}
		}

		// Token: 0x040012ED RID: 4845
		private Form active;

		// Token: 0x02000618 RID: 1560
		private class ListItem
		{
			// Token: 0x06005DEE RID: 24046 RVA: 0x00186252 File Offset: 0x00184452
			public ListItem(Form f)
			{
				this.form = f;
			}

			// Token: 0x06005DEF RID: 24047 RVA: 0x00186261 File Offset: 0x00184461
			public override string ToString()
			{
				return this.form.Text;
			}

			// Token: 0x04003A17 RID: 14871
			public Form form;
		}
	}
}
