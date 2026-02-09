using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001BD RID: 445
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_OMathArgPr
	{
		// Token: 0x06001081 RID: 4225 RVA: 0x00025D18 File Offset: 0x00023F18
		public static CT_OMathArgPr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OMathArgPr ct_OMathArgPr = new CT_OMathArgPr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "argSz")
				{
					ct_OMathArgPr.argSz = CT_Integer2.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_OMathArgPr;
		}

		// Token: 0x06001082 RID: 4226 RVA: 0x00025D98 File Offset: 0x00023F98
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.argSz != null)
			{
				this.argSz.Write(sw, "argSz");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000633 RID: 1587
		// (get) Token: 0x06001084 RID: 4228 RVA: 0x00025DF3 File Offset: 0x00023FF3
		// (set) Token: 0x06001085 RID: 4229 RVA: 0x00025DFB File Offset: 0x00023FFB
		[XmlElement(Order = 0)]
		public CT_Integer2 argSz
		{
			get
			{
				return this.argSzField;
			}
			set
			{
				this.argSzField = value;
			}
		}

		// Token: 0x04000946 RID: 2374
		private CT_Integer2 argSzField;
	}
}
