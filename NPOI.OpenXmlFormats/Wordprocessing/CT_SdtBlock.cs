using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200032E RID: 814
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtBlock
	{
		// Token: 0x0600222A RID: 8746 RVA: 0x00055894 File Offset: 0x00053A94
		public static CT_SdtBlock Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtBlock ct_SdtBlock = new CT_SdtBlock();
			ct_SdtBlock.sdtEndPr = new List<CT_RPr>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "sdtPr")
				{
					ct_SdtBlock.sdtPr = CT_SdtPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtContent")
				{
					ct_SdtBlock.sdtContent = CT_SdtContentBlock.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "sdtEndPr")
				{
					ct_SdtBlock.sdtEndPr.Add(CT_RPr.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_SdtBlock;
		}

		// Token: 0x0600222B RID: 8747 RVA: 0x00055964 File Offset: 0x00053B64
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

		// Token: 0x17000C85 RID: 3205
		// (get) Token: 0x0600222C RID: 8748 RVA: 0x00055A24 File Offset: 0x00053C24
		// (set) Token: 0x0600222D RID: 8749 RVA: 0x00055A2C File Offset: 0x00053C2C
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

		// Token: 0x17000C86 RID: 3206
		// (get) Token: 0x0600222E RID: 8750 RVA: 0x00055A35 File Offset: 0x00053C35
		// (set) Token: 0x0600222F RID: 8751 RVA: 0x00055A3D File Offset: 0x00053C3D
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

		// Token: 0x17000C87 RID: 3207
		// (get) Token: 0x06002230 RID: 8752 RVA: 0x00055A46 File Offset: 0x00053C46
		// (set) Token: 0x06002231 RID: 8753 RVA: 0x00055A4E File Offset: 0x00053C4E
		[XmlElement(Order = 2)]
		public CT_SdtContentBlock sdtContent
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

		// Token: 0x06002232 RID: 8754 RVA: 0x00055A57 File Offset: 0x00053C57
		public CT_SdtPr AddNewSdtPr()
		{
			if (this.sdtPrField == null)
			{
				this.sdtPrField = new CT_SdtPr();
			}
			return this.sdtPrField;
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x00055A74 File Offset: 0x00053C74
		public CT_SdtEndPr AddNewSdtEndPr()
		{
			CT_SdtEndPr ct_SdtEndPr = new CT_SdtEndPr();
			this.sdtEndPrField = ct_SdtEndPr.Items;
			return ct_SdtEndPr;
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x00055A94 File Offset: 0x00053C94
		public CT_SdtContentBlock AddNewSdtContent()
		{
			if (this.sdtContentField == null)
			{
				this.sdtContentField = new CT_SdtContentBlock();
			}
			return this.sdtContentField;
		}

		// Token: 0x04001304 RID: 4868
		private CT_SdtPr sdtPrField;

		// Token: 0x04001305 RID: 4869
		private List<CT_RPr> sdtEndPrField;

		// Token: 0x04001306 RID: 4870
		private CT_SdtContentBlock sdtContentField;
	}
}
