using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200030D RID: 781
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_NumRestart
	{
		// Token: 0x06002117 RID: 8471 RVA: 0x00052848 File Offset: 0x00050A48
		public static CT_NumRestart Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_NumRestart ct_NumRestart = new CT_NumRestart();
			if (node.Attributes["w:val"] != null)
			{
				ct_NumRestart.val = (ST_RestartNumber)Enum.Parse(typeof(ST_RestartNumber), node.Attributes["w:val"].Value);
			}
			return ct_NumRestart;
		}

		// Token: 0x06002118 RID: 8472 RVA: 0x000528A4 File Offset: 0x00050AA4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C1F RID: 3103
		// (get) Token: 0x06002119 RID: 8473 RVA: 0x000528F9 File Offset: 0x00050AF9
		// (set) Token: 0x0600211A RID: 8474 RVA: 0x00052901 File Offset: 0x00050B01
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_RestartNumber val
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

		// Token: 0x04001251 RID: 4689
		private ST_RestartNumber valField;
	}
}
