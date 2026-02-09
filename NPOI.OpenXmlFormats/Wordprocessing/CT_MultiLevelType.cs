using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000312 RID: 786
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MultiLevelType
	{
		// Token: 0x06002147 RID: 8519 RVA: 0x000530AC File Offset: 0x000512AC
		public static CT_MultiLevelType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MultiLevelType ct_MultiLevelType = new CT_MultiLevelType();
			if (node.Attributes["w:val"] != null)
			{
				ct_MultiLevelType.val = (ST_MultiLevelType)Enum.Parse(typeof(ST_MultiLevelType), node.Attributes["w:val"].Value);
			}
			return ct_MultiLevelType;
		}

		// Token: 0x06002148 RID: 8520 RVA: 0x00053106 File Offset: 0x00051306
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000C2E RID: 3118
		// (get) Token: 0x06002149 RID: 8521 RVA: 0x0005313F File Offset: 0x0005133F
		// (set) Token: 0x0600214A RID: 8522 RVA: 0x00053147 File Offset: 0x00051347
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_MultiLevelType val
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

		// Token: 0x04001264 RID: 4708
		private ST_MultiLevelType valField;
	}
}
