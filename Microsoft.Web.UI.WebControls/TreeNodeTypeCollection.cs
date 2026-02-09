using System;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000039 RID: 57
	public class TreeNodeTypeCollection : BaseChildNodeCollection
	{
		// Token: 0x060003BC RID: 956 RVA: 0x00011B88 File Offset: 0x00010B88
		public TreeNodeTypeCollection()
		{
			this._Parent = null;
		}

		// Token: 0x060003BD RID: 957 RVA: 0x00011BA4 File Offset: 0x00010BA4
		public TreeNodeTypeCollection(object parent)
		{
			this._Parent = parent;
		}

		// Token: 0x170000F6 RID: 246
		// (get) Token: 0x060003BE RID: 958 RVA: 0x00011BC0 File Offset: 0x00010BC0
		// (set) Token: 0x060003BF RID: 959 RVA: 0x00011BD4 File Offset: 0x00010BD4
		public object Parent
		{
			get
			{
				return this._Parent;
			}
			set
			{
				this._Parent = value;
				if (value != null)
				{
					foreach (object obj in this)
					{
						TreeNodeType itemProperties = (TreeNodeType)obj;
						this.SetItemProperties(itemProperties);
					}
				}
			}
		}

		// Token: 0x060003C0 RID: 960 RVA: 0x00011C40 File Offset: 0x00010C40
		private void SetItemProperties(TreeNodeType item)
		{
			item._Parent = this.Parent;
		}

		// Token: 0x060003C1 RID: 961 RVA: 0x00011C5C File Offset: 0x00010C5C
		protected override void OnInsert(int index, object value)
		{
			this.SetItemProperties((TreeNodeType)value);
			base.OnInsert(index, value);
		}

		// Token: 0x060003C2 RID: 962 RVA: 0x00011C80 File Offset: 0x00010C80
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.SetItemProperties((TreeNodeType)newValue);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060003C3 RID: 963 RVA: 0x00011CA4 File Offset: 0x00010CA4
		public void Add(TreeNodeType item)
		{
			base.List.Add(item);
		}

		// Token: 0x060003C4 RID: 964 RVA: 0x00011CC0 File Offset: 0x00010CC0
		public void AddAt(int index, TreeNodeType item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x060003C5 RID: 965 RVA: 0x00011CDC File Offset: 0x00010CDC
		public bool Contains(TreeNodeType item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x00011CF8 File Offset: 0x00010CF8
		public int IndexOf(TreeNodeType item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x060003C7 RID: 967 RVA: 0x00011D14 File Offset: 0x00010D14
		public void Remove(TreeNodeType item)
		{
			base.List.Remove(item);
		}

		// Token: 0x170000F7 RID: 247
		public TreeNodeType this[int index]
		{
			get
			{
				return (TreeNodeType)base.List[index];
			}
		}

		// Token: 0x0400009A RID: 154
		private object _Parent;
	}
}
