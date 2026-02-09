using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F4 RID: 756
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FFStatusText
	{
		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x0600206E RID: 8302 RVA: 0x000513B5 File Offset: 0x0004F5B5
		// (set) Token: 0x0600206F RID: 8303 RVA: 0x000513BD File Offset: 0x0004F5BD
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_InfoTextType type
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

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06002070 RID: 8304 RVA: 0x000513C6 File Offset: 0x0004F5C6
		// (set) Token: 0x06002071 RID: 8305 RVA: 0x000513CE File Offset: 0x0004F5CE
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

		// Token: 0x17000BE0 RID: 3040
		// (get) Token: 0x06002072 RID: 8306 RVA: 0x000513D7 File Offset: 0x0004F5D7
		// (set) Token: 0x06002073 RID: 8307 RVA: 0x000513DF File Offset: 0x0004F5DF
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

		// Token: 0x06002074 RID: 8308 RVA: 0x000513E8 File Offset: 0x0004F5E8
		public static CT_FFStatusText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFStatusText ct_FFStatusText = new CT_FFStatusText();
			if (node.Attributes["w:type"] != null)
			{
				ct_FFStatusText.typeFieldSpecified = true;
				ct_FFStatusText.typeField = (ST_InfoTextType)Enum.Parse(typeof(ST_InfoTextType), node.Attributes["w:type"].Value);
			}
			ct_FFStatusText.valField = XmlHelper.ReadString(node.Attributes["w:val"]);
			return ct_FFStatusText;
		}

		// Token: 0x06002075 RID: 8309 RVA: 0x00051464 File Offset: 0x0004F664
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.valField);
			if (this.typeFieldSpecified)
			{
				XmlHelper.WriteAttribute(sw, "w:type", this.typeField.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x04001198 RID: 4504
		private ST_InfoTextType typeField;

		// Token: 0x04001199 RID: 4505
		private bool typeFieldSpecified;

		// Token: 0x0400119A RID: 4506
		private string valField;
	}
}
