using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000121 RID: 289
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_GroupShapeNonVisual
	{
		// Token: 0x06000AD7 RID: 2775 RVA: 0x000196AC File Offset: 0x000178AC
		public static CT_GroupShapeNonVisual Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupShapeNonVisual ct_GroupShapeNonVisual = new CT_GroupShapeNonVisual();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cNvPr")
				{
					ct_GroupShapeNonVisual.cNvPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvGrpSpPr")
				{
					ct_GroupShapeNonVisual.cNvGrpSpPr = CT_NonVisualGroupDrawingShapeProps.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupShapeNonVisual;
		}

		// Token: 0x06000AD8 RID: 2776 RVA: 0x0001974C File Offset: 0x0001794C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvGrpSpPr != null)
			{
				this.cNvGrpSpPr.Write(sw, "cNvGrpSpPr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06000AD9 RID: 2777 RVA: 0x000197B8 File Offset: 0x000179B8
		public CT_NonVisualGroupDrawingShapeProps AddNewCNvGrpSpPr()
		{
			this.cNvGrpSpPrField = new CT_NonVisualGroupDrawingShapeProps();
			return this.cNvGrpSpPrField;
		}

		// Token: 0x06000ADA RID: 2778 RVA: 0x000197CB File Offset: 0x000179CB
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPrField = new CT_NonVisualDrawingProps();
			return this.cNvPrField;
		}

		// Token: 0x1700041D RID: 1053
		// (get) Token: 0x06000ADB RID: 2779 RVA: 0x000197DE File Offset: 0x000179DE
		// (set) Token: 0x06000ADC RID: 2780 RVA: 0x000197E6 File Offset: 0x000179E6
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

		// Token: 0x1700041E RID: 1054
		// (get) Token: 0x06000ADD RID: 2781 RVA: 0x000197EF File Offset: 0x000179EF
		// (set) Token: 0x06000ADE RID: 2782 RVA: 0x000197F7 File Offset: 0x000179F7
		public CT_NonVisualGroupDrawingShapeProps cNvGrpSpPr
		{
			get
			{
				return this.cNvGrpSpPrField;
			}
			set
			{
				this.cNvGrpSpPrField = value;
			}
		}

		// Token: 0x04000597 RID: 1431
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04000598 RID: 1432
		private CT_NonVisualGroupDrawingShapeProps cNvGrpSpPrField;
	}
}
