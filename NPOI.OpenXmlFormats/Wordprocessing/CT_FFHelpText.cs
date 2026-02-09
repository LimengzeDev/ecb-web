using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002F2 RID: 754
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FFHelpText
	{
		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x06002065 RID: 8293 RVA: 0x000512A0 File Offset: 0x0004F4A0
		// (set) Token: 0x06002066 RID: 8294 RVA: 0x000512A8 File Offset: 0x0004F4A8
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

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x06002067 RID: 8295 RVA: 0x000512B1 File Offset: 0x0004F4B1
		// (set) Token: 0x06002068 RID: 8296 RVA: 0x000512B9 File Offset: 0x0004F4B9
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

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06002069 RID: 8297 RVA: 0x000512C2 File Offset: 0x0004F4C2
		// (set) Token: 0x0600206A RID: 8298 RVA: 0x000512CA File Offset: 0x0004F4CA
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

		// Token: 0x0600206B RID: 8299 RVA: 0x000512D4 File Offset: 0x0004F4D4
		public static CT_FFHelpText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FFHelpText ct_FFHelpText = new CT_FFHelpText();
			if (node.Attributes["w:type"] != null)
			{
				ct_FFHelpText.typeFieldSpecified = true;
				ct_FFHelpText.typeField = (ST_InfoTextType)Enum.Parse(typeof(ST_InfoTextType), node.Attributes["w:type"].Value);
			}
			ct_FFHelpText.valField = XmlHelper.ReadString(node.Attributes["w:val"]);
			return ct_FFHelpText;
		}

		// Token: 0x0600206C RID: 8300 RVA: 0x00051350 File Offset: 0x0004F550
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

		// Token: 0x04001192 RID: 4498
		private ST_InfoTextType typeField;

		// Token: 0x04001193 RID: 4499
		private bool typeFieldSpecified;

		// Token: 0x04001194 RID: 4500
		private string valField;
	}
}
