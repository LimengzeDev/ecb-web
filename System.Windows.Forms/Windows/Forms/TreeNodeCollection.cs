using System;
using System.Collections;
using System.ComponentModel;
using System.Drawing.Design;
using System.Globalization;

namespace System.Windows.Forms
{
	// Token: 0x02000403 RID: 1027
	[Editor("System.Windows.Forms.Design.TreeNodeCollectionEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", typeof(UITypeEditor))]
	public class TreeNodeCollection : IList, ICollection, IEnumerable
	{
		// Token: 0x0600464A RID: 17994 RVA: 0x0012C50F File Offset: 0x0012A70F
		internal TreeNodeCollection(TreeNode owner)
		{
			this.owner = owner;
		}

		// Token: 0x170011A1 RID: 4513
		// (get) Token: 0x0600464B RID: 17995 RVA: 0x0012C52C File Offset: 0x0012A72C
		// (set) Token: 0x0600464C RID: 17996 RVA: 0x0012C534 File Offset: 0x0012A734
		internal int FixedIndex
		{
			get
			{
				return this.fixedIndex;
			}
			set
			{
				this.fixedIndex = value;
			}
		}

		// Token: 0x170011A2 RID: 4514
		public virtual TreeNode this[int index]
		{
			get
			{
				if (index < 0 || index >= this.owner.childCount)
				{
					throw new ArgumentOutOfRangeException("index");
				}
				return this.owner.children[index];
			}
			set
			{
				if (index < 0 || index >= this.owner.childCount)
				{
					throw new ArgumentOutOfRangeException("index", SR.GetString("InvalidArgument", new object[]
					{
						"index",
						index.ToString(CultureInfo.CurrentCulture)
					}));
				}
				value.parent = this.owner;
				value.index = index;
				this.owner.children[index] = value;
				value.Realize(false);
			}
		}

		// Token: 0x170011A3 RID: 4515
		object IList.this[int index]
		{
			get
			{
				return this[index];
			}
			set
			{
				if (value is TreeNode)
				{
					this[index] = (TreeNode)value;
					return;
				}
				throw new ArgumentException(SR.GetString("TreeNodeCollectionBadTreeNode"), "value");
			}
		}

		// Token: 0x170011A4 RID: 4516
		public virtual TreeNode this[string key]
		{
			get
			{
				if (string.IsNullOrEmpty(key))
				{
					return null;
				}
				int index = this.IndexOfKey(key);
				if (this.IsValidIndex(index))
				{
					return this[index];
				}
				return null;
			}
		}

		// Token: 0x170011A5 RID: 4517
		// (get) Token: 0x06004652 RID: 18002 RVA: 0x0012C64D File Offset: 0x0012A84D
		[Browsable(false)]
		public int Count
		{
			get
			{
				return this.owner.childCount;
			}
		}

		// Token: 0x170011A6 RID: 4518
		// (get) Token: 0x06004653 RID: 18003 RVA: 0x000069ED File Offset: 0x00004BED
		object ICollection.SyncRoot
		{
			get
			{
				return this;
			}
		}

		// Token: 0x170011A7 RID: 4519
		// (get) Token: 0x06004654 RID: 18004 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170011A8 RID: 4520
		// (get) Token: 0x06004655 RID: 18005 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		bool IList.IsFixedSize
		{
			get
			{
				return false;
			}
		}

