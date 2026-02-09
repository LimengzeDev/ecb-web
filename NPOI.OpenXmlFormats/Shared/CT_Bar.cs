using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C0 RID: 448
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Bar
	{
		// Token: 0x0600108E RID: 4238 RVA: 0x00025F44 File Offset: 0x00024144
		public static CT_Bar Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Bar ct_Bar = new CT_Bar();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "barPr")
				{
					ct_Bar.barPr = CT_BarPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Bar.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Bar;
		}

		// Token: 0x0600108F RID: 4239 RVA: 0x00025FE4 File Offset: 0x000241E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.barPr != null)
			{
				this.barPr.Write(sw, "barPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000636 RID: 1590
		// (get) Token: 0x06001090 RID: 4240 RVA: 0x00026050 File Offset: 0x00024250
		// (set) Token: 0x06001091 RID: 4241 RVA: 0x00026058 File Offset: 0x00024258
		[XmlElement(Order = 0)]
		public CT_BarPr barPr
		{
			get
			{
				return this.barPrField;
			}
			set
			{
				this.barPrField = value;
			}
		}

		// Token: 0x17000637 RID: 1591
		// (get) Token: 0x06001092 RID: 4242 RVA: 0x00026061 File Offset: 0x00024261
		// (set) Token: 0x06001093 RID: 4243 RVA: 0x00026069 File Offset: 0x00024269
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

		// Token: 0x04000977 RID: 2423
		private CT_BarPr barPrField;

		// Token: 0x04000978 RID: 2424
		private CT_OMathArg eField;
	}
}
