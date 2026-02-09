using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200041D RID: 1053
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_NonVisualGraphicFrameProperties
	{
		// Token: 0x06002933 RID: 10547 RVA: 0x0006ECC0 File Offset: 0x0006CEC0
		public static CT_NonVisualGraphicFrameProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NonVisualGraphicFrameProperties ct_NonVisualGraphicFrameProperties = new CT_NonVisualGraphicFrameProperties();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "graphicFrameLocks")
				{
					ct_NonVisualGraphicFrameProperties.graphicFrameLocks = CT_GraphicalObjectFrameLocking.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_NonVisualGraphicFrameProperties.extLst = CT_OfficeArtExtensionList.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_NonVisualGraphicFrameProperties;
		}

		// Token: 0x06002934 RID: 10548 RVA: 0x0006ED60 File Offset: 0x0006CF60
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.graphicFrameLocks != null)
			{
				this.graphicFrameLocks.Write(sw, "graphicFrameLocks");
			}
			if (this.extLst != null)
			{
				this.extLst.Write(sw, "extLst");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x17000ED8 RID: 3800
		// (get) Token: 0x06002935 RID: 10549 RVA: 0x0006EDCC File Offset: 0x0006CFCC
		// (set) Token: 0x06002936 RID: 10550 RVA: 0x0006EDD4 File Offset: 0x0006CFD4
		[XmlElement(Order = 0)]
		public CT_GraphicalObjectFrameLocking graphicFrameLocks
		{
			get
			{
				return this.graphicFrameLocksField;
			}
			set
			{
				this.graphicFrameLocksField = value;
			}
		}

		// Token: 0x17000ED9 RID: 3801
		// (get) Token: 0x06002937 RID: 10551 RVA: 0x0006EDDD File Offset: 0x0006CFDD
		// (set) Token: 0x06002938 RID: 10552 RVA: 0x0006EDE5 File Offset: 0x0006CFE5
		[XmlElement(Order = 1)]
		public CT_OfficeArtExtensionList extLst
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

		// Token: 0x04001AD0 RID: 6864
		private CT_GraphicalObjectFrameLocking graphicFrameLocksField;

		// Token: 0x04001AD1 RID: 6865
		private CT_OfficeArtExtensionList extLstField;
	}
}
