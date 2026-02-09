using System;
using System.Text;
using System.Xml;
using System.Xml.XPath;

namespace MS.Internal.Xml.Cache
{
	// Token: 0x02000054 RID: 84
	internal sealed class XPathDocumentNavigator : XPathNavigator, IXmlLineInfo
	{
		// Token: 0x060002B3 RID: 691 RVA: 0x0000B055 File Offset: 0x00009255
		public XPathDocumentNavigator(XPathNode[] pageCurrent, int idxCurrent, XPathNode[] pageParent, int idxParent)
		{
			this.pageCurrent = pageCurrent;
			this.pageParent = pageParent;
			this.idxCurrent = idxCurrent;
			this.idxParent = idxParent;
		}

		// Token: 0x060002B4 RID: 692 RVA: 0x0000B07A File Offset: 0x0000927A
		public XPathDocumentNavigator(XPathDocumentNavigator nav) : this(nav.pageCurrent, nav.idxCurrent, nav.pageParent, nav.idxParent)
		{
			this.atomizedLocalName = nav.atomizedLocalName;
		}

		// Token: 0x17000093 RID: 147
		// (get) Token: 0x060002B5 RID: 693 RVA: 0x0000B0A8 File Offset: 0x000092A8
		public override string Value
		{
			get
			{
				string value = this.pageCurrent[this.idxCurrent].Value;
				if (value != null)
				{
					return value;
				}
				if (this.idxParent != 0)
				{
					return this.pageParent[this.idxParent].Value;
				}
				string text = string.Empty;
				StringBuilder stringBuilder = null;
				XPathNode[] array;
				XPathNode[] pageEnd = array = this.pageCurrent;
				int num;
				int idxEnd = num = this.idxCurrent;
				if (!XPathNodeHelper.GetNonDescendant(ref pageEnd, ref idxEnd))
				{
					pageEnd = null;
					idxEnd = 0;
				}
				while (XPathNodeHelper.GetTextFollowing(ref array, ref num, pageEnd, idxEnd))
				{
					if (text.Length == 0)
					{
						text = array[num].Value;
					}
					else
					{
						if (stringBuilder == null)
						{
							stringBuilder = new StringBuilder();
							stringBuilder.Append(text);
						}
						stringBuilder.Append(array[num].Value);
					}
				}
				if (stringBuilder == null)
				{
					return text;
				}
				return stringBuilder.ToString();
			}
		}

		// Token: 0x060002B6 RID: 694 RVA: 0x0000B17D File Offset: 0x0000937D
		public override XPathNavigator Clone()
		{
			return new XPathDocumentNavigator(this.pageCurrent, this.idxCurrent, this.pageParent, this.idxParent);
		}

