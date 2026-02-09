using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A8 RID: 680
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_String
	{
		// Token: 0x06001EA6 RID: 7846 RVA: 0x00048CA0 File Offset: 0x00046EA0
		public static CT_String Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_String
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001EA7 RID: 7847 RVA: 0x00048CD4 File Offset: 0x00046ED4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			sw.Write("/>");
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06001EA8 RID: 7848 RVA: 0x00048D03 File Offset: 0x00046F03
		// (set) Token: 0x06001EA9 RID: 7849 RVA: 0x00048D0B File Offset: 0x00046F0B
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

		// Token: 0x04000F96 RID: 3990
		private string valField;
	}
}
