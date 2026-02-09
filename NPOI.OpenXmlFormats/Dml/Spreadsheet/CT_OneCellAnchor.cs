using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200042A RID: 1066
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	public class CT_OneCellAnchor : IEG_Anchor
	{
		// Token: 0x17000F0D RID: 3853
		// (get) Token: 0x060029D6 RID: 10710 RVA: 0x00070464 File Offset: 0x0006E664
		// (set) Token: 0x060029D7 RID: 10711 RVA: 0x0007046C File Offset: 0x0006E66C
		[XmlElement]
		public CT_Marker from
		{
			get
			{
				return this.fromField;
			}
			set
			{
				this.fromField = value;
			}
		}

		// Token: 0x17000F0E RID: 3854
		// (get) Token: 0x060029D8 RID: 10712 RVA: 0x00070475 File Offset: 0x0006E675
		// (set) Token: 0x060029D9 RID: 10713 RVA: 0x0007047D File Offset: 0x0006E67D
		[XmlElement]
		public CT_PositiveSize2D ext
		{
			get
			{
				return this.extField;
			}
			set
			{
				this.extField = value;
			}
		}

		// Token: 0x060029DA RID: 10714 RVA: 0x00070486 File Offset: 0x0006E686
		public CT_AnchorClientData AddNewClientData()
		{
			this.clientDataField = new CT_AnchorClientData();
			return this.clientDataField;
		}

		// Token: 0x17000F0F RID: 3855
		// (get) Token: 0x060029DB RID: 10715 RVA: 0x00070499 File Offset: 0x0006E699
		// (set) Token: 0x060029DC RID: 10716 RVA: 0x000704A1 File Offset: 0x0006E6A1
		[XmlElement]
		public CT_AnchorClientData clientData
		{
			get
			{
				return this.clientDataField;
			}
			set
			{
				this.clientDataField = value;
			}
		}

		// Token: 0x17000F10 RID: 3856
		// (get) Token: 0x060029DD RID: 10717 RVA: 0x000704AA File Offset: 0x0006E6AA
		// (set) Token: 0x060029DE RID: 10718 RVA: 0x000704B2 File Offset: 0x0006E6B2
		public CT_Shape sp
		{
			get
			{
				return this.shapeField;
			}
			set
			{
				this.shapeField = value;
			}
		}

		// Token: 0x17000F11 RID: 3857
		// (get) Token: 0x060029DF RID: 10719 RVA: 0x000704BB File Offset: 0x0006E6BB
		// (set) Token: 0x060029E0 RID: 10720 RVA: 0x000704C3 File Offset: 0x0006E6C3
		public CT_GroupShape groupShape
		{
			get
			{
				return this.groupShapeField;
			}
			set
			{
				this.groupShapeField = value;
			}
		}

		// Token: 0x17000F12 RID: 3858
		// (get) Token: 0x060029E1 RID: 10721 RVA: 0x000704CC File Offset: 0x0006E6CC
		// (set) Token: 0x060029E2 RID: 10722 RVA: 0x000704D4 File Offset: 0x0006E6D4
		public CT_GraphicalObjectFrame graphicFrame
		{
			get
			{
				return this.graphicalObjectField;
			}
			set
			{
				this.graphicalObjectField = value;
			}
		}

		// Token: 0x17000F13 RID: 3859
		// (get) Token: 0x060029E3 RID: 10723 RVA: 0x000704DD File Offset: 0x0006E6DD
		// (set) Token: 0x060029E4 RID: 10724 RVA: 0x000704E5 File Offset: 0x0006E6E5
		public CT_Connector connector
		{
			get
			{
				return this.connectorField;
			}
			set
			{
				this.connectorField = value;
			}
		}

		// Token: 0x17000F14 RID: 3860
		// (get) Token: 0x060029E5 RID: 10725 RVA: 0x000704EE File Offset: 0x0006E6EE
		// (set) Token: 0x060029E6 RID: 10726 RVA: 0x000704F6 File Offset: 0x0006E6F6
		public CT_Picture picture
		{
			get
			{
				return this.pictureField;
			}
			set
			{
				this.pictureField = value;
			}
		}

		// Token: 0x060029E7 RID: 10727 RVA: 0x00070500 File Offset: 0x0006E700
		public void Write(StreamWriter sw)
		{
			sw.Write("<xdr:oneCellAnchor>");
			this.from.Write(sw, "xdr:from");
			this.ext.Write(sw, "xdr:ext");
			if (this.sp != null)
			{
				this.sp.Write(sw, "sp");
			}
			else if (this.connector != null)
			{
				this.connector.Write(sw, "cxnSp");
			}
			else if (this.groupShape != null)
			{
				this.groupShape.Write(sw, "grpSp");
			}
			else if (this.graphicalObjectField != null)
			{
				this.graphicalObjectField.Write(sw, "graphicFrame");
			}
			else if (this.pictureField != null)
			{
				this.picture.Write(sw, "pic");
			}
			if (this.clientData != null)
			{
				this.clientData.Write(sw, "clientData");
			}
			sw.Write("</xdr:oneCellAnchor>");
		}

		// Token: 0x060029E8 RID: 10728 RVA: 0x000705E4 File Offset: 0x0006E7E4
		internal static CT_OneCellAnchor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_OneCellAnchor ct_OneCellAnchor = new CT_OneCellAnchor();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "from")
				{
					ct_OneCellAnchor.from = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ext")
				{
					ct_OneCellAnchor.ext = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp")
				{
					ct_OneCellAnchor.sp = CT_Shape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pic")
				{
					ct_OneCellAnchor.picture = CT_Picture.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cxnSp")
				{
					ct_OneCellAnchor.connector = CT_Connector.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpSp")
				{
					ct_OneCellAnchor.groupShape = CT_GroupShape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphicFrame")
				{
					ct_OneCellAnchor.graphicFrame = CT_GraphicalObjectFrame.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clientData")
				{
					ct_OneCellAnchor.clientData = CT_AnchorClientData.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OneCellAnchor;
		}

		// Token: 0x04001B03 RID: 6915
		private CT_Marker fromField = new CT_Marker();

		// Token: 0x04001B04 RID: 6916
		private CT_PositiveSize2D extField;

		// Token: 0x04001B05 RID: 6917
		private CT_AnchorClientData clientDataField = new CT_AnchorClientData();

		// Token: 0x04001B06 RID: 6918
		private CT_Shape shapeField;

		// Token: 0x04001B07 RID: 6919
		private CT_GroupShape groupShapeField;

		// Token: 0x04001B08 RID: 6920
		private CT_GraphicalObjectFrame graphicalObjectField;

		// Token: 0x04001B09 RID: 6921
		private CT_Connector connectorField;

		// Token: 0x04001B0A RID: 6922
		private CT_Picture pictureField;
	}
}
