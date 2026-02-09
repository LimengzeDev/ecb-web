using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000665 RID: 1637
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblLayoutType
	{
		// Token: 0x06004523 RID: 17699 RVA: 0x000A59A0 File Offset: 0x000A3BA0
		public static CT_TblLayoutType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblLayoutType ct_TblLayoutType = new CT_TblLayoutType();
			if (node.Attributes["w:type"] != null)
			{
				ct_TblLayoutType.type = (ST_TblLayoutType)Enum.Parse(typeof(ST_TblLayoutType), node.Attributes["w:type"].Value);
			}
			return ct_TblLayoutType;
		}

		// Token: 0x06004524 RID: 17700 RVA: 0x000A59FC File Offset: 0x000A3BFC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17001A4C RID: 6732
		// (get) Token: 0x06004525 RID: 17701 RVA: 0x000A5A51 File Offset: 0x000A3C51
		// (set) Token: 0x06004526 RID: 17702 RVA: 0x000A5A59 File Offset: 0x000A3C59
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TblLayoutType type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17001A4D RID: 6733
		// (get) Token: 0x06004527 RID: 17703 RVA: 0x000A5A62 File Offset: 0x000A3C62
		// (set) Token: 0x06004528 RID: 17704 RVA: 0x000A5A6A File Offset: 0x000A3C6A
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x04002B93 RID: 11155
		private ST_TblLayoutType typeField;

		// Token: 0x04002B94 RID: 11156
		private bool typeFieldSpecified;
	}
}
