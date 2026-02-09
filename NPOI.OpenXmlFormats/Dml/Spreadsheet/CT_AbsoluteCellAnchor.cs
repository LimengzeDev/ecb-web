using System;
using System.IO;
using System.Xml;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200042B RID: 1067
	public class CT_AbsoluteCellAnchor : IEG_Anchor
	{
		// Token: 0x060029EA RID: 10730 RVA: 0x00070784 File Offset: 0x0006E984
		public static CT_AbsoluteCellAnchor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_AbsoluteCellAnchor ct_AbsoluteCellAnchor = new CT_AbsoluteCellAnchor();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pos")
				{
					ct_AbsoluteCellAnchor.pos = CT_Point2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ext")
				{
					ct_AbsoluteCellAnchor.ext = CT_PositiveSize2D.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp")
				{
					ct_AbsoluteCellAnchor.sp = CT_Shape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pic")
				{
					ct_AbsoluteCellAnchor.picture = CT_Picture.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cxnSp")
				{
					ct_AbsoluteCellAnchor.connector = CT_Connector.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpSp")
				{
					ct_AbsoluteCellAnchor.groupShape = CT_GroupShape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphicFrame")
				{
					ct_AbsoluteCellAnchor.graphicFrame = CT_GraphicalObjectFrame.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clientData")
				{
					ct_AbsoluteCellAnchor.clientData = CT_AnchorClientData.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_AbsoluteCellAnchor;
		}

		// Token: 0x17000F15 RID: 3861
		// (get) Token: 0x060029EB RID: 10731 RVA: 0x00070904 File Offset: 0x0006EB04
		// (set) Token: 0x060029EC RID: 10732 RVA: 0x0007090C File Offset: 0x0006EB0C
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

		// Token: 0x060029ED RID: 10733 RVA: 0x00070915 File Offset: 0x0006EB15
		public CT_Point2D AddNewOff()
		{
			this.posField = new CT_Point2D();
			return this.posField;
		}

		// Token: 0x17000F16 RID: 3862
		// (get) Token: 0x060029EE RID: 10734 RVA: 0x00070928 File Offset: 0x0006EB28
		// (set) Token: 0x060029EF RID: 10735 RVA: 0x00070930 File Offset: 0x0006EB30
		public CT_Point2D pos
		{
			get
			{
				return this.posField;
			}
			set
			{
				this.posField = value;
			}
		}

		// Token: 0x17000F17 RID: 3863
		// (get) Token: 0x060029F0 RID: 10736 RVA: 0x00070939 File Offset: 0x0006EB39
		// (set) Token: 0x060029F1 RID: 10737 RVA: 0x00070941 File Offset: 0x0006EB41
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

		// Token: 0x060029F2 RID: 10738 RVA: 0x0007094A File Offset: 0x0006EB4A
		public CT_AnchorClientData AddNewClientData()
		{
			this.clientDataField = new CT_AnchorClientData();
			return this.clientDataField;
		}

		// Token: 0x17000F18 RID: 3864
		// (get) Token: 0x060029F3 RID: 10739 RVA: 0x0007095D File Offset: 0x0006EB5D
		// (set) Token: 0x060029F4 RID: 10740 RVA: 0x00070965 File Offset: 0x0006EB65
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

		// Token: 0x17000F19 RID: 3865
		// (get) Token: 0x060029F5 RID: 10741 RVA: 0x0007096E File Offset: 0x0006EB6E
		// (set) Token: 0x060029F6 RID: 10742 RVA: 0x00070976 File Offset: 0x0006EB76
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

		// Token: 0x17000F1A RID: 3866
		// (get) Token: 0x060029F7 RID: 10743 RVA: 0x0007097F File Offset: 0x0006EB7F
		// (set) Token: 0x060029F8 RID: 10744 RVA: 0x00070987 File Offset: 0x0006EB87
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

		// Token: 0x17000F1B RID: 3867
		// (get) Token: 0x060029F9 RID: 10745 RVA: 0x00070990 File Offset: 0x0006EB90
		// (set) Token: 0x060029FA RID: 10746 RVA: 0x00070998 File Offset: 0x0006EB98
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

		// Token: 0x17000F1C RID: 3868
		// (get) Token: 0x060029FB RID: 10747 RVA: 0x000709A1 File Offset: 0x0006EBA1
		// (set) Token: 0x060029FC RID: 10748 RVA: 0x000709A9 File Offset: 0x0006EBA9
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

		// Token: 0x060029FD RID: 10749 RVA: 0x000709B4 File Offset: 0x0006EBB4
		public void Write(StreamWriter sw)
		{
			sw.Write("<xdr:absCellAnchor>");
			if (this.pos != null)
			{
				this.pos.Write(sw, "pos");
			}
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
			sw.Write("</xdr:oneCellAnchor>");
			if (this.clientData != null)
			{
				this.clientData.Write(sw, "clientData");
			}
			sw.Write("</xdr:absCellAnchor");
		}

		// Token: 0x04001B0B RID: 6923
		private CT_Point2D posField;

		// Token: 0x04001B0C RID: 6924
		private CT_PositiveSize2D extField;

		// Token: 0x04001B0D RID: 6925
		private CT_AnchorClientData clientDataField = new CT_AnchorClientData();

		// Token: 0x04001B0E RID: 6926
		private CT_Shape shapeField;

		// Token: 0x04001B0F RID: 6927
		private CT_GroupShape groupShapeField;

		// Token: 0x04001B10 RID: 6928
		private CT_GraphicalObjectFrame graphicalObjectField;

		// Token: 0x04001B11 RID: 6929
		private CT_Connector connectorField;

		// Token: 0x04001B12 RID: 6930
		private CT_Picture pictureField;
	}
}
