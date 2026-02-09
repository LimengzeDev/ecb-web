using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001DC RID: 476
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_Phant
	{
		// Token: 0x06001196 RID: 4502 RVA: 0x00028C18 File Offset: 0x00026E18
		public static CT_Phant Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Phant ct_Phant = new CT_Phant();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "phantPr")
				{
					ct_Phant.phantPr = CT_PhantPr.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "e")
				{
					ct_Phant.e = CT_OMathArg.Parse(xmlNode, namespaceManager);
				}
			}
			return ct_Phant;
		}

		// Token: 0x06001197 RID: 4503 RVA: 0x00028CB8 File Offset: 0x00026EB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			sw.Write(">");
			if (this.phantPr != null)
			{
				this.phantPr.Write(sw, "phantPr");
			}
			if (this.e != null)
			{
				this.e.Write(sw, "e");
			}
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001198 RID: 4504 RVA: 0x00028D24 File Offset: 0x00026F24
		// (set) Token: 0x06001199 RID: 4505 RVA: 0x00028D2C File Offset: 0x00026F2C
		[XmlElement(Order = 0)]
		public CT_PhantPr phantPr
		{
			get
			{
				return this.phantPrField;
			}
			set
			{
				this.phantPrField = value;
			}
		}

		// Token: 0x17000693 RID: 1683
		// (get) Token: 0x0600119A RID: 4506 RVA: 0x00028D35 File Offset: 0x00026F35
		// (set) Token: 0x0600119B RID: 4507 RVA: 0x00028D3D File Offset: 0x00026F3D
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

		// Token: 0x040009D3 RID: 2515
		private CT_PhantPr phantPrField;

		// Token: 0x040009D4 RID: 2516
		private CT_OMathArg eField;
	}
}
