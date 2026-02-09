using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200039C RID: 924
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_VerticalAlignRun
	{
		// Token: 0x060024E6 RID: 9446 RVA: 0x00062CC8 File Offset: 0x00060EC8
		public static CT_VerticalAlignRun Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_VerticalAlignRun ct_VerticalAlignRun = new CT_VerticalAlignRun();
			if (node.Attributes["w:val"] != null)
			{
				ct_VerticalAlignRun.val = (ST_VerticalAlignRun)Enum.Parse(typeof(ST_VerticalAlignRun), node.Attributes["w:val"].Value);
			}
			return ct_VerticalAlignRun;
		}

		// Token: 0x060024E7 RID: 9447 RVA: 0x00062D24 File Offset: 0x00060F24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D4B RID: 3403
		// (get) Token: 0x060024E8 RID: 9448 RVA: 0x00062D79 File Offset: 0x00060F79
		// (set) Token: 0x060024E9 RID: 9449 RVA: 0x00062D81 File Offset: 0x00060F81
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_VerticalAlignRun val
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

		// Token: 0x040015AA RID: 5546
		private ST_VerticalAlignRun valField;
	}
}
