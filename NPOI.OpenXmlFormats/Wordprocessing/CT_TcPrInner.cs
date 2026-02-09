using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000670 RID: 1648
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlInclude(typeof(CT_TcPr))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TcPrInner : CT_TcPrBase
	{
		// Token: 0x060045AC RID: 17836 RVA: 0x000A84A4 File Offset: 0x000A66A4
		public static CT_TcPrInner Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TcPrInner ct_TcPrInner = new CT_TcPrInner();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cellIns")
				{
					ct_TcPrInner.cellIns = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellDel")
				{
					ct_TcPrInner.cellDel = CT_TrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cellMerge")
				{
					ct_TcPrInner.cellMerge = CT_CellMergeTrackChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cnfStyle")
				{
					ct_TcPrInner.cnfStyle = CT_Cnf.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcW")
				{
					ct_TcPrInner.tcW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "gridSpan")
				{
					ct_TcPrInner.gridSpan = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hMerge")
				{
					ct_TcPrInner.hMerge = CT_HMerge.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vMerge")
				{
					ct_TcPrInner.vMerge = CT_VMerge.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcBorders")
				{
					ct_TcPrInner.tcBorders = CT_TcBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TcPrInner.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "noWrap")
				{
					ct_TcPrInner.noWrap = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcMar")
				{
					ct_TcPrInner.tcMar = CT_TcMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "textDirection")
				{
					ct_TcPrInner.textDirection = CT_TextDirection.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tcFitText")
				{
					ct_TcPrInner.tcFitText = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "vAlign")
				{
					ct_TcPrInner.vAlign = CT_VerticalJc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "hideMark")
				{
					ct_TcPrInner.hideMark = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TcPrInner;
		}

		// Token: 0x060045AD RID: 17837 RVA: 0x000A8748 File Offset: 0x000A6948
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.cellIns != null)
			{
				this.cellIns.Write(sw, "cellIns");
			}
			if (this.cellDel != null)
			{
				this.cellDel.Write(sw, "cellDel");
			}
			if (this.cellMerge != null)
			{
				this.cellMerge.Write(sw, "cellMerge");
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

		// Token: 0x17001A6B RID: 6763
		// (get) Token: 0x060045AE RID: 17838 RVA: 0x000A8912 File Offset: 0x000A6B12
		// (set) Token: 0x060045AF RID: 17839 RVA: 0x000A891A File Offset: 0x000A6B1A
		[XmlElement(Order = 0)]
		public CT_TrackChange cellIns
		{
			get
			{
				return this.cellInsField;
			}
			set
			{
				this.cellInsField = value;
			}
		}

		// Token: 0x17001A6C RID: 6764
		// (get) Token: 0x060045B0 RID: 17840 RVA: 0x000A8923 File Offset: 0x000A6B23
		// (set) Token: 0x060045B1 RID: 17841 RVA: 0x000A892B File Offset: 0x000A6B2B
		[XmlElement(Order = 1)]
		public CT_TrackChange cellDel
		{
			get
			{
				return this.cellDelField;
			}
			set
			{
				this.cellDelField = value;
			}
		}

		// Token: 0x17001A6D RID: 6765
		// (get) Token: 0x060045B2 RID: 17842 RVA: 0x000A8934 File Offset: 0x000A6B34
		// (set) Token: 0x060045B3 RID: 17843 RVA: 0x000A893C File Offset: 0x000A6B3C
		[XmlElement(Order = 2)]
		public CT_CellMergeTrackChange cellMerge
		{
			get
			{
				return this.cellMergeField;
			}
			set
			{
				this.cellMergeField = value;
			}
		}

		// Token: 0x04002BD4 RID: 11220
		private CT_TrackChange cellInsField;

		// Token: 0x04002BD5 RID: 11221
		private CT_TrackChange cellDelField;

		// Token: 0x04002BD6 RID: 11222
		private CT_CellMergeTrackChange cellMergeField;
	}
}
