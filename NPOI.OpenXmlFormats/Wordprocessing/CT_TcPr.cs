using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000675 RID: 1653
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TcPr : CT_TcPrInner
	{
		// Token: 0x060045DD RID: 17885 RVA: 0x000A9010 File Offset: 0x000A7210
		public new static CT_TcPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TcPr ct_TcPr = new CT_TcPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tcPrChange")
				{
					ct_TcPr.tcPrChange = CT_TcPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellIns")
				{
					ct_TcPr.cellIns = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellDel")
				{
					ct_TcPr.cellDel = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellMerge")
				{
					ct_TcPr.cellMerge = CT_CellMergeTrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_TcPr.cnfStyle = CT_Cnf.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcW")
				{
					ct_TcPr.tcW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gridSpan")
				{
					ct_TcPr.gridSpan = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hMerge")
				{
					ct_TcPr.hMerge = CT_HMerge.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vMerge")
				{
					ct_TcPr.vMerge = CT_VMerge.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcBorders")
				{
					ct_TcPr.tcBorders = CT_TcBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TcPr.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noWrap")
				{
					ct_TcPr.noWrap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcMar")
				{
					ct_TcPr.tcMar = CT_TcMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_TcPr.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcFitText")
				{
					ct_TcPr.tcFitText = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vAlign")
				{
					ct_TcPr.vAlign = CT_VerticalJc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideMark")
				{
					ct_TcPr.hideMark = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TcPr;
		}

		// Token: 0x060045DE RID: 17886 RVA: 0x000A92D8 File Offset: 0x000A74D8
		public CT_TblWidth AddNewTcW()
		{
			base.tcW = new CT_TblWidth();
			return base.tcW;
		}

		// Token: 0x060045DF RID: 17887 RVA: 0x000A92EC File Offset: 0x000A74EC
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tcPrChange != null)
			{
				this.tcPrChange.Write(sw, "tcPrChange");
			}
			if (base.cellIns != null)
			{
				base.cellIns.Write(sw, "cellIns");
			}
			if (base.cellDel != null)
			{
				base.cellDel.Write(sw, "cellDel");
			}
			if (base.cellMerge != null)
			{
				base.cellMerge.Write(sw, "cellMerge");
			}
			if (base.cnfStyle != null)
			{
				base.cnfStyle.Write(sw, "cnfStyle");
			}
			if (base.tcW != null)
			{
				base.tcW.Write(sw, "tcW");
			}
			if (base.gridSpan != null)
			{
				base.gridSpan.Write(sw, "gridSpan");
			}
			if (base.hMerge != null)
			{
				base.hMerge.Write(sw, "hMerge");
			}
			if (base.vMerge != null)
			{
				base.vMerge.Write(sw, "vMerge");
			}
			if (base.tcBorders != null)
			{
				base.tcBorders.Write(sw, "tcBorders");
			}
			if (base.shd != null)
			{
				base.shd.Write(sw, "shd");
			}
			if (base.noWrap != null)
			{
				base.noWrap.Write(sw, "noWrap");
			}
			if (base.tcMar != null)
			{
				base.tcMar.Write(sw, "tcMar");
			}
			if (base.textDirection != null)
			{
				base.textDirection.Write(sw, "textDirection");
			}
			if (base.tcFitText != null)
			{
				base.tcFitText.Write(sw, "tcFitText");
			}
			if (base.vAlign != null)
			{
				base.vAlign.Write(sw, "vAlign");
			}
			if (base.hideMark != null)
			{
				base.hideMark.Write(sw, "hideMark");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A7E RID: 6782
		// (get) Token: 0x060045E1 RID: 17889 RVA: 0x000A94D7 File Offset: 0x000A76D7
		// (set) Token: 0x060045E2 RID: 17890 RVA: 0x000A94DF File Offset: 0x000A76DF
		[XmlElement(Order = 0)]
		public CT_TcPrChange tcPrChange
		{
			get
			{
				return this.tcPrChangeField;
			}
			set
			{
				this.tcPrChangeField = value;
			}
		}

		// Token: 0x04002BEA RID: 11242
		private CT_TcPrChange tcPrChangeField;
	}
}
