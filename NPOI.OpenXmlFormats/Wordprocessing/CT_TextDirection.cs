using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000396 RID: 918
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_TextDirection
	{
		// Token: 0x060024D7 RID: 9431 RVA: 0x00062A84 File Offset: 0x00060C84
		public static CT_TextDirection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TextDirection ct_TextDirection = new CT_TextDirection();
			if (node.Attributes["w:val"] != null)
			{
				ct_TextDirection.val = (ST_TextDirection)Enum.Parse(typeof(ST_TextDirection), node.Attributes["w:val"].Value);
			}
			return ct_TextDirection;
		}

		// Token: 0x060024D8 RID: 9432 RVA: 0x00062AE0 File Offset: 0x00060CE0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D48 RID: 3400
		// (get) Token: 0x060024D9 RID: 9433 RVA: 0x00062B35 File Offset: 0x00060D35
		// (set) Token: 0x060024DA RID: 9434 RVA: 0x00062B3D File Offset: 0x00060D3D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TextDirection val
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

		// Token: 0x04001594 RID: 5524
		private ST_TextDirection valField;
	}
}
