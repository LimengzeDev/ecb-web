using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000BE RID: 190
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_DispUnitsLbl
	{
		// Token: 0x06000728 RID: 1832 RVA: 0x00010BA4 File Offset: 0x0000EDA4
		public static CT_DispUnitsLbl Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DispUnitsLbl ct_DispUnitsLbl = new CT_DispUnitsLbl();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "layout")
				{
					ct_DispUnitsLbl.layout = CT_Layout.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "tx")
				{
					ct_DispUnitsLbl.tx = CT_Tx.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "spPr")
				{
					ct_DispUnitsLbl.spPr = CT_ShapeProperties.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "txPr")
				{
					ct_DispUnitsLbl.txPr = CT_TextBody.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DispUnitsLbl;
		}

		// Token: 0x06000729 RID: 1833 RVA: 0x00010C8C File Offset: 0x0000EE8C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			sw.Write(">");
			if (this.layout != null)
			{
				this.layout.Write(sw, "layout");
			}
			if (this.tx != null)
			{
				this.tx.Write(sw, "tx");
			}
			if (this.spPr != null)
			{
				this.spPr.Write(sw, "spPr");
			}
			if (this.txPr != null)
			{
				this.txPr.Write(sw, "txPr");
			}
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170002D5 RID: 725
		// (get) Token: 0x0600072A RID: 1834 RVA: 0x00010D2A File Offset: 0x0000EF2A
		// (set) Token: 0x0600072B RID: 1835 RVA: 0x00010D32 File Offset: 0x0000EF32
		[XmlElement(Order = 0)]
		public CT_Layout layout
		{
			get
			{
				return this.layoutField;
			}
			set
			{
				this.layoutField = value;
			}
		}

		// Token: 0x170002D6 RID: 726
		// (get) Token: 0x0600072C RID: 1836 RVA: 0x00010D3B File Offset: 0x0000EF3B
		// (set) Token: 0x0600072D RID: 1837 RVA: 0x00010D43 File Offset: 0x0000EF43
		[XmlElement(Order = 1)]
		public CT_Tx tx
		{
			get
			{
				return this.txField;
			}
			set
			{
				this.txField = value;
			}
		}

		// Token: 0x170002D7 RID: 727
		// (get) Token: 0x0600072E RID: 1838 RVA: 0x00010D4C File Offset: 0x0000EF4C
		// (set) Token: 0x0600072F RID: 1839 RVA: 0x00010D54 File Offset: 0x0000EF54
		[XmlElement(Order = 2)]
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

		// Token: 0x170002D8 RID: 728
		// (get) Token: 0x06000730 RID: 1840 RVA: 0x00010D5D File Offset: 0x0000EF5D
		// (set) Token: 0x06000731 RID: 1841 RVA: 0x00010D65 File Offset: 0x0000EF65
		[XmlElement(Order = 3)]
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

		// Token: 0x04000401 RID: 1025
		private CT_Layout layoutField;

		// Token: 0x04000402 RID: 1026
		private CT_Tx txField;

		// Token: 0x04000403 RID: 1027
		private CT_ShapeProperties spPrField;

		// Token: 0x04000404 RID: 1028
		private CT_TextBody txPrField;
	}
}
