using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A7 RID: 679
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MacroName
	{
		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06001EA1 RID: 7841 RVA: 0x00048C21 File Offset: 0x00046E21
		// (set) Token: 0x06001EA2 RID: 7842 RVA: 0x00048C29 File Offset: 0x00046E29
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

		// Token: 0x06001EA3 RID: 7843 RVA: 0x00048C34 File Offset: 0x00046E34
		public static CT_MacroName Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_MacroName
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001EA4 RID: 7844 RVA: 0x00048C68 File Offset: 0x00046E68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x04000F95 RID: 3989
		private string valField;
	}
}
