using System;
using System.Collections;
using System.Collections.Generic;

namespace HtmlAgilityPack
{
	// Token: 0x02000019 RID: 25
	public class HtmlNodeCollection : IList<HtmlNode>, ICollection<HtmlNode>, IEnumerable<HtmlNode>, IEnumerable
	{
		// Token: 0x06000141 RID: 321 RVA: 0x00008831 File Offset: 0x00006A31
		public HtmlNodeCollection(HtmlNode parentnode)
		{
			this._parentnode = parentnode;
		}

		// Token: 0x17000055 RID: 85
		public int this[HtmlNode node]
		{
			get
			{
				int nodeIndex = this.GetNodeIndex(node);
				if (nodeIndex == -1)
				{
					throw new ArgumentOutOfRangeException("node", "Node \"" + node.CloneNode(false).OuterHtml + "\" was not found in the collection");
				}
				return nodeIndex;
			}
		}

		// Token: 0x17000056 RID: 86
		public HtmlNode this[string nodeName]
		{
			get
			{
				nodeName = nodeName.ToLower();
				for (int i = 0; i < this._items.Count; i++)
				{
					if (this._items[i].Equals(nodeName))
					{
						return this._items[i];
					}
				}
				return null;
			}
		}

		// Token: 0x17000057 RID: 87
		// (get) Token: 0x06000144 RID: 324 RVA: 0x000088D9 File Offset: 0x00006AD9
		public int Count
		{
			get
			{
				return this._items.Count;
			}
		}

		// Token: 0x17000058 RID: 88
		// (get) Token: 0x06000145 RID: 325 RVA: 0x000088E6 File Offset: 0x00006AE6
		public bool IsReadOnly
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000059 RID: 89
		public HtmlNode this[int index]
		{
			get
			{
				return this._items[index];
			}
			set
			{
				this._items[index] = value;
			}
		}

		// Token: 0x06000148 RID: 328 RVA: 0x00008906 File Offset: 0x00006B06
		public void Add(HtmlNode node)
		{
			this._items.Add(node);
		}

		// Token: 0x06000149 RID: 329 RVA: 0x00008914 File Offset: 0x00006B14
		public void Clear()
		{
			foreach (HtmlNode htmlNode in this._items)
			{
				htmlNode.ParentNode = null;
				htmlNode.NextSibling = null;
				htmlNode.PreviousSibling = null;
			}
			this._items.Clear();
		}

		// Token: 0x0600014A RID: 330 RVA: 0x00008980 File Offset: 0x00006B80
		public bool Contains(HtmlNode item)
		{
			return this._items.Contains(item);
		}

		// Token: 0x0600014B RID: 331 RVA: 0x0000898E File Offset: 0x00006B8E
		public void CopyTo(HtmlNode[] array, int arrayIndex)
		{
			this._items.CopyTo(array, arrayIndex);
		}

		// Token: 0x0600014C RID: 332 RVA: 0x0000899D File Offset: 0x00006B9D
		IEnumerator<HtmlNode> IEnumerable<HtmlNode>.GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x0600014D RID: 333 RVA: 0x000089AF File Offset: 0x00006BAF
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this._items.GetEnumerator();
		}

		// Token: 0x0600014E RID: 334 RVA: 0x000089C1 File Offset: 0x00006BC1
		public int IndexOf(HtmlNode item)
		{
			return this._items.IndexOf(item);
		}

