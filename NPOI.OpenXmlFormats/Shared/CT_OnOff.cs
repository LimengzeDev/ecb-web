using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x0200019B RID: 411
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_OnOff
	{
		// Token: 0x06000FE8 RID: 4072 RVA: 0x00022D20 File Offset: 0x00020F20
		public static CT_OnOff Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_OnOff ct_OnOff = new CT_OnOff();
			if (node.Attributes["m:val"] != null)
			{
				ct_OnOff.val = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["m:val"].Value);
			}
			return ct_OnOff;
		}

		// Token: 0x06000FE9 RID: 4073 RVA: 0x00022D7C File Offset: 0x00020F7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			if (this.val == ST_OnOff.off || this.val == ST_OnOff.Value0)
			{
				XmlHelper.WriteAttribute(sw, "m:val", "0");
			}
			else
			{
				XmlHelper.WriteAttribute(sw, "m:val", "1");
			}
			sw.Write("/>");
		}

		// Token: 0x17000609 RID: 1545
		// (get) Token: 0x06000FEA RID: 4074 RVA: 0x00022DD8 File Offset: 0x00020FD8
		// (set) Token: 0x06000FEB RID: 4075 RVA: 0x00022DE0 File Offset: 0x00020FE0
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff val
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

		// Token: 0x1700060A RID: 1546
		// (get) Token: 0x06000FEC RID: 4076 RVA: 0x00022DE9 File Offset: 0x00020FE9
		// (set) Token: 0x06000FED RID: 4077 RVA: 0x00022DF1 File Offset: 0x00020FF1
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x040008CC RID: 2252
		private ST_OnOff valField;

		// Token: 0x040008CD RID: 2253
		private bool valFieldSpecified;
	}
}
