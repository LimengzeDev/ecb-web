using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000646 RID: 1606
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DocRsids
	{
		// Token: 0x060043B3 RID: 17331 RVA: 0x000A1590 File Offset: 0x0009F790
		public static CT_DocRsids Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DocRsids ct_DocRsids = new CT_DocRsids();
			ct_DocRsids.rsid = new List<CT_LongHexNumber>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "rsidRoot")
				{
					ct_DocRsids.rsidRoot = CT_LongHexNumber.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "rsid")
				{
					ct_DocRsids.rsid.Add(CT_LongHexNumber.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_DocRsids;
		}

		// Token: 0x060043B4 RID: 17332 RVA: 0x000A1640 File Offset: 0x0009F840
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.rsidRoot != null)
			{
				this.rsidRoot.Write(sw, "rsidRoot");
			}
			if (this.rsid != null)
			{
				foreach (CT_LongHexNumber ct_LongHexNumber in this.rsid)
				{
					ct_LongHexNumber.Write(sw, "rsid");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019C8 RID: 6600
		// (get) Token: 0x060043B5 RID: 17333 RVA: 0x000A16E8 File Offset: 0x0009F8E8
		// (set) Token: 0x060043B6 RID: 17334 RVA: 0x000A16F0 File Offset: 0x0009F8F0
		[XmlElement(Order = 0)]
		public CT_LongHexNumber rsidRoot
		{
			get
			{
				return this.rsidRootField;
			}
			set
			{
				this.rsidRootField = value;
			}
		}

		// Token: 0x170019C9 RID: 6601
		// (get) Token: 0x060043B7 RID: 17335 RVA: 0x000A16F9 File Offset: 0x0009F8F9
		// (set) Token: 0x060043B8 RID: 17336 RVA: 0x000A1701 File Offset: 0x0009F901
		[XmlElement("rsid", Order = 1)]
		public List<CT_LongHexNumber> rsid
		{
			get
			{
				return this.rsidField;
			}
			set
			{
				this.rsidField = value;
			}
		}

		// Token: 0x04002AD7 RID: 10967
		private CT_LongHexNumber rsidRootField;

		// Token: 0x04002AD8 RID: 10968
		private List<CT_LongHexNumber> rsidField;
	}
}
