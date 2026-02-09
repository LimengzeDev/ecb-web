using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A4 RID: 932
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_PPrDefault
	{
		// Token: 0x0600251C RID: 9500 RVA: 0x0006478C File Offset: 0x0006298C
		public static CT_PPrDefault Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PPrDefault ct_PPrDefault = new CT_PPrDefault();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "pPr")
				{
					ct_PPrDefault.pPr = CT_PPr.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_PPrDefault;
		}

		// Token: 0x0600251D RID: 9501 RVA: 0x0006480C File Offset: 0x00062A0C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.pPr != null)
			{
				this.pPr.Write(sw, "pPr");
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D54 RID: 3412
		// (get) Token: 0x0600251E RID: 9502 RVA: 0x0006485F File Offset: 0x00062A5F
		// (set) Token: 0x0600251F RID: 9503 RVA: 0x00064867 File Offset: 0x00062A67
		[XmlElement(Order = 0)]
		public CT_PPr pPr
		{
			get
			{
				return this.pPrField;
			}
			set
			{
				this.pPrField = value;
			}
		}

		// Token: 0x06002520 RID: 9504 RVA: 0x00064870 File Offset: 0x00062A70
		public CT_PPr AddNewPPr()
		{
			this.pPrField = new CT_PPr();
			return this.pPrField;
		}

		// Token: 0x06002521 RID: 9505 RVA: 0x00064883 File Offset: 0x00062A83
		public bool IsSetPPr()
		{
			return this.pPrField != null;
		}

		// Token: 0x04001611 RID: 5649
		private CT_PPr pPrField;
	}
}
