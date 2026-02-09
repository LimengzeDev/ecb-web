using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200011E RID: 286
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_ShapeNonVisual
	{
		// Token: 0x06000AB8 RID: 2744 RVA: 0x0001922A File Offset: 0x0001742A
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPrField = new CT_NonVisualDrawingProps();
			return this.cNvPrField;
		}

		// Token: 0x06000AB9 RID: 2745 RVA: 0x0001923D File Offset: 0x0001743D
		public CT_NonVisualDrawingShapeProps AddNewCNvSpPr()
		{
			this.cNvSpPrField = new CT_NonVisualDrawingShapeProps();
			return this.cNvSpPrField;
		}

		// Token: 0x17000416 RID: 1046
		// (get) Token: 0x06000ABA RID: 2746 RVA: 0x00019250 File Offset: 0x00017450
		// (set) Token: 0x06000ABB RID: 2747 RVA: 0x00019258 File Offset: 0x00017458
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

		// Token: 0x17000417 RID: 1047
		// (get) Token: 0x06000ABC RID: 2748 RVA: 0x00019261 File Offset: 0x00017461
		// (set) Token: 0x06000ABD RID: 2749 RVA: 0x00019269 File Offset: 0x00017469
		public CT_NonVisualDrawingShapeProps cNvSpPr
		{
			get
			{
				return this.cNvSpPrField;
			}
			set
			{
				this.cNvSpPrField = value;
			}
		}

		// Token: 0x06000ABE RID: 2750 RVA: 0x00019274 File Offset: 0x00017474
		public static CT_ShapeNonVisual Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ShapeNonVisual ct_ShapeNonVisual = new CT_ShapeNonVisual();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cNvPr")
				{
					ct_ShapeNonVisual.cNvPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvSpPr")
				{
					ct_ShapeNonVisual.cNvSpPr = CT_NonVisualDrawingShapeProps.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ShapeNonVisual;
		}

		// Token: 0x06000ABF RID: 2751 RVA: 0x00019314 File Offset: 0x00017514
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvSpPr != null)
			{
				this.cNvSpPr.Write(sw, "cNvSpPr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x0400058D RID: 1421
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x0400058E RID: 1422
		private CT_NonVisualDrawingShapeProps cNvSpPrField;
	}
}
