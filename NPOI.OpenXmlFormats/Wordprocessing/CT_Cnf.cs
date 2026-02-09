using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035B RID: 859
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Cnf
	{
		// Token: 0x0600232F RID: 9007 RVA: 0x0005A998 File Offset: 0x00058B98
		public static CT_Cnf Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Cnf
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06002330 RID: 9008 RVA: 0x0005A9CC File Offset: 0x00058BCC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CD0 RID: 3280
		// (get) Token: 0x06002331 RID: 9009 RVA: 0x0005AA0C File Offset: 0x00058C0C
		// (set) Token: 0x06002332 RID: 9010 RVA: 0x0005AA14 File Offset: 0x00058C14
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string val
		{
			get
			{
				return this.valField;
			}
			set
			{
				this.valField = value;
			}
		}

		// Token: 0x04001420 RID: 5152
		private string valField;
	}
}
