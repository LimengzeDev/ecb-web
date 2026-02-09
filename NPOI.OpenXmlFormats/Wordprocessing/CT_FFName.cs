using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002ED RID: 749
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FFName
	{
		// Token: 0x17000BC9 RID: 3017
		// (get) Token: 0x06002028 RID: 8232 RVA: 0x00050335 File Offset: 0x0004E535
		// (set) Token: 0x06002029 RID: 8233 RVA: 0x0005033D File Offset: 0x0004E53D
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

		// Token: 0x0600202A RID: 8234 RVA: 0x00050348 File Offset: 0x0004E548
		public static CT_FFName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FFName
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x0600202B RID: 8235 RVA: 0x0005037C File Offset: 0x0004E57C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x04001180 RID: 4480
		private string valField;
	}
}
