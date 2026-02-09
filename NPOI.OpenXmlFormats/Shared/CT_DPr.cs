using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C5 RID: 453
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_DPr
	{
		// Token: 0x060010C7 RID: 4295 RVA: 0x000268D4 File Offset: 0x00024AD4
		public static CT_DPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DPr ct_DPr = new CT_DPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "begChr")
				{
					ct_DPr.begChr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sepChr")
				{
					ct_DPr.sepChr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "endChr")
				{
					ct_DPr.endChr = CT_Char.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "grow")
				{
					ct_DPr.grow = CT_OnOff.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shp")
				{
					ct_DPr.shp = CT_Shp.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "ctrlPr")
				{
					ct_DPr.ctrlPr = CT_CtrlPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_DPr;
		}

		// Token: 0x060010C8 RID: 4296 RVA: 0x00026A04 File Offset: 0x00024C04
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.begChr != null)
			{
				this.begChr.Write(sw, "begChr");
			}
			if (this.sepChr != null)
			{
				this.sepChr.Write(sw, "sepChr");
			}
			if (this.endChr != null)
			{
				this.endChr.Write(sw, "endChr");
			}
			if (this.grow != null)
			{
				this.grow.Write(sw, "grow");
			}
			if (this.shp != null)
			{
				this.shp.Write(sw, "shp");
			}
			if (this.ctrlPr != null)
			{
				this.ctrlPr.Write(sw, "ctrlPr");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x060010C9 RID: 4297 RVA: 0x00026AD4 File Offset: 0x00024CD4
		// (set) Token: 0x060010CA RID: 4298 RVA: 0x00026ADC File Offset: 0x00024CDC
		[XmlElement(Order = 0)]
		public CT_Char begChr
		{
			get
			{
				return this.begChrField;
			}
			set
			{
				this.begChrField = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x060010CB RID: 4299 RVA: 0x00026AE5 File Offset: 0x00024CE5
		// (set) Token: 0x060010CC RID: 4300 RVA: 0x00026AED File Offset: 0x00024CED
		[XmlElement(Order = 1)]
		public CT_Char sepChr
		{
			get
			{
				return this.sepChrField;
			}
			set
			{
				this.sepChrField = value;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x060010CD RID: 4301 RVA: 0x00026AF6 File Offset: 0x00024CF6
		// (set) Token: 0x060010CE RID: 4302 RVA: 0x00026AFE File Offset: 0x00024CFE
		[XmlElement(Order = 2)]
		public CT_Char endChr
		{
			get
			{
				return this.endChrField;
			}
			set
			{
				this.endChrField = value;
			}
		}

		// Token: 0x1700064E RID: 1614
		// (get) Token: 0x060010CF RID: 4303 RVA: 0x00026B07 File Offset: 0x00024D07
		// (set) Token: 0x060010D0 RID: 4304 RVA: 0x00026B0F File Offset: 0x00024D0F
		[XmlElement(Order = 3)]
		public CT_OnOff grow
		{
			get
			{
				return this.growField;
			}
			set
			{
				this.growField = value;
			}
		}

		// Token: 0x1700064F RID: 1615
		// (get) Token: 0x060010D1 RID: 4305 RVA: 0x00026B18 File Offset: 0x00024D18
		// (set) Token: 0x060010D2 RID: 4306 RVA: 0x00026B20 File Offset: 0x00024D20
		[XmlElement(Order = 4)]
		public CT_Shp shp
		{
			get
			{
				return this.shpField;
			}
			set
			{
				this.shpField = value;
			}
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x060010D3 RID: 4307 RVA: 0x00026B29 File Offset: 0x00024D29
		// (set) Token: 0x060010D4 RID: 4308 RVA: 0x00026B31 File Offset: 0x00024D31
		[XmlElement(Order = 5)]
		public CT_CtrlPr ctrlPr
		{
			get
			{
				return this.ctrlPrField;
			}
			set
			{
				this.ctrlPrField = value;
			}
		}

		// Token: 0x0400098C RID: 2444
		private CT_Char begChrField;

		// Token: 0x0400098D RID: 2445
		private CT_Char sepChrField;

		// Token: 0x0400098E RID: 2446
		private CT_Char endChrField;

		// Token: 0x0400098F RID: 2447
		private CT_OnOff growField;

		// Token: 0x04000990 RID: 2448
		private CT_Shp shpField;

		// Token: 0x04000991 RID: 2449
		private CT_CtrlPr ctrlPrField;
	}
}
