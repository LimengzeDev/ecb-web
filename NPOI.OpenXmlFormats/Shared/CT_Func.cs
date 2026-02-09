using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001CC RID: 460
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_Func
	{
		// Token: 0x06001108 RID: 4360 RVA: 0x0002745C File Offset: 0x0002565C
		public static CT_Func Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Func ct_Func = new CT_Func();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "funcPr")
				{
					ct_Func.funcPr = CT_FuncPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "fName")
				{
					ct_Func.fName = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Func.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Func;
		}

		// Token: 0x06001109 RID: 4361 RVA: 0x0002751C File Offset: 0x0002571C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.funcPr != null)
			{
				this.funcPr.Write(sw, "funcPr");
			}
			if (this.fName != null)
			{
				this.fName.Write(sw, "fName");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000661 RID: 1633
		// (get) Token: 0x0600110A RID: 4362 RVA: 0x000275A1 File Offset: 0x000257A1
		// (set) Token: 0x0600110B RID: 4363 RVA: 0x000275A9 File Offset: 0x000257A9
		[XmlElement(Order = 0)]
		public CT_FuncPr funcPr
		{
			get
			{
				return this.funcPrField;
			}
			set
			{
				this.funcPrField = value;
			}
		}

		// Token: 0x17000662 RID: 1634
		// (get) Token: 0x0600110C RID: 4364 RVA: 0x000275B2 File Offset: 0x000257B2
		// (set) Token: 0x0600110D RID: 4365 RVA: 0x000275BA File Offset: 0x000257BA
		[XmlElement(Order = 1)]
		public CT_OMathArg fName
		{
			get
			{
				return this.fNameField;
			}
			set
			{
				this.fNameField = value;
			}
		}

		// Token: 0x17000663 RID: 1635
		// (get) Token: 0x0600110E RID: 4366 RVA: 0x000275C3 File Offset: 0x000257C3
		// (set) Token: 0x0600110F RID: 4367 RVA: 0x000275CB File Offset: 0x000257CB
		[XmlElement(Order = 2)]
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

		// Token: 0x040009A2 RID: 2466
		private CT_FuncPr funcPrField;

		// Token: 0x040009A3 RID: 2467
		private CT_OMathArg fNameField;

		// Token: 0x040009A4 RID: 2468
		private CT_OMathArg eField;
	}
}
