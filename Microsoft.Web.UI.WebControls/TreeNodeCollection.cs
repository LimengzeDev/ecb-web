using System;
using System.ComponentModel;
using System.Drawing.Design;
using Microsoft.Web.UI.WebControls.Design;

namespace Microsoft.Web.UI.WebControls
{
	// Token: 0x02000038 RID: 56
	[Editor(typeof(TreeNodeCollectionEditor), typeof(UITypeEditor))]
	public class TreeNodeCollection : BaseChildNodeCollection
	{
		// Token: 0x060003AB RID: 939 RVA: 0x0001175C File Offset: 0x0001075C
		public TreeNodeCollection(object parent)
		{
			this._Parent = parent;
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00011778 File Offset: 0x00010778
		public TreeNodeCollection()
		{
			this._Parent = null;
		}

		// Token: 0x170000F4 RID: 244
		// (get) Token: 0x060003AD RID: 941 RVA: 0x00011794 File Offset: 0x00010794
		// (set) Token: 0x060003AE RID: 942 RVA: 0x000117A8 File Offset: 0x000107A8
		public object Parent
		{
			get
			{
				return this._Parent;
			}
			set
			{
				this._Parent = value;
			}
		}

		// Token: 0x060003AF RID: 943 RVA: 0x000117BC File Offset: 0x000107BC
		protected override void OnInsert(int index, object value)
		{
			if (((TreeNode)value)._Parent != null)
			{
				throw new Exception(Util.GetStringResource("TreeNodeAlreadyInCollection"));
			}
			this.SetItemProperties((TreeNode)value);
			if (!base.Reloading)
			{
				TreeView treeView;
				if (this.Parent is TreeNode)
				{
					treeView = ((TreeNode)this.Parent).ParentTreeView;
				}
				else
				{
					treeView = (TreeView)this.Parent;
				}
				if (treeView != null && treeView.IsInitialized)
				{
					this._tnSelected = treeView.GetNodeFromIndex(treeView.SelectedNodeIndex);
				}
			}
			base.OnInsert(index, value);
		}

		// Token: 0x060003B0 RID: 944 RVA: 0x0001184C File Offset: 0x0001084C
		protected override void OnInsertComplete(int index, object value)
		{
			base.OnInsertComplete(index, value);
			if (!base.Reloading)
			{
				TreeView treeView;
				if (this.Parent is TreeNode)
				{
					treeView = ((TreeNode)this.Parent).ParentTreeView;
				}
				else
				{
					treeView = (TreeView)this.Parent;
				}
				if (treeView != null && treeView.IsInitialized)
				{
					if (this._tnSelected != null)
					{
						treeView.SelectedNodeIndex = this._tnSelected.GetNodeIndex();
						return;
					}
					treeView.SelectedNodeIndex = "0";
				}
			}
		}

		// Token: 0x060003B1 RID: 945 RVA: 0x000118C8 File Offset: 0x000108C8
		protected override void OnSet(int index, object oldValue, object newValue)
		{
			this.SetItemProperties((TreeNode)newValue);
			base.OnSet(index, oldValue, newValue);
		}

		// Token: 0x060003B2 RID: 946 RVA: 0x000118EC File Offset: 0x000108EC
		private void SetItemProperties(TreeNode item)
		{
			item._Parent = this.Parent;
		}

		// Token: 0x060003B3 RID: 947 RVA: 0x00011908 File Offset: 0x00010908
		public void Add(TreeNode item)
		{
			base.List.Add(item);
		}

		// Token: 0x060003B4 RID: 948 RVA: 0x00011924 File Offset: 0x00010924
		public void AddAt(int index, TreeNode item)
		{
			base.List.Insert(index, item);
		}

		// Token: 0x060003B5 RID: 949 RVA: 0x00011940 File Offset: 0x00010940
		public bool Contains(TreeNode item)
		{
			return base.List.Contains(item);
		}

		// Token: 0x060003B6 RID: 950 RVA: 0x0001195C File Offset: 0x0001095C
		public int IndexOf(TreeNode item)
		{
			return base.List.IndexOf(item);
		}

		// Token: 0x060003B7 RID: 951 RVA: 0x00011978 File Offset: 0x00010978
		public void Remove(TreeNode item)
		{
			base.List.Remove(item);
		}

		// Token: 0x060003B8 RID: 952 RVA: 0x00011994 File Offset: 0x00010994
		protected override void OnRemove(int index, object value)
		{
			if (!base.Reloading)
			{
				TreeNode treeNode = (TreeNode)value;
				TreeView parentTreeView = treeNode.ParentTreeView;
				if (parentTreeView != null)
				{
					if (parentTreeView.SelectedNodeIndex.IndexOf(treeNode.GetNodeIndex()) == 0)
					{
						TreeNode tnSelected = null;
						if (base.Count > 1)
						{
							if (index == base.Count - 1)
							{
								tnSelected = this[index - 1];
							}
							else
							{
								tnSelected = this[index + 1];
							}
						}
						else if (this.Parent != null && this.Parent is TreeNode)
						{
							tnSelected = (TreeNode)this.Parent;
						}
						this._tnSelected = tnSelected;
					}
					else
					{
						this._tnSelected = parentTreeView.GetNodeFromIndex(parentTreeView.SelectedNodeIndex);
					}
				}
			}
			base.OnRemove(index, value);
		}

		// Token: 0x060003B9 RID: 953 RVA: 0x00011A44 File Offset: 0x00010A44
		protected override void OnRemoveComplete(int index, object value)
		{
			base.OnRemoveComplete(index, value);
			TreeNode treeNode = (TreeNode)value;
			treeNode.ParentTreeView = null;
			treeNode._Parent = null;
			TreeView treeView = (this.Parent is TreeNode) ? ((TreeNode)this.Parent).ParentTreeView : ((TreeView)this.Parent);
			if (!base.Reloading && treeView != null)
			{
				if (this._tnSelected != null)
				{
					treeView.SelectedNodeIndex = this._tnSelected.GetNodeIndex();
				}
				else
				{
					treeView.SelectedNodeIndex = null;
				}
				if (treeView.HoverNodeIndex != null && treeView.GetNodeFromIndex(treeView.HoverNodeIndex) == null)
				{
					treeView.HoverNodeIndex = "";
				}
			}
		}

		// Token: 0x060003BA RID: 954 RVA: 0x00011AE8 File Offset: 0x00010AE8
		protected override void OnClear()
		{
			if (!base.Reloading && this.Parent != null)
			{
				if (this.Parent is TreeView)
				{
					((TreeView)this.Parent).SelectedNodeIndex = null;
				}
				else
				{
					TreeView parentTreeView = ((TreeNode)this.Parent).ParentTreeView;
					if (parentTreeView != null)
					{
						string nodeIndex = ((TreeNode)this.Parent).GetNodeIndex();
						if (parentTreeView.SelectedNodeIndex.IndexOf(nodeIndex) == 0)
						{
							parentTreeView.SelectedNodeIndex = nodeIndex;
						}
					}
				}
			}
			base.OnClear();
		}

		// Token: 0x170000F5 RID: 245
		public TreeNode this[int index]
		{
			get
			{
				return (TreeNode)base.List[index];
			}
		}

		// Token: 0x04000098 RID: 152
		private object _Parent;

		// Token: 0x04000099 RID: 153
		private TreeNode _tnSelected;
	}
}
