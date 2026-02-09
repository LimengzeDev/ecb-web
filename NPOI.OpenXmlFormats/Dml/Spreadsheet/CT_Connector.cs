using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Spreadsheet
{
	// Token: 0x0200042D RID: 1069
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing")]
	[Serializable]
	public class CT_Connector
	{
		// Token: 0x17000F27 RID: 3879
		// (get) Token: 0x06002A1C RID: 10780 RVA: 0x00070ECC File Offset: 0x0006F0CC
		// (set) Token: 0x06002A1D RID: 10781 RVA: 0x00070ED4 File Offset: 0x0006F0D4
		public CT_ConnectorNonVisual nvCxnSpPr
		{
			get
			{
				return this.nvCxnSpPrField;
			}
			set
			{
				this.nvCxnSpPrField = value;
			}
		}

		// Token: 0x06002A1E RID: 10782 RVA: 0x00070EE0 File Offset: 0x0006F0E0
		public static CT_Connector Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Connector ct_Connector = new CT_Connector();
			ct_Connector.macro = XmlHelper.ReadString(node.Attributes["macro"]);
			ct_Connector.fPublished = XmlHelper.ReadBool(node.Attributes["fPublished"]);
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "nvCxnSpPr")
				{
					ct_Connector.nvCxnSpPr = CT_ConnectorNonVisual.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_Connector.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "style")
				{
					ct_Connector.style = CT_ShapeStyle.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Connector;
		}

		// Token: 0x06002A1F RID: 10783 RVA: 0x00070FD8 File Offset: 0x0006F1D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<xdr:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "macro", this.macro, true);
			XmlHelper.WriteAttribute(sw, "fPublished", this.fPublished, false);
			sw.Write(">");
			if (this.nvCxnSpPr != null)
			{
				this.nvCxnSpPr.Write(sw, "nvCxnSpPr");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.style != null)
			{
				this.style.Write(sw, "style");
			}
			sw.Write(string.Format("</xdr:{0}>", nodeName));
		}

		// Token: 0x06002A20 RID: 10784 RVA: 0x00071081 File Offset: 0x0006F281
		public void Set(CT_Connector obj)
		{
			this.macroField = obj.macro;
			this.fPublishedField = obj.fPublished;
			this.spPrField = obj.spPr;
			this.styleField = obj.style;
			this.nvCxnSpPrField = obj.nvCxnSpPr;
		}

		// Token: 0x06002A21 RID: 10785 RVA: 0x000710BF File Offset: 0x0006F2BF
		public CT_ConnectorNonVisual AddNewNvCxnSpPr()
		{
			this.nvCxnSpPr = new CT_ConnectorNonVisual();
			return this.nvCxnSpPr;
		}

		// Token: 0x06002A22 RID: 10786 RVA: 0x000710D2 File Offset: 0x0006F2D2
		public CT_ShapeProperties AddNewSpPr()
		{
			this.spPrField = new CT_ShapeProperties();
			return this.spPrField;
		}

		// Token: 0x06002A23 RID: 10787 RVA: 0x000710E5 File Offset: 0x0006F2E5
		public CT_ShapeStyle AddNewStyle()
		{
			this.styleField = new CT_ShapeStyle();
			return this.styleField;
		}

		// Token: 0x17000F28 RID: 3880
		// (get) Token: 0x06002A24 RID: 10788 RVA: 0x000710F8 File Offset: 0x0006F2F8
		// (set) Token: 0x06002A25 RID: 10789 RVA: 0x00071100 File Offset: 0x0006F300
		public CT_ShapeProperties spPr
		{
			get
			{
				return this.spPrField;
			}
			set
			{
				this.spPrField = value;
			}
		}

		// Token: 0x17000F29 RID: 3881
		// (get) Token: 0x06002A26 RID: 10790 RVA: 0x00071109 File Offset: 0x0006F309
		// (set) Token: 0x06002A27 RID: 10791 RVA: 0x00071111 File Offset: 0x0006F311
		public CT_ShapeStyle style
		{
			get
			{
				return this.styleField;
			}
			set
			{
				this.styleField = value;
			}
		}

		// Token: 0x17000F2A RID: 3882
		// (get) Token: 0x06002A28 RID: 10792 RVA: 0x0007111A File Offset: 0x0006F31A
		// (set) Token: 0x06002A29 RID: 10793 RVA: 0x00071122 File Offset: 0x0006F322
		[XmlAttribute]
		public string macro
		{
			get
			{
				return this.macroField;
			}
			set
			{
				this.macroField = value;
			}
		}

		// Token: 0x17000F2B RID: 3883
		// (get) Token: 0x06002A2A RID: 10794 RVA: 0x0007112B File Offset: 0x0006F32B
		// (set) Token: 0x06002A2B RID: 10795 RVA: 0x00071133 File Offset: 0x0006F333
		[XmlAttribute]
		public bool fPublished
		{
			get
			{
				return this.fPublishedField;
			}
			set
			{
				this.fPublishedField = value;
			}
		}

		// Token: 0x04001B1D RID: 6941
		private string macroField;

		// Token: 0x04001B1E RID: 6942
		private bool fPublishedField;

		// Token: 0x04001B1F RID: 6943
		private CT_ShapeProperties spPrField;

		// Token: 0x04001B20 RID: 6944
		private CT_ShapeStyle styleField;

		// Token: 0x04001B21 RID: 6945
		private CT_ConnectorNonVisual nvCxnSpPrField;
	}
}
