using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000342 RID: 834
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtRow
	{
		// Token: 0x060022C1 RID: 8897 RVA: 0x00059B7C File Offset: 0x00057D7C
		public static CT_SdtRow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtRow ct_SdtRow = new CT_SdtRow();
			ct_SdtRow.sdtEndPr = new List<CT_RPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sdtPr")
				{
					ct_SdtRow.sdtPr = CT_SdtPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtContent")
				{
					ct_SdtRow.sdtContent = CT_SdtContentRow.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtEndPr")
				{
					ct_SdtRow.sdtEndPr.Add(CT_RPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtRow;
		}

		// Token: 0x060022C2 RID: 8898 RVA: 0x00059C4C File Offset: 0x00057E4C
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

		// Token: 0x17000CAA RID: 3242
		// (get) Token: 0x060022C3 RID: 8899 RVA: 0x00059D0C File Offset: 0x00057F0C
		// (set) Token: 0x060022C4 RID: 8900 RVA: 0x00059D14 File Offset: 0x00057F14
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

		// Token: 0x17000CAB RID: 3243
		// (get) Token: 0x060022C5 RID: 8901 RVA: 0x00059D1D File Offset: 0x00057F1D
		// (set) Token: 0x060022C6 RID: 8902 RVA: 0x00059D25 File Offset: 0x00057F25
		[XmlArray(Order = 1)]
		[XmlArrayItem("rPr", IsNullable = false)]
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

		// Token: 0x17000CAC RID: 3244
		// (get) Token: 0x060022C7 RID: 8903 RVA: 0x00059D2E File Offset: 0x00057F2E
		// (set) Token: 0x060022C8 RID: 8904 RVA: 0x00059D36 File Offset: 0x00057F36
		[XmlElement(Order = 2)]
		public CT_SdtContentRow sdtContent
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

		// Token: 0x0400138D RID: 5005
		private CT_SdtPr sdtPrField;

		// Token: 0x0400138E RID: 5006
		private List<CT_RPr> sdtEndPrField;

		// Token: 0x0400138F RID: 5007
		private CT_SdtContentRow sdtContentField;
	}
}
