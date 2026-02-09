using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A9 RID: 169
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Title
	{
		// Token: 0x0600065A RID: 1626 RVA: 0x0000EB14 File Offset: 0x0000CD14
		public static CT_Title Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Title ct_Title = new CT_Title();
			ct_Title.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "tx")
				{
					ct_Title.tx = CT_Tx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "layout")
				{
					ct_Title.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "overlay")
				{
					ct_Title.overlay = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Title.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_Title.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_Title.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Title;
		}

		// Token: 0x0600065B RID: 1627 RVA: 0x0000EC54 File Offset: 0x0000CE54
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.tx != null)
			{
				this.tx.Write(sw, "tx");
			}
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.overlay != null)
			{
				this.overlay.Write(sw, "overlay");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700028D RID: 653
		// (get) Token: 0x0600065C RID: 1628 RVA: 0x0000ED60 File Offset: 0x0000CF60
		// (set) Token: 0x0600065D RID: 1629 RVA: 0x0000ED68 File Offset: 0x0000CF68
		[XmlElement(Order = 0)]
		public CT_Tx tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x1700028E RID: 654
		// (get) Token: 0x0600065E RID: 1630 RVA: 0x0000ED71 File Offset: 0x0000CF71
		// (set) Token: 0x0600065F RID: 1631 RVA: 0x0000ED79 File Offset: 0x0000CF79
		[XmlElement(Order = 1)]
		public CT_Layout layout
		{
			get
			{
				return this.layoutField;
			}
			set
			{
				this.layoutField = value;
			}
		}

		// Token: 0x1700028F RID: 655
		// (get) Token: 0x06000660 RID: 1632 RVA: 0x0000ED82 File Offset: 0x0000CF82
		// (set) Token: 0x06000661 RID: 1633 RVA: 0x0000ED8A File Offset: 0x0000CF8A
		[XmlElement(Order = 2)]
		public CT_Boolean overlay
		{
			get
			{
				return this.overlayField;
			}
			set
			{
				this.overlayField = value;
			}
		}

		// Token: 0x17000290 RID: 656
		// (get) Token: 0x06000662 RID: 1634 RVA: 0x0000ED93 File Offset: 0x0000CF93
		// (set) Token: 0x06000663 RID: 1635 RVA: 0x0000ED9B File Offset: 0x0000CF9B
		[XmlElement(Order = 3)]
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000291 RID: 657
		// (get) Token: 0x06000664 RID: 1636 RVA: 0x0000EDA4 File Offset: 0x0000CFA4
		// (set) Token: 0x06000665 RID: 1637 RVA: 0x0000EDAC File Offset: 0x0000CFAC
		[XmlElement(Order = 4)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x17000292 RID: 658
		// (get) Token: 0x06000666 RID: 1638 RVA: 0x0000EDB5 File Offset: 0x0000CFB5
		// (set) Token: 0x06000667 RID: 1639 RVA: 0x0000EDBD File Offset: 0x0000CFBD
		[XmlElement(Order = 5)]
		public List<CT_Extension> extLst
		{
			get
			{
				return this.extLstField;
			}
			set
			{
				this.extLstField = value;
			}
		}

		// Token: 0x040003A3 RID: 931
		private CT_Tx txField;

		// Token: 0x040003A4 RID: 932
		private CT_Layout layoutField;

		// Token: 0x040003A5 RID: 933
		private CT_Boolean overlayField;

		// Token: 0x040003A6 RID: 934
		private CT_ShapeProperties spPrField;

		// Token: 0x040003A7 RID: 935
		private CT_TextBody txPrField;

		// Token: 0x040003A8 RID: 936
		private List<CT_Extension> extLstField;
	}
}
