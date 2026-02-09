using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000263 RID: 611
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_RElt
	{
		// Token: 0x060019CB RID: 6603 RVA: 0x0003DD2C File Offset: 0x0003BF2C
		public static CT_RElt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RElt ct_RElt = new CT_RElt();
			XmlNode xmlNode = node.SelectSingleNode("d:t", namespaceManager);
			if (xmlNode != null)
			{
				ct_RElt.t = xmlNode.InnerText.Replace("\r", "");
			}
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode2 = (XmlNode)obj;
				if (xmlNode2.LocalName == "rPr")
				{
					ct_RElt.rPr = CT_RPrElt.Parse(xmlNode2, namespaceManager);
				}
			}
			return ct_RElt;
		}

		// Token: 0x060019CC RID: 6604 RVA: 0x0003DDD8 File Offset: 0x0003BFD8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}>", nodeName));
			if (this.rPr != null)
			{
				this.rPr.Write(sw, "rPr");
			}
			if (this.t != null)
			{
				sw.Write(string.Format("<t xml:space=\"preserve\">{0}</t>", XmlHelper.ExcelEncodeString(XmlHelper.EncodeXml(this.t))));
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x060019CD RID: 6605 RVA: 0x0003DE48 File Offset: 0x0003C048
		public CT_RPrElt AddNewRPr()
		{
			this.rPrField = new CT_RPrElt();
			return this.rPrField;
		}

		// Token: 0x170009D3 RID: 2515
		// (get) Token: 0x060019CE RID: 6606 RVA: 0x0003DE5B File Offset: 0x0003C05B
		// (set) Token: 0x060019CF RID: 6607 RVA: 0x0003DE63 File Offset: 0x0003C063
		[XmlElement("rPr")]
		public CT_RPrElt rPr
		{
			get
			{
				return this.rPrField;
			}
			set
			{
				this.rPrField = value;
			}
		}

		// Token: 0x170009D4 RID: 2516
		// (get) Token: 0x060019D0 RID: 6608 RVA: 0x0003DE6C File Offset: 0x0003C06C
		// (set) Token: 0x060019D1 RID: 6609 RVA: 0x0003DE74 File Offset: 0x0003C074
		[XmlElement("t")]
		public string t
		{
			get
			{
				return this.tField;
			}
			set
			{
				this.tField = value;
			}
		}

		// Token: 0x04000DF2 RID: 3570
		private CT_RPrElt rPrField;

		// Token: 0x04000DF3 RID: 3571
		private string tField = string.Empty;
	}
}