		// Token: 0x170011A9 RID: 4521
		// (get) Token: 0x06004656 RID: 18006 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06004657 RID: 18007 RVA: 0x0012C65C File Offset: 0x0012A85C
		public virtual TreeNode Add(string text)
		{
			TreeNode treeNode = new TreeNode(text);
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x06004658 RID: 18008 RVA: 0x0012C67C File Offset: 0x0012A87C
		public virtual TreeNode Add(string key, string text)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x06004659 RID: 18009 RVA: 0x0012C6A0 File Offset: 0x0012A8A0
		public virtual TreeNode Add(string key, string text, int imageIndex)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageIndex = imageIndex;
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x0600465A RID: 18010 RVA: 0x0012C6CC File Offset: 0x0012A8CC
		public virtual TreeNode Add(string key, string text, string imageKey)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageKey = imageKey;
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x0600465B RID: 18011 RVA: 0x0012C6F8 File Offset: 0x0012A8F8
		public virtual TreeNode Add(string key, string text, int imageIndex, int selectedImageIndex)
		{
			TreeNode treeNode = new TreeNode(text, imageIndex, selectedImageIndex);
			treeNode.Name = key;
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x0600465C RID: 18012 RVA: 0x0012C720 File Offset: 0x0012A920
		public virtual TreeNode Add(string key, string text, string imageKey, string selectedImageKey)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageKey = imageKey;
			treeNode.SelectedImageKey = selectedImageKey;
			this.Add(treeNode);
			return treeNode;
		}

		// Token: 0x0600465D RID: 18013 RVA: 0x0012C754 File Offset: 0x0012A954
		public virtual void AddRange(TreeNode[] nodes)
		{
			if (nodes == null)
			{
				throw new ArgumentNullException("nodes");
			}
			if (nodes.Length == 0)
			{
				return;
			}
			TreeView treeView = this.owner.TreeView;
			if (treeView != null && nodes.Length > 200)
			{
				treeView.BeginUpdate();
			}
			this.owner.Nodes.FixedIndex = this.owner.childCount;
			this.owner.EnsureCapacity(nodes.Length);
			for (int i = nodes.Length - 1; i >= 0; i--)
			{
				this.AddInternal(nodes[i], i);
			}
			this.owner.Nodes.FixedIndex = -1;
			if (treeView != null && nodes.Length > 200)
			{
				treeView.EndUpdate();
			}
		}

		// Token: 0x0600465E RID: 18014 RVA: 0x0012C7FC File Offset: 0x0012A9FC
		public TreeNode[] Find(string key, bool searchAllChildren)
		{
			ArrayList arrayList = this.FindInternal(key, searchAllChildren, this, new ArrayList());
			TreeNode[] array = new TreeNode[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x0600465F RID: 18015 RVA: 0x0012C830 File Offset: 0x0012AA30
		private ArrayList FindInternal(string key, bool searchAllChildren, TreeNodeCollection treeNodeCollectionToLookIn, ArrayList foundTreeNodes)
		{
			if (treeNodeCollectionToLookIn == null || foundTreeNodes == null)
			{
				return null;
			}
			for (int i = 0; i < treeNodeCollectionToLookIn.Count; i++)
			{
				if (treeNodeCollectionToLookIn[i] != null && WindowsFormsUtils.SafeCompareStrings(treeNodeCollectionToLookIn[i].Name, key, true))
				{
					foundTreeNodes.Add(treeNodeCollectionToLookIn[i]);
				}
			}
			if (searchAllChildren)
			{
				for (int j = 0; j < treeNodeCollectionToLookIn.Count; j++)
				{
					if (treeNodeCollectionToLookIn[j] != null && treeNodeCollectionToLookIn[j].Nodes != null && treeNodeCollectionToLookIn[j].Nodes.Count > 0)
					{
						foundTreeNodes = this.FindInternal(key, searchAllChildren, treeNodeCollectionToLookIn[j].Nodes, foundTreeNodes);
					}
				}
			}
			return foundTreeNodes;
		}

		// Token: 0x06004660 RID: 18016 RVA: 0x0012C8DD File Offset: 0x0012AADD
		public virtual int Add(TreeNode node)
		{
			return this.AddInternal(node, 0);
		}

		// Token: 0x06004661 RID: 18017 RVA: 0x0012C8E8 File Offset: 0x0012AAE8
		private int AddInternal(TreeNode node, int delta)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node.handle != IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
				{
					node.Text
				}), "node");
			}
			TreeView treeView = this.owner.TreeView;
			if (treeView != null && treeView.Sorted)
			{
				return this.owner.AddSorted(node);
			}
			node.parent = this.owner;
			int num = this.owner.Nodes.FixedIndex;
			if (num != -1)
			{
				node.index = num + delta;
			}
			else
			{
				this.owner.EnsureCapacity(1);
				node.index = this.owner.childCount;
			}
			this.owner.children[node.index] = node;
			this.owner.childCount++;
			node.Realize(false);
			if (treeView != null && node == treeView.selectedNode)
			{
				treeView.SelectedNode = node;
			}
			if (treeView != null && treeView.TreeViewNodeSorter != null)
			{
				treeView.Sort();
			}
			return node.index;
		}

