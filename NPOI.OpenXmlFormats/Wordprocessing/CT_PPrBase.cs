using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200060C RID: 1548
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_PPr))]
	[Serializable]
	public class CT_PPrBase
	{
		// Token: 0x17001792 RID: 6034
		// (get) Token: 0x06003E73 RID: 15987 RVA: 0x0009272C File Offset: 0x0009092C
		public virtual bool IsEmpty
		{
			get
			{
				return this.pStyleField == null && this.keepNextField == null && this.keepLinesField == null && this.pageBreakBeforeField == null && this.framePrField == null && this.widowControlField == null && this.numPrField == null && this.suppressLineNumbersField == null && this.pBdrField == null && this.shdField == null && this.tabsField == null && this.suppressAutoHyphensField == null && this.kinsokuField == null && this.wordWrapField == null && this.overflowPunctField == null && this.topLinePunctField == null && this.autoSpaceDEField == null && this.autoSpaceDNField == null && this.bidiField == null && this.adjustRightIndField == null && this.snapToGridField == null && this.spacingField == null && this.indField == null && this.contextualSpacingField == null && this.mirrorIndentsField == null && this.suppressOverlapField == null && this.jcField == null && this.textDirectionField == null && this.textAlignmentField == null && this.textboxTightWrapField == null && this.outlineLvlField == null && this.divIdField == null && this.cnfStyleField == null;
			}
		}

		// Token: 0x06003E75 RID: 15989 RVA: 0x00092880 File Offset: 0x00090A80
		public static CT_PPrBase Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PPrBase ct_PPrBase = new CT_PPrBase();
			ct_PPrBase.tabs = new List<CT_TabStop>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pStyle")
				{
					ct_PPrBase.pStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "keepNext")
				{
					ct_PPrBase.keepNext = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "keepLines")
				{
					ct_PPrBase.keepLines = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageBreakBefore")
				{
					ct_PPrBase.pageBreakBefore = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "framePr")
				{
					ct_PPrBase.framePr = CT_FramePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "widowControl")
				{
					ct_PPrBase.widowControl = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numPr")
				{
					ct_PPrBase.numPr = CT_NumPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressLineNumbers")
				{
					ct_PPrBase.suppressLineNumbers = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pBdr")
				{
					ct_PPrBase.pBdr = CT_PBdr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_PPrBase.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressAutoHyphens")
				{
					ct_PPrBase.suppressAutoHyphens = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "kinsoku")
				{
					ct_PPrBase.kinsoku = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wordWrap")
				{
					ct_PPrBase.wordWrap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "overflowPunct")
				{
					ct_PPrBase.overflowPunct = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "topLinePunct")
				{
					ct_PPrBase.topLinePunct = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSpaceDE")
				{
					ct_PPrBase.autoSpaceDE = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSpaceDN")
				{
					ct_PPrBase.autoSpaceDN = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidi")
				{
					ct_PPrBase.bidi = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "adjustRightInd")
				{
					ct_PPrBase.adjustRightInd = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_PPrBase.snapToGrid = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spacing")
				{
					ct_PPrBase.spacing = CT_Spacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ind")
				{
					ct_PPrBase.ind = CT_Ind.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "contextualSpacing")
				{
					ct_PPrBase.contextualSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mirrorIndents")
				{
					ct_PPrBase.mirrorIndents = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressOverlap")
				{
					ct_PPrBase.suppressOverlap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_PPrBase.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_PPrBase.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textAlignment")
				{
					ct_PPrBase.textAlignment = CT_TextAlignment.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textboxTightWrap")
				{
					ct_PPrBase.textboxTightWrap = CT_TextboxTightWrap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outlineLvl")
				{
					ct_PPrBase.outlineLvl = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "divId")
				{
					ct_PPrBase.divId = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_PPrBase.cnfStyle = CT_Cnf.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tabs")
				{
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode node2 = (XmlNode)obj2;
						ct_PPrBase.tabs.Add(CT_TabStop.Parse(node2, namespaceManager));
					}
				}
			}
			return ct_PPrBase;
		}

		// Token: 0x06003E76 RID: 15990 RVA: 0x00092DF4 File Offset: 0x00090FF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.pStyle != null)
			{
				this.pStyle.Write(sw, "pStyle");
			}
			if (this.tabs != null && this.tabs.Count > 0)
			{
				sw.Write("<w:tabs>");
				foreach (CT_TabStop ct_TabStop in this.tabs)
				{
					ct_TabStop.Write(sw, "tab");
				}
				sw.Write("</w:tabs>");
			}
			if (this.keepNext != null)
			{
				this.keepNext.Write(sw, "keepNext");
			}
			if (this.keepLines != null)
			{
				this.keepLines.Write(sw, "keepLines");
			}
			if (this.pageBreakBefore != null)
			{
				this.pageBreakBefore.Write(sw, "pageBreakBefore");
			}
			if (this.framePr != null)
			{
				this.framePr.Write(sw, "framePr");
			}
			if (this.widowControl != null)
			{
				this.widowControl.Write(sw, "widowControl");
			}
			if (this.numPr != null)
			{
				this.numPr.Write(sw, "numPr");
			}
			if (this.suppressLineNumbers != null)
			{
				this.suppressLineNumbers.Write(sw, "suppressLineNumbers");
			}
			if (this.pBdr != null)
			{
				this.pBdr.Write(sw, "pBdr");
			}
			if (this.shd != null)
			{
				this.shd.Write(sw, "shd");
			}
			if (this.suppressAutoHyphens != null)
			{
				this.suppressAutoHyphens.Write(sw, "suppressAutoHyphens");
			}
			if (this.kinsoku != null)
			{
				this.kinsoku.Write(sw, "kinsoku");
			}
			if (this.wordWrap != null)
			{
				this.wordWrap.Write(sw, "wordWrap");
			}
			if (this.overflowPunct != null)
			{
				this.overflowPunct.Write(sw, "overflowPunct");
			}
			if (this.topLinePunct != null)
			{
				this.topLinePunct.Write(sw, "topLinePunct");
			}
			if (this.autoSpaceDE != null)
			{
				this.autoSpaceDE.Write(sw, "autoSpaceDE");
			}
			if (this.autoSpaceDN != null)
			{
				this.autoSpaceDN.Write(sw, "autoSpaceDN");
			}
			if (this.bidi != null)
			{
				this.bidi.Write(sw, "bidi");
			}
			if (this.adjustRightInd != null)
			{
				this.adjustRightInd.Write(sw, "adjustRightInd");
			}
			if (this.snapToGrid != null)
			{
				this.snapToGrid.Write(sw, "snapToGrid");
			}
			if (this.spacing != null)
			{
				this.spacing.Write(sw, "spacing");
			}
			if (this.ind != null)
			{
				this.ind.Write(sw, "ind");
			}
			if (this.contextualSpacing != null)
			{
				this.contextualSpacing.Write(sw, "contextualSpacing");
			}
			if (this.mirrorIndents != null)
			{
				this.mirrorIndents.Write(sw, "mirrorIndents");
			}
			if (this.suppressOverlap != null)
			{
				this.suppressOverlap.Write(sw, "suppressOverlap");
			}
			if (this.jc != null)
			{
				this.jc.Write(sw, "jc");
			}
			if (this.textDirection != null)
			{
				this.textDirection.Write(sw, "textDirection");
			}
			if (this.textAlignment != null)
			{
				this.textAlignment.Write(sw, "textAlignment");
			}
			if (this.textboxTightWrap != null)
			{
				this.textboxTightWrap.Write(sw, "textboxTightWrap");
			}
			if (this.outlineLvl != null)
			{
				this.outlineLvl.Write(sw, "outlineLvl");
			}
			if (this.divId != null)
			{
				this.divId.Write(sw, "divId");
			}
			if (this.cnfStyle != null)
			{
				this.cnfStyle.Write(sw, "cnfStyle");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001793 RID: 6035
		// (get) Token: 0x06003E77 RID: 15991 RVA: 0x000931C8 File Offset: 0x000913C8
		// (set) Token: 0x06003E78 RID: 15992 RVA: 0x000931D0 File Offset: 0x000913D0
		[XmlElement(Order = 0)]
		public CT_String pStyle
		{
			get
			{
				return this.pStyleField;
			}
			set
			{
				this.pStyleField = value;
			}
		}

		// Token: 0x17001794 RID: 6036
		// (get) Token: 0x06003E79 RID: 15993 RVA: 0x000931D9 File Offset: 0x000913D9
		// (set) Token: 0x06003E7A RID: 15994 RVA: 0x000931E1 File Offset: 0x000913E1
		[XmlElement(Order = 1)]
		public CT_OnOff keepNext
		{
			get
			{
				return this.keepNextField;
			}
			set
			{
				this.keepNextField = value;
			}
		}

		// Token: 0x17001795 RID: 6037
		// (get) Token: 0x06003E7B RID: 15995 RVA: 0x000931EA File Offset: 0x000913EA
		// (set) Token: 0x06003E7C RID: 15996 RVA: 0x000931F2 File Offset: 0x000913F2
		[XmlElement(Order = 2)]
		public CT_OnOff keepLines
		{
			get
			{
				return this.keepLinesField;
			}
			set
			{
				this.keepLinesField = value;
			}
		}

		// Token: 0x17001796 RID: 6038
		// (get) Token: 0x06003E7D RID: 15997 RVA: 0x000931FB File Offset: 0x000913FB
		// (set) Token: 0x06003E7E RID: 15998 RVA: 0x00093203 File Offset: 0x00091403
		[XmlElement(Order = 3)]
		public CT_OnOff pageBreakBefore
		{
			get
			{
				return this.pageBreakBeforeField;
			}
			set
			{
				this.pageBreakBeforeField = value;
			}
		}

		// Token: 0x17001797 RID: 6039
		// (get) Token: 0x06003E7F RID: 15999 RVA: 0x0009320C File Offset: 0x0009140C
		// (set) Token: 0x06003E80 RID: 16000 RVA: 0x00093214 File Offset: 0x00091414
		[XmlElement(Order = 4)]
		public CT_FramePr framePr
		{
			get
			{
				return this.framePrField;
			}
			set
			{
				this.framePrField = value;
			}
		}

		// Token: 0x17001798 RID: 6040
		// (get) Token: 0x06003E81 RID: 16001 RVA: 0x0009321D File Offset: 0x0009141D
		// (set) Token: 0x06003E82 RID: 16002 RVA: 0x00093225 File Offset: 0x00091425
		[XmlElement(Order = 5)]
		public CT_OnOff widowControl
		{
			get
			{
				return this.widowControlField;
			}
			set
			{
				this.widowControlField = value;
			}
		}

		// Token: 0x17001799 RID: 6041
		// (get) Token: 0x06003E83 RID: 16003 RVA: 0x0009322E File Offset: 0x0009142E
		// (set) Token: 0x06003E84 RID: 16004 RVA: 0x00093236 File Offset: 0x00091436
		[XmlElement(Order = 6)]
		public CT_NumPr numPr
		{
			get
			{
				return this.numPrField;
			}
			set
			{
				this.numPrField = value;
			}
		}

		// Token: 0x1700179A RID: 6042
		// (get) Token: 0x06003E85 RID: 16005 RVA: 0x0009323F File Offset: 0x0009143F
		// (set) Token: 0x06003E86 RID: 16006 RVA: 0x00093247 File Offset: 0x00091447
		[XmlElement(Order = 7)]
		public CT_OnOff suppressLineNumbers
		{
			get
			{
				return this.suppressLineNumbersField;
			}
			set
			{
				this.suppressLineNumbersField = value;
			}
		}

		// Token: 0x1700179B RID: 6043
		// (get) Token: 0x06003E87 RID: 16007 RVA: 0x00093250 File Offset: 0x00091450
		// (set) Token: 0x06003E88 RID: 16008 RVA: 0x00093258 File Offset: 0x00091458
		[XmlElement(Order = 8)]
		public CT_PBdr pBdr
		{
			get
			{
				return this.pBdrField;
			}
			set
			{
				this.pBdrField = value;
			}
		}

		// Token: 0x1700179C RID: 6044
		// (get) Token: 0x06003E89 RID: 16009 RVA: 0x00093261 File Offset: 0x00091461
		// (set) Token: 0x06003E8A RID: 16010 RVA: 0x00093269 File Offset: 0x00091469
		[XmlElement(Order = 9)]
		public CT_Shd shd
		{
			get
			{
				return this.shdField;
			}
			set
			{
				this.shdField = value;
			}
		}

		// Token: 0x1700179D RID: 6045
		// (get) Token: 0x06003E8B RID: 16011 RVA: 0x00093272 File Offset: 0x00091472
		// (set) Token: 0x06003E8C RID: 16012 RVA: 0x0009327A File Offset: 0x0009147A
		[XmlArrayItem("tab", IsNullable = false)]
		[XmlArray(Order = 10)]
		public List<CT_TabStop> tabs
		{
			get
			{
				return this.tabsField;
			}
			set
			{
				this.tabsField = value;
			}
		}

		// Token: 0x1700179E RID: 6046
		// (get) Token: 0x06003E8D RID: 16013 RVA: 0x00093283 File Offset: 0x00091483
		// (set) Token: 0x06003E8E RID: 16014 RVA: 0x0009328B File Offset: 0x0009148B
		[XmlElement(Order = 11)]
		public CT_OnOff suppressAutoHyphens
		{
			get
			{
				return this.suppressAutoHyphensField;
			}
			set
			{
				this.suppressAutoHyphensField = value;
			}
		}

		// Token: 0x1700179F RID: 6047
		// (get) Token: 0x06003E8F RID: 16015 RVA: 0x00093294 File Offset: 0x00091494
		// (set) Token: 0x06003E90 RID: 16016 RVA: 0x0009329C File Offset: 0x0009149C
		[XmlElement(Order = 12)]
		public CT_OnOff kinsoku
		{
			get
			{
				return this.kinsokuField;
			}
			set
			{
				this.kinsokuField = value;
			}
		}

		// Token: 0x170017A0 RID: 6048
		// (get) Token: 0x06003E91 RID: 16017 RVA: 0x000932A5 File Offset: 0x000914A5
		// (set) Token: 0x06003E92 RID: 16018 RVA: 0x000932AD File Offset: 0x000914AD
		[XmlElement(Order = 13)]
		public CT_OnOff wordWrap
		{
			get
			{
				return this.wordWrapField;
			}
			set
			{
				this.wordWrapField = value;
			}
		}

		// Token: 0x170017A1 RID: 6049
		// (get) Token: 0x06003E93 RID: 16019 RVA: 0x000932B6 File Offset: 0x000914B6
		// (set) Token: 0x06003E94 RID: 16020 RVA: 0x000932BE File Offset: 0x000914BE
		[XmlElement(Order = 14)]
		public CT_OnOff overflowPunct
		{
			get
			{
				return this.overflowPunctField;
			}
			set
			{
				this.overflowPunctField = value;
			}
		}

		// Token: 0x170017A2 RID: 6050
		// (get) Token: 0x06003E95 RID: 16021 RVA: 0x000932C7 File Offset: 0x000914C7
		// (set) Token: 0x06003E96 RID: 16022 RVA: 0x000932CF File Offset: 0x000914CF
		[XmlElement(Order = 15)]
		public CT_OnOff topLinePunct
		{
			get
			{
				return this.topLinePunctField;
			}
			set
			{
				this.topLinePunctField = value;
			}
		}

		// Token: 0x170017A3 RID: 6051
		// (get) Token: 0x06003E97 RID: 16023 RVA: 0x000932D8 File Offset: 0x000914D8
		// (set) Token: 0x06003E98 RID: 16024 RVA: 0x000932E0 File Offset: 0x000914E0
		[XmlElement(Order = 16)]
		public CT_OnOff autoSpaceDE
		{
			get
			{
				return this.autoSpaceDEField;
			}
			set
			{
				this.autoSpaceDEField = value;
			}
		}

		// Token: 0x170017A4 RID: 6052
		// (get) Token: 0x06003E99 RID: 16025 RVA: 0x000932E9 File Offset: 0x000914E9
		// (set) Token: 0x06003E9A RID: 16026 RVA: 0x000932F1 File Offset: 0x000914F1
		[XmlElement(Order = 17)]
		public CT_OnOff autoSpaceDN
		{
			get
			{
				return this.autoSpaceDNField;
			}
			set
			{
				this.autoSpaceDNField = value;
			}
		}

		// Token: 0x170017A5 RID: 6053
		// (get) Token: 0x06003E9B RID: 16027 RVA: 0x000932FA File Offset: 0x000914FA
		// (set) Token: 0x06003E9C RID: 16028 RVA: 0x00093302 File Offset: 0x00091502
		[XmlElement(Order = 18)]
		public CT_OnOff bidi
		{
			get
			{
				return this.bidiField;
			}
			set
			{
				this.bidiField = value;
			}
		}

		// Token: 0x170017A6 RID: 6054
		// (get) Token: 0x06003E9D RID: 16029 RVA: 0x0009330B File Offset: 0x0009150B
		// (set) Token: 0x06003E9E RID: 16030 RVA: 0x00093313 File Offset: 0x00091513
		[XmlElement(Order = 19)]
		public CT_OnOff adjustRightInd
		{
			get
			{
				return this.adjustRightIndField;
			}
			set
			{
				this.adjustRightIndField = value;
			}
		}

		// Token: 0x170017A7 RID: 6055
		// (get) Token: 0x06003E9F RID: 16031 RVA: 0x0009331C File Offset: 0x0009151C
		// (set) Token: 0x06003EA0 RID: 16032 RVA: 0x00093324 File Offset: 0x00091524
		[XmlElement(Order = 20)]
		public CT_OnOff snapToGrid
		{
			get
			{
				return this.snapToGridField;
			}
			set
			{
				this.snapToGridField = value;
			}
		}

		// Token: 0x170017A8 RID: 6056
		// (get) Token: 0x06003EA1 RID: 16033 RVA: 0x0009332D File Offset: 0x0009152D
		// (set) Token: 0x06003EA2 RID: 16034 RVA: 0x00093335 File Offset: 0x00091535
		[XmlElement(Order = 21)]
		public CT_Spacing spacing
		{
			get
			{
				return this.spacingField;
			}
			set
			{
				this.spacingField = value;
			}
		}

		// Token: 0x170017A9 RID: 6057
		// (get) Token: 0x06003EA3 RID: 16035 RVA: 0x0009333E File Offset: 0x0009153E
		// (set) Token: 0x06003EA4 RID: 16036 RVA: 0x00093346 File Offset: 0x00091546
		[XmlElement(Order = 22)]
		public CT_Ind ind
		{
			get
			{
				return this.indField;
			}
			set
			{
				this.indField = value;
			}
		}

		// Token: 0x170017AA RID: 6058
		// (get) Token: 0x06003EA5 RID: 16037 RVA: 0x0009334F File Offset: 0x0009154F
		// (set) Token: 0x06003EA6 RID: 16038 RVA: 0x00093357 File Offset: 0x00091557
		[XmlElement(Order = 23)]
		public CT_OnOff contextualSpacing
		{
			get
			{
				return this.contextualSpacingField;
			}
			set
			{
				this.contextualSpacingField = value;
			}
		}

		// Token: 0x170017AB RID: 6059
		// (get) Token: 0x06003EA7 RID: 16039 RVA: 0x00093360 File Offset: 0x00091560
		// (set) Token: 0x06003EA8 RID: 16040 RVA: 0x00093368 File Offset: 0x00091568
		[XmlElement(Order = 24)]
		public CT_OnOff mirrorIndents
		{
			get
			{
				return this.mirrorIndentsField;
			}
			set
			{
				this.mirrorIndentsField = value;
			}
		}

		// Token: 0x170017AC RID: 6060
		// (get) Token: 0x06003EA9 RID: 16041 RVA: 0x00093371 File Offset: 0x00091571
		// (set) Token: 0x06003EAA RID: 16042 RVA: 0x00093379 File Offset: 0x00091579
		[XmlElement(Order = 25)]
		public CT_OnOff suppressOverlap
		{
			get
			{
				return this.suppressOverlapField;
			}
			set
			{
				this.suppressOverlapField = value;
			}
		}

		// Token: 0x170017AD RID: 6061
		// (get) Token: 0x06003EAB RID: 16043 RVA: 0x00093382 File Offset: 0x00091582
		// (set) Token: 0x06003EAC RID: 16044 RVA: 0x0009338A File Offset: 0x0009158A
		[XmlElement(Order = 26)]
		public CT_Jc jc
		{
			get
			{
				return this.jcField;
			}
			set
			{
				this.jcField = value;
			}
		}

		// Token: 0x170017AE RID: 6062
		// (get) Token: 0x06003EAD RID: 16045 RVA: 0x00093393 File Offset: 0x00091593
		// (set) Token: 0x06003EAE RID: 16046 RVA: 0x0009339B File Offset: 0x0009159B
		[XmlElement(Order = 27)]
		public CT_TextDirection textDirection
		{
			get
			{
				return this.textDirectionField;
			}
			set
			{
				this.textDirectionField = value;
			}
		}

		// Token: 0x170017AF RID: 6063
		// (get) Token: 0x06003EAF RID: 16047 RVA: 0x000933A4 File Offset: 0x000915A4
		// (set) Token: 0x06003EB0 RID: 16048 RVA: 0x000933AC File Offset: 0x000915AC
		[XmlElement(Order = 28)]
		public CT_TextAlignment textAlignment
		{
			get
			{
				return this.textAlignmentField;
			}
			set
			{
				this.textAlignmentField = value;
			}
		}

		// Token: 0x170017B0 RID: 6064
		// (get) Token: 0x06003EB1 RID: 16049 RVA: 0x000933B5 File Offset: 0x000915B5
		// (set) Token: 0x06003EB2 RID: 16050 RVA: 0x000933BD File Offset: 0x000915BD
		[XmlElement(Order = 29)]
		public CT_TextboxTightWrap textboxTightWrap
		{
			get
			{
				return this.textboxTightWrapField;
			}
			set
			{
				this.textboxTightWrapField = value;
			}
		}

		// Token: 0x170017B1 RID: 6065
		// (get) Token: 0x06003EB3 RID: 16051 RVA: 0x000933C6 File Offset: 0x000915C6
		// (set) Token: 0x06003EB4 RID: 16052 RVA: 0x000933CE File Offset: 0x000915CE
		[XmlElement(Order = 30)]
		public CT_DecimalNumber outlineLvl
		{
			get
			{
				return this.outlineLvlField;
			}
			set
			{
				this.outlineLvlField = value;
			}
		}

		// Token: 0x170017B2 RID: 6066
		// (get) Token: 0x06003EB5 RID: 16053 RVA: 0x000933D7 File Offset: 0x000915D7
		// (set) Token: 0x06003EB6 RID: 16054 RVA: 0x000933DF File Offset: 0x000915DF
		[XmlElement(Order = 31)]
		public CT_DecimalNumber divId
		{
			get
			{
				return this.divIdField;
			}
			set
			{
				this.divIdField = value;
			}
		}

		// Token: 0x170017B3 RID: 6067
		// (get) Token: 0x06003EB7 RID: 16055 RVA: 0x000933E8 File Offset: 0x000915E8
		// (set) Token: 0x06003EB8 RID: 16056 RVA: 0x000933F0 File Offset: 0x000915F0
		[XmlElement(Order = 32)]
		public CT_Cnf cnfStyle
		{
			get
			{
				return this.cnfStyleField;
			}
			set
			{
				this.cnfStyleField = value;
			}
		}

		// Token: 0x06003EB9 RID: 16057 RVA: 0x000933F9 File Offset: 0x000915F9
		public bool IsSetTextAlignment()
		{
			return this.textAlignmentField != null && this.textAlignmentField != null;
		}

		// Token: 0x06003EBA RID: 16058 RVA: 0x00093411 File Offset: 0x00091611
		public CT_TextAlignment AddNewTextAlignment()
		{
			if (this.textAlignmentField == null)
			{
				this.textAlignmentField = new CT_TextAlignment();
			}
			return this.textAlignmentField;
		}

		// Token: 0x06003EBB RID: 16059 RVA: 0x0009342C File Offset: 0x0009162C
		public bool IsSetPStyle()
		{
			return this.pStyleField != null && !string.IsNullOrEmpty(this.pStyleField.val);
		}

		// Token: 0x06003EBC RID: 16060 RVA: 0x0009344B File Offset: 0x0009164B
		public CT_String AddNewPStyle()
		{
			if (this.pStyleField == null)
			{
				this.pStyleField = new CT_String();
			}
			return this.pStyleField;
		}

		// Token: 0x06003EBD RID: 16061 RVA: 0x00093466 File Offset: 0x00091666
		public bool IsSetShd()
		{
			return this.shdField != null;
		}

		// Token: 0x06003EBE RID: 16062 RVA: 0x00093474 File Offset: 0x00091674
		public CT_Shd AddNewShd()
		{
			if (this.shdField == null)
			{
				this.shdField = new CT_Shd();
			}
			return this.shdField;
		}

		// Token: 0x06003EBF RID: 16063 RVA: 0x0009348F File Offset: 0x0009168F
		public bool IsSetJc()
		{
			return this.jcField != null;
		}

		// Token: 0x06003EC0 RID: 16064 RVA: 0x0009349D File Offset: 0x0009169D
		public CT_Jc AddNewJc()
		{
			if (this.jcField == null)
			{
				this.jcField = new CT_Jc();
			}
			return this.jcField;
		}

		// Token: 0x06003EC1 RID: 16065 RVA: 0x000934B8 File Offset: 0x000916B8
		public bool IsSetPBdr()
		{
			return this.pBdrField != null;
		}

		// Token: 0x06003EC2 RID: 16066 RVA: 0x000934C6 File Offset: 0x000916C6
		public CT_Spacing AddNewSpacing()
		{
			if (this.spacingField == null)
			{
				this.spacingField = new CT_Spacing();
			}
			return this.spacingField;
		}

		// Token: 0x06003EC3 RID: 16067 RVA: 0x000934E1 File Offset: 0x000916E1
		public bool IsSetPageBreakBefore()
		{
			return this.pageBreakBeforeField != null && this.pageBreakBeforeField.val;
		}

		// Token: 0x06003EC4 RID: 16068 RVA: 0x000934F8 File Offset: 0x000916F8
		public CT_OnOff AddNewPageBreakBefore()
		{
			if (this.pageBreakBeforeField == null)
			{
				this.pageBreakBeforeField = new CT_OnOff();
			}
			return this.pageBreakBeforeField;
		}

		// Token: 0x06003EC5 RID: 16069 RVA: 0x00093513 File Offset: 0x00091713
		public CT_PBdr AddNewPBdr()
		{
			if (this.pBdrField == null)
			{
				this.pBdrField = new CT_PBdr();
			}
			return this.pBdrField;
		}

		// Token: 0x06003EC6 RID: 16070 RVA: 0x0009352E File Offset: 0x0009172E
		public bool IsSetWordWrap()
		{
			return this.wordWrapField != null && this.wordWrapField.val;
		}

		// Token: 0x06003EC7 RID: 16071 RVA: 0x00093545 File Offset: 0x00091745
		public CT_OnOff AddNewWordWrap()
		{
			if (this.wordWrapField == null)
			{
				this.wordWrapField = new CT_OnOff();
			}
			return this.wordWrapField;
		}

		// Token: 0x06003EC8 RID: 16072 RVA: 0x00093560 File Offset: 0x00091760
		public CT_Ind AddNewInd()
		{
			if (this.indField == null)
			{
				this.indField = new CT_Ind();
			}
			return this.indField;
		}

		// Token: 0x06003EC9 RID: 16073 RVA: 0x0009357C File Offset: 0x0009177C
		public CT_Tabs AddNewTabs()
		{
			CT_Tabs ct_Tabs = new CT_Tabs();
			this.tabsField = ct_Tabs.tab;
			return ct_Tabs;
		}

		// Token: 0x0400281B RID: 10267
		private CT_String pStyleField;

		// Token: 0x0400281C RID: 10268
		private CT_OnOff keepNextField;

		// Token: 0x0400281D RID: 10269
		private CT_OnOff keepLinesField;

		// Token: 0x0400281E RID: 10270
		private CT_OnOff pageBreakBeforeField;

		// Token: 0x0400281F RID: 10271
		private CT_FramePr framePrField;

		// Token: 0x04002820 RID: 10272
		private CT_OnOff widowControlField;

		// Token: 0x04002821 RID: 10273
		private CT_NumPr numPrField;

		// Token: 0x04002822 RID: 10274
		private CT_OnOff suppressLineNumbersField;

		// Token: 0x04002823 RID: 10275
		private CT_PBdr pBdrField;

		// Token: 0x04002824 RID: 10276
		private CT_Shd shdField;

		// Token: 0x04002825 RID: 10277
		private List<CT_TabStop> tabsField;

		// Token: 0x04002826 RID: 10278
		private CT_OnOff suppressAutoHyphensField;

		// Token: 0x04002827 RID: 10279
		private CT_OnOff kinsokuField;

		// Token: 0x04002828 RID: 10280
		private CT_OnOff wordWrapField;

		// Token: 0x04002829 RID: 10281
		private CT_OnOff overflowPunctField;

		// Token: 0x0400282A RID: 10282
		private CT_OnOff topLinePunctField;

		// Token: 0x0400282B RID: 10283
		private CT_OnOff autoSpaceDEField;

		// Token: 0x0400282C RID: 10284
		private CT_OnOff autoSpaceDNField;

		// Token: 0x0400282D RID: 10285
		private CT_OnOff bidiField;

		// Token: 0x0400282E RID: 10286
		private CT_OnOff adjustRightIndField;

		// Token: 0x0400282F RID: 10287
		private CT_OnOff snapToGridField;

		// Token: 0x04002830 RID: 10288
		private CT_Spacing spacingField;

		// Token: 0x04002831 RID: 10289
		private CT_Ind indField;

		// Token: 0x04002832 RID: 10290
		private CT_OnOff contextualSpacingField;

		// Token: 0x04002833 RID: 10291
		private CT_OnOff mirrorIndentsField;

		// Token: 0x04002834 RID: 10292
		private CT_OnOff suppressOverlapField;

		// Token: 0x04002835 RID: 10293
		private CT_Jc jcField;

		// Token: 0x04002836 RID: 10294
		private CT_TextDirection textDirectionField;

		// Token: 0x04002837 RID: 10295
		private CT_TextAlignment textAlignmentField;

		// Token: 0x04002838 RID: 10296
		private CT_TextboxTightWrap textboxTightWrapField;

		// Token: 0x04002839 RID: 10297
		private CT_DecimalNumber outlineLvlField;

		// Token: 0x0400283A RID: 10298
		private CT_DecimalNumber divIdField;

		// Token: 0x0400283B RID: 10299
		private CT_Cnf cnfStyleField;
	}
}
