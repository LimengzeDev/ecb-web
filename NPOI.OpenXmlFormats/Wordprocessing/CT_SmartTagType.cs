using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064E RID: 1614
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SmartTagType
	{
		// Token: 0x06004420 RID: 17440 RVA: 0x000A24B4 File Offset: 0x000A06B4
		public static CT_SmartTagType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SmartTagType
			{
				namespaceuri = XmlHelper.ReadString(node.Attributes["w:namespaceuri"]),
				name = XmlHelper.ReadString(node.Attributes["w:name"]),
				url = XmlHelper.ReadString(node.Attributes["w:url"])
			};
		}

		// Token: 0x06004421 RID: 17441 RVA: 0x000A2520 File Offset: 0x000A0720
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:namespaceuri", this.namespaceuri);
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:url", this.url);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019F6 RID: 6646
		// (get) Token: 0x06004422 RID: 17442 RVA: 0x000A258D File Offset: 0x000A078D
		// (set) Token: 0x06004423 RID: 17443 RVA: 0x000A2595 File Offset: 0x000A0795
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string namespaceuri
		{
			get
			{
				return this.namespaceuriField;
			}
			set
			{
				this.namespaceuriField = value;
			}
		}

		// Token: 0x170019F7 RID: 6647
		// (get) Token: 0x06004424 RID: 17444 RVA: 0x000A259E File Offset: 0x000A079E
		// (set) Token: 0x06004425 RID: 17445 RVA: 0x000A25A6 File Offset: 0x000A07A6
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170019F8 RID: 6648
		// (get) Token: 0x06004426 RID: 17446 RVA: 0x000A25AF File Offset: 0x000A07AF
		// (set) Token: 0x06004427 RID: 17447 RVA: 0x000A25B7 File Offset: 0x000A07B7
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string url
		{
			get
			{
				return this.urlField;
			}
			set
			{
				this.urlField = value;
			}
		}

		// Token: 0x04002B17 RID: 11031
		private string namespaceuriField;

		// Token: 0x04002B18 RID: 11032
		private string nameField;

		// Token: 0x04002B19 RID: 11033
		private string urlField;
	}
}
