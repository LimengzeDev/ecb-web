using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000264 RID: 612
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_RPrElt
	{
		// Token: 0x060019D3 RID: 6611 RVA: 0x0003DE90 File Offset: 0x0003C090
		public static CT_RPrElt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RPrElt ct_RPrElt = new CT_RPrElt();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rFont")
				{
					ct_RPrElt.rFont = CT_FontName.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "charset")
				{
					ct_RPrElt.charset = CT_IntProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "family")
				{
					ct_RPrElt.family = CT_IntProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_RPrElt.b = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_RPrElt.i = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_RPrElt.strike = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outline")
				{
					ct_RPrElt.outline = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_RPrElt.shadow = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "condense")
				{
					ct_RPrElt.condense = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extend")
				{
					ct_RPrElt.extend = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_RPrElt.color = CT_Color.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_RPrElt.sz = CT_FontSize.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_RPrElt.u = CT_UnderlineProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_RPrElt.vertAlign = CT_VerticalAlignFontProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "scheme")
				{
					ct_RPrElt.scheme = CT_FontScheme.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_RPrElt;
		}

		// Token: 0x060019D4 RID: 6612 RVA: 0x0003E110 File Offset: 0x0003C310
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.sz != null)
			{
				this.sz.Write(sw, "sz");
			}
			if (this.color != null)
			{
				this.color.Write(sw, "color");
			}
			if (this.rFont != null)
			{
				this.rFont.Write(sw, "rFont");
			}
			if (this.family != null)
			{
				this.family.Write(sw, "family");
			}
			if (this.charset != null)
			{
				this.charset.Write(sw, "charset");
			}
			if (this.b != null)
			{
				this.b.Write(sw, "b");
			}
			if (this.i != null)
			{
				this.i.Write(sw, "i");
			}
			if (this.strike != null)
			{
				this.strike.Write(sw, "strike");
			}
			if (this.outline != null)
			{
				this.outline.Write(sw, "outline");
			}
			if (this.shadow != null)
			{
				this.shadow.Write(sw, "shadow");
			}
			if (this.condense != null)
			{
				this.condense.Write(sw, "condense");
			}
			if (this.extend != null)
			{
				this.extend.Write(sw, "extend");
			}
			if (this.u != null)
			{
				this.u.Write(sw, "u");
			}
			if (this.vertAlign != null)
			{
				this.vertAlign.Write(sw, "vertAlign");
			}
			if (this.scheme != null)
			{
				this.scheme.Write(sw, "scheme");
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170009D5 RID: 2517
		// (get) Token: 0x060019D5 RID: 6613 RVA: 0x0003E2C1 File Offset: 0x0003C4C1
		// (set) Token: 0x060019D6 RID: 6614 RVA: 0x0003E2C9 File Offset: 0x0003C4C9
		[XmlElement]
		public CT_FontName rFont
		{
			get
			{
				return this.rFontField;
			}
			set
			{
				this.rFontField = value;
			}
		}

		// Token: 0x170009D6 RID: 2518
		// (get) Token: 0x060019D7 RID: 6615 RVA: 0x0003E2D2 File Offset: 0x0003C4D2
		[XmlIgnore]
		public bool rFontSpecified
		{
			get
			{
				return null != this.rFontField;
			}
		}

		// Token: 0x060019D8 RID: 6616 RVA: 0x0003E2E0 File Offset: 0x0003C4E0
		public int SizeOfRFontArray()
		{
			if (this.rFontField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019D9 RID: 6617 RVA: 0x0003E2ED File Offset: 0x0003C4ED
		public CT_FontName AddNewRFont()
		{
			this.rFontField = new CT_FontName();
			return this.rFontField;
		}

		// Token: 0x060019DA RID: 6618 RVA: 0x0003E300 File Offset: 0x0003C500
		public CT_FontName GetRFontArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.rFontField;
		}

		// Token: 0x170009D7 RID: 2519
		// (get) Token: 0x060019DB RID: 6619 RVA: 0x0003E316 File Offset: 0x0003C516
		// (set) Token: 0x060019DC RID: 6620 RVA: 0x0003E31E File Offset: 0x0003C51E
		[XmlElement]
		public CT_IntProperty charset
		{
			get
			{
				return this.charsetField;
			}
			set
			{
				this.charsetField = value;
			}
		}

		// Token: 0x170009D8 RID: 2520
		// (get) Token: 0x060019DD RID: 6621 RVA: 0x0003E327 File Offset: 0x0003C527
		[XmlIgnore]
		public bool charsetSpecified
		{
			get
			{
				return null != this.charsetField;
			}
		}

		// Token: 0x060019DE RID: 6622 RVA: 0x0003E335 File Offset: 0x0003C535
		public int sizeOfCharsetArray()
		{
			if (this.charsetField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019DF RID: 6623 RVA: 0x0003E342 File Offset: 0x0003C542
		public CT_IntProperty AddNewCharset()
		{
			this.charsetField = new CT_IntProperty();
			return this.charsetField;
		}

		// Token: 0x060019E0 RID: 6624 RVA: 0x0003E355 File Offset: 0x0003C555
		public CT_IntProperty GetCharsetArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.charsetField;
		}

		// Token: 0x170009D9 RID: 2521
		// (get) Token: 0x060019E1 RID: 6625 RVA: 0x0003E36B File Offset: 0x0003C56B
		// (set) Token: 0x060019E2 RID: 6626 RVA: 0x0003E373 File Offset: 0x0003C573
		[XmlElement]
		public CT_IntProperty family
		{
			get
			{
				return this.familyField;
			}
			set
			{
				this.familyField = value;
			}
		}

		// Token: 0x170009DA RID: 2522
		// (get) Token: 0x060019E3 RID: 6627 RVA: 0x0003E37C File Offset: 0x0003C57C
		[XmlIgnore]
		public bool familySpecified
		{
			get
			{
				return null != this.familyField;
			}
		}

		// Token: 0x060019E4 RID: 6628 RVA: 0x0003E38A File Offset: 0x0003C58A
		public int SizeOfFamilyArray()
		{
			if (this.familyField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019E5 RID: 6629 RVA: 0x0003E397 File Offset: 0x0003C597
		public CT_IntProperty AddNewFamily()
		{
			this.familyField = new CT_IntProperty();
			return this.familyField;
		}

		// Token: 0x060019E6 RID: 6630 RVA: 0x0003E3AA File Offset: 0x0003C5AA
		public CT_IntProperty GetFamilyArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.familyField;
		}

		// Token: 0x170009DB RID: 2523
		// (get) Token: 0x060019E7 RID: 6631 RVA: 0x0003E3C0 File Offset: 0x0003C5C0
		// (set) Token: 0x060019E8 RID: 6632 RVA: 0x0003E3C8 File Offset: 0x0003C5C8
		[XmlElement]
		public CT_BooleanProperty b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x170009DC RID: 2524
		// (get) Token: 0x060019E9 RID: 6633 RVA: 0x0003E3D1 File Offset: 0x0003C5D1
		[XmlIgnore]
		public bool bSpecified
		{
			get
			{
				return null != this.bField;
			}
		}

		// Token: 0x060019EA RID: 6634 RVA: 0x0003E3DF File Offset: 0x0003C5DF
		public int SizeOfBArray()
		{
			if (this.bField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019EB RID: 6635 RVA: 0x0003E3EC File Offset: 0x0003C5EC
		public CT_BooleanProperty AddNewB()
		{
			this.bField = new CT_BooleanProperty();
			return this.bField;
		}

		// Token: 0x060019EC RID: 6636 RVA: 0x0003E3FF File Offset: 0x0003C5FF
		public void SetBArray(CT_BooleanProperty[] array)
		{
			this.bField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x060019ED RID: 6637 RVA: 0x0003E413 File Offset: 0x0003C613
		public CT_BooleanProperty GetBArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.bField;
		}

		// Token: 0x170009DD RID: 2525
		// (get) Token: 0x060019EE RID: 6638 RVA: 0x0003E429 File Offset: 0x0003C629
		// (set) Token: 0x060019EF RID: 6639 RVA: 0x0003E431 File Offset: 0x0003C631
		[XmlElement]
		public CT_BooleanProperty i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x170009DE RID: 2526
		// (get) Token: 0x060019F0 RID: 6640 RVA: 0x0003E43A File Offset: 0x0003C63A
		[XmlIgnore]
		public bool iSpecified
		{
			get
			{
				return null != this.iField;
			}
		}

		// Token: 0x060019F1 RID: 6641 RVA: 0x0003E448 File Offset: 0x0003C648
		public int SizeOfIArray()
		{
			if (this.iField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019F2 RID: 6642 RVA: 0x0003E455 File Offset: 0x0003C655
		public CT_BooleanProperty AddNewI()
		{
			this.iField = new CT_BooleanProperty();
			return this.iField;
		}

		// Token: 0x060019F3 RID: 6643 RVA: 0x0003E468 File Offset: 0x0003C668
		public void SetIArray(CT_BooleanProperty[] array)
		{
			this.iField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x060019F4 RID: 6644 RVA: 0x0003E47C File Offset: 0x0003C67C
		public CT_BooleanProperty GetIArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.iField;
		}

		// Token: 0x170009DF RID: 2527
		// (get) Token: 0x060019F5 RID: 6645 RVA: 0x0003E492 File Offset: 0x0003C692
		// (set) Token: 0x060019F6 RID: 6646 RVA: 0x0003E49A File Offset: 0x0003C69A
		[XmlElement]
		public CT_BooleanProperty strike
		{
			get
			{
				return this.strikeField;
			}
			set
			{
				this.strikeField = value;
			}
		}

		// Token: 0x170009E0 RID: 2528
		// (get) Token: 0x060019F7 RID: 6647 RVA: 0x0003E4A3 File Offset: 0x0003C6A3
		[XmlIgnore]
		public bool strikeSpecified
		{
			get
			{
				return null != this.strikeField;
			}
		}

		// Token: 0x060019F8 RID: 6648 RVA: 0x0003E4B1 File Offset: 0x0003C6B1
		public int sizeOfStrikeArray()
		{
			if (this.strikeField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x060019F9 RID: 6649 RVA: 0x0003E4BE File Offset: 0x0003C6BE
		public CT_BooleanProperty AddNewStrike()
		{
			this.strikeField = new CT_BooleanProperty();
			return this.strikeField;
		}

		// Token: 0x060019FA RID: 6650 RVA: 0x0003E4D1 File Offset: 0x0003C6D1
		public void SetStrikeArray(CT_BooleanProperty[] array)
		{
			this.strikeField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x060019FB RID: 6651 RVA: 0x0003E4E5 File Offset: 0x0003C6E5
		public CT_BooleanProperty GetStrikeArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.strikeField;
		}

		// Token: 0x170009E1 RID: 2529
		// (get) Token: 0x060019FC RID: 6652 RVA: 0x0003E4FB File Offset: 0x0003C6FB
		// (set) Token: 0x060019FD RID: 6653 RVA: 0x0003E503 File Offset: 0x0003C703
		[XmlElement]
		public CT_BooleanProperty outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x060019FE RID: 6654 RVA: 0x0003E50C File Offset: 0x0003C70C
		[XmlIgnore]
		public bool outlineSpecified
		{
			get
			{
				return null != this.outlineField;
			}
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x0003E51A File Offset: 0x0003C71A
		public int sizeOfOutlineArray()
		{
			if (this.outlineField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x0003E527 File Offset: 0x0003C727
		public CT_BooleanProperty AddNewOutline()
		{
			this.outlineField = new CT_BooleanProperty();
			return this.outlineField;
		}

		// Token: 0x06001A01 RID: 6657 RVA: 0x0003E53A File Offset: 0x0003C73A
		public void SetOutlineArray(CT_BooleanProperty[] array)
		{
			this.outlineField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001A02 RID: 6658 RVA: 0x0003E54E File Offset: 0x0003C74E
		public CT_BooleanProperty GetOutlineArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.outlineField;
		}

		// Token: 0x170009E3 RID: 2531
		// (get) Token: 0x06001A03 RID: 6659 RVA: 0x0003E564 File Offset: 0x0003C764
		// (set) Token: 0x06001A04 RID: 6660 RVA: 0x0003E56C File Offset: 0x0003C76C
		[XmlElement]
		public CT_BooleanProperty shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x06001A05 RID: 6661 RVA: 0x0003E575 File Offset: 0x0003C775
		[XmlIgnore]
		public bool shadowSpecified
		{
			get
			{
				return null != this.shadowField;
			}
		}

		// Token: 0x06001A06 RID: 6662 RVA: 0x0003E583 File Offset: 0x0003C783
		public int sizeOfShadowArray()
		{
			if (this.shadowField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A07 RID: 6663 RVA: 0x0003E590 File Offset: 0x0003C790
		public CT_BooleanProperty AddNewShadow()
		{
			this.shadowField = new CT_BooleanProperty();
			return this.shadowField;
		}

		// Token: 0x06001A08 RID: 6664 RVA: 0x0003E5A3 File Offset: 0x0003C7A3
		public CT_BooleanProperty GetShadowArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.shadowField;
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06001A09 RID: 6665 RVA: 0x0003E5B9 File Offset: 0x0003C7B9
		// (set) Token: 0x06001A0A RID: 6666 RVA: 0x0003E5C1 File Offset: 0x0003C7C1
		[XmlElement]
		public CT_BooleanProperty condense
		{
			get
			{
				return this.condenseField;
			}
			set
			{
				this.condenseField = value;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06001A0B RID: 6667 RVA: 0x0003E5CA File Offset: 0x0003C7CA
		[XmlIgnore]
		public bool condenseSpecified
		{
			get
			{
				return null != this.condenseField;
			}
		}

		// Token: 0x06001A0C RID: 6668 RVA: 0x0003E5D8 File Offset: 0x0003C7D8
		public int sizeOfCondenseArray()
		{
			if (this.condenseField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A0D RID: 6669 RVA: 0x0003E5E5 File Offset: 0x0003C7E5
		public CT_BooleanProperty AddNewCondense()
		{
			this.condenseField = new CT_BooleanProperty();
			return this.condenseField;
		}

		// Token: 0x06001A0E RID: 6670 RVA: 0x0003E5F8 File Offset: 0x0003C7F8
		public CT_BooleanProperty GetCondenseArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.condenseField;
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06001A0F RID: 6671 RVA: 0x0003E60E File Offset: 0x0003C80E
		// (set) Token: 0x06001A10 RID: 6672 RVA: 0x0003E616 File Offset: 0x0003C816
		[XmlElement]
		public CT_BooleanProperty extend
		{
			get
			{
				return this.extendField;
			}
			set
			{
				this.extendField = value;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06001A11 RID: 6673 RVA: 0x0003E61F File Offset: 0x0003C81F
		[XmlIgnore]
		public bool extendSpecified
		{
			get
			{
				return null != this.extendField;
			}
		}

		// Token: 0x06001A12 RID: 6674 RVA: 0x0003E62D File Offset: 0x0003C82D
		public int sizeOfExtendArray()
		{
			if (this.extendField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A13 RID: 6675 RVA: 0x0003E63A File Offset: 0x0003C83A
		public CT_BooleanProperty AddNewExtend()
		{
			this.extendField = new CT_BooleanProperty();
			return this.extendField;
		}

		// Token: 0x06001A14 RID: 6676 RVA: 0x0003E64D File Offset: 0x0003C84D
		public CT_BooleanProperty GetExtendArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.extendField;
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06001A15 RID: 6677 RVA: 0x0003E663 File Offset: 0x0003C863
		// (set) Token: 0x06001A16 RID: 6678 RVA: 0x0003E66B File Offset: 0x0003C86B
		[XmlElement]
		public CT_Color color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06001A17 RID: 6679 RVA: 0x0003E674 File Offset: 0x0003C874
		[XmlIgnore]
		public bool colorSpecified
		{
			get
			{
				return null != this.colorField;
			}
		}

		// Token: 0x06001A18 RID: 6680 RVA: 0x0003E682 File Offset: 0x0003C882
		public int SizeOfColorArray()
		{
			if (this.colorField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A19 RID: 6681 RVA: 0x0003E68F File Offset: 0x0003C88F
		public CT_Color GetColorArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.colorField;
		}

		// Token: 0x06001A1A RID: 6682 RVA: 0x0003E6A5 File Offset: 0x0003C8A5
		public void SetColorArray(CT_Color[] array)
		{
			this.colorField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001A1B RID: 6683 RVA: 0x0003E6B9 File Offset: 0x0003C8B9
		public CT_Color AddNewColor()
		{
			this.colorField = new CT_Color();
			return this.colorField;
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06001A1C RID: 6684 RVA: 0x0003E6CC File Offset: 0x0003C8CC
		// (set) Token: 0x06001A1D RID: 6685 RVA: 0x0003E6D4 File Offset: 0x0003C8D4
		[XmlElement]
		public CT_FontSize sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x170009EC RID: 2540
		// (get) Token: 0x06001A1E RID: 6686 RVA: 0x0003E6DD File Offset: 0x0003C8DD
		[XmlIgnore]
		public bool szSpecified
		{
			get
			{
				return null != this.szField;
			}
		}

		// Token: 0x06001A1F RID: 6687 RVA: 0x0003E6EB File Offset: 0x0003C8EB
		public int SizeOfSzArray()
		{
			if (this.szField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A20 RID: 6688 RVA: 0x0003E6F8 File Offset: 0x0003C8F8
		public CT_FontSize AddNewSz()
		{
			this.szField = new CT_FontSize();
			return this.szField;
		}

		// Token: 0x06001A21 RID: 6689 RVA: 0x0003E70B File Offset: 0x0003C90B
		public void SetSzArray(CT_FontSize[] array)
		{
			this.szField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001A22 RID: 6690 RVA: 0x0003E71F File Offset: 0x0003C91F
		public CT_FontSize GetSzArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.szField;
		}

		// Token: 0x170009ED RID: 2541
		// (get) Token: 0x06001A23 RID: 6691 RVA: 0x0003E735 File Offset: 0x0003C935
		// (set) Token: 0x06001A24 RID: 6692 RVA: 0x0003E73D File Offset: 0x0003C93D
		[XmlElement]
		public CT_UnderlineProperty u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x170009EE RID: 2542
		// (get) Token: 0x06001A25 RID: 6693 RVA: 0x0003E746 File Offset: 0x0003C946
		[XmlIgnore]
		public bool uSpecified
		{
			get
			{
				return null != this.uField;
			}
		}

		// Token: 0x06001A26 RID: 6694 RVA: 0x0003E754 File Offset: 0x0003C954
		public int SizeOfUArray()
		{
			if (this.uField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A27 RID: 6695 RVA: 0x0003E761 File Offset: 0x0003C961
		public CT_UnderlineProperty AddNewU()
		{
			this.uField = new CT_UnderlineProperty();
			return this.uField;
		}

		// Token: 0x06001A28 RID: 6696 RVA: 0x0003E774 File Offset: 0x0003C974
		public void SetUArray(CT_UnderlineProperty[] array)
		{
			this.uField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001A29 RID: 6697 RVA: 0x0003E788 File Offset: 0x0003C988
		public CT_UnderlineProperty GetUArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.uField;
		}

		// Token: 0x170009EF RID: 2543
		// (get) Token: 0x06001A2A RID: 6698 RVA: 0x0003E79E File Offset: 0x0003C99E
		// (set) Token: 0x06001A2B RID: 6699 RVA: 0x0003E7A6 File Offset: 0x0003C9A6
		[XmlElement]
		public CT_VerticalAlignFontProperty vertAlign
		{
			get
			{
				return this.vertAlignField;
			}
			set
			{
				this.vertAlignField = value;
			}
		}

		// Token: 0x170009F0 RID: 2544
		// (get) Token: 0x06001A2C RID: 6700 RVA: 0x0003E7AF File Offset: 0x0003C9AF
		[XmlIgnore]
		public bool vertAlignSpecified
		{
			get
			{
				return null != this.vertAlignField;
			}
		}

		// Token: 0x06001A2D RID: 6701 RVA: 0x0003E7BD File Offset: 0x0003C9BD
		public int sizeOfVertAlignArray()
		{
			if (this.vertAlignField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A2E RID: 6702 RVA: 0x0003E7CA File Offset: 0x0003C9CA
		public CT_VerticalAlignFontProperty AddNewVertAlign()
		{
			this.vertAlignField = new CT_VerticalAlignFontProperty();
			return this.vertAlignField;
		}

		// Token: 0x06001A2F RID: 6703 RVA: 0x0003E7DD File Offset: 0x0003C9DD
		public void SetVertAlignArray(CT_VerticalAlignFontProperty[] array)
		{
			this.vertAlignField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001A30 RID: 6704 RVA: 0x0003E7F1 File Offset: 0x0003C9F1
		public CT_VerticalAlignFontProperty GetVertAlignArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.vertAlignField;
		}

		// Token: 0x170009F1 RID: 2545
		// (get) Token: 0x06001A31 RID: 6705 RVA: 0x0003E807 File Offset: 0x0003CA07
		// (set) Token: 0x06001A32 RID: 6706 RVA: 0x0003E80F File Offset: 0x0003CA0F
		[XmlElement]
		public CT_FontScheme scheme
		{
			get
			{
				return this.schemeField;
			}
			set
			{
				this.schemeField = value;
			}
		}

		// Token: 0x170009F2 RID: 2546
		// (get) Token: 0x06001A33 RID: 6707 RVA: 0x0003E818 File Offset: 0x0003CA18
		[XmlIgnore]
		public bool schemeSpecified
		{
			get
			{
				return null != this.schemeField;
			}
		}

		// Token: 0x06001A34 RID: 6708 RVA: 0x0003E826 File Offset: 0x0003CA26
		public int sizeOfSchemeArray()
		{
			if (this.schemeField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001A35 RID: 6709 RVA: 0x0003E833 File Offset: 0x0003CA33
		public CT_FontScheme AddNewScheme()
		{
			this.schemeField = new CT_FontScheme();
			return this.schemeField;
		}

		// Token: 0x06001A36 RID: 6710 RVA: 0x0003E846 File Offset: 0x0003CA46
		public CT_FontScheme GetSchemeArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.schemeField;
		}

		// Token: 0x04000DF4 RID: 3572
		private CT_FontName rFontField;

		// Token: 0x04000DF5 RID: 3573
		private CT_IntProperty charsetField;

		// Token: 0x04000DF6 RID: 3574
		private CT_IntProperty familyField;

		// Token: 0x04000DF7 RID: 3575
		private CT_BooleanProperty bField;

		// Token: 0x04000DF8 RID: 3576
		private CT_BooleanProperty iField;

		// Token: 0x04000DF9 RID: 3577
		private CT_BooleanProperty strikeField;

		// Token: 0x04000DFA RID: 3578
		private CT_BooleanProperty outlineField;

		// Token: 0x04000DFB RID: 3579
		private CT_BooleanProperty shadowField;

		// Token: 0x04000DFC RID: 3580
		private CT_BooleanProperty condenseField;

		// Token: 0x04000DFD RID: 3581
		private CT_BooleanProperty extendField;

		// Token: 0x04000DFE RID: 3582
		private CT_Color colorField;

		// Token: 0x04000DFF RID: 3583
		private CT_FontSize szField;

		// Token: 0x04000E00 RID: 3584
		private CT_UnderlineProperty uField;

		// Token: 0x04000E01 RID: 3585
		private CT_VerticalAlignFontProperty vertAlignField;

		// Token: 0x04000E02 RID: 3586
		private CT_FontScheme schemeField;
	}
}
