using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001C8 RID: 456
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_EqArr
	{
		// Token: 0x060010EC RID: 4332 RVA: 0x00026F34 File Offset: 0x00025134
		public static CT_EqArr Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EqArr ct_EqArr = new CT_EqArr();
			ct_EqArr.e = new List<CT_OMathArg>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "eqArrPr")
				{
					ct_EqArr.eqArrPr = CT_EqArrPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_EqArr.e.Add(CT_OMathArg.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_EqArr;
		}

		// Token: 0x060010ED RID: 4333 RVA: 0x00026FE4 File Offset: 0x000251E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.eqArrPr != null)
			{
				this.eqArrPr.Write(sw, "eqArrPr");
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

		// Token: 0x17000659 RID: 1625
		// (get) Token: 0x060010EE RID: 4334 RVA: 0x0002708C File Offset: 0x0002528C
		// (set) Token: 0x060010EF RID: 4335 RVA: 0x00027094 File Offset: 0x00025294
		[XmlElement(Order = 0)]
		public CT_EqArrPr eqArrPr
		{
			get
			{
				return this.eqArrPrField;
			}
			set
			{
				this.eqArrPrField = value;
			}
		}

		// Token: 0x1700065A RID: 1626
		// (get) Token: 0x060010F0 RID: 4336 RVA: 0x0002709D File Offset: 0x0002529D
		// (set) Token: 0x060010F1 RID: 4337 RVA: 0x000270A5 File Offset: 0x000252A5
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

		// Token: 0x0400099A RID: 2458
		private CT_EqArrPr eqArrPrField;

		// Token: 0x0400099B RID: 2459
		private List<CT_OMathArg> eField;
	}
}
