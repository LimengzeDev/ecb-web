using System;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000055 RID: 85
	internal struct XPathNode
	{
		// Token: 0x170000A2 RID: 162
		// (get) Token: 0x060002E6 RID: 742 RVA: 0x0000BEC8 File Offset: 0x0000A0C8
		public XPathNodeType NodeType
		{
			get
			{
				return (XPathNodeType)(this.props & 15U);
			}
		}

		// Token: 0x170000A3 RID: 163
		// (get) Token: 0x060002E7 RID: 743 RVA: 0x0000BED3 File Offset: 0x0000A0D3
		public string Prefix
		{
			get
			{
				return this.info.Prefix;
			}
		}

		// Token: 0x170000A4 RID: 164
		// (get) Token: 0x060002E8 RID: 744 RVA: 0x0000BEE0 File Offset: 0x0000A0E0
		public string LocalName
		{
			get
			{
				return this.info.LocalName;
			}
		}

		// Token: 0x170000A5 RID: 165
		// (get) Token: 0x060002E9 RID: 745 RVA: 0x0000BEED File Offset: 0x0000A0ED
		public string Name
		{
			get
			{
				if (this.Prefix.Length == 0)
				{
					return this.LocalName;
				}
				return this.Prefix + ":" + this.LocalName;
			}
		}

		// Token: 0x170000A6 RID: 166
		// (get) Token: 0x060002EA RID: 746 RVA: 0x0000BF19 File Offset: 0x0000A119
		public string NamespaceUri
		{
			get
			{
				return this.info.NamespaceUri;
			}
		}

		// Token: 0x170000A7 RID: 167
		// (get) Token: 0x060002EB RID: 747 RVA: 0x0000BF26 File Offset: 0x0000A126
		public XPathDocument Document
		{
			get
			{
				return this.info.Document;
			}
		}

		// Token: 0x170000A8 RID: 168
		// (get) Token: 0x060002EC RID: 748 RVA: 0x0000BF33 File Offset: 0x0000A133
		public string BaseUri
		{
			get
			{
				return this.info.BaseUri;
			}
		}

		// Token: 0x170000A9 RID: 169
		// (get) Token: 0x060002ED RID: 749 RVA: 0x0000BF40 File Offset: 0x0000A140
		public int LineNumber
		{
			get
			{
				return this.info.LineNumberBase + (int)((this.props & 16776192U) >> 10);
			}
		}

		// Token: 0x170000AA RID: 170
		// (get) Token: 0x060002EE RID: 750 RVA: 0x0000BF5D File Offset: 0x0000A15D
		public int LinePosition
		{
			get
			{
				return this.info.LinePositionBase + (int)this.posOffset;
			}
		}

		// Token: 0x170000AB RID: 171
		// (get) Token: 0x060002EF RID: 751 RVA: 0x0000BF71 File Offset: 0x0000A171
		public int CollapsedLinePosition
		{
			get
			{
				return this.LinePosition + (int)(this.props >> 24);
			}
		}

		// Token: 0x170000AC RID: 172
		// (get) Token: 0x060002F0 RID: 752 RVA: 0x0000BF83 File Offset: 0x0000A183
		public XPathNodePageInfo PageInfo
		{
			get
			{
				return this.info.PageInfo;
			}
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000BF90 File Offset: 0x0000A190
		public int GetRoot(out XPathNode[] pageNode)
		{
			return this.info.Document.GetRootNode(out pageNode);
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000BFA3 File Offset: 0x0000A1A3
		public int GetParent(out XPathNode[] pageNode)
		{
			pageNode = this.info.ParentPage;
			return (int)this.idxParent;
		}

		// Token: 0x060002F3 RID: 755 RVA: 0x0000BFB8 File Offset: 0x0000A1B8
		public int GetSibling(out XPathNode[] pageNode)
		{
			pageNode = this.info.SiblingPage;
			return (int)this.idxSibling;
		}

		// Token: 0x060002F4 RID: 756 RVA: 0x0000BFCD File Offset: 0x0000A1CD
		public int GetSimilarElement(out XPathNode[] pageNode)
		{
			pageNode = this.info.SimilarElementPage;
			return (int)this.idxSimilar;
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000BFE2 File Offset: 0x0000A1E2
		public bool NameMatch(string localName, string namespaceName)
		{
			return this.info.LocalName == localName && this.info.NamespaceUri == namespaceName;
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000C005 File Offset: 0x0000A205
		public bool ElementMatch(string localName, string namespaceName)
		{
			return this.NodeType == XPathNodeType.Element && this.info.LocalName == localName && this.info.NamespaceUri == namespaceName;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060002F7 RID: 759 RVA: 0x0000C034 File Offset: 0x0000A234
		public bool IsXmlNamespaceNode
		{
			get
			{
				string localName = this.info.LocalName;
				return this.NodeType == XPathNodeType.Namespace && localName.Length == 3 && localName == "xml";
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060002F8 RID: 760 RVA: 0x0000C06C File Offset: 0x0000A26C
		public bool HasSibling
		{
			get
			{
				return this.idxSibling > 0;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060002F9 RID: 761 RVA: 0x0000C077 File Offset: 0x0000A277
		public bool HasCollapsedText
		{
			get
			{
				return (this.props & 128U) > 0U;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x060002FA RID: 762 RVA: 0x0000C088 File Offset: 0x0000A288
		public bool HasAttribute
		{
			get
			{
				return (this.props & 16U) > 0U;
			}
		}

		// Token: 0x170000B1 RID: 177
		// (get) Token: 0x060002FB RID: 763 RVA: 0x0000C096 File Offset: 0x0000A296
		public bool HasContentChild
		{
			get
			{
				return (this.props & 32U) > 0U;
			}
		}

		// Token: 0x170000B2 RID: 178
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000C0A4 File Offset: 0x0000A2A4
		public bool HasElementChild
		{
			get
			{
				return (this.props & 64U) > 0U;
			}
		}

		// Token: 0x170000B3 RID: 179
		// (get) Token: 0x060002FD RID: 765 RVA: 0x0000C0B4 File Offset: 0x0000A2B4
		public bool IsAttrNmsp
		{
			get
			{
				XPathNodeType nodeType = this.NodeType;
				return nodeType == XPathNodeType.Attribute || nodeType == XPathNodeType.Namespace;
			}
		}

		// Token: 0x170000B4 RID: 180
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000C0D2 File Offset: 0x0000A2D2
		public bool IsText
		{
			get
			{
				return XPathNavigator.IsText(this.NodeType);
			}
		}

		// Token: 0x170000B5 RID: 181
		// (get) Token: 0x060002FF RID: 767 RVA: 0x0000C0DF File Offset: 0x0000A2DF
		// (set) Token: 0x06000300 RID: 768 RVA: 0x0000C0F0 File Offset: 0x0000A2F0
		public bool HasNamespaceDecls
		{
			get
			{
				return (this.props & 512U) > 0U;
			}
			set
			{
				if (value)
				{
					this.props |= 512U;
					return;
				}
				this.props &= 255U;
			}
		}

		// Token: 0x170000B6 RID: 182
		// (get) Token: 0x06000301 RID: 769 RVA: 0x0000C11A File Offset: 0x0000A31A
		public bool AllowShortcutTag
		{
			get
			{
				return (this.props & 256U) > 0U;
			}
		}

		// Token: 0x170000B7 RID: 183
		// (get) Token: 0x06000302 RID: 770 RVA: 0x0000C12B File Offset: 0x0000A32B
		public int LocalNameHashCode
		{
			get
			{
				return this.info.LocalNameHashCode;
			}
		}

		// Token: 0x170000B8 RID: 184
		// (get) Token: 0x06000303 RID: 771 RVA: 0x0000C138 File Offset: 0x0000A338
		public string Value
		{
			get
			{
				return this.value;
			}
		}

		// Token: 0x06000304 RID: 772 RVA: 0x0000C140 File Offset: 0x0000A340
		public void Create(XPathNodePageInfo pageInfo)
		{
			this.info = new XPathNodeInfoAtom(pageInfo);
		}

		// Token: 0x06000305 RID: 773 RVA: 0x0000C14E File Offset: 0x0000A34E
		public void Create(XPathNodeInfoAtom info, XPathNodeType xptyp, int idxParent)
		{
			this.info = info;
			this.props = (uint)xptyp;
			this.idxParent = (ushort)idxParent;
		}

		// Token: 0x06000306 RID: 774 RVA: 0x0000C166 File Offset: 0x0000A366
		public void SetLineInfoOffsets(int lineNumOffset, int linePosOffset)
		{
			this.props |= (uint)((uint)lineNumOffset << 10);
			this.posOffset = (ushort)linePosOffset;
		}

		// Token: 0x06000307 RID: 775 RVA: 0x0000C181 File Offset: 0x0000A381
		public void SetCollapsedLineInfoOffset(int posOffset)
		{
			this.props |= (uint)((uint)posOffset << 24);
		}

		// Token: 0x06000308 RID: 776 RVA: 0x0000C194 File Offset: 0x0000A394
		public void SetValue(string value)
		{
			this.value = value;
		}

		// Token: 0x06000309 RID: 777 RVA: 0x0000C19D File Offset: 0x0000A39D
		public void SetEmptyValue(bool allowShortcutTag)
		{
			this.value = string.Empty;
			if (allowShortcutTag)
			{
				this.props |= 256U;
			}
		}

		// Token: 0x0600030A RID: 778 RVA: 0x0000C1BF File Offset: 0x0000A3BF
		public void SetCollapsedValue(string value)
		{
			this.value = value;
			this.props |= 160U;
		}

		// Token: 0x0600030B RID: 779 RVA: 0x0000C1DA File Offset: 0x0000A3DA
		public void SetParentProperties(XPathNodeType xptyp)
		{
			if (xptyp == XPathNodeType.Attribute)
			{
				this.props |= 16U;
				return;
			}
			this.props |= 32U;
			if (xptyp == XPathNodeType.Element)
			{
				this.props |= 64U;
			}
		}

		// Token: 0x0600030C RID: 780 RVA: 0x0000C214 File Offset: 0x0000A414
		public void SetSibling(XPathNodeInfoTable infoTable, XPathNode[] pageSibling, int idxSibling)
		{
			this.idxSibling = (ushort)idxSibling;
			if (pageSibling != this.info.SiblingPage)
			{
				this.info = infoTable.Create(this.info.LocalName, this.info.NamespaceUri, this.info.Prefix, this.info.BaseUri, this.info.ParentPage, pageSibling, this.info.SimilarElementPage, this.info.Document, this.info.LineNumberBase, this.info.LinePositionBase);
			}
		}

		// Token: 0x0600030D RID: 781 RVA: 0x0000C2A8 File Offset: 0x0000A4A8
		public void SetSimilarElement(XPathNodeInfoTable infoTable, XPathNode[] pageSimilar, int idxSimilar)
		{
			this.idxSimilar = (ushort)idxSimilar;
			if (pageSimilar != this.info.SimilarElementPage)
			{
				this.info = infoTable.Create(this.info.LocalName, this.info.NamespaceUri, this.info.Prefix, this.info.BaseUri, this.info.ParentPage, this.info.SiblingPage, pageSimilar, this.info.Document, this.info.LineNumberBase, this.info.LinePositionBase);
			}
		}

		// Token: 0x0400012B RID: 299
		private XPathNodeInfoAtom info;

		// Token: 0x0400012C RID: 300
		private ushort idxSibling;

		// Token: 0x0400012D RID: 301
		private ushort idxParent;

		// Token: 0x0400012E RID: 302
		private ushort idxSimilar;

		// Token: 0x0400012F RID: 303
		private ushort posOffset;

		// Token: 0x04000130 RID: 304
		private uint props;

		// Token: 0x04000131 RID: 305
		private string value;

		// Token: 0x04000132 RID: 306
		private const uint NodeTypeMask = 15U;

		// Token: 0x04000133 RID: 307
		private const uint HasAttributeBit = 16U;

		// Token: 0x04000134 RID: 308
		private const uint HasContentChildBit = 32U;

		// Token: 0x04000135 RID: 309
		private const uint HasElementChildBit = 64U;

		// Token: 0x04000136 RID: 310
		private const uint HasCollapsedTextBit = 128U;

		// Token: 0x04000137 RID: 311
		private const uint AllowShortcutTagBit = 256U;

		// Token: 0x04000138 RID: 312
		private const uint HasNmspDeclsBit = 512U;

		// Token: 0x04000139 RID: 313
		private const uint LineNumberMask = 16776192U;

		// Token: 0x0400013A RID: 314
		private const int LineNumberShift = 10;

		// Token: 0x0400013B RID: 315
		private const int CollapsedPositionShift = 24;

		// Token: 0x0400013C RID: 316
		public const int MaxLineNumberOffset = 16383;

		// Token: 0x0400013D RID: 317
		public const int MaxLinePositionOffset = 65535;

		// Token: 0x0400013E RID: 318
		public const int MaxCollapsedPositionOffset = 255;
	}
}
