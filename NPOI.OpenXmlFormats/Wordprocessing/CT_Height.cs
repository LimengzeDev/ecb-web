using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065F RID: 1631
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Height
	{
		// Token: 0x060044E6 RID: 17638 RVA: 0x000A4D80 File Offset: 0x000A2F80
		public static CT_Height Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Height ct_Height = new CT_Height();
			ct_Height.val = XmlHelper.ReadULong(node.Attributes["w:val"]);
			if (node.Attributes["w:hRule"] != null)
			{
				ct_Height.hRule = (ST_HeightRule)Enum.Parse(typeof(ST_HeightRule), node.Attributes["w:hRule"].Value);
			}
			return ct_Height;
		}

		// Token: 0x060044E7 RID: 17639 RVA: 0x000A4DF8 File Offset: 0x000A2FF8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			if (this.hRule != ST_HeightRule.auto)
			{
				XmlHelper.WriteAttribute(sw, "w:hRule", this.hRule.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17001A39 RID: 6713
		// (get) Token: 0x060044E8 RID: 17640 RVA: 0x000A4E57 File Offset: 0x000A3057
		// (set) Token: 0x060044E9 RID: 17641 RVA: 0x000A4E5F File Offset: 0x000A305F
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong val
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

		// Token: 0x17001A3A RID: 6714
		// (get) Token: 0x060044EA RID: 17642 RVA: 0x000A4E68 File Offset: 0x000A3068
		// (set) Token: 0x060044EB RID: 17643 RVA: 0x000A4E70 File Offset: 0x000A3070
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HeightRule hRule
		{
			get
			{
				return this.hRuleField;
			}
			set
			{
				this.hRuleField = value;
			}
		}

		// Token: 0x04002B73 RID: 11123
		private ulong valField;

		// Token: 0x04002B74 RID: 11124
		private ST_HeightRule hRuleField;
	}
}
