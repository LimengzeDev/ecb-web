using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200041E RID: 1054
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_GraphicalObjectFrameNonVisual
	{
		// Token: 0x06002939 RID: 10553 RVA: 0x0006EDF0 File Offset: 0x0006CFF0
		public static CT_GraphicalObjectFrameNonVisual Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GraphicalObjectFrameNonVisual ct_GraphicalObjectFrameNonVisual = new CT_GraphicalObjectFrameNonVisual();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cNvPr")
				{
					ct_GraphicalObjectFrameNonVisual.cNvPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvGraphicFramePr")
				{
					ct_GraphicalObjectFrameNonVisual.cNvGraphicFramePr = CT_NonVisualGraphicFrameProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GraphicalObjectFrameNonVisual;
		}

		// Token: 0x0600293A RID: 10554 RVA: 0x0006EE90 File Offset: 0x0006D090
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvGraphicFramePr != null)
			{
				this.cNvGraphicFramePr.Write(sw, "cNvGraphicFramePr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x0600293B RID: 10555 RVA: 0x0006EEFC File Offset: 0x0006D0FC
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPrField = new CT_NonVisualDrawingProps();
			return this.cNvPrField;
		}

		// Token: 0x0600293C RID: 10556 RVA: 0x0006EF0F File Offset: 0x0006D10F
		public CT_NonVisualGraphicFrameProperties AddNewCNvGraphicFramePr()
		{
			this.cNvGraphicFramePrField = new CT_NonVisualGraphicFrameProperties();
			return this.cNvGraphicFramePrField;
		}

		// Token: 0x17000EDA RID: 3802
		// (get) Token: 0x0600293D RID: 10557 RVA: 0x0006EF22 File Offset: 0x0006D122
		// (set) Token: 0x0600293E RID: 10558 RVA: 0x0006EF2A File Offset: 0x0006D12A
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

		// Token: 0x17000EDB RID: 3803
		// (get) Token: 0x0600293F RID: 10559 RVA: 0x0006EF33 File Offset: 0x0006D133
		// (set) Token: 0x06002940 RID: 10560 RVA: 0x0006EF3B File Offset: 0x0006D13B
		public CT_NonVisualGraphicFrameProperties cNvGraphicFramePr
		{
			get
			{
				return this.cNvGraphicFramePrField;
			}
			set
			{
				this.cNvGraphicFramePrField = value;
			}
		}

		// Token: 0x04001AD2 RID: 6866
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04001AD3 RID: 6867
		private CT_NonVisualGraphicFrameProperties cNvGraphicFramePrField;
	}
}
