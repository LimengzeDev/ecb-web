using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200060D RID: 1549
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PPr : CT_PPrBase
	{
		// Token: 0x170017B4 RID: 6068
		// (get) Token: 0x06003ECB RID: 16075 RVA: 0x000935A4 File Offset: 0x000917A4
		public override bool IsEmpty
		{
			get
			{
				return base.IsEmpty && this.rPrField == null && this.sectPrField == null && this.pPrChangeField == null;
			}
		}

		// Token: 0x06003ECC RID: 16076 RVA: 0x000935CC File Offset: 0x000917CC
		public new static CT_PPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PPr ct_PPr = new CT_PPr();
			ct_PPr.tabs = new List<CT_TabStop>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rPr")
				{
					ct_PPr.rPr = CT_ParaRPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sectPr")
				{
					ct_PPr.sectPr = CT_SectPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pPrChange")
				{
					ct_PPr.pPrChange = CT_PPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pStyle")
				{
					ct_PPr.pStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "keepNext")
				{
					ct_PPr.keepNext = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "keepLines")
				{
					ct_PPr.keepLines = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pageBreakBefore")
				{
					ct_PPr.pageBreakBefore = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "framePr")
				{
					ct_PPr.framePr = CT_FramePr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "widowControl")
				{
					ct_PPr.widowControl = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "numPr")
				{
					ct_PPr.numPr = CT_NumPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressLineNumbers")
				{
					ct_PPr.suppressLineNumbers = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pBdr")
				{
					ct_PPr.pBdr = CT_PBdr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_PPr.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressAutoHyphens")
				{
					ct_PPr.suppressAutoHyphens = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "kinsoku")
				{
					ct_PPr.kinsoku = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "wordWrap")
				{
					ct_PPr.wordWrap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "overflowPunct")
				{
					ct_PPr.overflowPunct = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "topLinePunct")
				{
					ct_PPr.topLinePunct = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSpaceDE")
				{
					ct_PPr.autoSpaceDE = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "autoSpaceDN")
				{
					ct_PPr.autoSpaceDN = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidi")
				{
					ct_PPr.bidi = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "adjustRightInd")
				{
					ct_PPr.adjustRightInd = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "snapToGrid")
				{
					ct_PPr.snapToGrid = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spacing")
				{
					ct_PPr.spacing = CT_Spacing.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ind")
				{
					ct_PPr.ind = CT_Ind.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "contextualSpacing")
				{
					ct_PPr.contextualSpacing = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mirrorIndents")
				{
					ct_PPr.mirrorIndents = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "suppressOverlap")
				{
					ct_PPr.suppressOverlap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_PPr.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_PPr.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textAlignment")
				{
					ct_PPr.textAlignment = CT_TextAlignment.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textboxTightWrap")
				{
					ct_PPr.textboxTightWrap = CT_TextboxTightWrap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "outlineLvl")
				{
					ct_PPr.outlineLvl = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "divId")
				{
					ct_PPr.divId = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_PPr.cnfStyle = CT_Cnf.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tabs")
				{
					foreach (object obj2 in xmlNode.ChildNodes)
					{
						XmlNode node2 = (XmlNode)obj2;
						ct_PPr.tabs.Add(CT_TabStop.Parse(node2, namespaceManager));
					}
				}
			}
			return ct_PPr;
		}

		// Token: 0x06003ECD RID: 16077 RVA: 0x00093BAC File Offset: 0x00091DAC
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.sectPr != null)
			{
				this.sectPr.Write(sw, "sectPr");
			}
			if (this.pPrChange != null)
			{
				this.pPrChange.Write(sw, "pPrChange");
			}
			if (base.pStyle != null)
			{
				base.pStyle.Write(sw, "pStyle");
			}
			if (base.keepNext != null)
			{
				base.keepNext.Write(sw, "keepNext");
			}
			if (base.keepLines != null)
			{
				base.keepLines.Write(sw, "keepLines");
			}
			if (base.pageBreakBefore != null)
			{
				base.pageBreakBefore.Write(sw, "pageBreakBefore");
			}
			if (base.framePr != null)
			{
				base.framePr.Write(sw, "framePr");
			}
			if (base.widowControl != null)
			{
				base.widowControl.Write(sw, "widowControl");
			}
			if (base.numPr != null)
			{
				base.numPr.Write(sw, "numPr");
			}
			if (base.pBdr != null)
			{
				base.pBdr.Write(sw, "pBdr");
			}
			if (base.tabs != null && base.tabs.Count > 0)
			{
				sw.Write("<w:tabs>");
				foreach (CT_TabStop ct_TabStop in base.tabs)
				{
					ct_TabStop.Write(sw, "tab");
				}
				sw.Write("</w:tabs>");
			}
			if (base.suppressLineNumbers != null)
			{
				base.suppressLineNumbers.Write(sw, "suppressLineNumbers");
			}
			if (base.shd != null)
			{
				base.shd.Write(sw, "shd");
			}
			if (base.suppressAutoHyphens != null)
			{
				base.suppressAutoHyphens.Write(sw, "suppressAutoHyphens");
			}
			if (base.kinsoku != null)
			{
				base.kinsoku.Write(sw, "kinsoku");
			}
			if (base.wordWrap != null)
			{
				base.wordWrap.Write(sw, "wordWrap");
			}
			if (base.overflowPunct != null)
			{
				base.overflowPunct.Write(sw, "overflowPunct");
			}
			if (base.topLinePunct != null)
			{
				base.topLinePunct.Write(sw, "topLinePunct");
			}
			if (base.autoSpaceDE != null)
			{
				base.autoSpaceDE.Write(sw, "autoSpaceDE");
			}
			if (base.autoSpaceDN != null)
			{
				base.autoSpaceDN.Write(sw, "autoSpaceDN");
			}
			if (base.bidi != null)
			{
				base.bidi.Write(sw, "bidi");
			}
			if (base.adjustRightInd != null)
			{
				base.adjustRightInd.Write(sw, "adjustRightInd");
			}
			if (base.snapToGrid != null)
			{
				base.snapToGrid.Write(sw, "snapToGrid");
			}
			if (base.spacing != null)
			{
				base.spacing.Write(sw, "spacing");
			}
			if (base.ind != null)
			{
				base.ind.Write(sw, "ind");
			}
			if (base.contextualSpacing != null)
			{
				base.contextualSpacing.Write(sw, "contextualSpacing");
			}
			if (base.mirrorIndents != null)
			{
				base.mirrorIndents.Write(sw, "mirrorIndents");
			}
			if (base.suppressOverlap != null)
			{
				base.suppressOverlap.Write(sw, "suppressOverlap");
			}
			if (base.jc != null)
			{
				base.jc.Write(sw, "jc");
			}
			if (base.outlineLvl != null)
			{
				base.outlineLvl.Write(sw, "outlineLvl");
			}
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (base.textDirection != null)
			{
				base.textDirection.Write(sw, "textDirection");
			}
			if (base.textAlignment != null)
			{
				base.textAlignment.Write(sw, "textAlignment");
			}
			if (base.textboxTightWrap != null)
			{
				base.textboxTightWrap.Write(sw, "textboxTightWrap");
			}
			if (base.divId != null)
			{
				base.divId.Write(sw, "divId");
			}
			if (base.cnfStyle != null)
			{
				base.cnfStyle.Write(sw, "cnfStyle");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170017B5 RID: 6069
		// (get) Token: 0x06003ECE RID: 16078 RVA: 0x00093FC8 File Offset: 0x000921C8
		// (set) Token: 0x06003ECF RID: 16079 RVA: 0x00093FD0 File Offset: 0x000921D0
		[XmlElement(Order = 0)]
		public CT_ParaRPr rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x170017B6 RID: 6070
		// (get) Token: 0x06003ED0 RID: 16080 RVA: 0x00093FD9 File Offset: 0x000921D9
		// (set) Token: 0x06003ED1 RID: 16081 RVA: 0x00093FE1 File Offset: 0x000921E1
		[XmlElement(Order = 1)]
		public CT_SectPr sectPr
		{
			get
			{
				return this.sectPrField;
			}
			set
			{
				this.sectPrField = value;
			}
		}

		// Token: 0x170017B7 RID: 6071
		// (get) Token: 0x06003ED2 RID: 16082 RVA: 0x00093FEA File Offset: 0x000921EA
		// (set) Token: 0x06003ED3 RID: 16083 RVA: 0x00093FF2 File Offset: 0x000921F2
		[XmlElement(Order = 2)]
		public CT_PPrChange pPrChange
		{
			get
			{
				return this.pPrChangeField;
			}
			set
			{
				this.pPrChangeField = value;
			}
		}

		// Token: 0x06003ED4 RID: 16084 RVA: 0x00093FFB File Offset: 0x000921FB
		public CT_ParaRPr AddNewRPr()
		{
			if (this.rPrField == null)
			{
				this.rPrField = new CT_ParaRPr();
			}
			return this.rPrField;
		}

		// Token: 0x06003ED5 RID: 16085 RVA: 0x00094016 File Offset: 0x00092216
		public CT_NumPr AddNewNumPr()
		{
			if (base.numPr == null)
			{
				base.numPr = new CT_NumPr();
			}
			return base.numPr;
		}

		// Token: 0x06003ED6 RID: 16086 RVA: 0x00094031 File Offset: 0x00092231
		public bool IsSetSpacing()
		{
			return base.spacing != null;
		}

		// Token: 0x0400283C RID: 10300
		private CT_ParaRPr rPrField;

		// Token: 0x0400283D RID: 10301
		private CT_SectPr sectPrField;

		// Token: 0x0400283E RID: 10302
		private CT_PPrChange pPrChangeField;
	}
}
