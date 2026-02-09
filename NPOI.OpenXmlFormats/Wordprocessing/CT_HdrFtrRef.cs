using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000376 RID: 886
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_HdrFtrRef : CT_Rel
	{
		// Token: 0x060023EB RID: 9195 RVA: 0x0005E23C File Offset: 0x0005C43C
		public new static CT_HdrFtrRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HdrFtrRef ct_HdrFtrRef = new CT_HdrFtrRef();
			if (node.Attributes["w:type"] != null)
			{
				ct_HdrFtrRef.type = (ST_HdrFtr)Enum.Parse(typeof(ST_HdrFtr), node.Attributes["w:type"].Value);
			}
			ct_HdrFtrRef.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			return ct_HdrFtrRef;
		}

		// Token: 0x060023EC RID: 9196 RVA: 0x0005E2B4 File Offset: 0x0005C4B4
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			XmlHelper.WriteAttribute(sw, "r:id", base.id);
			sw.Write("/>");
		}

		// Token: 0x17000D0B RID: 3339
		// (get) Token: 0x060023ED RID: 9197 RVA: 0x0005E309 File Offset: 0x0005C509
		// (set) Token: 0x060023EE RID: 9198 RVA: 0x0005E311 File Offset: 0x0005C511
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_HdrFtr type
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

		// Token: 0x040014D9 RID: 5337
		private ST_HdrFtr typeField;
	}
}
