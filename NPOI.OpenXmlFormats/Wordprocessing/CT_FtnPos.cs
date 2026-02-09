using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000379 RID: 889
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FtnPos
	{
		// Token: 0x060023FB RID: 9211 RVA: 0x0005E4F8 File Offset: 0x0005C6F8
		public static CT_FtnPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_FtnPos ct_FtnPos = new CT_FtnPos();
			if (node.Attributes["w:val"] != null)
			{
				ct_FtnPos.val = (ST_FtnPos)Enum.Parse(typeof(ST_FtnPos), node.Attributes["w:val"].Value);
			}
			return ct_FtnPos;
		}

		// Token: 0x060023FC RID: 9212 RVA: 0x0005E554 File Offset: 0x0005C754
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D10 RID: 3344
		// (get) Token: 0x060023FD RID: 9213 RVA: 0x0005E5A9 File Offset: 0x0005C7A9
		// (set) Token: 0x060023FE RID: 9214 RVA: 0x0005E5B1 File Offset: 0x0005C7B1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_FtnPos val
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

		// Token: 0x040014E2 RID: 5346
		private ST_FtnPos valField;
	}
}
