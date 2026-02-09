using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace System.Transactions.Diagnostics
{
	// Token: 0x020000B0 RID: 176
	internal class TraceXPathNavigator : XPathNavigator
	{
		// Token: 0x060004F5 RID: 1269 RVA: 0x00018614 File Offset: 0x00017A14
		internal void AddElement(string prefix, string name, string xmlns)
		{
			TraceXPathNavigator.ElementNode item = new TraceXPathNavigator.ElementNode(name, prefix, xmlns, this.current);
			if (this.closed)
			{
				throw new InvalidOperationException(SR.GetString("CannotAddToClosedDocument"));
			}
			if (this.current == null)
			{
				this.root = item;
				this.current = this.root;
				return;
			}
			if (!this.closed)
			{
				this.current.childNodes.Add(item);
				this.current = item;
			}
		}

		// Token: 0x060004F6 RID: 1270 RVA: 0x00018684 File Offset: 0x00017A84
		internal void AddText(string value)
		{
			if (this.closed)
			{
				throw new InvalidOperationException(SR.GetString("CannotAddToClosedDocument"));
			}
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			if (this.current.text != null)
			{
				throw new InvalidOperationException(SR.GetString("TextNodeAlreadyPopulated"));
			}
			this.current.text = new TraceXPathNavigator.TextNode(value);
		}

		// Token: 0x060004F7 RID: 1271 RVA: 0x000186F0 File Offset: 0x00017AF0
		internal void AddAttribute(string name, string value, string xmlns, string prefix)
		{
			if (this.closed)
			{
				throw new InvalidOperationException(SR.GetString("CannotAddToClosedDocument"));
			}
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			TraceXPathNavigator.AttributeNode item = new TraceXPathNavigator.AttributeNode(name, prefix, xmlns, value);
			this.current.attributes.Add(item);
		}

		// Token: 0x060004F8 RID: 1272 RVA: 0x0001874C File Offset: 0x00017B4C
		internal void CloseElement()
		{
			if (this.closed)
			{
				throw new InvalidOperationException(SR.GetString("DocumentAlreadyClosed"));
			}
			this.current = this.current.parent;
			if (this.current == null)
			{
				this.closed = true;
			}
		}

		// Token: 0x170000C0 RID: 192
		// (get) Token: 0x060004F9 RID: 1273 RVA: 0x00018794 File Offset: 0x00017B94
		public override string BaseURI
		{
			get
			{
				return null;
			}
		}

		// Token: 0x060004FA RID: 1274 RVA: 0x000187A4 File Offset: 0x00017BA4
		public override XPathNavigator Clone()
		{
			return this;
		}

		// Token: 0x170000C1 RID: 193
		// (get) Token: 0x060004FB RID: 1275 RVA: 0x000187B4 File Offset: 0x00017BB4
		public override bool IsEmptyElement
		{
			get
			{
				bool result = true;
				if (this.current != null)
				{
					result = (this.current.text != null || this.current.childNodes.Count > 0);
				}
				return result;
			}
		}

		// Token: 0x060004FC RID: 1276 RVA: 0x000187F0 File Offset: 0x00017BF0
		public override bool IsSamePosition(XPathNavigator other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x170000C2 RID: 194
		// (get) Token: 0x060004FD RID: 1277 RVA: 0x00018804 File Offset: 0x00017C04
		public override string LocalName
		{
			get
			{
				return this.Name;
			}
		}

		// Token: 0x060004FE RID: 1278 RVA: 0x00018818 File Offset: 0x00017C18
		public override bool MoveTo(XPathNavigator other)
		{
			throw new NotSupportedException();
		}

		// Token: 0x060004FF RID: 1279 RVA: 0x0001882C File Offset: 0x00017C2C
		public override bool MoveToFirstAttribute()
		{
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			bool flag = this.current.MoveToFirstAttribute();
			if (flag)
			{
				this.state = XPathNodeType.Attribute;
			}
			return flag;
		}

		// Token: 0x06000500 RID: 1280 RVA: 0x00018868 File Offset: 0x00017C68
		public override bool MoveToFirstChild()
		{
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			bool result = false;
			if (this.current.childNodes.Count > 0)
			{
				this.current = this.current.childNodes[0];
				this.state = XPathNodeType.Element;
				result = true;
			}
			else if (this.current.childNodes.Count == 0 && this.current.text != null)
			{
				this.state = XPathNodeType.Text;
				this.current.movedToText = true;
				result = true;
			}
			return result;
		}

		// Token: 0x06000501 RID: 1281 RVA: 0x000188FC File Offset: 0x00017CFC
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x06000502 RID: 1282 RVA: 0x0001890C File Offset: 0x00017D0C
		public override bool MoveToId(string id)
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000503 RID: 1283 RVA: 0x00018920 File Offset: 0x00017D20
		public override bool MoveToNext()
		{
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			bool result = false;
			if (this.state != XPathNodeType.Text)
			{
				TraceXPathNavigator.ElementNode parent = this.current.parent;
				if (parent != null)
				{
					TraceXPathNavigator.ElementNode elementNode = parent.MoveToNext();
					if (elementNode == null && parent.text != null && !parent.movedToText)
					{
						this.state = XPathNodeType.Text;
						parent.movedToText = true;
						result = true;
					}
					else if (elementNode != null)
					{
						this.state = XPathNodeType.Element;
						result = true;
						this.current = elementNode;
					}
				}
			}
			return result;
		}

		// Token: 0x06000504 RID: 1284 RVA: 0x000189A0 File Offset: 0x00017DA0
		public override bool MoveToNextAttribute()
		{
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			bool flag = this.current.MoveToNextAttribute();
			if (flag)
			{
				this.state = XPathNodeType.Attribute;
			}
			return flag;
		}

		// Token: 0x06000505 RID: 1285 RVA: 0x000189DC File Offset: 0x00017DDC
		public override bool MoveToNextNamespace(XPathNamespaceScope namespaceScope)
		{
			return false;
		}

		// Token: 0x06000506 RID: 1286 RVA: 0x000189EC File Offset: 0x00017DEC
		public override bool MoveToParent()
		{
			if (this.current == null)
			{
				throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
			}
			bool result = false;
			switch (this.state)
			{
			case XPathNodeType.Element:
				if (this.current.parent != null)
				{
					this.current = this.current.parent;
					this.state = XPathNodeType.Element;
					result = true;
				}
				break;
			case XPathNodeType.Attribute:
				this.state = XPathNodeType.Element;
				result = true;
				break;
			case XPathNodeType.Namespace:
				this.state = XPathNodeType.Element;
				result = true;
				break;
			case XPathNodeType.Text:
				this.state = XPathNodeType.Element;
				result = true;
				break;
			}
			return result;
		}

		// Token: 0x06000507 RID: 1287 RVA: 0x00018A80 File Offset: 0x00017E80
		public override bool MoveToPrevious()
		{
			throw new NotSupportedException();
		}

		// Token: 0x06000508 RID: 1288 RVA: 0x00018A94 File Offset: 0x00017E94
		public override void MoveToRoot()
		{
			this.current = this.root;
			this.state = XPathNodeType.Element;
			this.root.Reset();
		}

		// Token: 0x170000C3 RID: 195
		// (get) Token: 0x06000509 RID: 1289 RVA: 0x00018AC0 File Offset: 0x00017EC0
		public override string Name
		{
			get
			{
				if (this.current == null)
				{
					throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
				}
				string result = null;
				XPathNodeType xpathNodeType = this.state;
				if (xpathNodeType != XPathNodeType.Element)
				{
					if (xpathNodeType == XPathNodeType.Attribute)
					{
						result = this.current.CurrentAttribute.name;
					}
				}
				else
				{
					result = this.current.name;
				}
				return result;
			}
		}

		// Token: 0x170000C4 RID: 196
		// (get) Token: 0x0600050A RID: 1290 RVA: 0x00018B18 File Offset: 0x00017F18
		public override XmlNameTable NameTable
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000C5 RID: 197
		// (get) Token: 0x0600050B RID: 1291 RVA: 0x00018B28 File Offset: 0x00017F28
		public override string NamespaceURI
		{
			get
			{
				return null;
			}
		}

		// Token: 0x170000C6 RID: 198
		// (get) Token: 0x0600050C RID: 1292 RVA: 0x00018B38 File Offset: 0x00017F38
		public override XPathNodeType NodeType
		{
			get
			{
				return this.state;
			}
		}

		// Token: 0x170000C7 RID: 199
		// (get) Token: 0x0600050D RID: 1293 RVA: 0x00018B4C File Offset: 0x00017F4C
		public override string Prefix
		{
			get
			{
				if (this.current == null)
				{
					throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
				}
				string result = null;
				switch (this.state)
				{
				case XPathNodeType.Element:
					result = this.current.prefix;
					break;
				case XPathNodeType.Attribute:
					result = this.current.CurrentAttribute.prefix;
					break;
				case XPathNodeType.Namespace:
					result = this.current.prefix;
					break;
				}
				return result;
			}
		}

		// Token: 0x170000C8 RID: 200
		// (get) Token: 0x0600050E RID: 1294 RVA: 0x00018BC0 File Offset: 0x00017FC0
		public override string Value
		{
			get
			{
				if (this.current == null)
				{
					throw new InvalidOperationException(SR.GetString("OperationInvalidOnAnEmptyDocument"));
				}
				string result = null;
				switch (this.state)
				{
				case XPathNodeType.Attribute:
					result = this.current.CurrentAttribute.nodeValue;
					break;
				case XPathNodeType.Namespace:
					result = this.current.xmlns;
					break;
				case XPathNodeType.Text:
					result = this.current.text.nodeValue;
					break;
				}
				return result;
			}
		}

		// Token: 0x0600050F RID: 1295 RVA: 0x00018C38 File Offset: 0x00018038
		public override string ToString()
		{
			this.MoveToRoot();
			StringBuilder stringBuilder = new StringBuilder();
			XmlTextWriter xmlTextWriter = new XmlTextWriter(new StringWriter(stringBuilder, CultureInfo.CurrentCulture));
			xmlTextWriter.WriteNode(this, false);
			return stringBuilder.ToString();
		}

		// Token: 0x0400023B RID: 571
		private TraceXPathNavigator.ElementNode root;

		// Token: 0x0400023C RID: 572
		private TraceXPathNavigator.ElementNode current;

		// Token: 0x0400023D RID: 573
		private bool closed;

		// Token: 0x0400023E RID: 574
		private XPathNodeType state = XPathNodeType.Element;

		// Token: 0x020000D9 RID: 217
		private class ElementNode
		{
			// Token: 0x06000618 RID: 1560 RVA: 0x000206C4 File Offset: 0x0001FAC4
			internal ElementNode(string name, string prefix, string xmlns, TraceXPathNavigator.ElementNode parent)
			{
				this.name = name;
				this.prefix = prefix;
				this.xmlns = xmlns;
				this.parent = parent;
			}

			// Token: 0x06000619 RID: 1561 RVA: 0x0002070C File Offset: 0x0001FB0C
			internal TraceXPathNavigator.ElementNode MoveToNext()
			{
				TraceXPathNavigator.ElementNode result = null;
				if (this.elementIndex + 1 < this.childNodes.Count)
				{
					this.elementIndex++;
					result = this.childNodes[this.elementIndex];
				}
				return result;
			}

			// Token: 0x0600061A RID: 1562 RVA: 0x00020754 File Offset: 0x0001FB54
			internal bool MoveToFirstAttribute()
			{
				this.attributeIndex = 0;
				return this.attributes.Count > 0;
			}

			// Token: 0x0600061B RID: 1563 RVA: 0x00020778 File Offset: 0x0001FB78
			internal bool MoveToNextAttribute()
			{
				bool result = false;
				if (this.attributeIndex + 1 < this.attributes.Count)
				{
					this.attributeIndex++;
					result = true;
				}
				return result;
			}

			// Token: 0x0600061C RID: 1564 RVA: 0x000207B0 File Offset: 0x0001FBB0
			internal void Reset()
			{
				this.attributeIndex = 0;
				this.elementIndex = 0;
				foreach (TraceXPathNavigator.ElementNode elementNode in this.childNodes)
				{
					elementNode.Reset();
				}
			}

			// Token: 0x17000104 RID: 260
			// (get) Token: 0x0600061D RID: 1565 RVA: 0x0002081C File Offset: 0x0001FC1C
			internal TraceXPathNavigator.AttributeNode CurrentAttribute
			{
				get
				{
					return this.attributes[this.attributeIndex];
				}
			}

			// Token: 0x0400031F RID: 799
			internal string name;

			// Token: 0x04000320 RID: 800
			internal string xmlns;

			// Token: 0x04000321 RID: 801
			internal string prefix;

			// Token: 0x04000322 RID: 802
			internal List<TraceXPathNavigator.ElementNode> childNodes = new List<TraceXPathNavigator.ElementNode>();

			// Token: 0x04000323 RID: 803
			internal TraceXPathNavigator.ElementNode parent;

			// Token: 0x04000324 RID: 804
			internal List<TraceXPathNavigator.AttributeNode> attributes = new List<TraceXPathNavigator.AttributeNode>();

			// Token: 0x04000325 RID: 805
			internal TraceXPathNavigator.TextNode text;

			// Token: 0x04000326 RID: 806
			internal bool movedToText;

			// Token: 0x04000327 RID: 807
			private int attributeIndex;

			// Token: 0x04000328 RID: 808
			private int elementIndex;
		}

		// Token: 0x020000DA RID: 218
		private class AttributeNode
		{
			// Token: 0x0600061E RID: 1566 RVA: 0x0002083C File Offset: 0x0001FC3C
			internal AttributeNode(string name, string prefix, string xmlns, string value)
			{
				this.name = name;
				this.prefix = prefix;
				this.xmlns = xmlns;
				this.nodeValue = value;
			}

			// Token: 0x04000329 RID: 809
			internal string name;

			// Token: 0x0400032A RID: 810
			internal string xmlns;

			// Token: 0x0400032B RID: 811
			internal string prefix;

			// Token: 0x0400032C RID: 812
			internal string nodeValue;
		}

		// Token: 0x020000DB RID: 219
		private class TextNode
		{
			// Token: 0x0600061F RID: 1567 RVA: 0x0002086C File Offset: 0x0001FC6C
			internal TextNode(string value)
			{
				this.nodeValue = value;
			}

			// Token: 0x0400032D RID: 813
			internal string nodeValue;
		}
	}
}