		// Token: 0x0600014F RID: 335 RVA: 0x000089D0 File Offset: 0x00006BD0
		public void Insert(int index, HtmlNode node)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count)
			{
				htmlNode = this._items[index];
			}
			this._items.Insert(index, node);
			if (htmlNode2 != null)
			{
				if (node == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = node;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
			node._prevnode = htmlNode2;
			if (htmlNode == node)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._parentnode = this._parentnode;
		}

		// Token: 0x06000150 RID: 336 RVA: 0x00008A68 File Offset: 0x00006C68
		public bool Remove(HtmlNode item)
		{
			int index = this._items.IndexOf(item);
			this.RemoveAt(index);
			return true;
		}

		// Token: 0x06000151 RID: 337 RVA: 0x00008A8C File Offset: 0x00006C8C
		public void RemoveAt(int index)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			HtmlNode htmlNode3 = this._items[index];
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count - 1)
			{
				htmlNode = this._items[index + 1];
			}
			this._items.RemoveAt(index);
			if (htmlNode2 != null)
			{
				if (htmlNode == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = htmlNode;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = htmlNode2;
			}
			htmlNode3._prevnode = null;
			htmlNode3._nextnode = null;
			htmlNode3._parentnode = null;
		}

		// Token: 0x06000152 RID: 338 RVA: 0x00008B20 File Offset: 0x00006D20
		public static HtmlNode FindFirst(HtmlNodeCollection items, string name)
		{
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)items))
			{
				if (htmlNode.Name.ToLower().Contains(name))
				{
					return htmlNode;
				}
				if (htmlNode.HasChildNodes)
				{
					HtmlNode htmlNode2 = HtmlNodeCollection.FindFirst(htmlNode.ChildNodes, name);
					if (htmlNode2 != null)
					{
						return htmlNode2;
					}
				}
			}
			return null;
		}

		// Token: 0x06000153 RID: 339 RVA: 0x00008B98 File Offset: 0x00006D98
		public void Append(HtmlNode node)
		{
			HtmlNode htmlNode = null;
			if (this._items.Count > 0)
			{
				htmlNode = this._items[this._items.Count - 1];
			}
			this._items.Add(node);
			node._prevnode = htmlNode;
			node._nextnode = null;
			node._parentnode = this._parentnode;
			if (htmlNode != null)
			{
				if (htmlNode == node)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode._nextnode = node;
			}
		}

		// Token: 0x06000154 RID: 340 RVA: 0x00008C0D File Offset: 0x00006E0D
		public HtmlNode FindFirst(string name)
		{
			return HtmlNodeCollection.FindFirst(this, name);
		}

		// Token: 0x06000155 RID: 341 RVA: 0x00008C18 File Offset: 0x00006E18
		public int GetNodeIndex(HtmlNode node)
		{
			for (int i = 0; i < this._items.Count; i++)
			{
				if (node == this._items[i])
				{
					return i;
				}
			}
			return -1;
		}

		// Token: 0x06000156 RID: 342 RVA: 0x00008C50 File Offset: 0x00006E50
		public void Prepend(HtmlNode node)
		{
			HtmlNode htmlNode = null;
			if (this._items.Count > 0)
			{
				htmlNode = this._items[0];
			}
			this._items.Insert(0, node);
			if (node == htmlNode)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._prevnode = null;
			node._parentnode = this._parentnode;
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
		}

		// Token: 0x06000157 RID: 343 RVA: 0x00008CBA File Offset: 0x00006EBA
		public bool Remove(int index)
		{
			this.RemoveAt(index);
			return true;
		}

		// Token: 0x06000158 RID: 344 RVA: 0x00008CC4 File Offset: 0x00006EC4
		public void Replace(int index, HtmlNode node)
		{
			HtmlNode htmlNode = null;
			HtmlNode htmlNode2 = null;
			HtmlNode htmlNode3 = this._items[index];
			if (index > 0)
			{
				htmlNode2 = this._items[index - 1];
			}
			if (index < this._items.Count - 1)
			{
				htmlNode = this._items[index + 1];
			}
			this._items[index] = node;
			if (htmlNode2 != null)
			{
				if (node == htmlNode2)
				{
					throw new InvalidProgramException("Unexpected error.");
				}
				htmlNode2._nextnode = node;
			}
			if (htmlNode != null)
			{
				htmlNode._prevnode = node;
			}
			node._prevnode = htmlNode2;
			if (htmlNode == node)
			{
				throw new InvalidProgramException("Unexpected error.");
			}
			node._nextnode = htmlNode;
			node._parentnode = this._parentnode;
			htmlNode3._prevnode = null;
			htmlNode3._nextnode = null;
			htmlNode3._parentnode = null;
		}

		// Token: 0x06000159 RID: 345 RVA: 0x00008FA0 File Offset: 0x000071A0
		public IEnumerable<HtmlNode> Descendants()
		{
			foreach (HtmlNode item in this._items)
			{
				foreach (HtmlNode i in item.Descendants())
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600015A RID: 346 RVA: 0x000091F0 File Offset: 0x000073F0
		public IEnumerable<HtmlNode> Descendants(string name)
		{
			foreach (HtmlNode item in this._items)
			{
				foreach (HtmlNode i in item.Descendants(name))
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600015B RID: 347 RVA: 0x00009430 File Offset: 0x00007630
		public IEnumerable<HtmlNode> Elements()
		{
			foreach (HtmlNode item in this._items)
			{
				foreach (HtmlNode i in ((IEnumerable<HtmlNode>)item.ChildNodes))
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600015C RID: 348 RVA: 0x00009680 File Offset: 0x00007880
		public IEnumerable<HtmlNode> Elements(string name)
		{
			foreach (HtmlNode item in this._items)
			{
				foreach (HtmlNode i in item.Elements(name))
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600015D RID: 349 RVA: 0x000098C0 File Offset: 0x00007AC0
		public IEnumerable<HtmlNode> Nodes()
		{
			foreach (HtmlNode item in this._items)
			{
				foreach (HtmlNode i in ((IEnumerable<HtmlNode>)item.ChildNodes))
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x04000096 RID: 150
		private readonly HtmlNode _parentnode;

		// Token: 0x04000097 RID: 151
		private readonly List<HtmlNode> _items = new List<HtmlNode>();
	}
}
