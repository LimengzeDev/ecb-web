using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Vml.Presentation
{
	// Token: 0x020005FB RID: 1531
	[DesignerCategory("code")]
	[XmlType(Namespace = "urn:schemas-microsoft-com:office:powerpoint")]
	[XmlRoot(Namespace = "urn:schemas-microsoft-com:office:powerpoint", IsNullable = true)]
	[Serializable]
	public class CT_Rel
	{
		// Token: 0x17001770 RID: 6000
		// (get) Token: 0x06003DFC RID: 15868 RVA: 0x00090A71 File Offset: 0x0008EC71
		// (set) Token: 0x06003DFD RID: 15869 RVA: 0x00090A79 File Offset: 0x0008EC79
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x06003DFE RID: 15870 RVA: 0x00090A84 File Offset: 0x0008EC84
		public static CT_Rel Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Rel
			{
				id = XmlHelper.ReadString(node.Attributes["r:id"])
			};
		}

		// Token: 0x06003DFF RID: 15871 RVA: 0x00090AB8 File Offset: 0x0008ECB8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<p:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</p:{0}>", nodeName));
		}

		// Token: 0x0400273E RID: 10046
		private string idField;
	}
}
