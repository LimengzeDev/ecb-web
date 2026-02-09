using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200031A RID: 794
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TrackChangeNumbering : CT_TrackChange
	{
		// Token: 0x060021A1 RID: 8609 RVA: 0x00053D04 File Offset: 0x00051F04
		public new static CT_TrackChangeNumbering Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TrackChangeNumbering
			{
				original = XmlHelper.ReadString(node.Attributes["original"]),
				author = XmlHelper.ReadString(node.Attributes["author"]),
				date = XmlHelper.ReadString(node.Attributes["date"]),
				id = XmlHelper.ReadString(node.Attributes["id"])
			};
		}

		// Token: 0x060021A2 RID: 8610 RVA: 0x00053D8C File Offset: 0x00051F8C
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "original", this.original);
			XmlHelper.WriteAttribute(sw, "author", base.author);
			XmlHelper.WriteAttribute(sw, "date", base.date);
			XmlHelper.WriteAttribute(sw, "id", base.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x060021A3 RID: 8611 RVA: 0x00053E0A File Offset: 0x0005200A
		// (set) Token: 0x060021A4 RID: 8612 RVA: 0x00053E12 File Offset: 0x00052012
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string original
		{
			get
			{
				return this.originalField;
			}
			set
			{
				this.originalField = value;
			}
		}

		// Token: 0x04001290 RID: 4752
		private string originalField;
	}
}
