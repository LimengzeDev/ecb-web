using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020003A7 RID: 935
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Em
	{
		// Token: 0x0600257B RID: 9595 RVA: 0x000655F8 File Offset: 0x000637F8
		public static CT_Em Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Em ct_Em = new CT_Em();
			if (node.Attributes["w:val"] != null)
			{
				ct_Em.val = (ST_Em)Enum.Parse(typeof(ST_Em), node.Attributes["w:val"].Value);
			}
			return ct_Em;
		}

		// Token: 0x0600257C RID: 9596 RVA: 0x00065654 File Offset: 0x00063854
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x0600257D RID: 9597 RVA: 0x000656A9 File Offset: 0x000638A9
		// (set) Token: 0x0600257E RID: 9598 RVA: 0x000656B1 File Offset: 0x000638B1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Em val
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

		// Token: 0x0400163A RID: 5690
		private ST_Em valField;
	}
}
