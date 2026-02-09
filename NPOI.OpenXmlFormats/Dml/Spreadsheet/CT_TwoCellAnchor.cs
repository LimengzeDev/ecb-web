using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200042C RID: 1068
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_TwoCellAnchor : IEG_Anchor
	{
		// Token: 0x060029FF RID: 10751 RVA: 0x00070AAC File Offset: 0x0006ECAC
		public CT_TwoCellAnchor()
		{
			this.clientDataField = new CT_AnchorClientData();
		}

		// Token: 0x06002A00 RID: 10752 RVA: 0x00070AD5 File Offset: 0x0006ECD5
		public CT_Shape AddNewSp()
		{
			this.shapeField = new CT_Shape();
			return this.shapeField;
		}

		// Token: 0x06002A01 RID: 10753 RVA: 0x00070AE8 File Offset: 0x0006ECE8
		public CT_GroupShape AddNewGrpSp()
		{
			this.groupShapeField = new CT_GroupShape();
			return this.groupShapeField;
		}

		// Token: 0x06002A02 RID: 10754 RVA: 0x00070AFB File Offset: 0x0006ECFB
		public CT_GraphicalObjectFrame AddNewGraphicFrame()
		{
			this.graphicalObjectField = new CT_GraphicalObjectFrame();
			return this.graphicalObjectField;
		}

		// Token: 0x06002A03 RID: 10755 RVA: 0x00070B0E File Offset: 0x0006ED0E
		public CT_Connector AddNewCxnSp()
		{
			this.connectorField = new CT_Connector();
			return this.connectorField;
		}

		// Token: 0x06002A04 RID: 10756 RVA: 0x00070B21 File Offset: 0x0006ED21
		public CT_Picture AddNewPic()
		{
			this.pictureField = new CT_Picture();
			return this.pictureField;
		}

		// Token: 0x06002A05 RID: 10757 RVA: 0x00070B34 File Offset: 0x0006ED34
		public CT_AnchorClientData AddNewClientData()
		{
			this.clientDataField = new CT_AnchorClientData();
			return this.clientDataField;
		}

		// Token: 0x17000F1D RID: 3869
		// (get) Token: 0x06002A06 RID: 10758 RVA: 0x00070B47 File Offset: 0x0006ED47
		// (set) Token: 0x06002A07 RID: 10759 RVA: 0x00070B4F File Offset: 0x0006ED4F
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

		// Token: 0x17000F1E RID: 3870
		// (get) Token: 0x06002A08 RID: 10760 RVA: 0x00070B58 File Offset: 0x0006ED58
		// (set) Token: 0x06002A09 RID: 10761 RVA: 0x00070B60 File Offset: 0x0006ED60
		[XmlAttribute]
		public ST_EditAs editAs
		{
			get
			{
				return this.editAsField;
			}
			set
			{
				this.editAsField = value;
			}
		}

		// Token: 0x17000F1F RID: 3871
		// (get) Token: 0x06002A0A RID: 10762 RVA: 0x00070B69 File Offset: 0x0006ED69
		// (set) Token: 0x06002A0B RID: 10763 RVA: 0x00070B71 File Offset: 0x0006ED71
		[XmlIgnore]
		public bool editAsSpecified
		{
			get
			{
				return this.editAsSpecifiedField;
			}
			set
			{
				this.editAsSpecifiedField = value;
			}
		}

		// Token: 0x17000F20 RID: 3872
		// (get) Token: 0x06002A0C RID: 10764 RVA: 0x00070B7A File Offset: 0x0006ED7A
		// (set) Token: 0x06002A0D RID: 10765 RVA: 0x00070B82 File Offset: 0x0006ED82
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

		// Token: 0x17000F21 RID: 3873
		// (get) Token: 0x06002A0E RID: 10766 RVA: 0x00070B8B File Offset: 0x0006ED8B
		// (set) Token: 0x06002A0F RID: 10767 RVA: 0x00070B93 File Offset: 0x0006ED93
		[XmlElement]
		public CT_Marker to
		{
			get
			{
				return this.toField;
			}
			set
			{
				this.toField = value;
			}
		}

		// Token: 0x17000F22 RID: 3874
		// (get) Token: 0x06002A10 RID: 10768 RVA: 0x00070B9C File Offset: 0x0006ED9C
		// (set) Token: 0x06002A11 RID: 10769 RVA: 0x00070BA4 File Offset: 0x0006EDA4
		[XmlElement]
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

		// Token: 0x17000F23 RID: 3875
		// (get) Token: 0x06002A12 RID: 10770 RVA: 0x00070BAD File Offset: 0x0006EDAD
		// (set) Token: 0x06002A13 RID: 10771 RVA: 0x00070BB5 File Offset: 0x0006EDB5
		[XmlElement]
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

		// Token: 0x17000F24 RID: 3876
		// (get) Token: 0x06002A14 RID: 10772 RVA: 0x00070BBE File Offset: 0x0006EDBE
		// (set) Token: 0x06002A15 RID: 10773 RVA: 0x00070BC6 File Offset: 0x0006EDC6
		[XmlElement]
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

		// Token: 0x17000F25 RID: 3877
		// (get) Token: 0x06002A16 RID: 10774 RVA: 0x00070BCF File Offset: 0x0006EDCF
		// (set) Token: 0x06002A17 RID: 10775 RVA: 0x00070BD7 File Offset: 0x0006EDD7
		[XmlElement]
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

		// Token: 0x17000F26 RID: 3878
		// (get) Token: 0x06002A18 RID: 10776 RVA: 0x00070BE0 File Offset: 0x0006EDE0
		// (set) Token: 0x06002A19 RID: 10777 RVA: 0x00070BE8 File Offset: 0x0006EDE8
		[XmlElement("pic")]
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

		// Token: 0x06002A1A RID: 10778 RVA: 0x00070BF4 File Offset: 0x0006EDF4
		public void Write(StreamWriter sw)
		{
			sw.Write("<xdr:twoCellAnchor");
			if (this.editAsField != ST_EditAs.NONE)
			{
				sw.Write(string.Format(" editAs=\"{0}\"", this.editAsField.ToString()));
			}
			sw.Write(">");
			this.from.Write(sw, "xdr:from");
			this.to.Write(sw, "xdr:to");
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
			sw.Write("</xdr:twoCellAnchor>");
		}

		// Token: 0x06002A1B RID: 10779 RVA: 0x00070D0C File Offset: 0x0006EF0C
		internal static CT_TwoCellAnchor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			CT_TwoCellAnchor ct_TwoCellAnchor = new CT_TwoCellAnchor();
			if (node.Attributes["editAs"] != null)
			{
				ct_TwoCellAnchor.editAs = (ST_EditAs)Enum.Parse(typeof(ST_EditAs), node.Attributes["editAs"].Value);
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "from")
				{
					ct_TwoCellAnchor.from = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "to")
				{
					ct_TwoCellAnchor.to = CT_Marker.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sp")
				{
					ct_TwoCellAnchor.sp = CT_Shape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "pic")
				{
					ct_TwoCellAnchor.picture = CT_Picture.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cxnSp")
				{
					ct_TwoCellAnchor.connector = CT_Connector.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpSp")
				{
					ct_TwoCellAnchor.groupShape = CT_GroupShape.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "graphicFrame")
				{
					ct_TwoCellAnchor.graphicFrame = CT_GraphicalObjectFrame.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "clientData")
				{
					ct_TwoCellAnchor.clientData = CT_AnchorClientData.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_TwoCellAnchor;
		}

		// Token: 0x04001B13 RID: 6931
		private CT_Marker fromField = new CT_Marker();

		// Token: 0x04001B14 RID: 6932
		private CT_Marker toField = new CT_Marker();

		// Token: 0x04001B15 RID: 6933
		private CT_Shape shapeField;

		// Token: 0x04001B16 RID: 6934
		private CT_GroupShape groupShapeField;

		// Token: 0x04001B17 RID: 6935
		private CT_GraphicalObjectFrame graphicalObjectField;

		// Token: 0x04001B18 RID: 6936
		private CT_Connector connectorField;

		// Token: 0x04001B19 RID: 6937
		private CT_Picture pictureField;

		// Token: 0x04001B1A RID: 6938
		private CT_AnchorClientData clientDataField;

		// Token: 0x04001B1B RID: 6939
		private ST_EditAs editAsField;

		// Token: 0x04001B1C RID: 6940
		private bool editAsSpecifiedField;
	}
}
