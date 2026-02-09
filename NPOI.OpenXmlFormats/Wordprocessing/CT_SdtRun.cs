using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032F RID: 815
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtRun
	{
		// Token: 0x06002236 RID: 8758 RVA: 0x00055AB8 File Offset: 0x00053CB8
		public static CT_SdtRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtRun ct_SdtRun = new CT_SdtRun();
			ct_SdtRun.sdtEndPr = new List<CT_RPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sdtPr")
				{
					ct_SdtRun.sdtPr = CT_SdtPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtContent")
				{
					ct_SdtRun.sdtContent = CT_SdtContentRun.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtEndPr")
				{
					ct_SdtRun.sdtEndPr.Add(CT_RPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtRun;
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x00055B88 File Offset: 0x00053D88
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			sw.Write(">");
			if (this.sdtPr != null)
			{
				this.sdtPr.Write(sw, "sdtPr");
			}
			if (this.sdtContent != null)
			{
				this.sdtContent.Write(sw, "sdtContent");
			}
			if (this.sdtEndPr != null)
			{
				foreach (CT_RPr ct_RPr in this.sdtEndPr)
				{
					ct_RPr.Write(sw, "sdtEndPr");
				}
			}
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C88 RID: 3208
		// (get) Token: 0x06002238 RID: 8760 RVA: 0x00055C48 File Offset: 0x00053E48
		// (set) Token: 0x06002239 RID: 8761 RVA: 0x00055C50 File Offset: 0x00053E50
		[XmlElement(Order = 0)]
		public CT_SdtPr sdtPr
		{
			get
			{
				return this.sdtPrField;
			}
			set
			{
				this.sdtPrField = value;
			}
		}

		// Token: 0x17000C89 RID: 3209
		// (get) Token: 0x0600223A RID: 8762 RVA: 0x00055C59 File Offset: 0x00053E59
		// (set) Token: 0x0600223B RID: 8763 RVA: 0x00055C61 File Offset: 0x00053E61
		[XmlArrayItem("rPr", IsNullable = false)]
		[XmlArray(Order = 1)]
		public List<CT_RPr> sdtEndPr
		{
			get
			{
				return this.sdtEndPrField;
			}
			set
			{
				this.sdtEndPrField = value;
			}
		}

		// Token: 0x17000C8A RID: 3210
		// (get) Token: 0x0600223C RID: 8764 RVA: 0x00055C6A File Offset: 0x00053E6A
		// (set) Token: 0x0600223D RID: 8765 RVA: 0x00055C72 File Offset: 0x00053E72
		[XmlElement(Order = 2)]
		public CT_SdtContentRun sdtContent
		{
			get
			{
				return this.sdtContentField;
			}
			set
			{
				this.sdtContentField = value;
			}
		}

		// Token: 0x04001307 RID: 4871
		private CT_SdtPr sdtPrField;

		// Token: 0x04001308 RID: 4872
		private List<CT_RPr> sdtEndPrField;

		// Token: 0x04001309 RID: 4873
		private CT_SdtContentRun sdtContentField;
	}
}
