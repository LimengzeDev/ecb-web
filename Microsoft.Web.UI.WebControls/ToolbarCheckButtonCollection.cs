using System;
using System.Collections;
using System.Web.UI;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000016 RID: 22
	public class ToolbarCheckButtonCollection : BaseChildNodeCollection
	{
		// Token: 0x0600010A RID: 266 RVA: 0x00006188 File Offset: 0x00005188
		public ToolbarCheckButtonCollection()
		{
		}

		// Token: 0x0600010B RID: 267 RVA: 0x0000619C File Offset: 0x0000519C
		public ToolbarCheckButtonCollection(ToolbarCheckGroup parent)
		{
			this._Parent = parent;
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600010C RID: 268 RVA: 0x000061B8 File Offset: 0x000051B8
		private Toolbar ParentToolbar
		{
			get
			{
				if (this._Parent == null)
				{
					return null;
				}
				return this._Parent.ParentToolbar;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600010D RID: 269 RVA: 0x000061DC File Offset: 0x000051DC
		private ToolbarCheckGroup ParentCheckGroup
		{
			get
			{
				return this._Parent;
			}
		}

		// Token: 0x0600010E RID: 270 RVA: 0x000061F0 File Offset: 0x000051F0
		protected override void OnInsert(int index, object value)
		{
			ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)value;
			IList list = null;
			if (toolbarCheckButton.Group != null)
			{
				list = toolbarCheckButton.Group.Items;
			}
			else if (toolbarCheckButton.ParentToolbar != null)
			{
				list = toolbarCheckButton.ParentToolbar.Items;
			}
			if (list != null)
			{
				list.Remove(toolbarCheckButton);
			}
			if (!base.Reloading && ((IStateManager)this).IsTrackingViewState && this.ParentCheckGroup.SelectedCheckButton != null && toolbarCheckButton.Selected)
			{
				this.ParentCheckGroup.SelectedCheckButton.SetSelected(false);
			}
			this.SetItemProperties(toolbarCheckButton);
			base.OnInsert(index, value);
		}

		// Token: 0x0600010F RID: 271 RVA: 0x00006280 File Offset: 0x00005280
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			ToolbarCheckGroup parentCheckGroup = this.ParentCheckGroup;
			if (!base.Reloading && parentCheckGroup != null && ((IStateManager)this).IsTrackingViewState)
			{
				parentCheckGroup.ResolveSelectedItems();
			}
		}

		// Token: 0x06000110 RID: 272 RVA: 0x000062B8 File Offset: 0x000052B8
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)value;
			ToolbarCheckGroup parentCheckGroup = this.ParentCheckGroup;
			if (!base.Reloading && parentCheckGroup != null && toolbarCheckButton.Selected)
			{
				parentCheckGroup.ResolveSelectedItems();
			}
			toolbarCheckButton.SetParentCheckGroup(null);
			toolbarCheckButton.SetParentToolbar(null);
		}

		// Token: 0x06000111 RID: 273 RVA: 0x00006304 File Offset: 0x00005304
		protected override void OnClear()
		{
			foreach (object obj in base.List)
			{
				ToolbarCheckButton toolbarCheckButton = (ToolbarCheckButton)obj;
				toolbarCheckButton.SetParentCheckGroup(null);
				toolbarCheckButton.SetParentToolbar(null);
			}
			base.OnClear();
		}

		// Token: 0x06000112 RID: 274 RVA: 0x00006378 File Offset: 0x00005378
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.SetItemProperties((ToolbarCheckButton)newValue);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x06000113 RID: 275 RVA: 0x0000639C File Offset: 0x0000539C
		private void SetItemProperties(ToolbarCheckButton item)
		{
			item.SetParentToolbar(this.ParentToolbar);
			item.SetParentCheckGroup(this.ParentCheckGroup);
		}

		// Token: 0x06000114 RID: 276 RVA: 0x000063C4 File Offset: 0x000053C4
		internal void SetParent(ToolbarCheckGroup parentCheckGroup)
		{
			this._Parent = parentCheckGroup;
			foreach (object obj in this)
			{
				ToolbarCheckButton itemProperties = (ToolbarCheckButton)obj;
				this.SetItemProperties(itemProperties);
			}
		}

		// Token: 0x06000115 RID: 277 RVA: 0x0000642C File Offset: 0x0000542C
		public void Add(ToolbarCheckButton item)
		{
			if (!this.Contains(item))
			{
				base.List.Add(item);
			}
		}

		// Token: 0x06000116 RID: 278 RVA: 0x00006450 File Offset: 0x00005450
		public void AddAt(int index, ToolbarCheckButton item)
		{
			if (!this.Contains(item))
			{
				base.List.Insert(index, item);
			}
		}

		// Token: 0x06000117 RID: 279 RVA: 0x00006474 File Offset: 0x00005474
		public bool Contains(ToolbarCheckButton item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x06000118 RID: 280 RVA: 0x00006490 File Offset: 0x00005490
		public int IndexOf(ToolbarCheckButton item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x06000119 RID: 281 RVA: 0x000064AC File Offset: 0x000054AC
		public void Remove(ToolbarCheckButton item)
		{
			base.List.Remove(item);
		}

		// Token: 0x17000023 RID: 35
		public ToolbarCheckButton this[int index]
		{
			get
			{
				return (ToolbarCheckButton)base.List[index];
			}
		}

		// Token: 0x04000040 RID: 64
		private ToolbarCheckGroup _Parent;
	}
}
