using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Shared
{
	// Token: 0x020001B2 RID: 434
	[XmlType(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/math", IsNullable = true)]
	[Serializable]
	public class CT_Style
	{
		// Token: 0x1700061A RID: 1562
		// (get) Token: 0x06001034 RID: 4148 RVA: 0x0002374B File Offset: 0x0002194B
		// (set) Token: 0x06001035 RID: 4149 RVA: 0x00023753 File Offset: 0x00021953
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_Style val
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

		// Token: 0x06001036 RID: 4150 RVA: 0x0002375C File Offset: 0x0002195C
		public static CT_Style Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Style ct_Style = new CT_Style();
			if (node.Attributes["m:val"] != null)
			{
				ct_Style.val = (ST_Style)Enum.Parse(typeof(ST_Style), node.Attributes["m:val"].Value);
			}
			return ct_Style;
		}

		// Token: 0x06001037 RID: 4151 RVA: 0x000237B6 File Offset: 0x000219B6
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<m:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "m:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x04000905 RID: 2309
		private ST_Style valField;
	}
}
