using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001AE RID: 430
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_TopBot
	{
		// Token: 0x0600102A RID: 4138 RVA: 0x000235D4 File Offset: 0x000217D4
		public static CT_TopBot Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TopBot ct_TopBot = new CT_TopBot();
			if (node.Attributes["m:val"] != null)
			{
				ct_TopBot.val = (ST_TopBot)Enum.Parse(typeof(ST_TopBot), node.Attributes["m:val"].Value);
			}
			return ct_TopBot;
		}

		// Token: 0x0600102B RID: 4139 RVA: 0x00023630 File Offset: 0x00021830
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000618 RID: 1560
		// (get) Token: 0x0600102C RID: 4140 RVA: 0x00023685 File Offset: 0x00021885
		// (set) Token: 0x0600102D RID: 4141 RVA: 0x0002368D File Offset: 0x0002188D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TopBot val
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

		// Token: 0x040008F9 RID: 2297
		private ST_TopBot valField;
	}
}
