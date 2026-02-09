using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000120 RID: 288
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_GroupShape
	{
		// Token: 0x06000ACA RID: 2762 RVA: 0x000194FD File Offset: 0x000176FD
		public void Set(CT_GroupShape groupShape)
		{
			this.grpSpPrField = groupShape.grpSpPr;
			this.nvGrpSpPrField = groupShape.nvGrpSpPr;
		}

		// Token: 0x06000ACB RID: 2763 RVA: 0x00019517 File Offset: 0x00017717
		public CT_GroupShapeProperties AddNewGrpSpPr()
		{
			this.grpSpPrField = new CT_GroupShapeProperties();
			return this.grpSpPrField;
		}

		// Token: 0x06000ACC RID: 2764 RVA: 0x0001952A File Offset: 0x0001772A
		public CT_GroupShapeNonVisual AddNewNvGrpSpPr()
		{
			this.nvGrpSpPrField = new CT_GroupShapeNonVisual();
			return this.nvGrpSpPrField;
		}

		// Token: 0x06000ACD RID: 2765 RVA: 0x0001953D File Offset: 0x0001773D
		public CT_Connector AddNewCxnSp()
		{
			this.connectorField = new CT_Connector();
			return this.connectorField;
		}

		// Token: 0x06000ACE RID: 2766 RVA: 0x00019550 File Offset: 0x00017750
		public CT_Shape AddNewSp()
		{
			this.shapeField = new CT_Shape();
			return this.shapeField;
		}

		// Token: 0x06000ACF RID: 2767 RVA: 0x00019563 File Offset: 0x00017763
		public CT_Picture AddNewPic()
		{
			this.pictureField = new CT_Picture();
			return this.pictureField;
		}

		// Token: 0x1700041B RID: 1051
		// (get) Token: 0x06000AD0 RID: 2768 RVA: 0x00019576 File Offset: 0x00017776
		// (set) Token: 0x06000AD1 RID: 2769 RVA: 0x0001957E File Offset: 0x0001777E
		public CT_GroupShapeNonVisual nvGrpSpPr
		{
			get
			{
				return this.nvGrpSpPrField;
			}
			set
			{
				this.nvGrpSpPrField = value;
			}
		}

		// Token: 0x1700041C RID: 1052
		// (get) Token: 0x06000AD2 RID: 2770 RVA: 0x00019587 File Offset: 0x00017787
		// (set) Token: 0x06000AD3 RID: 2771 RVA: 0x0001958F File Offset: 0x0001778F
		public CT_GroupShapeProperties grpSpPr
		{
			get
			{
				return this.grpSpPrField;
			}
			set
			{
				this.grpSpPrField = value;
			}
		}

		// Token: 0x06000AD4 RID: 2772 RVA: 0x00019598 File Offset: 0x00017798
		public static CT_GroupShape Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupShape ct_GroupShape = new CT_GroupShape();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nvGrpSpPr")
				{
					ct_GroupShape.nvGrpSpPr = CT_GroupShapeNonVisual.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grpSpPr")
				{
					ct_GroupShape.grpSpPr = CT_GroupShapeProperties.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupShape;
		}

		// Token: 0x06000AD5 RID: 2773 RVA: 0x00019638 File Offset: 0x00017838
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.nvGrpSpPr != null)
			{
				this.nvGrpSpPr.Write(sw, "nvGrpSpPr");
			}
			if (this.grpSpPr != null)
			{
				this.grpSpPr.Write(sw, "grpSpPr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x04000592 RID: 1426
		private CT_GroupShapeProperties grpSpPrField;

		// Token: 0x04000593 RID: 1427
		private CT_GroupShapeNonVisual nvGrpSpPrField;

		// Token: 0x04000594 RID: 1428
		private CT_Connector connectorField;

		// Token: 0x04000595 RID: 1429
		private CT_Picture pictureField;

		// Token: 0x04000596 RID: 1430
		private CT_Shape shapeField;
	}
}
