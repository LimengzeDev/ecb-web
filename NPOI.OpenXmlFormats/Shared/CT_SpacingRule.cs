using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001A3 RID: 419
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_SpacingRule
	{
		// Token: 0x06001007 RID: 4103 RVA: 0x000230F4 File Offset: 0x000212F4
		public static CT_SpacingRule Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_SpacingRule
			{
				val = XmlHelper.ReadString(node.Attributes["m:val"])
			};
		}

		// Token: 0x06001008 RID: 4104 RVA: 0x00023128 File Offset: 0x00021328
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000611 RID: 1553
		// (get) Token: 0x06001009 RID: 4105 RVA: 0x00023168 File Offset: 0x00021368
		// (set) Token: 0x0600100A RID: 4106 RVA: 0x00023170 File Offset: 0x00021370
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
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

		// Token: 0x040008E2 RID: 2274
		private string valField;
	}
}
