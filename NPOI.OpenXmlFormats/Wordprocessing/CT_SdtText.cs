using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000343 RID: 835
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_SdtText
	{
		// Token: 0x060022C9 RID: 8905 RVA: 0x00059D40 File Offset: 0x00057F40
		public static CT_SdtText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtText ct_SdtText = new CT_SdtText();
			if (node.Attributes["w:multiLine"] != null)
			{
				ct_SdtText.multiLine = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:multiLine"].Value);
			}
			return ct_SdtText;
		}

		// Token: 0x060022CA RID: 8906 RVA: 0x00059D9C File Offset: 0x00057F9C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:multiLine", this.multiLine.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CAD RID: 3245
		// (get) Token: 0x060022CB RID: 8907 RVA: 0x00059DF1 File Offset: 0x00057FF1
		// (set) Token: 0x060022CC RID: 8908 RVA: 0x00059DF9 File Offset: 0x00057FF9
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff multiLine
		{
			get
			{
				return this.multiLineField;
			}
			set
			{
				this.multiLineField = value;
			}
		}

		// Token: 0x17000CAE RID: 3246
		// (get) Token: 0x060022CD RID: 8909 RVA: 0x00059E02 File Offset: 0x00058002
		// (set) Token: 0x060022CE RID: 8910 RVA: 0x00059E0A File Offset: 0x0005800A
		[XmlIgnore]
		public bool multiLineSpecified
		{
			get
			{
				return this.multiLineFieldSpecified;
			}
			set
			{
				this.multiLineFieldSpecified = value;
			}
		}

		// Token: 0x04001390 RID: 5008
		private ST_OnOff multiLineField;

		// Token: 0x04001391 RID: 5009
		private bool multiLineFieldSpecified;
	}
}
