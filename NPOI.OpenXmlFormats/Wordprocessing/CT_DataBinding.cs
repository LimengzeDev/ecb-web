using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000371 RID: 881
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_DataBinding
	{
		// Token: 0x060023CA RID: 9162 RVA: 0x0005D210 File Offset: 0x0005B410
		public static CT_DataBinding Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DataBinding
			{
				prefixMappings = XmlHelper.ReadString(node.Attributes["w:prefixMappings"]),
				xpath = XmlHelper.ReadString(node.Attributes["w:xpath"]),
				storeItemID = XmlHelper.ReadString(node.Attributes["w:storeItemID"])
			};
		}

		// Token: 0x060023CB RID: 9163 RVA: 0x0005D27C File Offset: 0x0005B47C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:prefixMappings", this.prefixMappings);
			XmlHelper.WriteAttribute(sw, "w:xpath", this.xpath);
			XmlHelper.WriteAttribute(sw, "w:storeItemID", this.storeItemID);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D06 RID: 3334
		// (get) Token: 0x060023CC RID: 9164 RVA: 0x0005D2E9 File Offset: 0x0005B4E9
		// (set) Token: 0x060023CD RID: 9165 RVA: 0x0005D2F1 File Offset: 0x0005B4F1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string prefixMappings
		{
			get
			{
				return this.prefixMappingsField;
			}
			set
			{
				this.prefixMappingsField = value;
			}
		}

		// Token: 0x17000D07 RID: 3335
		// (get) Token: 0x060023CE RID: 9166 RVA: 0x0005D2FA File Offset: 0x0005B4FA
		// (set) Token: 0x060023CF RID: 9167 RVA: 0x0005D302 File Offset: 0x0005B502
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string xpath
		{
			get
			{
				return this.xpathField;
			}
			set
			{
				this.xpathField = value;
			}
		}

		// Token: 0x17000D08 RID: 3336
		// (get) Token: 0x060023D0 RID: 9168 RVA: 0x0005D30B File Offset: 0x0005B50B
		// (set) Token: 0x060023D1 RID: 9169 RVA: 0x0005D313 File Offset: 0x0005B513
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string storeItemID
		{
			get
			{
				return this.storeItemIDField;
			}
			set
			{
				this.storeItemIDField = value;
			}
		}

		// Token: 0x040014B5 RID: 5301
		private string prefixMappingsField;

		// Token: 0x040014B6 RID: 5302
		private string xpathField;

		// Token: 0x040014B7 RID: 5303
		private string storeItemIDField;
	}
}
