using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C6 RID: 454
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_D
	{
		// Token: 0x060010D6 RID: 4310 RVA: 0x00026B44 File Offset: 0x00024D44
		public static CT_D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_D ct_D = new CT_D();
			ct_D.e = new List<CT_OMathArg>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "dPr")
				{
					ct_D.dPr = CT_DPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_D.e.Add(CT_OMathArg.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_D;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x00026BF4 File Offset: 0x00024DF4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.dPr != null)
			{
				this.dPr.Write(sw, "dPr");
			}
			if (this.e != null)
			{
				foreach (CT_OMathArg ct_OMathArg in this.e)
				{
					ct_OMathArg.Write(sw, "e");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x060010D8 RID: 4312 RVA: 0x00026C9C File Offset: 0x00024E9C
		// (set) Token: 0x060010D9 RID: 4313 RVA: 0x00026CA4 File Offset: 0x00024EA4
		[XmlElement(Order = 0)]
		public CT_DPr dPr
		{
			get
			{
				return this.dPrField;
			}
			set
			{
				this.dPrField = value;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x060010DA RID: 4314 RVA: 0x00026CAD File Offset: 0x00024EAD
		// (set) Token: 0x060010DB RID: 4315 RVA: 0x00026CB5 File Offset: 0x00024EB5
		[XmlElement("e", Order = 1)]
		public List<CT_OMathArg> e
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

		// Token: 0x04000992 RID: 2450
		private CT_DPr dPrField;

		// Token: 0x04000993 RID: 2451
		private List<CT_OMathArg> eField;
	}
}