		// Token: 0x17000094 RID: 148
		// (get) Token: 0x060002B7 RID: 695 RVA: 0x0000B19C File Offset: 0x0000939C
		public override XPathNodeType NodeType
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].NodeType;
			}
		}

		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060002B8 RID: 696 RVA: 0x0000B1B4 File Offset: 0x000093B4
		public override string LocalName
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].LocalName;
			}
		}

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060002B9 RID: 697 RVA: 0x0000B1CC File Offset: 0x000093CC
		public override string NamespaceURI
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].NamespaceUri;
			}
		}

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060002BA RID: 698 RVA: 0x0000B1E4 File Offset: 0x000093E4
		public override string Name
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].Name;
			}
		}

		// Token: 0x17000098 RID: 152
		// (get) Token: 0x060002BB RID: 699 RVA: 0x0000B1FC File Offset: 0x000093FC
		public override string Prefix
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].Prefix;
			}
		}

		// Token: 0x17000099 RID: 153
		// (get) Token: 0x060002BC RID: 700 RVA: 0x0000B214 File Offset: 0x00009414
		public override string BaseURI
		{
			get
			{
				XPathNode[] array;
				int parent;
				if (this.idxParent != 0)
				{
					array = this.pageParent;
					parent = this.idxParent;
				}
				else
				{
					array = this.pageCurrent;
					parent = this.idxCurrent;
				}
				for (;;)
				{
					XPathNodeType nodeType = array[parent].NodeType;
					if (nodeType <= XPathNodeType.Element || nodeType == XPathNodeType.ProcessingInstruction)
					{
						break;
					}
					parent = array[parent].GetParent(out array);
					if (parent == 0)
					{
						goto Block_3;
					}
				}
				return array[parent].BaseUri;
				Block_3:
				return string.Empty;
			}
		}

		// Token: 0x1700009A RID: 154
		// (get) Token: 0x060002BD RID: 701 RVA: 0x0000B280 File Offset: 0x00009480
		public override bool IsEmptyElement
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].AllowShortcutTag;
			}
		}

		// Token: 0x1700009B RID: 155
		// (get) Token: 0x060002BE RID: 702 RVA: 0x0000B298 File Offset: 0x00009498
		public override XmlNameTable NameTable
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].Document.NameTable;
			}
		}

		// Token: 0x060002BF RID: 703 RVA: 0x0000B2B8 File Offset: 0x000094B8
		public override bool MoveToFirstAttribute()
		{
			XPathNode[] array = this.pageCurrent;
			int num = this.idxCurrent;
			if (XPathNodeHelper.GetFirstAttribute(ref this.pageCurrent, ref this.idxCurrent))
			{
				this.pageParent = array;
				this.idxParent = num;
				return true;
			}
			return false;
		}

		// Token: 0x060002C0 RID: 704 RVA: 0x0000B2F7 File Offset: 0x000094F7
		public override bool MoveToNextAttribute()
		{
			return XPathNodeHelper.GetNextAttribute(ref this.pageCurrent, ref this.idxCurrent);
		}

		// Token: 0x1700009C RID: 156
		// (get) Token: 0x060002C1 RID: 705 RVA: 0x0000B30A File Offset: 0x0000950A
		public override bool HasAttributes
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].HasAttribute;
			}
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000B324 File Offset: 0x00009524
		public override bool MoveToAttribute(string localName, string namespaceURI)
		{
			XPathNode[] array = this.pageCurrent;
			int num = this.idxCurrent;
			if (localName != this.atomizedLocalName)
			{
				this.atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			if (XPathNodeHelper.GetAttribute(ref this.pageCurrent, ref this.idxCurrent, this.atomizedLocalName, namespaceURI))
			{
				this.pageParent = array;
				this.idxParent = num;
				return true;
			}
			return false;
		}

		// Token: 0x060002C3 RID: 707 RVA: 0x0000B38C File Offset: 0x0000958C
		public override bool MoveToFirstNamespace(XPathNamespaceScope namespaceScope)
		{
			XPathNode[] array;
			int num;
			if (namespaceScope == XPathNamespaceScope.Local)
			{
				num = XPathNodeHelper.GetLocalNamespaces(this.pageCurrent, this.idxCurrent, out array);
			}
			else
			{
				num = XPathNodeHelper.GetInScopeNamespaces(this.pageCurrent, this.idxCurrent, out array);
			}
			while (num != 0)
			{
				if (namespaceScope != XPathNamespaceScope.ExcludeXml || !array[num].IsXmlNamespaceNode)
				{
					this.pageParent = this.pageCurrent;
					this.idxParent = this.idxCurrent;
					this.pageCurrent = array;
					this.idxCurrent = num;
					return true;
				}
				num = array[num].GetSibling(out array);
			}
			return false;
		}

		// Token: 0x060002C4 RID: 708 RVA: 0x0000B418 File Offset: 0x00009618
		public override bool MoveToNextNamespace(XPathNamespaceScope scope)
		{
			XPathNode[] array = this.pageCurrent;
			int sibling = this.idxCurrent;
			if (array[sibling].NodeType != XPathNodeType.Namespace)
			{
				return false;
			}
			for (;;)
			{
				sibling = array[sibling].GetSibling(out array);
				if (sibling == 0)
				{
					break;
				}
				if (scope != XPathNamespaceScope.ExcludeXml)
				{
					goto Block_3;
				}
				if (!array[sibling].IsXmlNamespaceNode)
				{
					goto IL_6C;
				}
			}
			return false;
			Block_3:
			if (scope == XPathNamespaceScope.Local)
			{
				XPathNode[] array2;
				int parent = array[sibling].GetParent(out array2);
				if (parent != this.idxParent || array2 != this.pageParent)
				{
					return false;
				}
			}
			IL_6C:
			this.pageCurrent = array;
			this.idxCurrent = sibling;
			return true;
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000B4A0 File Offset: 0x000096A0
		public override bool MoveToNext()
		{
			return XPathNodeHelper.GetContentSibling(ref this.pageCurrent, ref this.idxCurrent);
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000B4B3 File Offset: 0x000096B3
		public override bool MoveToPrevious()
		{
			return this.idxParent == 0 && XPathNodeHelper.GetPreviousContentSibling(ref this.pageCurrent, ref this.idxCurrent);
		}

		// Token: 0x060002C7 RID: 711 RVA: 0x0000B4D0 File Offset: 0x000096D0
		public override bool MoveToFirstChild()
		{
			if (this.pageCurrent[this.idxCurrent].HasCollapsedText)
			{
				this.pageParent = this.pageCurrent;
				this.idxParent = this.idxCurrent;
				this.idxCurrent = this.pageCurrent[this.idxCurrent].Document.GetCollapsedTextNode(out this.pageCurrent);
				return true;
			}
			return XPathNodeHelper.GetContentChild(ref this.pageCurrent, ref this.idxCurrent);
		}

		// Token: 0x060002C8 RID: 712 RVA: 0x0000B548 File Offset: 0x00009748
		public override bool MoveToParent()
		{
			if (this.idxParent != 0)
			{
				this.pageCurrent = this.pageParent;
				this.idxCurrent = this.idxParent;
				this.pageParent = null;
				this.idxParent = 0;
				return true;
			}
			return XPathNodeHelper.GetParent(ref this.pageCurrent, ref this.idxCurrent);
		}

		// Token: 0x060002C9 RID: 713 RVA: 0x0000B598 File Offset: 0x00009798
		public override bool MoveTo(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				this.pageCurrent = xpathDocumentNavigator.pageCurrent;
				this.idxCurrent = xpathDocumentNavigator.idxCurrent;
				this.pageParent = xpathDocumentNavigator.pageParent;
				this.idxParent = xpathDocumentNavigator.idxParent;
				return true;
			}
			return false;
		}

		// Token: 0x060002CA RID: 714 RVA: 0x0000B5E4 File Offset: 0x000097E4
		public override bool MoveToId(string id)
		{
			XPathNode[] array;
			int num = this.pageCurrent[this.idxCurrent].Document.LookupIdElement(id, out array);
			if (num != 0)
			{
				this.pageCurrent = array;
				this.idxCurrent = num;
				this.pageParent = null;
				this.idxParent = 0;
				return true;
			}
			return false;
		}

		// Token: 0x060002CB RID: 715 RVA: 0x0000B634 File Offset: 0x00009834
		public override bool IsSamePosition(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			return xpathDocumentNavigator != null && (this.idxCurrent == xpathDocumentNavigator.idxCurrent && this.pageCurrent == xpathDocumentNavigator.pageCurrent && this.idxParent == xpathDocumentNavigator.idxParent) && this.pageParent == xpathDocumentNavigator.pageParent;
		}

		// Token: 0x1700009D RID: 157
		// (get) Token: 0x060002CC RID: 716 RVA: 0x0000B687 File Offset: 0x00009887
		public override bool HasChildren
		{
			get
			{
				return this.pageCurrent[this.idxCurrent].HasContentChild;
			}
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000B69F File Offset: 0x0000989F
		public override void MoveToRoot()
		{
			if (this.idxParent != 0)
			{
				this.pageParent = null;
				this.idxParent = 0;
			}
			this.idxCurrent = this.pageCurrent[this.idxCurrent].GetRoot(out this.pageCurrent);
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000B6D9 File Offset: 0x000098D9
		public override bool MoveToChild(string localName, string namespaceURI)
		{
			if (localName != this.atomizedLocalName)
			{
				this.atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return XPathNodeHelper.GetElementChild(ref this.pageCurrent, ref this.idxCurrent, this.atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002CF RID: 719 RVA: 0x0000B714 File Offset: 0x00009914
		public override bool MoveToNext(string localName, string namespaceURI)
		{
			if (localName != this.atomizedLocalName)
			{
				this.atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return XPathNodeHelper.GetElementSibling(ref this.pageCurrent, ref this.idxCurrent, this.atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002D0 RID: 720 RVA: 0x0000B750 File Offset: 0x00009950
		public override bool MoveToChild(XPathNodeType type)
		{
			if (!this.pageCurrent[this.idxCurrent].HasCollapsedText)
			{
				return XPathNodeHelper.GetContentChild(ref this.pageCurrent, ref this.idxCurrent, type);
			}
			if (type != XPathNodeType.Text && type != XPathNodeType.All)
			{
				return false;
			}
			this.pageParent = this.pageCurrent;
			this.idxParent = this.idxCurrent;
			this.idxCurrent = this.pageCurrent[this.idxCurrent].Document.GetCollapsedTextNode(out this.pageCurrent);
			return true;
		}

		// Token: 0x060002D1 RID: 721 RVA: 0x0000B7D3 File Offset: 0x000099D3
		public override bool MoveToNext(XPathNodeType type)
		{
			return XPathNodeHelper.GetContentSibling(ref this.pageCurrent, ref this.idxCurrent, type);
		}

		// Token: 0x060002D2 RID: 722 RVA: 0x0000B7E8 File Offset: 0x000099E8
		public override bool MoveToFollowing(string localName, string namespaceURI, XPathNavigator end)
		{
			if (localName != this.atomizedLocalName)
			{
				this.atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			XPathNode[] pageEnd;
			int followingEnd = this.GetFollowingEnd(end as XPathDocumentNavigator, false, out pageEnd);
			if (this.idxParent == 0)
			{
				return XPathNodeHelper.GetElementFollowing(ref this.pageCurrent, ref this.idxCurrent, pageEnd, followingEnd, this.atomizedLocalName, namespaceURI);
			}
			if (!XPathNodeHelper.GetElementFollowing(ref this.pageParent, ref this.idxParent, pageEnd, followingEnd, this.atomizedLocalName, namespaceURI))
			{
				return false;
			}
			this.pageCurrent = this.pageParent;
			this.idxCurrent = this.idxParent;
			this.pageParent = null;
			this.idxParent = 0;
			return true;
		}

		// Token: 0x060002D3 RID: 723 RVA: 0x0000B890 File Offset: 0x00009A90
		public override bool MoveToFollowing(XPathNodeType type, XPathNavigator end)
		{
			XPathDocumentNavigator xpathDocumentNavigator = end as XPathDocumentNavigator;
			XPathNode[] array;
			int followingEnd;
			if (type == XPathNodeType.Text || type == XPathNodeType.All)
			{
				if (this.pageCurrent[this.idxCurrent].HasCollapsedText)
				{
					if (xpathDocumentNavigator != null && this.idxCurrent == xpathDocumentNavigator.idxParent && this.pageCurrent == xpathDocumentNavigator.pageParent)
					{
						return false;
					}
					this.pageParent = this.pageCurrent;
					this.idxParent = this.idxCurrent;
					this.idxCurrent = this.pageCurrent[this.idxCurrent].Document.GetCollapsedTextNode(out this.pageCurrent);
					return true;
				}
				else if (type == XPathNodeType.Text)
				{
					followingEnd = this.GetFollowingEnd(xpathDocumentNavigator, true, out array);
					XPathNode[] array2;
					int num;
					if (this.idxParent != 0)
					{
						array2 = this.pageParent;
						num = this.idxParent;
					}
					else
					{
						array2 = this.pageCurrent;
						num = this.idxCurrent;
					}
					if (xpathDocumentNavigator != null && xpathDocumentNavigator.idxParent != 0 && num == followingEnd && array2 == array)
					{
						return false;
					}
					if (!XPathNodeHelper.GetTextFollowing(ref array2, ref num, array, followingEnd))
					{
						return false;
					}
					if (array2[num].NodeType == XPathNodeType.Element)
					{
						this.idxCurrent = array2[num].Document.GetCollapsedTextNode(out this.pageCurrent);
						this.pageParent = array2;
						this.idxParent = num;
					}
					else
					{
						this.pageCurrent = array2;
						this.idxCurrent = num;
						this.pageParent = null;
						this.idxParent = 0;
					}
					return true;
				}
			}
			followingEnd = this.GetFollowingEnd(xpathDocumentNavigator, false, out array);
			if (this.idxParent == 0)
			{
				return XPathNodeHelper.GetContentFollowing(ref this.pageCurrent, ref this.idxCurrent, array, followingEnd, type);
			}
			if (!XPathNodeHelper.GetContentFollowing(ref this.pageParent, ref this.idxParent, array, followingEnd, type))
			{
				return false;
			}
			this.pageCurrent = this.pageParent;
			this.idxCurrent = this.idxParent;
			this.pageParent = null;
			this.idxParent = 0;
			return true;
		}

		// Token: 0x060002D4 RID: 724 RVA: 0x0000BA4D File Offset: 0x00009C4D
		public override XPathNodeIterator SelectChildren(XPathNodeType type)
		{
			return new XPathDocumentKindChildIterator(this, type);
		}

		// Token: 0x060002D5 RID: 725 RVA: 0x0000BA56 File Offset: 0x00009C56
		public override XPathNodeIterator SelectChildren(string name, string namespaceURI)
		{
			if (name == null || name.Length == 0)
			{
				return base.SelectChildren(name, namespaceURI);
			}
			return new XPathDocumentElementChildIterator(this, name, namespaceURI);
		}

		// Token: 0x060002D6 RID: 726 RVA: 0x0000BA74 File Offset: 0x00009C74
		public override XPathNodeIterator SelectDescendants(XPathNodeType type, bool matchSelf)
		{
			return new XPathDocumentKindDescendantIterator(this, type, matchSelf);
		}

		// Token: 0x060002D7 RID: 727 RVA: 0x0000BA7E File Offset: 0x00009C7E
		public override XPathNodeIterator SelectDescendants(string name, string namespaceURI, bool matchSelf)
		{
			if (name == null || name.Length == 0)
			{
				return base.SelectDescendants(name, namespaceURI, matchSelf);
			}
			return new XPathDocumentElementDescendantIterator(this, name, namespaceURI, matchSelf);
		}

		// Token: 0x060002D8 RID: 728 RVA: 0x0000BAA0 File Offset: 0x00009CA0
		public override XmlNodeOrder ComparePosition(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				XPathDocument document = this.pageCurrent[this.idxCurrent].Document;
				XPathDocument document2 = xpathDocumentNavigator.pageCurrent[xpathDocumentNavigator.idxCurrent].Document;
				if (document == document2)
				{
					int num = this.GetPrimaryLocation();
					int num2 = xpathDocumentNavigator.GetPrimaryLocation();
					if (num == num2)
					{
						num = this.GetSecondaryLocation();
						num2 = xpathDocumentNavigator.GetSecondaryLocation();
						if (num == num2)
						{
							return XmlNodeOrder.Same;
						}
					}
					if (num >= num2)
					{
						return XmlNodeOrder.After;
					}
					return XmlNodeOrder.Before;
				}
			}
			return XmlNodeOrder.Unknown;
		}

		// Token: 0x060002D9 RID: 729 RVA: 0x0000BB20 File Offset: 0x00009D20
		public override bool IsDescendant(XPathNavigator other)
		{
			XPathDocumentNavigator xpathDocumentNavigator = other as XPathDocumentNavigator;
			if (xpathDocumentNavigator != null)
			{
				XPathNode[] array;
				int parent;
				if (xpathDocumentNavigator.idxParent != 0)
				{
					array = xpathDocumentNavigator.pageParent;
					parent = xpathDocumentNavigator.idxParent;
				}
				else
				{
					parent = xpathDocumentNavigator.pageCurrent[xpathDocumentNavigator.idxCurrent].GetParent(out array);
				}
				while (parent != 0)
				{
					if (parent == this.idxCurrent && array == this.pageCurrent)
					{
						return true;
					}
					parent = array[parent].GetParent(out array);
				}
			}
			return false;
		}

		// Token: 0x060002DA RID: 730 RVA: 0x0000BB91 File Offset: 0x00009D91
		private int GetPrimaryLocation()
		{
			if (this.idxParent == 0)
			{
				return XPathNodeHelper.GetLocation(this.pageCurrent, this.idxCurrent);
			}
			return XPathNodeHelper.GetLocation(this.pageParent, this.idxParent);
		}

		// Token: 0x060002DB RID: 731 RVA: 0x0000BBC0 File Offset: 0x00009DC0
		private int GetSecondaryLocation()
		{
			if (this.idxParent == 0)
			{
				return int.MinValue;
			}
			XPathNodeType nodeType = this.pageCurrent[this.idxCurrent].NodeType;
			if (nodeType == XPathNodeType.Attribute)
			{
				return XPathNodeHelper.GetLocation(this.pageCurrent, this.idxCurrent);
			}
			if (nodeType == XPathNodeType.Namespace)
			{
				return -2147483647 + XPathNodeHelper.GetLocation(this.pageCurrent, this.idxCurrent);
			}
			return int.MaxValue;
		}

		// Token: 0x1700009E RID: 158
		// (get) Token: 0x060002DC RID: 732 RVA: 0x0000BC2C File Offset: 0x00009E2C
		internal override string UniqueId
		{
			get
			{
				char[] array = new char[16];
				int length = 0;
				array[length++] = XPathNavigator.NodeTypeLetter[(int)this.pageCurrent[this.idxCurrent].NodeType];
				int num;
				if (this.idxParent != 0)
				{
					num = (this.pageParent[0].PageInfo.PageNumber - 1 << 16 | this.idxParent - 1);
					do
					{
						array[length++] = XPathNavigator.UniqueIdTbl[num & 31];
						num >>= 5;
					}
					while (num != 0);
					array[length++] = '0';
				}
				num = (this.pageCurrent[0].PageInfo.PageNumber - 1 << 16 | this.idxCurrent - 1);
				do
				{
					array[length++] = XPathNavigator.UniqueIdTbl[num & 31];
					num >>= 5;
				}
				while (num != 0);
				return new string(array, 0, length);
			}
		}

		// Token: 0x1700009F RID: 159
		// (get) Token: 0x060002DD RID: 733 RVA: 0x0000BCF9 File Offset: 0x00009EF9
		public override object UnderlyingObject
		{
			get
			{
				return this.Clone();
			}
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000BD01 File Offset: 0x00009F01
		public bool HasLineInfo()
		{
			return this.pageCurrent[this.idxCurrent].Document.HasLineInfo;
		}

		// Token: 0x170000A0 RID: 160
		// (get) Token: 0x060002DF RID: 735 RVA: 0x0000BD1E File Offset: 0x00009F1E
		public int LineNumber
		{
			get
			{
				if (this.idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this.pageParent[this.idxParent].LineNumber;
				}
				return this.pageCurrent[this.idxCurrent].LineNumber;
			}
		}

		// Token: 0x170000A1 RID: 161
		// (get) Token: 0x060002E0 RID: 736 RVA: 0x0000BD5E File Offset: 0x00009F5E
		public int LinePosition
		{
			get
			{
				if (this.idxParent != 0 && this.NodeType == XPathNodeType.Text)
				{
					return this.pageParent[this.idxParent].CollapsedLinePosition;
				}
				return this.pageCurrent[this.idxCurrent].LinePosition;
			}
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000BD9E File Offset: 0x00009F9E
		public int GetPositionHashCode()
		{
			return this.idxCurrent ^ this.idxParent;
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000BDB0 File Offset: 0x00009FB0
		public bool IsElementMatch(string localName, string namespaceURI)
		{
			if (localName != this.atomizedLocalName)
			{
				this.atomizedLocalName = ((localName != null) ? this.NameTable.Get(localName) : null);
			}
			return this.idxParent == 0 && this.pageCurrent[this.idxCurrent].ElementMatch(this.atomizedLocalName, namespaceURI);
		}

		// Token: 0x060002E3 RID: 739 RVA: 0x0000BE05 File Offset: 0x0000A005
		public bool IsContentKindMatch(XPathNodeType typ)
		{
			return (1 << (int)this.pageCurrent[this.idxCurrent].NodeType & XPathNavigator.GetContentKindMask(typ)) != 0;
		}

		// Token: 0x060002E4 RID: 740 RVA: 0x0000BE2C File Offset: 0x0000A02C
		public bool IsKindMatch(XPathNodeType typ)
		{
			return (1 << (int)this.pageCurrent[this.idxCurrent].NodeType & XPathNavigator.GetKindMask(typ)) != 0;
		}

		// Token: 0x060002E5 RID: 741 RVA: 0x0000BE54 File Offset: 0x0000A054
		private int GetFollowingEnd(XPathDocumentNavigator end, bool useParentOfVirtual, out XPathNode[] pageEnd)
		{
			if (end == null || this.pageCurrent[this.idxCurrent].Document != end.pageCurrent[end.idxCurrent].Document)
			{
				pageEnd = null;
				return 0;
			}
			if (end.idxParent == 0)
			{
				pageEnd = end.pageCurrent;
				return end.idxCurrent;
			}
			pageEnd = end.pageParent;
			if (!useParentOfVirtual)
			{
				return end.idxParent + 1;
			}
			return end.idxParent;
		}

		// Token: 0x04000126 RID: 294
		private XPathNode[] pageCurrent;

		// Token: 0x04000127 RID: 295
		private XPathNode[] pageParent;

		// Token: 0x04000128 RID: 296
		private int idxCurrent;

		// Token: 0x04000129 RID: 297
		private int idxParent;

		// Token: 0x0400012A RID: 298
		private string atomizedLocalName;
	}
}
