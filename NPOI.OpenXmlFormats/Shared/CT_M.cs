using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001D8 RID: 472
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_M
	{
		// Token: 0x06001166 RID: 4454 RVA: 0x000283E0 File Offset: 0x000265E0
		public static CT_M Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_M ct_M = new CT_M();
			ct_M.mr = new List<CT_OMathArg>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "mPr")
				{
					ct_M.mPr = CT_MPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "mr")
				{
					ct_M.mr.Add(CT_OMathArg.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_M;
		}

		// Token: 0x06001167 RID: 4455 RVA: 0x00028490 File Offset: 0x00026690
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.mPr != null)
			{
				this.mPr.Write(sw, "mPr");
			}
			if (this.mr != null)
			{
				foreach (CT_OMathArg ct_OMathArg in this.mr)
				{
					ct_OMathArg.Write(sw, "mr");
				}
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000680 RID: 1664
		// (get) Token: 0x06001168 RID: 4456 RVA: 0x00028538 File Offset: 0x00026738
		// (set) Token: 0x06001169 RID: 4457 RVA: 0x00028540 File Offset: 0x00026740
		[XmlElement(Order = 0)]
		public CT_MPr mPr
		{
			get
			{
				return this.mPrField;
			}
			set
			{
				this.mPrField = value;
			}
		}

		// Token: 0x17000681 RID: 1665
		// (get) Token: 0x0600116A RID: 4458 RVA: 0x00028549 File Offset: 0x00026749
		// (set) Token: 0x0600116B RID: 4459 RVA: 0x00028551 File Offset: 0x00026751
		[XmlArray(Order = 1)]
		[XmlArrayItem("e", typeof(CT_OMathArg), IsNullable = false)]
		public List<CT_OMathArg> mr
		{
			get
			{
				return this.mrField;
			}
			set
			{
				this.mrField = value;
			}
		}

		// Token: 0x040009C1 RID: 2497
		private CT_MPr mPrField;

		// Token: 0x040009C2 RID: 2498
		private List<CT_OMathArg> mrField;
	}
}
