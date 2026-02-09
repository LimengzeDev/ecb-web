using System;

namespace System.Xml
{
	// Token: 0x020000C1 RID: 193
	internal class ValidatingReaderNodeData
	{
		// Token: 0x060006B4 RID: 1716 RVA: 0x00017AA3 File Offset: 0x00015CA3
		public ValidatingReaderNodeData()
		{
			this.Clear(XmlNodeType.None);
		}

		// Token: 0x060006B5 RID: 1717 RVA: 0x00017AB2 File Offset: 0x00015CB2
		public ValidatingReaderNodeData(XmlNodeType nodeType)
		{
			this.Clear(nodeType);
		}

		// Token: 0x1700014D RID: 333
		// (get) Token: 0x060006B6 RID: 1718 RVA: 0x00017AC1 File Offset: 0x00015CC1
		// (set) Token: 0x060006B7 RID: 1719 RVA: 0x00017AC9 File Offset: 0x00015CC9
		public string LocalName
		{
			get
			{
				return this.localName;
			}
			set
			{
				this.localName = value;
			}
		}

		// Token: 0x1700014E RID: 334
		// (get) Token: 0x060006B8 RID: 1720 RVA: 0x00017AD2 File Offset: 0x00015CD2
		// (set) Token: 0x060006B9 RID: 1721 RVA: 0x00017ADA File Offset: 0x00015CDA
		public string Namespace
		{
			get
			{
				return this.namespaceUri;
			}
			set
			{
				this.namespaceUri = value;
			}
		}

		// Token: 0x1700014F RID: 335
		// (get) Token: 0x060006BA RID: 1722 RVA: 0x00017AE3 File Offset: 0x00015CE3
		// (set) Token: 0x060006BB RID: 1723 RVA: 0x00017AEB File Offset: 0x00015CEB
		public string Prefix
		{
			get
			{
				return this.prefix;
			}
			set
			{
				this.prefix = value;
			}
		}

		// Token: 0x060006BC RID: 1724 RVA: 0x00017AF4 File Offset: 0x00015CF4
		public string GetAtomizedNameWPrefix(XmlNameTable nameTable)
		{
			if (this.nameWPrefix == null)
			{
				if (this.prefix.Length == 0)
				{
					this.nameWPrefix = this.localName;
				}
				else
				{
					this.nameWPrefix = nameTable.Add(this.prefix + ":" + this.localName);
				}
			}
			return this.nameWPrefix;
		}

		// Token: 0x17000150 RID: 336
		// (get) Token: 0x060006BD RID: 1725 RVA: 0x00017B4C File Offset: 0x00015D4C
		// (set) Token: 0x060006BE RID: 1726 RVA: 0x00017B54 File Offset: 0x00015D54
		public int Depth
		{
			get
			{
				return this.depth;
			}
			set
			{
				this.depth = value;
			}
		}

		// Token: 0x17000151 RID: 337
		// (get) Token: 0x060006BF RID: 1727 RVA: 0x00017B5D File Offset: 0x00015D5D
		// (set) Token: 0x060006C0 RID: 1728 RVA: 0x00017B65 File Offset: 0x00015D65
		public string RawValue
		{
			get
			{
				return this.rawValue;
			}
			set
			{
				this.rawValue = value;
			}
		}

		// Token: 0x17000152 RID: 338
		// (get) Token: 0x060006C1 RID: 1729 RVA: 0x00017B6E File Offset: 0x00015D6E
		// (set) Token: 0x060006C2 RID: 1730 RVA: 0x00017B76 File Offset: 0x00015D76
		public string OriginalStringValue
		{
			get
			{
				return this.originalStringValue;
			}
			set
			{
				this.originalStringValue = value;
			}
		}

		// Token: 0x17000153 RID: 339
		// (get) Token: 0x060006C3 RID: 1731 RVA: 0x00017B7F File Offset: 0x00015D7F
		// (set) Token: 0x060006C4 RID: 1732 RVA: 0x00017B87 File Offset: 0x00015D87
		public XmlNodeType NodeType
		{
			get
			{
				return this.nodeType;
			}
			set
			{
				this.nodeType = value;
			}
		}

