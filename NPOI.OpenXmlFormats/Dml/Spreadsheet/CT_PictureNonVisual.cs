using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x020003F2 RID: 1010
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_PictureNonVisual
	{
		// Token: 0x0600274E RID: 10062 RVA: 0x0006A980 File Offset: 0x00068B80
		public static CT_PictureNonVisual Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PictureNonVisual ct_PictureNonVisual = new CT_PictureNonVisual();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cNvPr")
				{
					ct_PictureNonVisual.cNvPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvPicPr")
				{
					ct_PictureNonVisual.cNvPicPr = CT_NonVisualPictureProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PictureNonVisual;
		}

		// Token: 0x0600274F RID: 10063 RVA: 0x0006AA20 File Offset: 0x00068C20
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvPicPr != null)
			{
				this.cNvPicPr.Write(sw, "cNvPicPr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06002750 RID: 10064 RVA: 0x0006AA8C File Offset: 0x00068C8C
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPrField = new CT_NonVisualDrawingProps();
			return this.cNvPrField;
		}

		// Token: 0x06002751 RID: 10065 RVA: 0x0006AA9F File Offset: 0x00068C9F
		public CT_NonVisualPictureProperties AddNewCNvPicPr()
		{
			this.cNvPicPrField = new CT_NonVisualPictureProperties();
			return this.cNvPicPrField;
		}

		// Token: 0x17000E1F RID: 3615
		// (get) Token: 0x06002752 RID: 10066 RVA: 0x0006AAB2 File Offset: 0x00068CB2
		// (set) Token: 0x06002753 RID: 10067 RVA: 0x0006AABA File Offset: 0x00068CBA
		[XmlElement]
		public CT_NonVisualDrawingProps cNvPr
		{
			get
			{
				return this.cNvPrField;
			}
			set
			{
				this.cNvPrField = value;
			}
		}

		// Token: 0x17000E20 RID: 3616
		// (get) Token: 0x06002754 RID: 10068 RVA: 0x0006AAC3 File Offset: 0x00068CC3
		// (set) Token: 0x06002755 RID: 10069 RVA: 0x0006AACB File Offset: 0x00068CCB
		[XmlElement]
		public CT_NonVisualPictureProperties cNvPicPr
		{
			get
			{
				return this.cNvPicPrField;
			}
			set
			{
				this.cNvPicPrField = value;
			}
		}

		// Token: 0x04001927 RID: 6439
		private CT_NonVisualDrawingProps cNvPrField = new CT_NonVisualDrawingProps();

		// Token: 0x04001928 RID: 6440
		private CT_NonVisualPictureProperties cNvPicPrField = new CT_NonVisualPictureProperties();
	}
}
