using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x02000196 RID: 406
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_LimLoc
	{
		// Token: 0x06000FD7 RID: 4055 RVA: 0x00022B14 File Offset: 0x00020D14
		public static CT_LimLoc Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LimLoc ct_LimLoc = new CT_LimLoc();
			if (node.Attributes["m:val"] != null)
			{
				ct_LimLoc.val = (ST_LimLoc)Enum.Parse(typeof(ST_LimLoc), node.Attributes["m:val"].Value);
			}
			return ct_LimLoc;
		}

		// Token: 0x06000FD8 RID: 4056 RVA: 0x00022B70 File Offset: 0x00020D70
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000605 RID: 1541
		// (get) Token: 0x06000FD9 RID: 4057 RVA: 0x00022BC5 File Offset: 0x00020DC5
		// (set) Token: 0x06000FDA RID: 4058 RVA: 0x00022BCD File Offset: 0x00020DCD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_LimLoc val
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

		// Token: 0x040008C0 RID: 2240
		private ST_LimLoc valField;
	}
}
