using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000330 RID: 816
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtCell
	{
		// Token: 0x0600223F RID: 8767 RVA: 0x00055C84 File Offset: 0x00053E84
		public static CT_SdtCell Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtCell ct_SdtCell = new CT_SdtCell();
			ct_SdtCell.sdtEndPr = new List<CT_RPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sdtPr")
				{
					ct_SdtCell.sdtPr = CT_SdtPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtContent")
				{
					ct_SdtCell.sdtContent = CT_SdtContentCell.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtEndPr")
				{
					ct_SdtCell.sdtEndPr.Add(CT_RPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtCell;
		}

		// Token: 0x06002240 RID: 8768 RVA: 0x00055D54 File Offset: 0x00053F54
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

		// Token: 0x17000C8B RID: 3211
		// (get) Token: 0x06002241 RID: 8769 RVA: 0x00055E14 File Offset: 0x00054014
		// (set) Token: 0x06002242 RID: 8770 RVA: 0x00055E1C File Offset: 0x0005401C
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

		// Token: 0x17000C8C RID: 3212
		// (get) Token: 0x06002243 RID: 8771 RVA: 0x00055E25 File Offset: 0x00054025
		// (set) Token: 0x06002244 RID: 8772 RVA: 0x00055E2D File Offset: 0x0005402D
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

		// Token: 0x17000C8D RID: 3213
		// (get) Token: 0x06002245 RID: 8773 RVA: 0x00055E36 File Offset: 0x00054036
		// (set) Token: 0x06002246 RID: 8774 RVA: 0x00055E3E File Offset: 0x0005403E
		[XmlElement(Order = 2)]
		public CT_SdtContentCell sdtContent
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

		// Token: 0x0400130A RID: 4874
		private CT_SdtPr sdtPrField;

		// Token: 0x0400130B RID: 4875
		private List<CT_RPr> sdtEndPrField;

		// Token: 0x0400130C RID: 4876
		private CT_SdtContentCell sdtContentField;
	}
}
