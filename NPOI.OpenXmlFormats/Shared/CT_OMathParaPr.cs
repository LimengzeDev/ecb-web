using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001E7 RID: 487
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMathParaPr
	{
		// Token: 0x060011EB RID: 4587 RVA: 0x00029AAC File Offset: 0x00027CAC
		public static CT_OMathParaPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMathParaPr ct_OMathParaPr = new CT_OMathParaPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "jc")
				{
					ct_OMathParaPr.jc = CT_OMathJc.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OMathParaPr;
		}

		// Token: 0x060011EC RID: 4588 RVA: 0x00029B2C File Offset: 0x00027D2C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.jc != null)
			{
				this.jc.Write(sw, "jc");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x170006AC RID: 1708
		// (get) Token: 0x060011ED RID: 4589 RVA: 0x00029B7F File Offset: 0x00027D7F
		// (set) Token: 0x060011EE RID: 4590 RVA: 0x00029B87 File Offset: 0x00027D87
		[XmlElement(Order = 0)]
		public CT_OMathJc jc
		{
			get
			{
				return this.jcField;
			}
			set
			{
				this.jcField = value;
			}
		}

		// Token: 0x040009ED RID: 2541
		private CT_OMathJc jcField;
	}
}
