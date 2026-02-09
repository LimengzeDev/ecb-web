using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B7 RID: 695
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_MoveBookmark : CT_Bookmark
	{
		// Token: 0x06001EF3 RID: 7923 RVA: 0x00049524 File Offset: 0x00047724
		public new static CT_MoveBookmark Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MoveBookmark ct_MoveBookmark = new CT_MoveBookmark();
			ct_MoveBookmark.author = XmlHelper.ReadString(node.Attributes["w:author"]);
			ct_MoveBookmark.date = XmlHelper.ReadString(node.Attributes["w:date"]);
			ct_MoveBookmark.name = XmlHelper.ReadString(node.Attributes["w:name"]);
			ct_MoveBookmark.colFirst = XmlHelper.ReadString(node.Attributes["w:colFirst"]);
			ct_MoveBookmark.colLast = XmlHelper.ReadString(node.Attributes["w:colLast"]);
			if (node.Attributes["w:displacedByCustomXml"] != null)
			{
				ct_MoveBookmark.displacedByCustomXml = (ST_DisplacedByCustomXml)Enum.Parse(typeof(ST_DisplacedByCustomXml), node.Attributes["w:displacedByCustomXml"].Value);
			}
			ct_MoveBookmark.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			return ct_MoveBookmark;
		}

		// Token: 0x06001EF4 RID: 7924 RVA: 0x00049620 File Offset: 0x00047820
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:author", this.author);
			XmlHelper.WriteAttribute(sw, "w:date", this.date);
			XmlHelper.WriteAttribute(sw, "w:name", base.name);
			XmlHelper.WriteAttribute(sw, "w:colFirst", base.colFirst);
			XmlHelper.WriteAttribute(sw, "w:colLast", base.colLast);
			XmlHelper.WriteAttribute(sw, "w:displacedByCustomXml", base.displacedByCustomXml.ToString());
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			sw.Write("/>");
		}

		// Token: 0x17000B61 RID: 2913
		// (get) Token: 0x06001EF5 RID: 7925 RVA: 0x000496CA File Offset: 0x000478CA
		// (set) Token: 0x06001EF6 RID: 7926 RVA: 0x000496D2 File Offset: 0x000478D2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string author
		{
			get
			{
				return this.authorField;
			}
			set
			{
				this.authorField = value;
			}
		}

		// Token: 0x17000B62 RID: 2914
		// (get) Token: 0x06001EF7 RID: 7927 RVA: 0x000496DB File Offset: 0x000478DB
		// (set) Token: 0x06001EF8 RID: 7928 RVA: 0x000496E3 File Offset: 0x000478E3
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string date
		{
			get
			{
				return this.dateField;
			}
			set
			{
				this.dateField = value;
			}
		}

		// Token: 0x04000FA7 RID: 4007
		private string authorField;

		// Token: 0x04000FA8 RID: 4008
		private string dateField;
	}
}
