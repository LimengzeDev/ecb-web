using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035C RID: 860
	[XmlInclude(typeof(CT_HdrFtrRef))]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_FontRel))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Rel
	{
		// Token: 0x17000CD1 RID: 3281
		// (get) Token: 0x06002334 RID: 9012 RVA: 0x0005AA25 File Offset: 0x00058C25
		// (set) Token: 0x06002335 RID: 9013 RVA: 0x0005AA2D File Offset: 0x00058C2D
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

		// Token: 0x06002336 RID: 9014 RVA: 0x0005AA38 File Offset: 0x00058C38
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

		// Token: 0x06002337 RID: 9015 RVA: 0x0005AA6C File Offset: 0x00058C6C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x04001421 RID: 5153
		private string idField;
	}
}