		// Token: 0x06004662 RID: 18018 RVA: 0x0012C9FD File Offset: 0x0012ABFD
		int IList.Add(object node)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			if (node is TreeNode)
			{
				return this.Add((TreeNode)node);
			}
			return this.Add(node.ToString()).index;
		}

		// Token: 0x06004663 RID: 18019 RVA: 0x0012CA33 File Offset: 0x0012AC33
		public bool Contains(TreeNode node)
		{
			return this.IndexOf(node) != -1;
		}

		// Token: 0x06004664 RID: 18020 RVA: 0x0012CA42 File Offset: 0x0012AC42
		public virtual bool ContainsKey(string key)
		{
			return this.IsValidIndex(this.IndexOfKey(key));
		}

		// Token: 0x06004665 RID: 18021 RVA: 0x0012CA51 File Offset: 0x0012AC51
		bool IList.Contains(object node)
		{
			return node is TreeNode && this.Contains((TreeNode)node);
		}

		// Token: 0x06004666 RID: 18022 RVA: 0x0012CA6C File Offset: 0x0012AC6C
		public int IndexOf(TreeNode node)
		{
			for (int i = 0; i < this.Count; i++)
			{
				if (this[i] == node)
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06004667 RID: 18023 RVA: 0x0012CA97 File Offset: 0x0012AC97
		int IList.IndexOf(object node)
		{
			if (node is TreeNode)
			{
				return this.IndexOf((TreeNode)node);
			}
			return -1;
		}

		// Token: 0x06004668 RID: 18024 RVA: 0x0012CAB0 File Offset: 0x0012ACB0
		public virtual int IndexOfKey(string key)
		{
			if (string.IsNullOrEmpty(key))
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

		// Token: 0x06004669 RID: 18025 RVA: 0x0012CB30 File Offset: 0x0012AD30
		public virtual void Insert(int index, TreeNode node)
		{
			if (node.handle != IntPtr.Zero)
			{
				throw new ArgumentException(SR.GetString("OnlyOneControl", new object[]
				{
					node.Text
				}), "node");
			}
			TreeView treeView = this.owner.TreeView;
			if (treeView != null && treeView.Sorted)
			{
				this.owner.AddSorted(node);
				return;
			}
			if (index < 0)
			{
				index = 0;
			}
			if (index > this.owner.childCount)
			{
				index = this.owner.childCount;
			}
			this.owner.InsertNodeAt(index, node);
		}

		// Token: 0x0600466A RID: 18026 RVA: 0x0012CBC7 File Offset: 0x0012ADC7
		void IList.Insert(int index, object node)
		{
			if (node is TreeNode)
			{
				this.Insert(index, (TreeNode)node);
				return;
			}
			throw new ArgumentException(SR.GetString("TreeNodeCollectionBadTreeNode"), "node");
		}

		// Token: 0x0600466B RID: 18027 RVA: 0x0012CBF4 File Offset: 0x0012ADF4
		public virtual TreeNode Insert(int index, string text)
		{
			TreeNode treeNode = new TreeNode(text);
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x0600466C RID: 18028 RVA: 0x0012CC14 File Offset: 0x0012AE14
		public virtual TreeNode Insert(int index, string key, string text)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x0600466D RID: 18029 RVA: 0x0012CC38 File Offset: 0x0012AE38
		public virtual TreeNode Insert(int index, string key, string text, int imageIndex)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageIndex = imageIndex;
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x0600466E RID: 18030 RVA: 0x0012CC64 File Offset: 0x0012AE64
		public virtual TreeNode Insert(int index, string key, string text, string imageKey)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageKey = imageKey;
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x0600466F RID: 18031 RVA: 0x0012CC90 File Offset: 0x0012AE90
		public virtual TreeNode Insert(int index, string key, string text, int imageIndex, int selectedImageIndex)
		{
			TreeNode treeNode = new TreeNode(text, imageIndex, selectedImageIndex);
			treeNode.Name = key;
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x06004670 RID: 18032 RVA: 0x0012CCB8 File Offset: 0x0012AEB8
		public virtual TreeNode Insert(int index, string key, string text, string imageKey, string selectedImageKey)
		{
			TreeNode treeNode = new TreeNode(text);
			treeNode.Name = key;
			treeNode.ImageKey = imageKey;
			treeNode.SelectedImageKey = selectedImageKey;
			this.Insert(index, treeNode);
			return treeNode;
		}

		// Token: 0x06004671 RID: 18033 RVA: 0x0012CCEC File Offset: 0x0012AEEC
		private bool IsValidIndex(int index)
		{
			return index >= 0 && index < this.Count;
		}

		// Token: 0x06004672 RID: 18034 RVA: 0x0012CCFD File Offset: 0x0012AEFD
		public virtual void Clear()
		{
			this.owner.Clear();
		}

		// Token: 0x06004673 RID: 18035 RVA: 0x0012CD0A File Offset: 0x0012AF0A
		public void CopyTo(Array dest, int index)
		{
			if (this.owner.childCount > 0)
			{
				Array.Copy(this.owner.children, 0, dest, index, this.owner.childCount);
			}
		}

		// Token: 0x06004674 RID: 18036 RVA: 0x0012CD38 File Offset: 0x0012AF38
		public void Remove(TreeNode node)
		{
			node.Remove();
		}

		// Token: 0x06004675 RID: 18037 RVA: 0x0012CD40 File Offset: 0x0012AF40
		void IList.Remove(object node)
		{
			if (node is TreeNode)
			{
				this.Remove((TreeNode)node);
			}
		}

		// Token: 0x06004676 RID: 18038 RVA: 0x0012CD56 File Offset: 0x0012AF56
		public virtual void RemoveAt(int index)
		{
			this[index].Remove();
		}

		// Token: 0x06004677 RID: 18039 RVA: 0x0012CD64 File Offset: 0x0012AF64
		public virtual void RemoveByKey(string key)
		{
			int index = this.IndexOfKey(key);
			if (this.IsValidIndex(index))
			{
				this.RemoveAt(index);
			}
		}

		// Token: 0x06004678 RID: 18040 RVA: 0x0012CD89 File Offset: 0x0012AF89
		public IEnumerator GetEnumerator()
		{
			return new WindowsFormsUtils.ArraySubsetEnumerator(this.owner.children, this.owner.childCount);
		}

		// Token: 0x04002648 RID: 9800
		private TreeNode owner;

		// Token: 0x04002649 RID: 9801
		private int lastAccessedIndex = -1;

		// Token: 0x0400264A RID: 9802
		private int fixedIndex = -1;
	}
}
