using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B6 RID: 694
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_MoveBookmark))]
	[Serializable]
	public class CT_Bookmark : CT_BookmarkRange
	{
		// Token: 0x06001EEE RID: 7918 RVA: 0x000493B0 File Offset: 0x000475B0
		public new static CT_Bookmark Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Bookmark ct_Bookmark = new CT_Bookmark();
			ct_Bookmark.name = XmlHelper.ReadString(node.Attributes["w:name"]);
			ct_Bookmark.colFirst = XmlHelper.ReadString(node.Attributes["w:colFirst"]);
			ct_Bookmark.colLast = XmlHelper.ReadString(node.Attributes["w:colLast"]);
			if (node.Attributes["w:displacedByCustomXml"] != null)
			{
				ct_Bookmark.displacedByCustomXml = (ST_DisplacedByCustomXml)Enum.Parse(typeof(ST_DisplacedByCustomXml), node.Attributes["w:displacedByCustomXml"].Value);
			}
			ct_Bookmark.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			return ct_Bookmark;
		}

		// Token: 0x06001EEF RID: 7919 RVA: 0x00049478 File Offset: 0x00047678
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			XmlHelper.WriteAttribute(sw, "w:name", this.name);
			XmlHelper.WriteAttribute(sw, "w:colFirst", base.colFirst);
			XmlHelper.WriteAttribute(sw, "w:colLast", base.colLast);
			if (base.displacedByCustomXml != ST_DisplacedByCustomXml.next)
			{
				XmlHelper.WriteAttribute(sw, "w:displacedByCustomXml", base.displacedByCustomXml.ToString());
			}
			sw.Write("/>");
		}

		// Token: 0x17000B60 RID: 2912
		// (get) Token: 0x06001EF0 RID: 7920 RVA: 0x00049508 File Offset: 0x00047708
		// (set) Token: 0x06001EF1 RID: 7921 RVA: 0x00049510 File Offset: 0x00047710
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x04000FA6 RID: 4006
		private string nameField;
	}
}
