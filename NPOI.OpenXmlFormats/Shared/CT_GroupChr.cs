using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CE RID: 462
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_GroupChr
	{
		// Token: 0x0600111C RID: 4380 RVA: 0x000277B0 File Offset: 0x000259B0
		public static CT_GroupChr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_GroupChr ct_GroupChr = new CT_GroupChr();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "groupChrPr")
				{
					ct_GroupChr.groupChrPr = CT_GroupChrPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_GroupChr.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_GroupChr;
		}

		// Token: 0x0600111D RID: 4381 RVA: 0x00027850 File Offset: 0x00025A50
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.groupChrPr != null)
			{
				this.groupChrPr.Write(sw, "groupChrPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000668 RID: 1640
		// (get) Token: 0x0600111E RID: 4382 RVA: 0x000278BC File Offset: 0x00025ABC
		// (set) Token: 0x0600111F RID: 4383 RVA: 0x000278C4 File Offset: 0x00025AC4
		[XmlElement(Order = 0)]
		public CT_GroupChrPr groupChrPr
		{
			get
			{
				return this.groupChrPrField;
			}
			set
			{
				this.groupChrPrField = value;
			}
		}

		// Token: 0x17000669 RID: 1641
		// (get) Token: 0x06001120 RID: 4384 RVA: 0x000278CD File Offset: 0x00025ACD
		// (set) Token: 0x06001121 RID: 4385 RVA: 0x000278D5 File Offset: 0x00025AD5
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

		// Token: 0x040009A9 RID: 2473
		private CT_GroupChrPr groupChrPrField;

		// Token: 0x040009AA RID: 2474
		private CT_OMathArg eField;
	}
}
