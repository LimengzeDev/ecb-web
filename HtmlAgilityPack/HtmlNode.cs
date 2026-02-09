using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.XPath;

namespace HtmlAgilityPack
{
	// Token: 0x02000006 RID: 6
	[DebuggerDisplay("Name: {OriginalName}}")]
	public class HtmlNode : IXPathNavigable
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00002A70 File Offset: 0x00000C70
		static HtmlNode()
		{
			HtmlNode.ElementsFlags.Add("script", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("style", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("noxhtml", HtmlElementFlag.CData);
			HtmlNode.ElementsFlags.Add("base", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("link", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("meta", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("isindex", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("hr", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("col", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("img", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("param", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("embed", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("frame", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("wbr", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("bgsound", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("spacer", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("keygen", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("area", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("input", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("basefont", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("form", HtmlElementFlag.Empty | HtmlElementFlag.CanOverlap);
			HtmlNode.ElementsFlags.Add("option", HtmlElementFlag.Empty);
			HtmlNode.ElementsFlags.Add("br", HtmlElementFlag.Empty | HtmlElementFlag.Closed);
			HtmlNode.ElementsFlags.Add("p", HtmlElementFlag.Empty | HtmlElementFlag.Closed);
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00002CA0 File Offset: 0x00000EA0
		public HtmlNode(HtmlNodeType type, HtmlDocument ownerdocument, int index)
		{
			this._nodetype = type;
			this._ownerdocument = ownerdocument;
			this._outerstartindex = index;
			switch (type)
			{
			case HtmlNodeType.Document:
				this.Name = HtmlNode.HtmlNodeTypeNameDocument;
				this._endnode = this;
				break;
			case HtmlNodeType.Comment:
				this.Name = HtmlNode.HtmlNodeTypeNameComment;
				this._endnode = this;
				break;
			case HtmlNodeType.Text:
				this.Name = HtmlNode.HtmlNodeTypeNameText;
				this._endnode = this;
				break;
			}
			if (this._ownerdocument._openednodes != null && !this.Closed && -1 != index)
			{
				this._ownerdocument._openednodes.Add(index, this);
			}
			if (-1 != index || type == HtmlNodeType.Comment || type == HtmlNodeType.Text)
			{
				return;
			}
			this._outerchanged = true;
			this._innerchanged = true;
		}

		// Token: 0x17000015 RID: 21
		// (get) Token: 0x0600003E RID: 62 RVA: 0x00002D67 File Offset: 0x00000F67
		// (set) Token: 0x0600003F RID: 63 RVA: 0x00002D83 File Offset: 0x00000F83
		public HtmlAttributeCollection Attributes
		{
			get
			{
				if (!this.HasAttributes)
				{
					this._attributes = new HtmlAttributeCollection(this);
				}
				return this._attributes;
			}
			internal set
			{
				this._attributes = value;
			}
		}

		// Token: 0x17000016 RID: 22
		// (get) Token: 0x06000040 RID: 64 RVA: 0x00002D8C File Offset: 0x00000F8C
		// (set) Token: 0x06000041 RID: 65 RVA: 0x00002DA8 File Offset: 0x00000FA8
		public HtmlNodeCollection ChildNodes
		{
			get
			{
				if (this._childnodes == null)
				{
					this._childnodes = new HtmlNodeCollection(this);
				}
				return this._childnodes;
			}
			internal set
			{
				this._childnodes = value;
			}
		}

		// Token: 0x17000017 RID: 23
		// (get) Token: 0x06000042 RID: 66 RVA: 0x00002DB1 File Offset: 0x00000FB1
		public bool Closed
		{
			get
			{
				return this._endnode != null;
			}
		}

		// Token: 0x17000018 RID: 24
		// (get) Token: 0x06000043 RID: 67 RVA: 0x00002DBF File Offset: 0x00000FBF
		public HtmlAttributeCollection ClosingAttributes
		{
			get
			{
				if (!this.HasClosingAttributes)
				{
					return new HtmlAttributeCollection(this);
				}
				return this._endnode.Attributes;
			}
		}

		// Token: 0x17000019 RID: 25
		// (get) Token: 0x06000044 RID: 68 RVA: 0x00002DDB File Offset: 0x00000FDB
		internal HtmlNode EndNode
		{
			get
			{
				return this._endnode;
			}
		}

		// Token: 0x1700001A RID: 26
		// (get) Token: 0x06000045 RID: 69 RVA: 0x00002DE3 File Offset: 0x00000FE3
		public HtmlNode FirstChild
		{
			get
			{
				if (!this.HasChildNodes)
				{
					return null;
				}
				return this._childnodes[0];
			}
		}

		// Token: 0x1700001B RID: 27
		// (get) Token: 0x06000046 RID: 70 RVA: 0x00002DFB File Offset: 0x00000FFB
		public bool HasAttributes
		{
			get
			{
				return this._attributes != null && this._attributes.Count > 0;
			}
		}

		// Token: 0x1700001C RID: 28
		// (get) Token: 0x06000047 RID: 71 RVA: 0x00002E18 File Offset: 0x00001018
		public bool HasChildNodes
		{
			get
			{
				return this._childnodes != null && this._childnodes.Count > 0;
			}
		}

		// Token: 0x1700001D RID: 29
		// (get) Token: 0x06000048 RID: 72 RVA: 0x00002E35 File Offset: 0x00001035
		public bool HasClosingAttributes
		{
			get
			{
				return this._endnode != null && this._endnode != this && this._endnode._attributes != null && this._endnode._attributes.Count > 0;
			}
		}

		// Token: 0x1700001E RID: 30
		// (get) Token: 0x06000049 RID: 73 RVA: 0x00002E6F File Offset: 0x0000106F
		// (set) Token: 0x0600004A RID: 74 RVA: 0x00002E8F File Offset: 0x0000108F
		public string Id
		{
			get
			{
				if (this._ownerdocument._nodesid == null)
				{
					throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
				}
				return this.GetId();
			}
			set
			{
				if (this._ownerdocument._nodesid == null)
				{
					throw new Exception(HtmlDocument.HtmlExceptionUseIdAttributeFalse);
				}
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				this.SetId(value);
			}
		}

		// Token: 0x1700001F RID: 31
		// (get) Token: 0x0600004B RID: 75 RVA: 0x00002EC0 File Offset: 0x000010C0
		// (set) Token: 0x0600004C RID: 76 RVA: 0x00002F2C File Offset: 0x0000112C
		public virtual string InnerHtml
		{
			get
			{
				if (this._innerchanged)
				{
					this._innerhtml = this.WriteContentTo();
					this._innerchanged = false;
					return this._innerhtml;
				}
				if (this._innerhtml != null)
				{
					return this._innerhtml;
				}
				if (this._innerstartindex < 0)
				{
					return string.Empty;
				}
				return this._ownerdocument._text.Substring(this._innerstartindex, this._innerlength);
			}
			set
			{
				HtmlDocument htmlDocument = new HtmlDocument();
				htmlDocument.LoadHtml(value);
				this.RemoveAllChildren();
				this.AppendChildren(htmlDocument.DocumentNode.ChildNodes);
			}
		}

		// Token: 0x17000020 RID: 32
		// (get) Token: 0x0600004D RID: 77 RVA: 0x00002F60 File Offset: 0x00001160
		public virtual string InnerText
		{
			get
			{
				if (this._nodetype == HtmlNodeType.Text)
				{
					return ((HtmlTextNode)this).Text;
				}
				if (this._nodetype == HtmlNodeType.Comment)
				{
					return ((HtmlCommentNode)this).Comment;
				}
				if (!this.HasChildNodes)
				{
					return string.Empty;
				}
				string text = null;
				foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
				{
					text += htmlNode.InnerText;
				}
				return text;
			}
		}

		// Token: 0x17000021 RID: 33
		// (get) Token: 0x0600004E RID: 78 RVA: 0x00002FF0 File Offset: 0x000011F0
		public HtmlNode LastChild
		{
			get
			{
				if (this.HasChildNodes)
				{
					return this._childnodes[this._childnodes.Count - 1];
				}
				return null;
			}
		}

		// Token: 0x17000022 RID: 34
		// (get) Token: 0x0600004F RID: 79 RVA: 0x00003014 File Offset: 0x00001214
		// (set) Token: 0x06000050 RID: 80 RVA: 0x0000301C File Offset: 0x0000121C
		public int Line
		{
			get
			{
				return this._line;
			}
			internal set
			{
				this._line = value;
			}
		}

		// Token: 0x17000023 RID: 35
		// (get) Token: 0x06000051 RID: 81 RVA: 0x00003025 File Offset: 0x00001225
		// (set) Token: 0x06000052 RID: 82 RVA: 0x0000302D File Offset: 0x0000122D
		public int LinePosition
		{
			get
			{
				return this._lineposition;
			}
			internal set
			{
				this._lineposition = value;
			}
		}

		// Token: 0x17000024 RID: 36
		// (get) Token: 0x06000053 RID: 83 RVA: 0x00003038 File Offset: 0x00001238
		// (set) Token: 0x06000054 RID: 84 RVA: 0x00003088 File Offset: 0x00001288
		public string Name
		{
			get
			{
				if (this._name == null)
				{
					this.Name = this._ownerdocument._text.Substring(this._namestartindex, this._namelength);
				}
				if (this._name == null)
				{
					return string.Empty;
				}
				return this._name.ToLower();
			}
			set
			{
				this._name = value;
			}
		}

		// Token: 0x17000025 RID: 37
		// (get) Token: 0x06000055 RID: 85 RVA: 0x00003091 File Offset: 0x00001291
		// (set) Token: 0x06000056 RID: 86 RVA: 0x00003099 File Offset: 0x00001299
		public HtmlNode NextSibling
		{
			get
			{
				return this._nextnode;
			}
			internal set
			{
				this._nextnode = value;
			}
		}

		// Token: 0x17000026 RID: 38
		// (get) Token: 0x06000057 RID: 87 RVA: 0x000030A2 File Offset: 0x000012A2
		// (set) Token: 0x06000058 RID: 88 RVA: 0x000030AA File Offset: 0x000012AA
		public HtmlNodeType NodeType
		{
			get
			{
				return this._nodetype;
			}
			internal set
			{
				this._nodetype = value;
			}
		}

		// Token: 0x17000027 RID: 39
		// (get) Token: 0x06000059 RID: 89 RVA: 0x000030B3 File Offset: 0x000012B3
		public string OriginalName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600005A RID: 90 RVA: 0x000030BC File Offset: 0x000012BC
		public virtual string OuterHtml
		{
			get
			{
				if (this._outerchanged)
				{
					this._outerhtml = this.WriteTo();
					this._outerchanged = false;
					return this._outerhtml;
				}
				if (this._outerhtml != null)
				{
					return this._outerhtml;
				}
				if (this._outerstartindex < 0)
				{
					return string.Empty;
				}
				return this._ownerdocument._text.Substring(this._outerstartindex, this._outerlength);
			}
		}

		// Token: 0x17000029 RID: 41
		// (get) Token: 0x0600005B RID: 91 RVA: 0x00003125 File Offset: 0x00001325
		// (set) Token: 0x0600005C RID: 92 RVA: 0x0000312D File Offset: 0x0000132D
		public HtmlDocument OwnerDocument
		{
			get
			{
				return this._ownerdocument;
			}
			internal set
			{
				this._ownerdocument = value;
			}
		}

		// Token: 0x1700002A RID: 42
		// (get) Token: 0x0600005D RID: 93 RVA: 0x00003136 File Offset: 0x00001336
		// (set) Token: 0x0600005E RID: 94 RVA: 0x0000313E File Offset: 0x0000133E
		public HtmlNode ParentNode
		{
			get
			{
				return this._parentnode;
			}
			internal set
			{
				this._parentnode = value;
			}
		}

		// Token: 0x1700002B RID: 43
		// (get) Token: 0x0600005F RID: 95 RVA: 0x00003147 File Offset: 0x00001347
		// (set) Token: 0x06000060 RID: 96 RVA: 0x0000314F File Offset: 0x0000134F
		public HtmlNode PreviousSibling
		{
			get
			{
				return this._prevnode;
			}
			internal set
			{
				this._prevnode = value;
			}
		}

		// Token: 0x1700002C RID: 44
		// (get) Token: 0x06000061 RID: 97 RVA: 0x00003158 File Offset: 0x00001358
		public int StreamPosition
		{
			get
			{
				return this._streamposition;
			}
		}

		// Token: 0x1700002D RID: 45
		// (get) Token: 0x06000062 RID: 98 RVA: 0x00003160 File Offset: 0x00001360
		public string XPath
		{
			get
			{
				string str = (this.ParentNode == null || this.ParentNode.NodeType == HtmlNodeType.Document) ? "/" : (this.ParentNode.XPath + "/");
				return str + this.GetRelativeXpath();
			}
		}

		// Token: 0x06000063 RID: 99 RVA: 0x000031AB File Offset: 0x000013AB
		public XPathNavigator CreateNavigator()
		{
			return new HtmlNodeNavigator(this._ownerdocument, this);
		}

		// Token: 0x06000064 RID: 100 RVA: 0x000031BC File Offset: 0x000013BC
		public static bool CanOverlapElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = HtmlNode.ElementsFlags[name.ToLower()];
			return obj != null && ((HtmlElementFlag)obj & HtmlElementFlag.CanOverlap) != (HtmlElementFlag)0;
		}

		// Token: 0x06000065 RID: 101 RVA: 0x000031FC File Offset: 0x000013FC
		public static HtmlNode CreateNode(string html)
		{
			HtmlDocument htmlDocument = new HtmlDocument();
			htmlDocument.LoadHtml(html);
			return htmlDocument.DocumentNode.FirstChild;
		}

		// Token: 0x06000066 RID: 102 RVA: 0x00003224 File Offset: 0x00001424
		public static bool IsCDataElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = HtmlNode.ElementsFlags[name.ToLower()];
			return obj != null && ((HtmlElementFlag)obj & HtmlElementFlag.CData) != (HtmlElementFlag)0;
		}

		// Token: 0x06000067 RID: 103 RVA: 0x00003264 File Offset: 0x00001464
		public static bool IsClosedElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			object obj = HtmlNode.ElementsFlags[name.ToLower()];
			return obj != null && ((HtmlElementFlag)obj & HtmlElementFlag.Closed) != (HtmlElementFlag)0;
		}

		// Token: 0x06000068 RID: 104 RVA: 0x000032A4 File Offset: 0x000014A4
		public static bool IsEmptyElement(string name)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (name.Length == 0)
			{
				return true;
			}
			if ('!' == name[0])
			{
				return true;
			}
			if ('?' == name[0])
			{
				return true;
			}
			object obj = HtmlNode.ElementsFlags[name.ToLower()];
			return obj != null && ((HtmlElementFlag)obj & HtmlElementFlag.Empty) != (HtmlElementFlag)0;
		}

		// Token: 0x06000069 RID: 105 RVA: 0x00003308 File Offset: 0x00001508
		public static bool IsOverlappedClosingElement(string text)
		{
			if (text == null)
			{
				throw new ArgumentNullException("text");
			}
			if (text.Length <= 4)
			{
				return false;
			}
			if (text[0] != '<' || text[text.Length - 1] != '>' || text[1] != '/')
			{
				return false;
			}
			string name = text.Substring(2, text.Length - 3);
			return HtmlNode.CanOverlapElement(name);
		}

		// Token: 0x0600006A RID: 106 RVA: 0x00003478 File Offset: 0x00001678
		public IEnumerable<HtmlNode> Ancestors()
		{
			HtmlNode node = this.ParentNode;
			while (node.ParentNode != null)
			{
				yield return node.ParentNode;
				node = node.ParentNode;
			}
			yield break;
		}

		// Token: 0x0600006B RID: 107 RVA: 0x000035B8 File Offset: 0x000017B8
		public IEnumerable<HtmlNode> Ancestors(string name)
		{
			for (HtmlNode i = this.ParentNode; i != null; i = i.ParentNode)
			{
				if (i.Name == name)
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600006C RID: 108 RVA: 0x000036D4 File Offset: 0x000018D4
		public IEnumerable<HtmlNode> AncestorsAndSelf()
		{
			for (HtmlNode i = this; i != null; i = i.ParentNode)
			{
				yield return i;
			}
			yield break;
		}

		// Token: 0x0600006D RID: 109 RVA: 0x00003810 File Offset: 0x00001A10
		public IEnumerable<HtmlNode> AncestorsAndSelf(string name)
		{
			for (HtmlNode i = this; i != null; i = i.ParentNode)
			{
				if (i.Name == name)
				{
					yield return i;
				}
			}
			yield break;
		}

		// Token: 0x0600006E RID: 110 RVA: 0x00003834 File Offset: 0x00001A34
		public HtmlNode AppendChild(HtmlNode newChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.ChildNodes.Append(newChild);
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return newChild;
		}

		// Token: 0x0600006F RID: 111 RVA: 0x00003874 File Offset: 0x00001A74
		public void AppendChildren(HtmlNodeCollection newChildren)
		{
			if (newChildren == null)
			{
				throw new ArgumentNullException("newChildrend");
			}
			foreach (HtmlNode newChild in ((IEnumerable<HtmlNode>)newChildren))
			{
				this.AppendChild(newChild);
			}
		}

		// Token: 0x06000070 RID: 112 RVA: 0x000038CC File Offset: 0x00001ACC
		public IEnumerable<HtmlAttribute> ChildAttributes(string name)
		{
			return this.Attributes.AttributesWithName(name);
		}

		// Token: 0x06000071 RID: 113 RVA: 0x000038DA File Offset: 0x00001ADA
		public HtmlNode Clone()
		{
			return this.CloneNode(true);
		}

		// Token: 0x06000072 RID: 114 RVA: 0x000038E3 File Offset: 0x00001AE3
		public HtmlNode CloneNode(string newName)
		{
			return this.CloneNode(newName, true);
		}

		// Token: 0x06000073 RID: 115 RVA: 0x000038F0 File Offset: 0x00001AF0
		public HtmlNode CloneNode(string newName, bool deep)
		{
			if (newName == null)
			{
				throw new ArgumentNullException("newName");
			}
			HtmlNode htmlNode = this.CloneNode(deep);
			htmlNode.Name = newName;
			return htmlNode;
		}

		// Token: 0x06000074 RID: 116 RVA: 0x0000391C File Offset: 0x00001B1C
		public HtmlNode CloneNode(bool deep)
		{
			HtmlNode htmlNode = this._ownerdocument.CreateNode(this._nodetype);
			htmlNode.Name = this.Name;
			switch (this._nodetype)
			{
			case HtmlNodeType.Comment:
				((HtmlCommentNode)htmlNode).Comment = ((HtmlCommentNode)this).Comment;
				return htmlNode;
			case HtmlNodeType.Text:
				((HtmlTextNode)htmlNode).Text = ((HtmlTextNode)this).Text;
				return htmlNode;
			default:
				if (this.HasAttributes)
				{
					foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)this._attributes))
					{
						HtmlAttribute newAttribute = htmlAttribute.Clone();
						htmlNode.Attributes.Append(newAttribute);
					}
				}
				if (this.HasClosingAttributes)
				{
					htmlNode._endnode = this._endnode.CloneNode(false);
					foreach (HtmlAttribute htmlAttribute2 in ((IEnumerable<HtmlAttribute>)this._endnode._attributes))
					{
						HtmlAttribute newAttribute2 = htmlAttribute2.Clone();
						htmlNode._endnode._attributes.Append(newAttribute2);
					}
				}
				if (!deep)
				{
					return htmlNode;
				}
				if (!this.HasChildNodes)
				{
					return htmlNode;
				}
				foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)this._childnodes))
				{
					HtmlNode newChild = htmlNode2.Clone();
					htmlNode.AppendChild(newChild);
				}
				return htmlNode;
			}
		}

		// Token: 0x06000075 RID: 117 RVA: 0x00003AC0 File Offset: 0x00001CC0
		public void CopyFrom(HtmlNode node)
		{
			this.CopyFrom(node, true);
		}

		// Token: 0x06000076 RID: 118 RVA: 0x00003ACC File Offset: 0x00001CCC
		public void CopyFrom(HtmlNode node, bool deep)
		{
			if (node == null)
			{
				throw new ArgumentNullException("node");
			}
			this.Attributes.RemoveAll();
			if (node.HasAttributes)
			{
				foreach (HtmlAttribute htmlAttribute in ((IEnumerable<HtmlAttribute>)node.Attributes))
				{
					this.SetAttributeValue(htmlAttribute.Name, htmlAttribute.Value);
				}
			}
			if (!deep)
			{
				this.RemoveAllChildren();
				if (node.HasChildNodes)
				{
					foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)node.ChildNodes))
					{
						this.AppendChild(htmlNode.CloneNode(true));
					}
				}
			}
		}

		// Token: 0x06000077 RID: 119 RVA: 0x00003B9C File Offset: 0x00001D9C
		public XPathNavigator CreateRootNavigator()
		{
			return new HtmlNodeNavigator(this._ownerdocument, this._ownerdocument.DocumentNode);
		}

		// Token: 0x06000078 RID: 120 RVA: 0x00003E0C File Offset: 0x0000200C
		public IEnumerable<HtmlNode> DescendantNodes()
		{
			foreach (HtmlNode node in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				yield return node;
				foreach (HtmlNode descendant in node.DescendantNodes())
				{
					yield return descendant;
				}
			}
			yield break;
		}

		// Token: 0x06000079 RID: 121 RVA: 0x00003E29 File Offset: 0x00002029
		public IEnumerable<HtmlNode> DescendantNodesAndSelf()
		{
			return this.DescendantsAndSelf();
		}

		// Token: 0x0600007A RID: 122 RVA: 0x00003FC4 File Offset: 0x000021C4
		public IEnumerable<HtmlNode> Descendants()
		{
			foreach (HtmlNode node in this.DescendantNodes())
			{
				yield return node;
			}
			yield break;
		}

		// Token: 0x0600007B RID: 123 RVA: 0x0000419C File Offset: 0x0000239C
		public IEnumerable<HtmlNode> Descendants(string name)
		{
			foreach (HtmlNode node in this.Descendants())
			{
				if (node.Name == name)
				{
					yield return node;
				}
			}
			yield break;
		}

		// Token: 0x0600007C RID: 124 RVA: 0x0000438C File Offset: 0x0000258C
		public IEnumerable<HtmlNode> DescendantsAndSelf()
		{
			yield return this;
			foreach (HtmlNode i in this.DescendantNodes())
			{
				HtmlNode el = i;
				if (el != null)
				{
					yield return el;
				}
			}
			yield break;
		}

		// Token: 0x0600007D RID: 125 RVA: 0x00004588 File Offset: 0x00002788
		public IEnumerable<HtmlNode> DescendantsAndSelf(string name)
		{
			yield return this;
			foreach (HtmlNode node in this.Descendants())
			{
				if (node.Name == name)
				{
					yield return node;
				}
			}
			yield break;
		}

		// Token: 0x0600007E RID: 126 RVA: 0x000045AC File Offset: 0x000027AC
		public HtmlNode Element(string name)
		{
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				if (htmlNode.Name == name)
				{
					return htmlNode;
				}
			}
			return null;
		}

		// Token: 0x0600007F RID: 127 RVA: 0x000047C0 File Offset: 0x000029C0
		public IEnumerable<HtmlNode> Elements(string name)
		{
			foreach (HtmlNode node in ((IEnumerable<HtmlNode>)this.ChildNodes))
			{
				if (node.Name == name)
				{
					yield return node;
				}
			}
			yield break;
		}

		// Token: 0x06000080 RID: 128 RVA: 0x000047E4 File Offset: 0x000029E4
		public string GetAttributeValue(string name, string def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			return htmlAttribute.Value;
		}

		// Token: 0x06000081 RID: 129 RVA: 0x00004824 File Offset: 0x00002A24
		public int GetAttributeValue(string name, int def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			int result;
			try
			{
				result = Convert.ToInt32(htmlAttribute.Value);
			}
			catch
			{
				result = def;
			}
			return result;
		}

		// Token: 0x06000082 RID: 130 RVA: 0x00004880 File Offset: 0x00002A80
		public bool GetAttributeValue(string name, bool def)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			if (!this.HasAttributes)
			{
				return def;
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return def;
			}
			bool result;
			try
			{
				result = Convert.ToBoolean(htmlAttribute.Value);
			}
			catch
			{
				result = def;
			}
			return result;
		}

		// Token: 0x06000083 RID: 131 RVA: 0x000048DC File Offset: 0x00002ADC
		public HtmlNode InsertAfter(HtmlNode newChild, HtmlNode refChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (refChild == null)
			{
				return this.PrependChild(newChild);
			}
			if (newChild == refChild)
			{
				return newChild;
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[refChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Insert(num + 1, newChild);
			}
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return newChild;
		}

		// Token: 0x06000084 RID: 132 RVA: 0x00004968 File Offset: 0x00002B68
		public HtmlNode InsertBefore(HtmlNode newChild, HtmlNode refChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			if (refChild == null)
			{
				return this.AppendChild(newChild);
			}
			if (newChild == refChild)
			{
				return newChild;
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[refChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Insert(num, newChild);
			}
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return newChild;
		}

		// Token: 0x06000085 RID: 133 RVA: 0x000049F0 File Offset: 0x00002BF0
		public HtmlNode PrependChild(HtmlNode newChild)
		{
			if (newChild == null)
			{
				throw new ArgumentNullException("newChild");
			}
			this.ChildNodes.Prepend(newChild);
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return newChild;
		}

		// Token: 0x06000086 RID: 134 RVA: 0x00004A30 File Offset: 0x00002C30
		public void PrependChildren(HtmlNodeCollection newChildren)
		{
			if (newChildren == null)
			{
				throw new ArgumentNullException("newChildren");
			}
			foreach (HtmlNode newChild in ((IEnumerable<HtmlNode>)newChildren))
			{
				this.PrependChild(newChild);
			}
		}

		// Token: 0x06000087 RID: 135 RVA: 0x00004A88 File Offset: 0x00002C88
		public void Remove()
		{
			if (this.ParentNode != null)
			{
				this.ParentNode.ChildNodes.Remove(this);
			}
		}

		// Token: 0x06000088 RID: 136 RVA: 0x00004AA4 File Offset: 0x00002CA4
		public void RemoveAll()
		{
			this.RemoveAllChildren();
			if (this.HasAttributes)
			{
				this._attributes.Clear();
			}
			if (this._endnode != null && this._endnode != this && this._endnode._attributes != null)
			{
				this._endnode._attributes.Clear();
			}
			this._outerchanged = true;
			this._innerchanged = true;
		}

		// Token: 0x06000089 RID: 137 RVA: 0x00004B08 File Offset: 0x00002D08
		public void RemoveAllChildren()
		{
			if (!this.HasChildNodes)
			{
				return;
			}
			if (this._ownerdocument.OptionUseIdAttribute)
			{
				foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
				{
					this._ownerdocument.SetIdForNode(null, htmlNode.GetId());
				}
			}
			this._childnodes.Clear();
			this._outerchanged = true;
			this._innerchanged = true;
		}

		// Token: 0x0600008A RID: 138 RVA: 0x00004B90 File Offset: 0x00002D90
		public HtmlNode RemoveChild(HtmlNode oldChild)
		{
			if (oldChild == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[oldChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Remove(num);
			}
			this._ownerdocument.SetIdForNode(null, oldChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return oldChild;
		}

		// Token: 0x0600008B RID: 139 RVA: 0x00004C08 File Offset: 0x00002E08
		public HtmlNode RemoveChild(HtmlNode oldChild, bool keepGrandChildren)
		{
			if (oldChild == null)
			{
				throw new ArgumentNullException("oldChild");
			}
			if (oldChild._childnodes != null && keepGrandChildren)
			{
				HtmlNode previousSibling = oldChild.PreviousSibling;
				foreach (HtmlNode newChild in ((IEnumerable<HtmlNode>)oldChild._childnodes))
				{
					this.InsertAfter(newChild, previousSibling);
				}
			}
			this.RemoveChild(oldChild);
			this._outerchanged = true;
			this._innerchanged = true;
			return oldChild;
		}

		// Token: 0x0600008C RID: 140 RVA: 0x00004C90 File Offset: 0x00002E90
		public HtmlNode ReplaceChild(HtmlNode newChild, HtmlNode oldChild)
		{
			if (newChild == null)
			{
				return this.RemoveChild(oldChild);
			}
			if (oldChild == null)
			{
				return this.AppendChild(newChild);
			}
			int num = -1;
			if (this._childnodes != null)
			{
				num = this._childnodes[oldChild];
			}
			if (num == -1)
			{
				throw new ArgumentException(HtmlDocument.HtmlExceptionRefNotChild);
			}
			if (this._childnodes != null)
			{
				this._childnodes.Replace(num, newChild);
			}
			this._ownerdocument.SetIdForNode(null, oldChild.GetId());
			this._ownerdocument.SetIdForNode(newChild, newChild.GetId());
			this._outerchanged = true;
			this._innerchanged = true;
			return newChild;
		}

		// Token: 0x0600008D RID: 141 RVA: 0x00004D24 File Offset: 0x00002F24
		public HtmlNodeCollection SelectNodes(string xpath)
		{
			HtmlNodeCollection htmlNodeCollection = new HtmlNodeCollection(null);
			HtmlNodeNavigator htmlNodeNavigator = new HtmlNodeNavigator(this._ownerdocument, this);
			XPathNodeIterator xpathNodeIterator = htmlNodeNavigator.Select(xpath);
			while (xpathNodeIterator.MoveNext())
			{
				XPathNavigator xpathNavigator = xpathNodeIterator.Current;
				HtmlNodeNavigator htmlNodeNavigator2 = (HtmlNodeNavigator)xpathNavigator;
				htmlNodeCollection.Add(htmlNodeNavigator2.CurrentNode);
			}
			if (htmlNodeCollection.Count == 0)
			{
				return null;
			}
			return htmlNodeCollection;
		}

		// Token: 0x0600008E RID: 142 RVA: 0x00004D7C File Offset: 0x00002F7C
		public HtmlNode SelectSingleNode(string xpath)
		{
			if (xpath == null)
			{
				throw new ArgumentNullException("xpath");
			}
			HtmlNodeNavigator htmlNodeNavigator = new HtmlNodeNavigator(this._ownerdocument, this);
			XPathNodeIterator xpathNodeIterator = htmlNodeNavigator.Select(xpath);
			if (!xpathNodeIterator.MoveNext())
			{
				return null;
			}
			HtmlNodeNavigator htmlNodeNavigator2 = (HtmlNodeNavigator)xpathNodeIterator.Current;
			return htmlNodeNavigator2.CurrentNode;
		}

		// Token: 0x0600008F RID: 143 RVA: 0x00004DC8 File Offset: 0x00002FC8
		public HtmlAttribute SetAttributeValue(string name, string value)
		{
			if (name == null)
			{
				throw new ArgumentNullException("name");
			}
			HtmlAttribute htmlAttribute = this.Attributes[name];
			if (htmlAttribute == null)
			{
				return this.Attributes.Append(this._ownerdocument.CreateAttribute(name, value));
			}
			htmlAttribute.Value = value;
			return htmlAttribute;
		}

		// Token: 0x06000090 RID: 144 RVA: 0x00004E14 File Offset: 0x00003014
		public void WriteContentTo(TextWriter outText)
		{
			if (this._childnodes == null)
			{
				return;
			}
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
			{
				htmlNode.WriteTo(outText);
			}
		}

		// Token: 0x06000091 RID: 145 RVA: 0x00004E6C File Offset: 0x0000306C
		public string WriteContentTo()
		{
			StringWriter stringWriter = new StringWriter();
			this.WriteContentTo(stringWriter);
			stringWriter.Flush();
			return stringWriter.ToString();
		}

		// Token: 0x06000092 RID: 146 RVA: 0x00004E94 File Offset: 0x00003094
		public void WriteTo(TextWriter outText)
		{
			switch (this._nodetype)
			{
			case HtmlNodeType.Document:
				if (this._ownerdocument.OptionOutputAsXml)
				{
					outText.Write("<?xml version=\"1.0\" encoding=\"" + this._ownerdocument.GetOutEncoding().BodyName + "\"?>");
					if (this._ownerdocument.DocumentNode.HasChildNodes)
					{
						int num = this._ownerdocument.DocumentNode._childnodes.Count;
						if (num > 0)
						{
							HtmlNode xmlDeclaration = this._ownerdocument.GetXmlDeclaration();
							if (xmlDeclaration != null)
							{
								num--;
							}
							if (num > 1)
							{
								if (this._ownerdocument.OptionOutputUpperCase)
								{
									outText.Write("<SPAN>");
									this.WriteContentTo(outText);
									outText.Write("</SPAN>");
									return;
								}
								outText.Write("<span>");
								this.WriteContentTo(outText);
								outText.Write("</span>");
								return;
							}
						}
					}
				}
				this.WriteContentTo(outText);
				return;
			case HtmlNodeType.Element:
			{
				string text;
				if (this._ownerdocument.OptionOutputUpperCase)
				{
					text = this.Name.ToUpper();
				}
				else
				{
					text = this.Name;
				}
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					text = this.OriginalName;
				}
				if (this._ownerdocument.OptionOutputAsXml)
				{
					if (text.Length <= 0)
					{
						return;
					}
					if (text[0] == '?')
					{
						return;
					}
					if (text.Trim().Length == 0)
					{
						return;
					}
					text = HtmlDocument.GetXmlName(text);
				}
				outText.Write("<" + text);
				this.WriteAttributes(outText, false);
				if (!this.HasChildNodes)
				{
					if (!HtmlNode.IsEmptyElement(this.Name))
					{
						outText.Write("></" + text + ">");
						return;
					}
					if (this._ownerdocument.OptionWriteEmptyNodes || this._ownerdocument.OptionOutputAsXml)
					{
						outText.Write(" />");
						return;
					}
					if (this.Name.Length > 0 && this.Name[0] == '?')
					{
						outText.Write("?");
					}
					outText.Write(">");
					return;
				}
				else
				{
					outText.Write(">");
					bool flag = false;
					if (this._ownerdocument.OptionOutputAsXml && HtmlNode.IsCDataElement(this.Name))
					{
						flag = true;
						outText.Write("\r\n//<![CDATA[\r\n");
					}
					if (flag)
					{
						if (this.HasChildNodes)
						{
							this.ChildNodes[0].WriteTo(outText);
						}
						outText.Write("\r\n//]]>//\r\n");
					}
					else
					{
						this.WriteContentTo(outText);
					}
					outText.Write("</" + text);
					if (!this._ownerdocument.OptionOutputAsXml)
					{
						this.WriteAttributes(outText, true);
					}
					outText.Write(">");
				}
				return;
			}
			case HtmlNodeType.Comment:
			{
				string text2 = ((HtmlCommentNode)this).Comment;
				if (this._ownerdocument.OptionOutputAsXml)
				{
					outText.Write("<!--" + HtmlNode.GetXmlComment((HtmlCommentNode)this) + " -->");
					return;
				}
				outText.Write(text2);
				return;
			}
			case HtmlNodeType.Text:
			{
				string text2 = ((HtmlTextNode)this).Text;
				if (this._ownerdocument.OptionOutputAsXml)
				{
					outText.Write(HtmlDocument.HtmlEncode(text2));
					return;
				}
				outText.Write(text2);
				return;
			}
			default:
				return;
			}
		}

		// Token: 0x06000093 RID: 147 RVA: 0x000051A4 File Offset: 0x000033A4
		public void WriteTo(XmlWriter writer)
		{
			switch (this._nodetype)
			{
			case HtmlNodeType.Document:
				writer.WriteProcessingInstruction("xml", "version=\"1.0\" encoding=\"" + this._ownerdocument.GetOutEncoding().BodyName + "\"");
				if (!this.HasChildNodes)
				{
					return;
				}
				using (IEnumerator<HtmlNode> enumerator = ((IEnumerable<HtmlNode>)this.ChildNodes).GetEnumerator())
				{
					while (enumerator.MoveNext())
					{
						HtmlNode htmlNode = enumerator.Current;
						htmlNode.WriteTo(writer);
					}
					return;
				}
				break;
			case HtmlNodeType.Element:
			{
				string localName = this._ownerdocument.OptionOutputUpperCase ? this.Name.ToUpper() : this.Name;
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					localName = this.OriginalName;
				}
				writer.WriteStartElement(localName);
				HtmlNode.WriteAttributes(writer, this);
				if (this.HasChildNodes)
				{
					foreach (HtmlNode htmlNode2 in ((IEnumerable<HtmlNode>)this.ChildNodes))
					{
						htmlNode2.WriteTo(writer);
					}
				}
				writer.WriteEndElement();
				return;
			}
			case HtmlNodeType.Comment:
				writer.WriteComment(HtmlNode.GetXmlComment((HtmlCommentNode)this));
				return;
			case HtmlNodeType.Text:
				break;
			default:
				return;
			}
			string text = ((HtmlTextNode)this).Text;
			writer.WriteString(text);
		}

		// Token: 0x06000094 RID: 148 RVA: 0x00005308 File Offset: 0x00003508
		public string WriteTo()
		{
			string result;
			using (StringWriter stringWriter = new StringWriter())
			{
				this.WriteTo(stringWriter);
				stringWriter.Flush();
				result = stringWriter.ToString();
			}
			return result;
		}

		// Token: 0x06000095 RID: 149 RVA: 0x0000534C File Offset: 0x0000354C
		internal static string GetXmlComment(HtmlCommentNode comment)
		{
			string comment2 = comment.Comment;
			return comment2.Substring(4, comment2.Length - 7).Replace("--", " - -");
		}

		// Token: 0x06000096 RID: 150 RVA: 0x00005380 File Offset: 0x00003580
		internal static void WriteAttributes(XmlWriter writer, HtmlNode node)
		{
			if (!node.HasAttributes)
			{
				return;
			}
			foreach (HtmlAttribute htmlAttribute in node.Attributes.Hashitems.Values)
			{
				writer.WriteAttributeString(htmlAttribute.XmlName, htmlAttribute.Value);
			}
		}

		// Token: 0x06000097 RID: 151 RVA: 0x000053F4 File Offset: 0x000035F4
		internal void CloseNode(HtmlNode endnode)
		{
			if (!this._ownerdocument.OptionAutoCloseOnEnd && this._childnodes != null)
			{
				foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this._childnodes))
				{
					if (!htmlNode.Closed)
					{
						HtmlNode htmlNode2 = new HtmlNode(this.NodeType, this._ownerdocument, -1);
						htmlNode2._endnode = htmlNode2;
						htmlNode.CloseNode(htmlNode2);
					}
				}
			}
			if (!this.Closed)
			{
				this._endnode = endnode;
				if (this._ownerdocument._openednodes != null)
				{
					this._ownerdocument._openednodes.Remove(this._outerstartindex);
				}
				HtmlNode htmlNode3 = this._ownerdocument._lastnodes[this.Name] as HtmlNode;
				if (htmlNode3 == this)
				{
					this._ownerdocument._lastnodes.Remove(this.Name);
					this._ownerdocument.UpdateLastParentNode();
				}
				if (endnode == this)
				{
					return;
				}
				this._innerstartindex = this._outerstartindex + this._outerlength;
				this._innerlength = endnode._outerstartindex - this._innerstartindex;
				this._outerlength = endnode._outerstartindex + endnode._outerlength - this._outerstartindex;
			}
		}

		// Token: 0x06000098 RID: 152 RVA: 0x00005538 File Offset: 0x00003738
		internal string GetId()
		{
			HtmlAttribute htmlAttribute = this.Attributes["id"];
			if (htmlAttribute == null)
			{
				return string.Empty;
			}
			return htmlAttribute.Value;
		}

		// Token: 0x06000099 RID: 153 RVA: 0x00005568 File Offset: 0x00003768
		internal void SetId(string id)
		{
			HtmlAttribute htmlAttribute = this.Attributes["id"];
			if (htmlAttribute == null)
			{
				htmlAttribute = this._ownerdocument.CreateAttribute("id");
			}
			htmlAttribute.Value = id;
			this._ownerdocument.SetIdForNode(this, htmlAttribute.Value);
			this._outerchanged = true;
		}

		// Token: 0x0600009A RID: 154 RVA: 0x000055C8 File Offset: 0x000037C8
		internal void WriteAttribute(TextWriter outText, HtmlAttribute att)
		{
			string text = (att.QuoteType == AttributeValueQuote.DoubleQuote) ? "\"" : "'";
			string text2;
			if (this._ownerdocument.OptionOutputAsXml)
			{
				if (this._ownerdocument.OptionOutputUpperCase)
				{
					text2 = att.XmlName.ToUpper();
				}
				else
				{
					text2 = att.XmlName;
				}
				if (this._ownerdocument.OptionOutputOriginalCase)
				{
					text2 = att.OriginalName;
				}
				outText.Write(string.Concat(new string[]
				{
					" ",
					text2,
					"=",
					text,
					HtmlDocument.HtmlEncode(att.XmlValue),
					text
				}));
				return;
			}
			if (this._ownerdocument.OptionOutputUpperCase)
			{
				text2 = att.Name.ToUpper();
			}
			else
			{
				text2 = att.Name;
			}
			if (att.Name.Length >= 4 && att.Name[0] == '<' && att.Name[1] == '%' && att.Name[att.Name.Length - 1] == '>' && att.Name[att.Name.Length - 2] == '%')
			{
				outText.Write(" " + text2);
				return;
			}
			if (!this._ownerdocument.OptionOutputOptimizeAttributeValues)
			{
				outText.Write(string.Concat(new string[]
				{
					" ",
					text2,
					"=",
					text,
					att.Value,
					text
				}));
				return;
			}
			if (att.Value.IndexOfAny(new char[]
			{
				'\n',
				'\r',
				'\t',
				' '
			}) < 0)
			{
				outText.Write(" " + text2 + "=" + att.Value);
				return;
			}
			outText.Write(string.Concat(new string[]
			{
				" ",
				text2,
				"=",
				text,
				att.Value,
				text
			}));
		}

		// Token: 0x0600009B RID: 155 RVA: 0x000057C8 File Offset: 0x000039C8
		internal void WriteAttributes(TextWriter outText, bool closing)
		{
			if (!this._ownerdocument.OptionOutputAsXml)
			{
				if (!closing)
				{
					if (this._attributes != null)
					{
						foreach (HtmlAttribute att in ((IEnumerable<HtmlAttribute>)this._attributes))
						{
							this.WriteAttribute(outText, att);
						}
					}
					if (!this._ownerdocument.OptionAddDebuggingAttributes)
					{
						return;
					}
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_closed", this.Closed.ToString()));
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_children", this.ChildNodes.Count.ToString()));
					int num = 0;
					using (IEnumerator<HtmlNode> enumerator2 = ((IEnumerable<HtmlNode>)this.ChildNodes).GetEnumerator())
					{
						while (enumerator2.MoveNext())
						{
							HtmlNode htmlNode = enumerator2.Current;
							this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_child_" + num, htmlNode.Name));
							num++;
						}
						return;
					}
				}
				if (this._endnode == null)
				{
					return;
				}
				if (this._endnode._attributes == null)
				{
					return;
				}
				if (this._endnode == this)
				{
					return;
				}
				foreach (HtmlAttribute att2 in ((IEnumerable<HtmlAttribute>)this._endnode._attributes))
				{
					this.WriteAttribute(outText, att2);
				}
				if (this._ownerdocument.OptionAddDebuggingAttributes)
				{
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_closed", this.Closed.ToString()));
					this.WriteAttribute(outText, this._ownerdocument.CreateAttribute("_children", this.ChildNodes.Count.ToString()));
				}
				return;
			}
			if (this._attributes == null)
			{
				return;
			}
			foreach (HtmlAttribute att3 in this._attributes.Hashitems.Values)
			{
				this.WriteAttribute(outText, att3);
			}
		}

		// Token: 0x0600009C RID: 156 RVA: 0x00005A24 File Offset: 0x00003C24
		private string GetRelativeXpath()
		{
			if (this.ParentNode == null)
			{
				return this.Name;
			}
			if (this.NodeType == HtmlNodeType.Document)
			{
				return string.Empty;
			}
			int num = 1;
			foreach (HtmlNode htmlNode in ((IEnumerable<HtmlNode>)this.ParentNode.ChildNodes))
			{
				if (!(htmlNode.Name != this.Name))
				{
					if (htmlNode == this)
					{
						break;
					}
					num++;
				}
			}
			return string.Concat(new object[]
			{
				this.Name,
				"[",
				num,
				"]"
			});
		}

		// Token: 0x04000014 RID: 20
		internal HtmlAttributeCollection _attributes;

		// Token: 0x04000015 RID: 21
		internal HtmlNodeCollection _childnodes;

		// Token: 0x04000016 RID: 22
		internal HtmlNode _endnode;

		// Token: 0x04000017 RID: 23
		internal bool _innerchanged;

		// Token: 0x04000018 RID: 24
		internal string _innerhtml;

		// Token: 0x04000019 RID: 25
		internal int _innerlength;

		// Token: 0x0400001A RID: 26
		internal int _innerstartindex;

		// Token: 0x0400001B RID: 27
		internal int _line;

		// Token: 0x0400001C RID: 28
		internal int _lineposition;

		// Token: 0x0400001D RID: 29
		private string _name;

		// Token: 0x0400001E RID: 30
		internal int _namelength;

		// Token: 0x0400001F RID: 31
		internal int _namestartindex;

		// Token: 0x04000020 RID: 32
		internal HtmlNode _nextnode;

		// Token: 0x04000021 RID: 33
		internal HtmlNodeType _nodetype;

		// Token: 0x04000022 RID: 34
		internal bool _outerchanged;

		// Token: 0x04000023 RID: 35
		internal string _outerhtml;

		// Token: 0x04000024 RID: 36
		internal int _outerlength;

		// Token: 0x04000025 RID: 37
		internal int _outerstartindex;

		// Token: 0x04000026 RID: 38
		internal HtmlDocument _ownerdocument;

		// Token: 0x04000027 RID: 39
		internal HtmlNode _parentnode;

		// Token: 0x04000028 RID: 40
		internal HtmlNode _prevnode;

		// Token: 0x04000029 RID: 41
		internal HtmlNode _prevwithsamename;

		// Token: 0x0400002A RID: 42
		internal bool _starttag;

		// Token: 0x0400002B RID: 43
		internal int _streamposition;

		// Token: 0x0400002C RID: 44
		public static readonly string HtmlNodeTypeNameComment = "#comment";

		// Token: 0x0400002D RID: 45
		public static readonly string HtmlNodeTypeNameDocument = "#document";

		// Token: 0x0400002E RID: 46
		public static readonly string HtmlNodeTypeNameText = "#text";

		// Token: 0x0400002F RID: 47
		public static Hashtable ElementsFlags = new Hashtable();
	}
}
