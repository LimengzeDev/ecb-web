using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001AA RID: 426
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Shp
	{
		// Token: 0x06001020 RID: 4128 RVA: 0x0002343C File Offset: 0x0002163C
		public static CT_Shp Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Shp ct_Shp = new CT_Shp();
			if (node.Attributes["m:val"] != null)
			{
				ct_Shp.val = (ST_Shp)Enum.Parse(typeof(ST_Shp), node.Attributes["m:val"].Value);
			}
			return ct_Shp;
		}

		// Token: 0x06001021 RID: 4129 RVA: 0x00023498 File Offset: 0x00021698
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000616 RID: 1558
		// (get) Token: 0x06001022 RID: 4130 RVA: 0x000234ED File Offset: 0x000216ED
		// (set) Token: 0x06001023 RID: 4131 RVA: 0x000234F5 File Offset: 0x000216F5
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Shp val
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

		// Token: 0x040008EF RID: 2287
		private ST_Shp valField;
	}
}
