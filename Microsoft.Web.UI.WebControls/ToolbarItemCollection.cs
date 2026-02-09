using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000015 RID: 21
	[Editor(typeof(ToolbarItemCollectionEditor), typeof(UITypeEditor))]
	public class ToolbarItemCollection : BaseChildNodeCollection
	{
		// Token: 0x060000FA RID: 250 RVA: 0x00005DC0 File Offset: 0x00004DC0
		public ToolbarItemCollection()
		{
			this._Parent = null;
		}

		// Token: 0x060000FB RID: 251 RVA: 0x00005DDC File Offset: 0x00004DDC
		public ToolbarItemCollection(Toolbar parent)
		{
			this._Parent = parent;
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x060000FC RID: 252 RVA: 0x00005DF8 File Offset: 0x00004DF8
		private Toolbar ParentToolbar
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x060000FD RID: 253 RVA: 0x00005E0C File Offset: 0x00004E0C
		protected override void OnInsert(int index, object value)
		{
			ToolbarItem toolbarItem = (ToolbarItem)value;
			IList list = null;
			if (toolbarItem is ToolbarCheckButton && ((ToolbarCheckButton)toolbarItem).Group != null)
			{
				list = ((ToolbarCheckButton)toolbarItem).Group.Items;
			}
			else if (toolbarItem.ParentToolbar != null)
			{
				list = toolbarItem.ParentToolbar.Items;
			}
			if (list != null)
			{
				list.Remove(toolbarItem);
			}
			this.SetItemProperties((ToolbarItem)value);
			base.OnInsert(index, value);
		}

		// Token: 0x060000FE RID: 254 RVA: 0x00005E7C File Offset: 0x00004E7C
		protected override void OnRemoveComplete(int index, object value)
		{
			((ToolbarItem)value).SetParentToolbar(null);
		}

		// Token: 0x060000FF RID: 255 RVA: 0x00005E98 File Offset: 0x00004E98
		protected override void OnClear()
		{
			foreach (object obj in base.List)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				toolbarItem.SetParentToolbar(null);
			}
			base.OnClear();
		}

		// Token: 0x06000100 RID: 256 RVA: 0x00005F04 File Offset: 0x00004F04
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.SetItemProperties((ToolbarItem)newValue);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x06000101 RID: 257 RVA: 0x00005F28 File Offset: 0x00004F28
		private void SetItemProperties(ToolbarItem item)
		{
			item.SetParentToolbar(this.ParentToolbar);
		}

		// Token: 0x06000102 RID: 258 RVA: 0x00005F44 File Offset: 0x00004F44
		public void Add(ToolbarItem item)
		{
			if (!this.Contains(item))
			{
				base.List.Add(item);
			}
		}

		// Token: 0x06000103 RID: 259 RVA: 0x00005F68 File Offset: 0x00004F68
		public void AddAt(int index, ToolbarItem item)
		{
			if (!this.Contains(item))
			{
				base.List.Insert(index, item);
			}
		}

		// Token: 0x06000104 RID: 260 RVA: 0x00005F8C File Offset: 0x00004F8C
		public bool Contains(ToolbarItem item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x06000105 RID: 261 RVA: 0x00005FA8 File Offset: 0x00004FA8
		public int IndexOf(ToolbarItem item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x06000106 RID: 262 RVA: 0x00005FC4 File Offset: 0x00004FC4
		public int FlatIndexOf(ToolbarItem item)
		{
			if (item is ToolbarCheckGroup)
			{
				return -1;
			}
			int num = 0;
			foreach (object obj in base.List)
			{
				ToolbarItem toolbarItem = (ToolbarItem)obj;
				if (toolbarItem.Equals(item))
				{
					return num;
				}
				if (toolbarItem is ToolbarCheckGroup)
				{
					ToolbarCheckGroup toolbarCheckGroup = (ToolbarCheckGroup)toolbarItem;
					int num2 = (item is ToolbarCheckButton) ? toolbarCheckGroup.Items.IndexOf((ToolbarCheckButton)item) : -1;
					if (num2 >= 0)
					{
						return num + num2;
					}
					num += toolbarCheckGroup.Items.Count;
				}
				else
				{
					num++;
				}
			}
			return -1;
		}

		// Token: 0x06000107 RID: 263 RVA: 0x00006094 File Offset: 0x00005094
		public ToolbarItem FlatIndexItem(int index)
		{
			if (index >= 0)
			{
				foreach (object obj in base.List)
				{
					ToolbarItem toolbarItem = (ToolbarItem)obj;
					if (toolbarItem is ToolbarCheckGroup)
					{
						ToolbarCheckGroup toolbarCheckGroup = (ToolbarCheckGroup)toolbarItem;
						if (index < toolbarCheckGroup.Items.Count)
						{
							return toolbarCheckGroup.Items[index];
						}
						index -= toolbarCheckGroup.Items.Count;
					}
					else
					{
						index--;
						if (index < 0)
						{
							return toolbarItem;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000108 RID: 264 RVA: 0x0000614C File Offset: 0x0000514C
		public void Remove(ToolbarItem item)
		{
			base.List.Remove(item);
		}

		// Token: 0x17000020 RID: 32
		public ToolbarItem this[int index]
		{
			get
			{
				return (ToolbarItem)base.List[index];
			}
		}

		// Token: 0x0400003F RID: 63
		private Toolbar _Parent;
	}
}
