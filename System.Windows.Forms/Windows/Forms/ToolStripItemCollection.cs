using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Design;
using System.Security.Permissions;
using System.Windows.Forms.Layout;

namespace System.Windows.Forms
{
	// Token: 0x020003C0 RID: 960
	[Editor("System.Windows.Forms.Design.ToolStripCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	[ListBindable(false)]
	[UIPermission(SecurityAction.InheritanceDemand, Window = UIPermissionWindow.AllWindows)]
	public class ToolStripItemCollection : ArrangedElementCollection, IList, ICollection, IEnumerable
	{
		// Token: 0x06004038 RID: 16440 RVA: 0x00115DF0 File Offset: 0x00113FF0
		internal ToolStripItemCollection(ToolStrip owner, bool itemsCollection) : this(owner, itemsCollection, false)
		{
		}

		// Token: 0x06004039 RID: 16441 RVA: 0x00115DFB File Offset: 0x00113FFB
		internal ToolStripItemCollection(ToolStrip owner, bool itemsCollection, bool isReadOnly)
		{
			this.lastAccessedIndex = -1;
			base..ctor();
			this.owner = owner;
			this.itemsCollection = itemsCollection;
			this.isReadOnly = isReadOnly;
		}

		// Token: 0x0600403A RID: 16442 RVA: 0x00115E1F File Offset: 0x0011401F
		public ToolStripItemCollection(ToolStrip owner, ToolStripItem[] value)
		{
			this.lastAccessedIndex = -1;
			base..ctor();
			if (owner == null)
			{
				throw new ArgumentNullException("owner");
			}
			this.owner = owner;
			this.AddRange(value);
		}

		// Token: 0x1700100C RID: 4108
		public virtual ToolStripItem this[int index]
		{
			get
			{
				return (ToolStripItem)base.InnerList[index];
			}
		}

		// Token: 0x1700100D RID: 4109
		public virtual ToolStripItem this[string key]
		{
			get
			{
				if (key == null || key.Length == 0)
				{
					return null;
				}
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					return (ToolStripItem)base.InnerList[index];
				}
				return null;
			}
		}

		// Token: 0x0600403D RID: 16445 RVA: 0x00115E9E File Offset: 0x0011409E
		public ToolStripItem Add(string text)
		{
			return this.Add(text, null, null);
		}

		// Token: 0x0600403E RID: 16446 RVA: 0x00115EA9 File Offset: 0x001140A9
		public ToolStripItem Add(Image image)
		{
			return this.Add(null, image, null);
		}

		// Token: 0x0600403F RID: 16447 RVA: 0x00115EB4 File Offset: 0x001140B4
		public ToolStripItem Add(string text, Image image)
		{
			return this.Add(text, image, null);
		}

		// Token: 0x06004040 RID: 16448 RVA: 0x00115EC0 File Offset: 0x001140C0
		public ToolStripItem Add(string text, Image image, EventHandler onClick)
		{
			ToolStripItem toolStripItem = this.owner.CreateDefaultItem(text, image, onClick);
			this.Add(toolStripItem);
			return toolStripItem;
		}

		// Token: 0x06004041 RID: 16449 RVA: 0x00115EE8 File Offset: 0x001140E8
		public int Add(ToolStripItem value)
		{
			this.CheckCanAddOrInsertItem(value);
			this.SetOwner(value);
			int result = base.InnerList.Add(value);
			if (this.itemsCollection && this.owner != null)
			{
				this.owner.OnItemAddedInternal(value);
				this.owner.OnItemAdded(new ToolStripItemEventArgs(value));
			}
			return result;
		}

		// Token: 0x06004042 RID: 16450 RVA: 0x00115F40 File Offset: 0x00114140
		public void AddRange(ToolStripItem[] toolStripItems)
		{
			if (toolStripItems == null)
			{
				throw new ArgumentNullException("toolStripItems");
			}
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			using (new LayoutTransaction(this.owner, this.owner, PropertyNames.Items))
			{
				for (int i = 0; i < toolStripItems.Length; i++)
				{
					this.Add(toolStripItems[i]);
				}
			}
		}

		// Token: 0x06004043 RID: 16451 RVA: 0x00115FC0 File Offset: 0x001141C0
		public void AddRange(ToolStripItemCollection toolStripItems)
		{
			if (toolStripItems == null)
			{
				throw new ArgumentNullException("toolStripItems");
			}
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			using (new LayoutTransaction(this.owner, this.owner, PropertyNames.Items))
			{
				int count = toolStripItems.Count;
				for (int i = 0; i < count; i++)
				{
					this.Add(toolStripItems[i]);
				}
			}
		}

		// Token: 0x06004044 RID: 16452 RVA: 0x00116048 File Offset: 0x00114248
		public bool Contains(ToolStripItem value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x06004045 RID: 16453 RVA: 0x00116058 File Offset: 0x00114258
		public virtual void Clear()
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			if (this.Count == 0)
			{
				return;
			}
			ToolStripOverflow toolStripOverflow = null;
			if (this.owner != null && !this.owner.IsDisposingItems)
			{
				this.owner.SuspendLayout();
				toolStripOverflow = this.owner.GetOverflow();
				if (toolStripOverflow != null)
				{
					toolStripOverflow.SuspendLayout();
				}
			}
			try
			{
				while (this.Count != 0)
				{
					this.RemoveAt(this.Count - 1);
				}
			}
			finally
			{
				if (toolStripOverflow != null)
				{
					toolStripOverflow.ResumeLayout(false);
				}
				if (this.owner != null && !this.owner.IsDisposingItems)
				{
					this.owner.ResumeLayout();
				}
			}
		}

		// Token: 0x06004046 RID: 16454 RVA: 0x00116114 File Offset: 0x00114314
		public virtual bool ContainsKey(string key)
		{
			return this.IsValidIndex(this.IndexOfKey(key));
		}

		// Token: 0x06004047 RID: 16455 RVA: 0x00116124 File Offset: 0x00114324
		private void CheckCanAddOrInsertItem(ToolStripItem value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			ToolStripDropDown toolStripDropDown = this.owner as ToolStripDropDown;
			if (toolStripDropDown != null)
			{
				if (toolStripDropDown.OwnerItem == value)
				{
					throw new NotSupportedException(SR.GetString("ToolStripItemCircularReference"));
				}
				if (value is ToolStripControlHost && !(value is ToolStripScrollButton) && toolStripDropDown.IsRestrictedWindow)
				{
					IntSecurity.AllWindows.Demand();
				}
			}
		}

		// Token: 0x06004048 RID: 16456 RVA: 0x001161A4 File Offset: 0x001143A4
		public ToolStripItem[] Find(string key, bool searchAllChildren)
		{
			if (key == null || key.Length == 0)
			{
				throw new ArgumentNullException("key", SR.GetString("FindKeyMayNotBeEmptyOrNull"));
			}
			ArrayList arrayList = this.FindInternal(key, searchAllChildren, this, new ArrayList());
			ToolStripItem[] array = new ToolStripItem[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06004049 RID: 16457 RVA: 0x001161F8 File Offset: 0x001143F8
		private ArrayList FindInternal(string key, bool searchAllChildren, ToolStripItemCollection itemsToLookIn, ArrayList foundItems)
		{
			if (itemsToLookIn == null || foundItems == null)
			{
				return null;
			}
			try
			{
				for (int i = 0; i < itemsToLookIn.Count; i++)
				{
					if (itemsToLookIn[i] != null && WindowsFormsUtils.SafeCompareStrings(itemsToLookIn[i].Name, key, true))
					{
						foundItems.Add(itemsToLookIn[i]);
					}
				}
				if (searchAllChildren)
				{
					for (int j = 0; j < itemsToLookIn.Count; j++)
					{
						ToolStripDropDownItem toolStripDropDownItem = itemsToLookIn[j] as ToolStripDropDownItem;
						if (toolStripDropDownItem != null && toolStripDropDownItem.HasDropDownItems)
						{
							foundItems = this.FindInternal(key, searchAllChildren, toolStripDropDownItem.DropDownItems, foundItems);
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsCriticalException(ex))
				{
					throw;
				}
			}
			return foundItems;
		}

		// Token: 0x1700100E RID: 4110
		// (get) Token: 0x0600404A RID: 16458 RVA: 0x001162AC File Offset: 0x001144AC
		public override bool IsReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
		}

		// Token: 0x0600404B RID: 16459 RVA: 0x001162B4 File Offset: 0x001144B4
		void IList.Clear()
		{
			this.Clear();
		}

		// Token: 0x1700100F RID: 4111
		// (get) Token: 0x0600404C RID: 16460 RVA: 0x001162BC File Offset: 0x001144BC
		bool IList.IsFixedSize
		{
			get
			{
				return base.InnerList.IsFixedSize;
			}
		}

		// Token: 0x0600404D RID: 16461 RVA: 0x00116048 File Offset: 0x00114248
		bool IList.Contains(object value)
		{
			return base.InnerList.Contains(value);
		}

		// Token: 0x0600404E RID: 16462 RVA: 0x001162C9 File Offset: 0x001144C9
		void IList.RemoveAt(int index)
		{
			this.RemoveAt(index);
		}

		// Token: 0x0600404F RID: 16463 RVA: 0x001162D2 File Offset: 0x001144D2
		void IList.Remove(object value)
		{
			this.Remove(value as ToolStripItem);
		}

		// Token: 0x06004050 RID: 16464 RVA: 0x001162E0 File Offset: 0x001144E0
		int IList.Add(object value)
		{
			return this.Add(value as ToolStripItem);
		}

		// Token: 0x06004051 RID: 16465 RVA: 0x001162EE File Offset: 0x001144EE
		int IList.IndexOf(object value)
		{
			return this.IndexOf(value as ToolStripItem);
		}

		// Token: 0x06004052 RID: 16466 RVA: 0x001162FC File Offset: 0x001144FC
		void IList.Insert(int index, object value)
		{
			this.Insert(index, value as ToolStripItem);
		}

		// Token: 0x17001010 RID: 4112
		object IList.this[int index]
		{
			get
			{
				return base.InnerList[index];
			}
			set
			{
				throw new NotSupportedException(SR.GetString("ToolStripCollectionMustInsertAndRemove"));
			}
		}

		// Token: 0x06004055 RID: 16469 RVA: 0x0011632C File Offset: 0x0011452C
		public void Insert(int index, ToolStripItem value)
		{
			this.CheckCanAddOrInsertItem(value);
			this.SetOwner(value);
			base.InnerList.Insert(index, value);
			if (this.itemsCollection && this.owner != null)
			{
				if (this.owner.IsHandleCreated)
				{
					LayoutTransaction.DoLayout(this.owner, value, PropertyNames.Parent);
				}
				else
				{
					CommonProperties.xClearPreferredSizeCache(this.owner);
				}
				this.owner.OnItemAddedInternal(value);
				this.owner.OnItemAdded(new ToolStripItemEventArgs(value));
			}
		}

		// Token: 0x06004056 RID: 16470 RVA: 0x001163AC File Offset: 0x001145AC
		public int IndexOf(ToolStripItem value)
		{
			return base.InnerList.IndexOf(value);
		}

		// Token: 0x06004057 RID: 16471 RVA: 0x001163BC File Offset: 0x001145BC
		public virtual int IndexOfKey(string key)
		{
			if (key == null || key.Length == 0)
			{
				return -1;
			}
			if (this.IsValidIndex(this.lastAccessedIndex) && WindowsFormsUtils.SafeCompareStrings(this[this.lastAccessedIndex].Name, key, true))
			{
				return this.lastAccessedIndex;
			}
			for (int i = 0; i < this.Count; i++)
			{
				if (WindowsFormsUtils.SafeCompareStrings(this[i].Name, key, true))
				{
					this.lastAccessedIndex = i;
					return i;
				}
			}
			this.lastAccessedIndex = -1;
			return -1;
		}

		// Token: 0x06004058 RID: 16472 RVA: 0x0011643C File Offset: 0x0011463C
		private bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.Count;
		}

		// Token: 0x06004059 RID: 16473 RVA: 0x00116450 File Offset: 0x00114650
		private void OnAfterRemove(ToolStripItem item)
		{
			if (this.itemsCollection)
			{
				ToolStrip toolStrip = null;
				if (item != null)
				{
					toolStrip = item.ParentInternal;
					item.SetOwner(null);
				}
				if (this.owner != null)
				{
					this.owner.OnItemRemovedInternal(item);
					if (!this.owner.IsDisposingItems)
					{
						ToolStripItemEventArgs e = new ToolStripItemEventArgs(item);
						this.owner.OnItemRemoved(e);
						if (toolStrip != null && toolStrip != this.owner)
						{
							toolStrip.OnItemVisibleChanged(e, false);
						}
					}
				}
			}
		}

		// Token: 0x0600405A RID: 16474 RVA: 0x001164C0 File Offset: 0x001146C0
		public void Remove(ToolStripItem value)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			base.InnerList.Remove(value);
			this.OnAfterRemove(value);
		}

		// Token: 0x0600405B RID: 16475 RVA: 0x001164F0 File Offset: 0x001146F0
		public void RemoveAt(int index)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			ToolStripItem item = null;
			if (index < this.Count && index >= 0)
			{
				item = (ToolStripItem)base.InnerList[index];
			}
			base.InnerList.RemoveAt(index);
			this.OnAfterRemove(item);
		}

		// Token: 0x0600405C RID: 16476 RVA: 0x0011654C File Offset: 0x0011474C
		public virtual void RemoveByKey(string key)
		{
			if (this.IsReadOnly)
			{
				throw new NotSupportedException(SR.GetString("ToolStripItemCollectionIsReadOnly"));
			}
			int index = this.IndexOfKey(key);
			if (this.IsValidIndex(index))
			{
				this.RemoveAt(index);
			}
		}

		// Token: 0x0600405D RID: 16477 RVA: 0x00116589 File Offset: 0x00114789
		public void CopyTo(ToolStripItem[] array, int index)
		{
			base.InnerList.CopyTo(array, index);
		}

		// Token: 0x0600405E RID: 16478 RVA: 0x00116598 File Offset: 0x00114798
		internal void MoveItem(ToolStripItem value)
		{
			if (value.ParentInternal != null)
			{
				int num = value.ParentInternal.Items.IndexOf(value);
				if (num >= 0)
				{
					value.ParentInternal.Items.RemoveAt(num);
				}
			}
			this.Add(value);
		}

		// Token: 0x0600405F RID: 16479 RVA: 0x001165DC File Offset: 0x001147DC
		internal void MoveItem(int index, ToolStripItem value)
		{
			if (index == this.Count)
			{
				this.MoveItem(value);
				return;
			}
			if (value.ParentInternal != null)
			{
				int num = value.ParentInternal.Items.IndexOf(value);
				if (num >= 0)
				{
					value.ParentInternal.Items.RemoveAt(num);
					if (value.ParentInternal == this.owner && index > num)
					{
						index--;
					}
				}
			}
			this.Insert(index, value);
		}

		// Token: 0x06004060 RID: 16480 RVA: 0x00116648 File Offset: 0x00114848
		private void SetOwner(ToolStripItem item)
		{
			if (this.itemsCollection && item != null)
			{
				if (item.Owner != null)
				{
					item.Owner.Items.Remove(item);
				}
				item.SetOwner(this.owner);
				if (item.Renderer != null)
				{
					item.Renderer.InitializeItem(item);
				}
			}
		}

		// Token: 0x04002499 RID: 9369
		private ToolStrip owner;

		// Token: 0x0400249A RID: 9370
		private bool itemsCollection;

		// Token: 0x0400249B RID: 9371
		private bool isReadOnly;

		// Token: 0x0400249C RID: 9372
		private int lastAccessedIndex;
	}
}
