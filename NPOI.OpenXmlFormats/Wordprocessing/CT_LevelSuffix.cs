using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000315 RID: 789
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_LevelSuffix
	{
		// Token: 0x0600216F RID: 8559 RVA: 0x00053700 File Offset: 0x00051900
		public static CT_LevelSuffix Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LevelSuffix ct_LevelSuffix = new CT_LevelSuffix();
			if (node.Attributes["w:val"] != null)
			{
				ct_LevelSuffix.val = (ST_LevelSuffix)Enum.Parse(typeof(ST_LevelSuffix), node.Attributes["w:val"].Value);
			}
			return ct_LevelSuffix;
		}

		// Token: 0x06002170 RID: 8560 RVA: 0x0005375A File Offset: 0x0005195A
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write("/>");
		}

		// Token: 0x17000C3F RID: 3135
		// (get) Token: 0x06002171 RID: 8561 RVA: 0x00053793 File Offset: 0x00051993
		// (set) Token: 0x06002172 RID: 8562 RVA: 0x0005379B File Offset: 0x0005199B
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_LevelSuffix val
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

		// Token: 0x04001279 RID: 4729
		private ST_LevelSuffix valField;
	}
}
