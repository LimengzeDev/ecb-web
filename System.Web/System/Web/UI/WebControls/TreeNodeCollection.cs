using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004FC RID: 1276
	public sealed class TreeNodeCollection : ICollection, IEnumerable, IStateManager
	{
		// Token: 0x06003FFB RID: 16379 RVA: 0x000CE89A File Offset: 0x000CCA9A
		public TreeNodeCollection() : this(null, true)
		{
		}

		// Token: 0x06003FFC RID: 16380 RVA: 0x000CE8A4 File Offset: 0x000CCAA4
		public TreeNodeCollection(TreeNode owner) : this(owner, true)
		{
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x000CE8AE File Offset: 0x000CCAAE
		internal TreeNodeCollection(TreeNode owner, bool updateParent)
		{
			this._owner = owner;
			this._list = new List<TreeNode>();
			this._updateParent = updateParent;
		}

		// Token: 0x170012B3 RID: 4787
		// (get) Token: 0x06003FFE RID: 16382 RVA: 0x000CE8CF File Offset: 0x000CCACF
		public int Count
		{
			get
			{
				return this._list.Count;
			}
		}

		// Token: 0x170012B4 RID: 4788
		// (get) Token: 0x06003FFF RID: 16383 RVA: 0x000CE8DC File Offset: 0x000CCADC
		public bool IsSynchronized
		{
			get
			{
				return ((ICollection)this._list).IsSynchronized;
			}
		}

		// Token: 0x170012B5 RID: 4789
		// (get) Token: 0x06004000 RID: 16384 RVA: 0x000CE8E9 File Offset: 0x000CCAE9
		private List<TreeNodeCollection.LogItem> Log
		{
			get
			{
				if (this._log == null)
				{
					this._log = new List<TreeNodeCollection.LogItem>();
				}
				return this._log;
			}
		}

		// Token: 0x170012B6 RID: 4790
		// (get) Token: 0x06004001 RID: 16385 RVA: 0x000CE904 File Offset: 0x000CCB04
		public object SyncRoot
		{
			get
			{
				return ((ICollection)this._list).SyncRoot;
			}
		}

		// Token: 0x170012B7 RID: 4791
		public TreeNode this[int index]
		{
			get
			{
				return this._list[index];
			}
		}

		// Token: 0x06004003 RID: 16387 RVA: 0x000CE91F File Offset: 0x000CCB1F
		public void Add(TreeNode child)
		{
			this.AddAt(this.Count, child);
		}

		// Token: 0x06004004 RID: 16388 RVA: 0x000CE930 File Offset: 0x000CCB30
		public void AddAt(int index, TreeNode child)
		{
			if (child == null)
			{
				throw new ArgumentNullException("child");
			}
			if (this._updateParent)
			{
				if (child.Owner != null && child.Parent == null)
				{
					child.Owner.Nodes.Remove(child);
				}
				if (child.Parent != null)
				{
					child.Parent.ChildNodes.Remove(child);
				}
				if (this._owner != null)
				{
					child.SetParent(this._owner);
					child.SetOwner(this._owner.Owner);
				}
			}
			this._list.Insert(index, child);
			this._version++;
			if (this._isTrackingViewState)
			{
				((IStateManager)child).TrackViewState();
				child.SetDirty();
			}
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Insert, index, this._isTrackingViewState));
		}

		// Token: 0x06004005 RID: 16389 RVA: 0x000CE9FC File Offset: 0x000CCBFC
		public void Clear()
		{
			if (this.Count == 0)
			{
				return;
			}
			if (this._owner != null)
			{
				TreeView owner = this._owner.Owner;
				if (owner != null)
				{
					if (owner.CheckedNodes.Count != 0)
					{
						owner.CheckedNodes.Clear();
					}
					for (TreeNode treeNode = owner.SelectedNode; treeNode != null; treeNode = treeNode.Parent)
					{
						if (this.Contains(treeNode))
						{
							owner.SetSelectedNode(null);
							break;
						}
					}
				}
			}
			foreach (TreeNode treeNode2 in this._list)
			{
				treeNode2.SetParent(null);
			}
			this._list.Clear();
			this._version++;
			if (this._isTrackingViewState)
			{
				this.Log.Clear();
			}
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Clear, 0, this._isTrackingViewState));
		}

		// Token: 0x06004006 RID: 16390 RVA: 0x00095C0D File Offset: 0x00093E0D
		public void CopyTo(TreeNode[] nodeArray, int index)
		{
			((ICollection)this).CopyTo(nodeArray, index);
		}

		// Token: 0x06004007 RID: 16391 RVA: 0x000CEAF0 File Offset: 0x000CCCF0
		public bool Contains(TreeNode c)
		{
			return this._list.Contains(c);
		}

		// Token: 0x06004008 RID: 16392 RVA: 0x000CEB00 File Offset: 0x000CCD00
		internal TreeNode FindNode(string[] path, int pos)
		{
			if (pos == path.Length)
			{
				return this._owner;
			}
			string b = TreeView.UnEscape(path[pos]);
			for (int i = 0; i < this.Count; i++)
			{
				TreeNode treeNode = this[i];
				if (treeNode.Value == b)
				{
					return treeNode.ChildNodes.FindNode(path, pos + 1);
				}
			}
			return null;
		}

		// Token: 0x06004009 RID: 16393 RVA: 0x000CEB5B File Offset: 0x000CCD5B
		public IEnumerator GetEnumerator()
		{
			return new TreeNodeCollection.TreeNodeCollectionEnumerator(this);
		}

		// Token: 0x0600400A RID: 16394 RVA: 0x000CEB63 File Offset: 0x000CCD63
		public int IndexOf(TreeNode value)
		{
			return this._list.IndexOf(value);
		}

		// Token: 0x0600400B RID: 16395 RVA: 0x000CEB74 File Offset: 0x000CCD74
		public void Remove(TreeNode value)
		{
			if (value == null)
			{
				throw new ArgumentNullException("value");
			}
			int num = this._list.IndexOf(value);
			if (num != -1)
			{
				this.RemoveAt(num);
			}
		}

		// Token: 0x0600400C RID: 16396 RVA: 0x000CEBA8 File Offset: 0x000CCDA8
		public void RemoveAt(int index)
		{
			TreeNode treeNode = this._list[index];
			if (this._updateParent)
			{
				TreeView owner = treeNode.Owner;
				if (owner != null)
				{
					if (owner.CheckedNodes.Count != 0)
					{
						TreeNodeCollection.UnCheckUnSelectRecursive(treeNode);
					}
					else
					{
						for (TreeNode treeNode2 = owner.SelectedNode; treeNode2 != null; treeNode2 = treeNode2.Parent)
						{
							if (treeNode2 == treeNode)
							{
								owner.SetSelectedNode(null);
								break;
							}
						}
					}
				}
				treeNode.SetParent(null);
			}
			this._list.RemoveAt(index);
			this._version++;
			this.Log.Add(new TreeNodeCollection.LogItem(TreeNodeCollection.LogItemType.Remove, index, this._isTrackingViewState));
		}

		// Token: 0x0600400D RID: 16397 RVA: 0x000CEC44 File Offset: 0x000CCE44
		internal void SetDirty()
		{
			foreach (TreeNodeCollection.LogItem logItem in this.Log)
			{
				logItem.Tracked = true;
			}
			for (int i = 0; i < this.Count; i++)
			{
				this[i].SetDirty();
			}
		}

		// Token: 0x0600400E RID: 16398 RVA: 0x000CECB4 File Offset: 0x000CCEB4
		private static void UnCheckUnSelectRecursive(TreeNode node)
		{
			TreeNodeCollection checkedNodes = node.Owner.CheckedNodes;
			if (node.Checked)
			{
				checkedNodes.Remove(node);
			}
			TreeNode treeNode = node.Owner.SelectedNode;
			if (node == treeNode)
			{
				node.Owner.SetSelectedNode(null);
				treeNode = null;
			}
			if (treeNode != null || checkedNodes.Count != 0)
			{
				foreach (object obj in node.ChildNodes)
				{
					TreeNode node2 = (TreeNode)obj;
					TreeNodeCollection.UnCheckUnSelectRecursive(node2);
				}
			}
		}

		// Token: 0x0600400F RID: 16399 RVA: 0x000CED54 File Offset: 0x000CCF54
		void ICollection.CopyTo(Array array, int index)
		{
			if (!(array is TreeNode[]))
			{
				throw new ArgumentException(SR.GetString("TreeNodeCollection_InvalidArrayType"), "array");
			}
			this._list.CopyTo((TreeNode[])array, index);
		}

		// Token: 0x170012B8 RID: 4792
		// (get) Token: 0x06004010 RID: 16400 RVA: 0x000CED85 File Offset: 0x000CCF85
		bool IStateManager.IsTrackingViewState
		{
			get
			{
				return this._isTrackingViewState;
			}
		}

		// Token: 0x06004011 RID: 16401 RVA: 0x000CED90 File Offset: 0x000CCF90
		void IStateManager.LoadViewState(object state)
		{
			object[] array = (object[])state;
			if (array != null)
			{
				if (array[0] != null)
				{
					string text = (string)array[0];
					string[] array2 = text.Split(new char[]
					{
						','
					});
					for (int i = 0; i < array2.Length; i++)
					{
						string[] array3 = array2[i].Split(new char[]
						{
							':'
						});
						TreeNodeCollection.LogItemType logItemType = (TreeNodeCollection.LogItemType)int.Parse(array3[0], CultureInfo.InvariantCulture);
						int index = int.Parse(array3[1], CultureInfo.InvariantCulture);
						if (logItemType == TreeNodeCollection.LogItemType.Insert)
						{
							if (this._owner != null && this._owner.Owner != null)
							{
								this.AddAt(index, this._owner.Owner.CreateNode());
							}
							else
							{
								this.AddAt(index, new TreeNode());
							}
						}
						else if (logItemType == TreeNodeCollection.LogItemType.Remove)
						{
							this.RemoveAt(index);
						}
						else if (logItemType == TreeNodeCollection.LogItemType.Clear)
						{
							this.Clear();
						}
					}
				}
				for (int j = 0; j < array.Length - 1; j++)
				{
					if (array[j + 1] != null && this[j] != null)
					{
						((IStateManager)this[j]).LoadViewState(array[j + 1]);
					}
				}
			}
		}

		// Token: 0x06004012 RID: 16402 RVA: 0x000CEEAC File Offset: 0x000CD0AC
		object IStateManager.SaveViewState()
		{
			object[] array = new object[this.Count + 1];
			bool flag = false;
			if (this._log != null && this._log.Count > 0)
			{
				StringBuilder stringBuilder = new StringBuilder();
				int num = 0;
				for (int i = 0; i < this._log.Count; i++)
				{
					TreeNodeCollection.LogItem logItem = this._log[i];
					if (logItem.Tracked)
					{
						stringBuilder.Append((int)logItem.Type);
						stringBuilder.Append(":");
						stringBuilder.Append(logItem.Index);
						if (i < this._log.Count - 1)
						{
							stringBuilder.Append(",");
						}
						num++;
					}
				}
				if (num > 0)
				{
					array[0] = stringBuilder.ToString();
					flag = true;
				}
			}
			for (int j = 0; j < this.Count; j++)
			{
				array[j + 1] = ((IStateManager)this[j]).SaveViewState();
				if (array[j + 1] != null)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				return null;
			}
			return array;
		}

		// Token: 0x06004013 RID: 16403 RVA: 0x000CEFB0 File Offset: 0x000CD1B0
		void IStateManager.TrackViewState()
		{
			this._isTrackingViewState = true;
			for (int i = 0; i < this.Count; i++)
			{
				((IStateManager)this[i]).TrackViewState();
			}
		}

		// Token: 0x04002462 RID: 9314
		private List<TreeNode> _list;

		// Token: 0x04002463 RID: 9315
		private TreeNode _owner;

		// Token: 0x04002464 RID: 9316
		private bool _updateParent;

		// Token: 0x04002465 RID: 9317
		private int _version;

		// Token: 0x04002466 RID: 9318
		private bool _isTrackingViewState;

		// Token: 0x04002467 RID: 9319
		private List<TreeNodeCollection.LogItem> _log;

		// Token: 0x020009CA RID: 2506
		private class LogItem
		{
			// Token: 0x06006C65 RID: 27749 RVA: 0x00183943 File Offset: 0x00181B43
			public LogItem(TreeNodeCollection.LogItemType type, int index, bool tracked)
			{
				this._type = type;
				this._index = index;
				this._tracked = tracked;
			}

			// Token: 0x17001DE1 RID: 7649
			// (get) Token: 0x06006C66 RID: 27750 RVA: 0x00183960 File Offset: 0x00181B60
			public int Index
			{
				get
				{
					return this._index;
				}
			}

			// Token: 0x17001DE2 RID: 7650
			// (get) Token: 0x06006C67 RID: 27751 RVA: 0x00183968 File Offset: 0x00181B68
			// (set) Token: 0x06006C68 RID: 27752 RVA: 0x00183970 File Offset: 0x00181B70
			public bool Tracked
			{
				get
				{
					return this._tracked;
				}
				set
				{
					this._tracked = value;
				}
			}

			// Token: 0x17001DE3 RID: 7651
			// (get) Token: 0x06006C69 RID: 27753 RVA: 0x00183979 File Offset: 0x00181B79
			public TreeNodeCollection.LogItemType Type
			{
				get
				{
					return this._type;
				}
			}

			// Token: 0x040039B1 RID: 14769
			private TreeNodeCollection.LogItemType _type;

			// Token: 0x040039B2 RID: 14770
			private int _index;

			// Token: 0x040039B3 RID: 14771
			private bool _tracked;
		}

		// Token: 0x020009CB RID: 2507
		private enum LogItemType
		{
			// Token: 0x040039B5 RID: 14773
			Insert,
			// Token: 0x040039B6 RID: 14774
			Remove,
			// Token: 0x040039B7 RID: 14775
			Clear
		}

		// Token: 0x020009CC RID: 2508
		private class TreeNodeCollectionEnumerator : IEnumerator
		{
			// Token: 0x06006C6A RID: 27754 RVA: 0x00183981 File Offset: 0x00181B81
			internal TreeNodeCollectionEnumerator(TreeNodeCollection list)
			{
				this.list = list;
				this.index = -1;
				this.version = list._version;
			}

			// Token: 0x06006C6B RID: 27755 RVA: 0x001839A4 File Offset: 0x00181BA4
			public bool MoveNext()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				if (this.index < this.list.Count - 1)
				{
					this.index++;
					this.currentElement = this.list[this.index];
					return true;
				}
				this.index = this.list.Count;
				return false;
			}

			// Token: 0x17001DE4 RID: 7652
			// (get) Token: 0x06006C6C RID: 27756 RVA: 0x00183A22 File Offset: 0x00181C22
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x17001DE5 RID: 7653
			// (get) Token: 0x06006C6D RID: 27757 RVA: 0x00183A2C File Offset: 0x00181C2C
			public TreeNode Current
			{
				get
				{
					if (this.index == -1)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					if (this.index >= this.list.Count)
					{
						throw new InvalidOperationException(SR.GetString("ListEnumCurrentOutOfRange"));
					}
					return this.currentElement;
				}
			}

			// Token: 0x06006C6E RID: 27758 RVA: 0x00183A7B File Offset: 0x00181C7B
			public void Reset()
			{
				if (this.version != this.list._version)
				{
					throw new InvalidOperationException(SR.GetString("ListEnumVersionMismatch"));
				}
				this.currentElement = null;
				this.index = -1;
			}

			// Token: 0x040039B8 RID: 14776
			private TreeNodeCollection list;

			// Token: 0x040039B9 RID: 14777
			private int index;

			// Token: 0x040039BA RID: 14778
			private int version;

			// Token: 0x040039BB RID: 14779
			private TreeNode currentElement;
		}
	}
}