		// Token: 0x17000154 RID: 340
		// (get) Token: 0x060006C5 RID: 1733 RVA: 0x00017B90 File Offset: 0x00015D90
		// (set) Token: 0x060006C6 RID: 1734 RVA: 0x00017B98 File Offset: 0x00015D98
		public AttributePSVIInfo AttInfo
		{
			get
			{
				return this.attributePSVIInfo;
			}
			set
			{
				this.attributePSVIInfo = value;
			}
		}

		// Token: 0x17000155 RID: 341
		// (get) Token: 0x060006C7 RID: 1735 RVA: 0x00017BA1 File Offset: 0x00015DA1
		public int LineNumber
		{
			get
			{
				return this.lineNo;
			}
		}

		// Token: 0x17000156 RID: 342
		// (get) Token: 0x060006C8 RID: 1736 RVA: 0x00017BA9 File Offset: 0x00015DA9
		public int LinePosition
		{
			get
			{
				return this.linePos;
			}
		}

		// Token: 0x060006C9 RID: 1737 RVA: 0x00017BB4 File Offset: 0x00015DB4
		internal void Clear(XmlNodeType nodeType)
		{
			this.nodeType = nodeType;
			this.localName = string.Empty;
			this.prefix = string.Empty;
			this.namespaceUri = string.Empty;
			this.rawValue = string.Empty;
			if (this.attributePSVIInfo != null)
			{
				this.attributePSVIInfo.Reset();
			}
			this.nameWPrefix = null;
			this.lineNo = 0;
			this.linePos = 0;
		}

		// Token: 0x060006CA RID: 1738 RVA: 0x00017C1C File Offset: 0x00015E1C
		internal void ClearName()
		{
			this.localName = string.Empty;
			this.prefix = string.Empty;
			this.namespaceUri = string.Empty;
		}

		// Token: 0x060006CB RID: 1739 RVA: 0x00017C3F File Offset: 0x00015E3F
		internal void SetLineInfo(int lineNo, int linePos)
		{
			this.lineNo = lineNo;
			this.linePos = linePos;
		}

		// Token: 0x060006CC RID: 1740 RVA: 0x00017C4F File Offset: 0x00015E4F
		internal void SetLineInfo(IXmlLineInfo lineInfo)
		{
			if (lineInfo != null)
			{
				this.lineNo = lineInfo.LineNumber;
				this.linePos = lineInfo.LinePosition;
			}
		}

		// Token: 0x060006CD RID: 1741 RVA: 0x00017C6C File Offset: 0x00015E6C
		internal void SetItemData(string localName, string prefix, string ns, string value)
		{
			this.localName = localName;
			this.prefix = prefix;
			this.namespaceUri = ns;
			this.rawValue = value;
		}

		// Token: 0x060006CE RID: 1742 RVA: 0x00017C8B File Offset: 0x00015E8B
		internal void SetItemData(string localName, string prefix, string ns, int depth)
		{
			this.localName = localName;
			this.prefix = prefix;
			this.namespaceUri = ns;
			this.depth = depth;
			this.rawValue = string.Empty;
		}

		// Token: 0x060006CF RID: 1743 RVA: 0x00017CB5 File Offset: 0x00015EB5
		internal void SetItemData(string value)
		{
			this.SetItemData(value, value);
		}

		// Token: 0x060006D0 RID: 1744 RVA: 0x00017CBF File Offset: 0x00015EBF
		internal void SetItemData(string value, string originalStringValue)
		{
			this.rawValue = value;
			this.originalStringValue = originalStringValue;
		}

		// Token: 0x040002C5 RID: 709
		private string localName;

		// Token: 0x040002C6 RID: 710
		private string namespaceUri;

		// Token: 0x040002C7 RID: 711
		private string prefix;

		// Token: 0x040002C8 RID: 712
		private string nameWPrefix;

		// Token: 0x040002C9 RID: 713
		private string rawValue;

		// Token: 0x040002CA RID: 714
		private string originalStringValue;

		// Token: 0x040002CB RID: 715
		private int depth;

		// Token: 0x040002CC RID: 716
		private AttributePSVIInfo attributePSVIInfo;

		// Token: 0x040002CD RID: 717
		private XmlNodeType nodeType;

		// Token: 0x040002CE RID: 718
		private int lineNo;

		// Token: 0x040002CF RID: 719
		private int linePos;
	}
}
