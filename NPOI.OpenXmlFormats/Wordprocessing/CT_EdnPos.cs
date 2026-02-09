using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000383 RID: 899
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_EdnPos
	{
		// Token: 0x06002439 RID: 9273 RVA: 0x0005FCE8 File Offset: 0x0005DEE8
		public static CT_EdnPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_EdnPos ct_EdnPos = new CT_EdnPos();
			if (node.Attributes["w:val"] != null)
			{
				ct_EdnPos.val = (ST_EdnPos)Enum.Parse(typeof(ST_EdnPos), node.Attributes["w:val"].Value);
			}
			return ct_EdnPos;
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x0005FD44 File Offset: 0x0005DF44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000D1E RID: 3358
		// (get) Token: 0x0600243B RID: 9275 RVA: 0x0005FD99 File Offset: 0x0005DF99
		// (set) Token: 0x0600243C RID: 9276 RVA: 0x0005FDA1 File Offset: 0x0005DFA1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_EdnPos val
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

		// Token: 0x04001519 RID: 5401
		private ST_EdnPos valField;
	}
}
