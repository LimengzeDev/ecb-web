using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000668 RID: 1640
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TblPr : CT_TblPrBase
	{
		// Token: 0x0600453D RID: 17725 RVA: 0x000A5CD4 File Offset: 0x000A3ED4
		public new static CT_TblPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblPr ct_TblPr = new CT_TblPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tblPrChange")
				{
					ct_TblPr.tblPrChange = CT_TblPrChange.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStyle")
				{
					ct_TblPr.tblStyle = CT_String.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblpPr")
				{
					ct_TblPr.tblpPr = CT_TblPPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblOverlap")
				{
					ct_TblPr.tblOverlap = CT_TblOverlap.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "bidiVisual")
				{
					ct_TblPr.bidiVisual = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStyleRowBandSize")
				{
					ct_TblPr.tblStyleRowBandSize = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblStyleColBandSize")
				{
					ct_TblPr.tblStyleColBandSize = CT_DecimalNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblW")
				{
					ct_TblPr.tblW = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "jc")
				{
					ct_TblPr.jc = CT_Jc.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellSpacing")
				{
					ct_TblPr.tblCellSpacing = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblInd")
				{
					ct_TblPr.tblInd = CT_TblWidth.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblBorders")
				{
					ct_TblPr.tblBorders = CT_TblBorders.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shd")
				{
					ct_TblPr.shd = CT_Shd.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLayout")
				{
					ct_TblPr.tblLayout = CT_TblLayoutType.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblCellMar")
				{
					ct_TblPr.tblCellMar = CT_TblCellMar.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tblLook")
				{
					ct_TblPr.tblLook = CT_ShortHexNumber.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TblPr;
		}

		// Token: 0x0600453E RID: 17726 RVA: 0x000A5F78 File Offset: 0x000A4178
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.tblPrChange != null)
			{
				this.tblPrChange.Write(sw, "tblPrChange");
			}
			if (base.tblStyle != null)
			{
				base.tblStyle.Write(sw, "tblStyle");
			}
			if (base.tblpPr != null)
			{
				base.tblpPr.Write(sw, "tblpPr");
			}
			if (base.tblOverlap != null)
			{
				base.tblOverlap.Write(sw, "tblOverlap");
			}
			if (base.bidiVisual != null)
			{
				base.bidiVisual.Write(sw, "bidiVisual");
			}
			if (base.tblStyleRowBandSize != null)
			{
				base.tblStyleRowBandSize.Write(sw, "tblStyleRowBandSize");
			}
			if (base.tblStyleColBandSize != null)
			{
				base.tblStyleColBandSize.Write(sw, "tblStyleColBandSize");
			}
			if (base.tblW != null)
			{
				base.tblW.Write(sw, "tblW");
			}
			if (base.jc != null)
			{
				base.jc.Write(sw, "jc");
			}
			if (base.tblCellSpacing != null)
			{
				base.tblCellSpacing.Write(sw, "tblCellSpacing");
			}
			if (base.tblInd != null)
			{
				base.tblInd.Write(sw, "tblInd");
			}
			if (base.tblBorders != null)
			{
				base.tblBorders.Write(sw, "tblBorders");
			}
			if (base.shd != null)
			{
				base.shd.Write(sw, "shd");
			}
			if (base.tblLayout != null)
			{
				base.tblLayout.Write(sw, "tblLayout");
			}
			if (base.tblCellMar != null)
			{
				base.tblCellMar.Write(sw, "tblCellMar");
			}
			if (base.tblLook != null)
			{
				base.tblLook.Write(sw, "tblLook");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A52 RID: 6738
		// (get) Token: 0x06004540 RID: 17728 RVA: 0x000A614A File Offset: 0x000A434A
		// (set) Token: 0x06004541 RID: 17729 RVA: 0x000A6152 File Offset: 0x000A4352
		[XmlElement(Order = 0)]
		public CT_TblPrChange tblPrChange
		{
			get
			{
				return this.tblPrChangeField;
			}
			set
			{
				this.tblPrChangeField = value;
			}
		}

		// Token: 0x06004542 RID: 17730 RVA: 0x000A615B File Offset: 0x000A435B
		public CT_TblLayoutType AddNewTblLayout()
		{
			base.tblLayout = new CT_TblLayoutType();
			return base.tblLayout;
		}

		// Token: 0x04002B9C RID: 11164
		private CT_TblPrChange tblPrChangeField;
	}
}
