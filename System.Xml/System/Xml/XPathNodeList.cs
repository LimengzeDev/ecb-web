using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.XPath;

namespace System.Xml
{
	// Token: 0x02000121 RID: 289
	internal class XPathNodeList : XmlNodeList
	{
		// Token: 0x0600145E RID: 5214 RVA: 0x000543F8 File Offset: 0x000525F8
		public XPathNodeList(XPathNodeIterator nodeIterator)
		{
			this.nodeIterator = nodeIterator;
			this.list = new List<XmlNode>();
			this.done = false;
		}

		// Token: 0x1700046C RID: 1132
		// (get) Token: 0x0600145F RID: 5215 RVA: 0x00054419 File Offset: 0x00052619
		public override int Count
		{
			get
			{
				if (!this.done)
				{
					this.ReadUntil(int.MaxValue);
				}
				return this.list.Count;
			}
		}

		// Token: 0x06001460 RID: 5216 RVA: 0x0005443C File Offset: 0x0005263C
		private XmlNode GetNode(XPathNavigator n)
		{
			IHasXmlNode hasXmlNode = (IHasXmlNode)n;
			return hasXmlNode.GetNode();
		}

		// Token: 0x06001461 RID: 5217 RVA: 0x00054458 File Offset: 0x00052658
		internal int ReadUntil(int index)
		{
			int num = this.list.Count;
			while (!this.done && num <= index)
			{
				if (!this.nodeIterator.MoveNext())
				{
					this.done = true;
					break;
				}
				XmlNode node = this.GetNode(this.nodeIterator.Current);
				if (node != null)
				{
					this.list.Add(node);
					num++;
				}
			}
			return num;
		}

		// Token: 0x06001462 RID: 5218 RVA: 0x000544BD File Offset: 0x000526BD
		public override XmlNode Item(int index)
		{
			if (this.list.Count <= index)
			{
				this.ReadUntil(index);
			}
			if (index < 0 || this.list.Count <= index)
			{
				return null;
			}
			return this.list[index];
		}

		// Token: 0x06001463 RID: 5219 RVA: 0x000544F5 File Offset: 0x000526F5
		public override IEnumerator GetEnumerator()
		{
			return new XmlNodeListEnumerator(this);
		}

		// Token: 0x04000589 RID: 1417
		private List<XmlNode> list;

		// Token: 0x0400058A RID: 1418
		private XPathNodeIterator nodeIterator;

		// Token: 0x0400058B RID: 1419
		private bool done;

		// Token: 0x0400058C RID: 1420
		private static readonly object[] nullparams = new object[0];
	}
}
