using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D0 RID: 464
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_LimLow
	{
		// Token: 0x06001128 RID: 4392 RVA: 0x000279D4 File Offset: 0x00025BD4
		public static CT_LimLow Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LimLow ct_LimLow = new CT_LimLow();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "limLowPr")
				{
					ct_LimLow.limLowPr = CT_LimLowPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_LimLow.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "lim")
				{
					ct_LimLow.lim = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_LimLow;
		}

		// Token: 0x06001129 RID: 4393 RVA: 0x00027A94 File Offset: 0x00025C94
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.limLowPr != null)
			{
				this.limLowPr.Write(sw, "limLowPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			if (this.lim != null)
			{
				this.lim.Write(sw, "lim");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x1700066B RID: 1643
		// (get) Token: 0x0600112A RID: 4394 RVA: 0x00027B19 File Offset: 0x00025D19
		// (set) Token: 0x0600112B RID: 4395 RVA: 0x00027B21 File Offset: 0x00025D21
		[XmlElement(Order = 0)]
		public CT_LimLowPr limLowPr
		{
			get
			{
				return this.limLowPrField;
			}
			set
			{
				this.limLowPrField = value;
			}
		}

		// Token: 0x1700066C RID: 1644
		// (get) Token: 0x0600112C RID: 4396 RVA: 0x00027B2A File Offset: 0x00025D2A
		// (set) Token: 0x0600112D RID: 4397 RVA: 0x00027B32 File Offset: 0x00025D32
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

		// Token: 0x1700066D RID: 1645
		// (get) Token: 0x0600112E RID: 4398 RVA: 0x00027B3B File Offset: 0x00025D3B
		// (set) Token: 0x0600112F RID: 4399 RVA: 0x00027B43 File Offset: 0x00025D43
		[XmlElement(Order = 2)]
		public CT_OMathArg lim
		{
			get
			{
				return this.limField;
			}
			set
			{
				this.limField = value;
			}
		}

		// Token: 0x040009AC RID: 2476
		private CT_LimLowPr limLowPrField;

		// Token: 0x040009AD RID: 2477
		private CT_OMathArg eField;

		// Token: 0x040009AE RID: 2478
		private CT_OMathArg limField;
	}
}
