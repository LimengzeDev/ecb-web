using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001AC RID: 428
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[Serializable]
	public class CT_FType
	{
		// Token: 0x06001025 RID: 4133 RVA: 0x00023508 File Offset: 0x00021708
		public static CT_FType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FType ct_FType = new CT_FType();
			if (node.Attributes["m:val"] != null)
			{
				ct_FType.val = (ST_FType)Enum.Parse(typeof(ST_FType), node.Attributes["m:val"].Value);
			}
			return ct_FType;
		}

		// Token: 0x06001026 RID: 4134 RVA: 0x00023564 File Offset: 0x00021764
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</m:{0}>", nodeName));
		}

		// Token: 0x17000617 RID: 1559
		// (get) Token: 0x06001027 RID: 4135 RVA: 0x000235B9 File Offset: 0x000217B9
		// (set) Token: 0x06001028 RID: 4136 RVA: 0x000235C1 File Offset: 0x000217C1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FType val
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

		// Token: 0x040008F3 RID: 2291
		private ST_FType valField;
	}
}
