using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002EB RID: 747
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_FFTextType
	{
		// Token: 0x17000BC8 RID: 3016
		// (get) Token: 0x06002023 RID: 8227 RVA: 0x00050299 File Offset: 0x0004E499
		// (set) Token: 0x06002024 RID: 8228 RVA: 0x000502A1 File Offset: 0x0004E4A1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FFTextType val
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

		// Token: 0x06002025 RID: 8229 RVA: 0x000502AC File Offset: 0x0004E4AC
		public static CT_FFTextType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FFTextType
			{
				valField = (ST_FFTextType)Enum.Parse(typeof(ST_FFTextType), XmlHelper.ReadString(node.Attributes["w:val"]))
			};
		}

		// Token: 0x06002026 RID: 8230 RVA: 0x000502F4 File Offset: 0x0004E4F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.valField.ToString());
			sw.Write("/>");
		}

		// Token: 0x04001178 RID: 4472
		private ST_FFTextType valField;
	}
}
