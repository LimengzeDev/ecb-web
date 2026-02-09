using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000317 RID: 791
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_LevelText
	{
		// Token: 0x06002174 RID: 8564 RVA: 0x000537AC File Offset: 0x000519AC
		public static CT_LevelText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_LevelText ct_LevelText = new CT_LevelText();
			ct_LevelText.val = XmlHelper.ReadString(node.Attributes["w:val"]);
			if (node.Attributes["w:null"] != null)
			{
				ct_LevelText.@null = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:null"].Value);
			}
			return ct_LevelText;
		}

		// Token: 0x06002175 RID: 8565 RVA: 0x00053824 File Offset: 0x00051A24
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			if (this.@null != ST_OnOff.off)
			{
				XmlHelper.WriteAttribute(sw, "w:null", this.@null.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000C40 RID: 3136
		// (get) Token: 0x06002176 RID: 8566 RVA: 0x00053881 File Offset: 0x00051A81
		// (set) Token: 0x06002177 RID: 8567 RVA: 0x00053889 File Offset: 0x00051A89
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x17000C41 RID: 3137
		// (get) Token: 0x06002178 RID: 8568 RVA: 0x00053892 File Offset: 0x00051A92
		// (set) Token: 0x06002179 RID: 8569 RVA: 0x0005389A File Offset: 0x00051A9A
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff @null
		{
			get
			{
				return this.nullField;
			}
			set
			{
				this.nullField = value;
			}
		}

		// Token: 0x17000C42 RID: 3138
		// (get) Token: 0x0600217A RID: 8570 RVA: 0x000538A3 File Offset: 0x00051AA3
		// (set) Token: 0x0600217B RID: 8571 RVA: 0x000538AB File Offset: 0x00051AAB
		[XmlIgnore]
		public bool nullSpecified
		{
			get
			{
				return this.nullFieldSpecified;
			}
			set
			{
				this.nullFieldSpecified = value;
			}
		}

		// Token: 0x0400127E RID: 4734
		private string valField;

		// Token: 0x0400127F RID: 4735
		private ST_OnOff nullField;

		// Token: 0x04001280 RID: 4736
		private bool nullFieldSpecified;
	}
}
