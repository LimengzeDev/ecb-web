using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A0 RID: 160
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_DTable
	{
		// Token: 0x060005F7 RID: 1527 RVA: 0x0000DB24 File Offset: 0x0000BD24
		public static CT_DTable Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DTable ct_DTable = new CT_DTable();
			ct_DTable.extLst = new List<CT_Extension>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "showHorzBorder")
				{
					ct_DTable.showHorzBorder = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showVertBorder")
				{
					ct_DTable.showVertBorder = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showOutline")
				{
					ct_DTable.showOutline = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "showKeys")
				{
					ct_DTable.showKeys = CT_Boolean.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DTable.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_DTable.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extLst")
				{
					ct_DTable.extLst.Add(CT_Extension.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DTable;
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x0000DC94 File Offset: 0x0000BE94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.showHorzBorder != null)
			{
				this.showHorzBorder.Write(sw, "showHorzBorder");
			}
			if (this.showVertBorder != null)
			{
				this.showVertBorder.Write(sw, "showVertBorder");
			}
			if (this.showOutline != null)
			{
				this.showOutline.Write(sw, "showOutline");
			}
			if (this.showKeys != null)
			{
				this.showKeys.Write(sw, "showKeys");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			if (this.extLst != null)
			{
				foreach (CT_Extension ct_Extension in this.extLst)
				{
					ct_Extension.Write(sw, "extLst");
				}
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700026A RID: 618
		// (get) Token: 0x060005F9 RID: 1529 RVA: 0x0000DDB8 File Offset: 0x0000BFB8
		// (set) Token: 0x060005FA RID: 1530 RVA: 0x0000DDC0 File Offset: 0x0000BFC0
		[XmlElement(Order = 0)]
		public CT_Boolean showHorzBorder
		{
			get
			{
				return this.showHorzBorderField;
			}
			set
			{
				this.showHorzBorderField = value;
			}
		}

		// Token: 0x1700026B RID: 619
		// (get) Token: 0x060005FB RID: 1531 RVA: 0x0000DDC9 File Offset: 0x0000BFC9
		// (set) Token: 0x060005FC RID: 1532 RVA: 0x0000DDD1 File Offset: 0x0000BFD1
		[XmlElement(Order = 1)]
		public CT_Boolean showVertBorder
		{
			get
			{
				return this.showVertBorderField;
			}
			set
			{
				this.showVertBorderField = value;
			}
		}

		// Token: 0x1700026C RID: 620
		// (get) Token: 0x060005FD RID: 1533 RVA: 0x0000DDDA File Offset: 0x0000BFDA
		// (set) Token: 0x060005FE RID: 1534 RVA: 0x0000DDE2 File Offset: 0x0000BFE2
		[XmlElement(Order = 2)]
		public CT_Boolean showOutline
		{
			get
			{
				return this.showOutlineField;
			}
			set
			{
				this.showOutlineField = value;
			}
		}

		// Token: 0x1700026D RID: 621
		// (get) Token: 0x060005FF RID: 1535 RVA: 0x0000DDEB File Offset: 0x0000BFEB
		// (set) Token: 0x06000600 RID: 1536 RVA: 0x0000DDF3 File Offset: 0x0000BFF3
		[XmlElement(Order = 3)]
		public CT_Boolean showKeys
		{
			get
			{
				return this.showKeysField;
			}
			set
			{
				this.showKeysField = value;
			}
		}

		// Token: 0x1700026E RID: 622
		// (get) Token: 0x06000601 RID: 1537 RVA: 0x0000DDFC File Offset: 0x0000BFFC
		// (set) Token: 0x06000602 RID: 1538 RVA: 0x0000DE04 File Offset: 0x0000C004
		[XmlElement(Order = 4)]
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

		// Token: 0x1700026F RID: 623
		// (get) Token: 0x06000603 RID: 1539 RVA: 0x0000DE0D File Offset: 0x0000C00D
		// (set) Token: 0x06000604 RID: 1540 RVA: 0x0000DE15 File Offset: 0x0000C015
		[XmlElement(Order = 5)]
		public CT_TextBody txPr
		{
			get
			{
				return this.txPrField;
			}
			set
			{
				this.txPrField = value;
			}
		}

		// Token: 0x17000270 RID: 624
		// (get) Token: 0x06000605 RID: 1541 RVA: 0x0000DE1E File Offset: 0x0000C01E
		// (set) Token: 0x06000606 RID: 1542 RVA: 0x0000DE26 File Offset: 0x0000C026
		[XmlElement(Order = 6)]
		public List<CT_Extension> extLst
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

		// Token: 0x04000378 RID: 888
		private CT_Boolean showHorzBorderField;

		// Token: 0x04000379 RID: 889
		private CT_Boolean showVertBorderField;

		// Token: 0x0400037A RID: 890
		private CT_Boolean showOutlineField;

		// Token: 0x0400037B RID: 891
		private CT_Boolean showKeysField;

		// Token: 0x0400037C RID: 892
		private CT_ShapeProperties spPrField;

		// Token: 0x0400037D RID: 893
		private CT_TextBody txPrField;

		// Token: 0x0400037E RID: 894
		private List<CT_Extension> extLstField;
	}
}
