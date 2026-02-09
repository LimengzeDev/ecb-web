using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BB RID: 443
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Acc
	{
		// Token: 0x06001070 RID: 4208 RVA: 0x00024B44 File Offset: 0x00022D44
		public static CT_Acc Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Acc ct_Acc = new CT_Acc();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "accPr")
				{
					ct_Acc.accPr = CT_AccPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Acc.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Acc;
		}

		// Token: 0x06001071 RID: 4209 RVA: 0x00024BE4 File Offset: 0x00022DE4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.accPr != null)
			{
				this.accPr.Write(sw, "accPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700062D RID: 1581
		// (get) Token: 0x06001072 RID: 4210 RVA: 0x00024C50 File Offset: 0x00022E50
		// (set) Token: 0x06001073 RID: 4211 RVA: 0x00024C58 File Offset: 0x00022E58
		[XmlElement(Order = 0)]
		public CT_AccPr accPr
		{
			get
			{
				return this.accPrField;
			}
			set
			{
				this.accPrField = value;
			}
		}

		// Token: 0x1700062E RID: 1582
		// (get) Token: 0x06001074 RID: 4212 RVA: 0x00024C61 File Offset: 0x00022E61
		// (set) Token: 0x06001075 RID: 4213 RVA: 0x00024C69 File Offset: 0x00022E69
		[XmlElement(Order = 1)]
		public CT_OMathArg e
		{
			get
			{
				return this.eField;
			}
			set
			{
				this.eField = value;
			}
		}

		// Token: 0x04000940 RID: 2368
		private CT_AccPr accPrField;

		// Token: 0x04000941 RID: 2369
		private CT_OMathArg eField;
	}
}
