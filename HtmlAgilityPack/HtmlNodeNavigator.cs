using System;
using System.Diagnostics;
using System.IO;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	// Token: 0x02000002 RID: 2
	public class HtmlNodeNavigator : XPathNavigator
	{
		// Token: 0x06000001 RID: 1 RVA: 0x000020D0 File Offset: 0x000002D0
		internal HtmlNodeNavigator()
		{
			this.Reset();
		}

		// Token: 0x06000002 RID: 2 RVA: 0x000020F4 File Offset: 0x000002F4
		internal HtmlNodeNavigator(HtmlDocument doc, HtmlNode currentNode)
		{
			if (currentNode == null)
			{
				throw new ArgumentNullException("currentNode");
			}
			if (currentNode.OwnerDocument != doc)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			this._doc = doc;
			this.Reset();
			this._currentnode = currentNode;
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00002154 File Offset: 0x00000354
		private HtmlNodeNavigator(HtmlNodeNavigator nav)
		{
			if (nav == null)
			{
				throw new ArgumentNullException("nav");
			}
			this._doc = nav._doc;
			this._currentnode = nav._currentnode;
			this._attindex = nav._attindex;
			this._nametable = nav._nametable;
		}

		// Token: 0x06000004 RID: 4 RVA: 0x000021BB File Offset: 0x000003BB
		public HtmlNodeNavigator(Stream stream)
		{
			this._doc.Load(stream);
			this.Reset();
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000021EB File Offset: 0x000003EB
		public HtmlNodeNavigator(Stream stream, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(stream, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		// Token: 0x06000006 RID: 6 RVA: 0x0000221C File Offset: 0x0000041C
		public HtmlNodeNavigator(Stream stream, Encoding encoding)
		{
			this._doc.Load(stream, encoding);
			this.Reset();
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000224D File Offset: 0x0000044D
		public HtmlNodeNavigator(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000227F File Offset: 0x0000047F
		public HtmlNodeNavigator(Stream stream, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this._doc.Load(stream, encoding, detectEncodingFromByteOrderMarks, buffersize);
			this.Reset();
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000022B3 File Offset: 0x000004B3
		public HtmlNodeNavigator(TextReader reader)
		{
			this._doc.Load(reader);
			this.Reset();
		}

		// Token: 0x0600000A RID: 10 RVA: 0x000022E3 File Offset: 0x000004E3
		public HtmlNodeNavigator(string path)
		{
			this._doc.Load(path);
			this.Reset();
		}

		// Token: 0x0600000B RID: 11 RVA: 0x00002313 File Offset: 0x00000513
		public HtmlNodeNavigator(string path, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(path, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		// Token: 0x0600000C RID: 12 RVA: 0x00002344 File Offset: 0x00000544
		public HtmlNodeNavigator(string path, Encoding encoding)
		{
			this._doc.Load(path, encoding);
			this.Reset();
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002375 File Offset: 0x00000575
		public HtmlNodeNavigator(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks)
		{
			this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks);
			this.Reset();
		}

		// Token: 0x0600000E RID: 14 RVA: 0x000023A7 File Offset: 0x000005A7
		public HtmlNodeNavigator(string path, Encoding encoding, bool detectEncodingFromByteOrderMarks, int buffersize)
		{
			this._doc.Load(path, encoding, detectEncodingFromByteOrderMarks, buffersize);
			this.Reset();
		}

		// Token: 0x17000001 RID: 1
		// (get) Token: 0x0600000F RID: 15 RVA: 0x000023DB File Offset: 0x000005DB
		public override string BaseURI
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000010 RID: 16 RVA: 0x000023ED File Offset: 0x000005ED
		public HtmlDocument CurrentDocument
		{
			get
			{
				return this._doc;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000011 RID: 17 RVA: 0x000023F5 File Offset: 0x000005F5
		public HtmlNode CurrentNode
		{
			get
			{
				return this._currentnode;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000012 RID: 18 RVA: 0x000023FD File Offset: 0x000005FD
		public override bool HasAttributes
		{
			get
			{
				return this._currentnode.Attributes.Count > 0;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000013 RID: 19 RVA: 0x00002412 File Offset: 0x00000612
		public override bool HasChildren
		{
			get
			{
				return this._currentnode.ChildNodes.Count > 0;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x06000014 RID: 20 RVA: 0x00002427 File Offset: 0x00000627
		public override bool IsEmptyElement
		{
			get
			{
				return !this.HasChildren;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x06000015 RID: 21 RVA: 0x00002434 File Offset: 0x00000634
		public override string LocalName
		{
			get
			{
				if (this._attindex != -1)
				{
					return this._nametable.GetOrAdd(this._currentnode.Attributes[this._attindex].Name);
				}
				return this._nametable.GetOrAdd(this._currentnode.Name);
			}
		}

		// Token: 0x17000008 RID: 8
		// (get) Token: 0x06000016 RID: 22 RVA: 0x00002487 File Offset: 0x00000687
		public override string Name
		{
			get
			{
				return this._nametable.GetOrAdd(this._currentnode.Name);
			}
		}

		// Token: 0x17000009 RID: 9
		// (get) Token: 0x06000017 RID: 23 RVA: 0x0000249F File Offset: 0x0000069F
		public override string NamespaceURI
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		// Token: 0x1700000A RID: 10
		// (get) Token: 0x06000018 RID: 24 RVA: 0x000024B1 File Offset: 0x000006B1
		public override XmlNameTable NameTable
		{
			get
			{
				return this._nametable;
			}
		}

		// Token: 0x1700000B RID: 11
		// (get) Token: 0x06000019 RID: 25 RVA: 0x000024BC File Offset: 0x000006BC
		public override XPathNodeType NodeType
		{
			get
			{
				switch (this._currentnode.NodeType)
				{
				case HtmlNodeType.Document:
					return XPathNodeType.Root;
				case HtmlNodeType.Element:
					if (this._attindex != -1)
					{
						return XPathNodeType.Attribute;
					}
					return XPathNodeType.Element;
				case HtmlNodeType.Comment:
					return XPathNodeType.Comment;
				case HtmlNodeType.Text:
					return XPathNodeType.Text;
				default:
					throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType);
				}
			}
		}

		// Token: 0x1700000C RID: 12
		// (get) Token: 0x0600001A RID: 26 RVA: 0x0000251F File Offset: 0x0000071F
		public override string Prefix
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600001B RID: 27 RVA: 0x00002534 File Offset: 0x00000734
		public override string Value
		{
			get
			{
				switch (this._currentnode.NodeType)
				{
				case HtmlNodeType.Document:
					return "";
				case HtmlNodeType.Element:
					if (this._attindex != -1)
					{
						return this._currentnode.Attributes[this._attindex].Value;
					}
					return this._currentnode.InnerText;
				case HtmlNodeType.Comment:
					return ((HtmlCommentNode)this._currentnode).Comment;
				case HtmlNodeType.Text:
					return ((HtmlTextNode)this._currentnode).Text;
				default:
					throw new NotImplementedException("Internal error: Unhandled HtmlNodeType: " + this._currentnode.NodeType);
				}
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600001C RID: 28 RVA: 0x000025DD File Offset: 0x000007DD
		public override string XmlLang
		{
			get
			{
				return this._nametable.GetOrAdd(string.Empty);
			}
		}

		// Token: 0x0600001D RID: 29 RVA: 0x000025EF File Offset: 0x000007EF
		public override XPathNavigator Clone()
		{
			return new HtmlNodeNavigator(this);
		}

		// Token: 0x0600001E RID: 30 RVA: 0x000025F8 File Offset: 0x000007F8
		public override string GetAttribute(string localName, string namespaceURI)
		{
			HtmlAttribute htmlAttribute = this._currentnode.Attributes[localName];
			if (htmlAttribute == null)
			{
				return null;
			}
			return htmlAttribute.Value;
		}

		// Token: 0x0600001F RID: 31 RVA: 0x00002622 File Offset: 0x00000822
		public override string GetNamespace(string name)
		{
			return string.Empty;
		}

		// Token: 0x06000020 RID: 32 RVA: 0x0000262C File Offset: 0x0000082C
		public override bool IsSamePosition(XPathNavigator other)
		{
			HtmlNodeNavigator htmlNodeNavigator = other as HtmlNodeNavigator;
			return htmlNodeNavigator != null && htmlNodeNavigator._currentnode == this._currentnode;
		}

		// Token: 0x06000021 RID: 33 RVA: 0x00002654 File Offset: 0x00000854
		public override bool MoveTo(XPathNavigator other)
		{
			HtmlNodeNavigator htmlNodeNavigator = other as HtmlNodeNavigator;
			if (htmlNodeNavigator == null)
			{
				return false;
			}
			if (htmlNodeNavigator._doc == this._doc)
			{
				this._currentnode = htmlNodeNavigator._currentnode;
				this._attindex = htmlNodeNavigator._attindex;
				return true;
			}
			return false;
		}

		// Token: 0x06000022 RID: 34 RVA: 0x00002698 File Offset: 0x00000898
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			int attributeIndex = this._currentnode.Attributes.GetAttributeIndex(localName);
			if (attributeIndex == -1)
			{
				return false;
			}
			this._attindex = attributeIndex;
			return true;
		}

		// Token: 0x06000023 RID: 35 RVA: 0x000026C5 File Offset: 0x000008C5
		public override bool MoveToFirst()
		{
			if (this._currentnode.ParentNode == null)
			{
				return false;
			}
			if (this._currentnode.ParentNode.FirstChild == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.ParentNode.FirstChild;
			return true;
		}

		// Token: 0x06000024 RID: 36 RVA: 0x00002701 File Offset: 0x00000901
		public override bool MoveToFirstAttribute()
		{
			if (!this.HasAttributes)
			{
				return false;
			}
			this._attindex = 0;
			return true;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x00002715 File Offset: 0x00000915
		public override bool MoveToFirstChild()
		{
			if (!this._currentnode.HasChildNodes)
			{
				return false;
			}
			this._currentnode = this._currentnode.ChildNodes[0];
			return true;
		}

		// Token: 0x06000026 RID: 38 RVA: 0x0000273E File Offset: 0x0000093E
		public override bool MoveToFirstNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x06000027 RID: 39 RVA: 0x00002744 File Offset: 0x00000944
		public override bool MoveToId(string id)
		{
			HtmlNode elementbyId = this._doc.GetElementbyId(id);
			if (elementbyId == null)
			{
				return false;
			}
			this._currentnode = elementbyId;
			return true;
		}

		// Token: 0x06000028 RID: 40 RVA: 0x0000276B File Offset: 0x0000096B
		public override bool MoveToNamespace(string name)
		{
			return false;
		}

		// Token: 0x06000029 RID: 41 RVA: 0x0000276E File Offset: 0x0000096E
		public override bool MoveToNext()
		{
			if (this._currentnode.NextSibling == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.NextSibling;
			return true;
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002791 File Offset: 0x00000991
		public override bool MoveToNextAttribute()
		{
			if (this._attindex >= this._currentnode.Attributes.Count - 1)
			{
				return false;
			}
			this._attindex++;
			return true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x000027BE File Offset: 0x000009BE
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			return false;
		}

		// Token: 0x0600002C RID: 44 RVA: 0x000027C1 File Offset: 0x000009C1
		public override bool MoveToParent()
		{
			if (this._currentnode.ParentNode == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.ParentNode;
			return true;
		}

		// Token: 0x0600002D RID: 45 RVA: 0x000027E4 File Offset: 0x000009E4
		public override bool MoveToPrevious()
		{
			if (this._currentnode.PreviousSibling == null)
			{
				return false;
			}
			this._currentnode = this._currentnode.PreviousSibling;
			return true;
		}

		// Token: 0x0600002E RID: 46 RVA: 0x00002807 File Offset: 0x00000A07
		public override void MoveToRoot()
		{
			this._currentnode = this._doc.DocumentNode;
		}

		// Token: 0x0600002F RID: 47 RVA: 0x0000281C File Offset: 0x00000A1C
		[Conditional("TRACE")]
		internal void InternalTrace(object traceValue)
		{
			if (!this.Trace)
			{
				return;
			}
			StackFrame stackFrame = new StackFrame(1, true);
			string name = stackFrame.GetMethod().Name;
			if (this._currentnode != null)
			{
				string name2 = this._currentnode.Name;
			}
			if (this._currentnode == null)
			{
				return;
			}
			switch (this._currentnode.NodeType)
			{
			case HtmlNodeType.Document:
				return;
			case HtmlNodeType.Comment:
			{
				string comment = ((HtmlCommentNode)this._currentnode).Comment;
				return;
			}
			case HtmlNodeType.Text:
			{
				string text = ((HtmlTextNode)this._currentnode).Text;
				return;
			}
			}
			string outerHtml = this._currentnode.CloneNode(false).OuterHtml;
		}

		// Token: 0x06000030 RID: 48 RVA: 0x000028BD File Offset: 0x00000ABD
		private void Reset()
		{
			this._currentnode = this._doc.DocumentNode;
			this._attindex = -1;
		}

		// Token: 0x04000001 RID: 1
		private int _attindex;

		// Token: 0x04000002 RID: 2
		private HtmlNode _currentnode;

		// Token: 0x04000003 RID: 3
		private HtmlDocument _doc = new HtmlDocument();

		// Token: 0x04000004 RID: 4
		private HtmlNameTable _nametable = new HtmlNameTable();

		// Token: 0x04000005 RID: 5
		internal bool Trace;
	}
}
