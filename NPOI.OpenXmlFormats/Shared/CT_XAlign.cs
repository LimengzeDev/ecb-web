using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A6 RID: 422
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_XAlign
	{
		// Token: 0x06001016 RID: 4118 RVA: 0x000232A4 File Offset: 0x000214A4
		public static CT_XAlign Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_XAlign ct_XAlign = new CT_XAlign();
			if (node.Attributes["m:val"] != null)
			{
				ct_XAlign.val = (ST_XAlign)Enum.Parse(typeof(ST_XAlign), node.Attributes["m:val"].Value);
			}
			return ct_XAlign;
		}

		// Token: 0x06001017 RID: 4119 RVA: 0x00023300 File Offset: 0x00021500
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000614 RID: 1556
		// (get) Token: 0x06001018 RID: 4120 RVA: 0x00023355 File Offset: 0x00021555
		// (set) Token: 0x06001019 RID: 4121 RVA: 0x0002335D File Offset: 0x0002155D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_XAlign val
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

		// Token: 0x040008E5 RID: 2277
		private ST_XAlign valField;
	}
}
