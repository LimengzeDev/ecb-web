using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x02000423 RID: 1059
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_ConnectorNonVisual
	{
		// Token: 0x17000EFD RID: 3837
		// (get) Token: 0x060029A0 RID: 10656 RVA: 0x0006FC31 File Offset: 0x0006DE31
		// (set) Token: 0x060029A1 RID: 10657 RVA: 0x0006FC39 File Offset: 0x0006DE39
		public CT_NonVisualConnectorProperties cNvCxnSpPr
		{
			get
			{
				return this.cNvCxnSpPrField;
			}
			set
			{
				this.cNvCxnSpPrField = value;
			}
		}

		// Token: 0x060029A2 RID: 10658 RVA: 0x0006FC42 File Offset: 0x0006DE42
		public CT_NonVisualDrawingProps AddNewCNvPr()
		{
			this.cNvPr = new CT_NonVisualDrawingProps();
			return this.cNvPr;
		}

		// Token: 0x060029A3 RID: 10659 RVA: 0x0006FC55 File Offset: 0x0006DE55
		public CT_NonVisualConnectorProperties AddNewCNvCxnSpPr()
		{
			this.cNvCxnSpPr = new CT_NonVisualConnectorProperties();
			return this.cNvCxnSpPr;
		}

		// Token: 0x17000EFE RID: 3838
		// (get) Token: 0x060029A4 RID: 10660 RVA: 0x0006FC68 File Offset: 0x0006DE68
		// (set) Token: 0x060029A5 RID: 10661 RVA: 0x0006FC70 File Offset: 0x0006DE70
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

		// Token: 0x060029A6 RID: 10662 RVA: 0x0006FC7C File Offset: 0x0006DE7C
		public static CT_ConnectorNonVisual Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ConnectorNonVisual ct_ConnectorNonVisual = new CT_ConnectorNonVisual();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "cNvCxnSpPr")
				{
					ct_ConnectorNonVisual.cNvCxnSpPr = CT_NonVisualConnectorProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "cNvPr")
				{
					ct_ConnectorNonVisual.cNvPr = CT_NonVisualDrawingProps.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_ConnectorNonVisual;
		}

		// Token: 0x060029A7 RID: 10663 RVA: 0x0006FD1C File Offset: 0x0006DF1C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			sw.Write(">");
			if (this.cNvPr != null)
			{
				this.cNvPr.Write(sw, "cNvPr");
			}
			if (this.cNvCxnSpPr != null)
			{
				this.cNvCxnSpPr.Write(sw, "cNvCxnSpPr");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x04001AF4 RID: 6900
		private CT_NonVisualDrawingProps cNvPrField;

		// Token: 0x04001AF5 RID: 6901
		private CT_NonVisualConnectorProperties cNvCxnSpPrField;
	}
}
