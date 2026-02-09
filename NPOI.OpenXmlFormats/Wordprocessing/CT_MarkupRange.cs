using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B4 RID: 692
	[XmlInclude(typeof(CT_MoveBookmark))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_Bookmark))]
	[XmlInclude(typeof(CT_BookmarkRange))]
	[Serializable]
	public class CT_MarkupRange : CT_Markup
	{
		// Token: 0x06001EE2 RID: 7906 RVA: 0x00049284 File Offset: 0x00047484
		public new static CT_MarkupRange Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_MarkupRange ct_MarkupRange = new CT_MarkupRange();
			if (node.Attributes["w:displacedByCustomXml"] != null)
			{
				ct_MarkupRange.displacedByCustomXml = (ST_DisplacedByCustomXml)Enum.Parse(typeof(ST_DisplacedByCustomXml), node.Attributes["w:displacedByCustomXml"].Value);
			}
			ct_MarkupRange.id = XmlHelper.ReadString(node.Attributes["w:id"]);
			return ct_MarkupRange;
		}

		// Token: 0x06001EE3 RID: 7907 RVA: 0x000492FC File Offset: 0x000474FC
		internal new void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			if (this.displacedByCustomXml != ST_DisplacedByCustomXml.next)
			{
				XmlHelper.WriteAttribute(sw, "w:displacedByCustomXml", this.displacedByCustomXml.ToString());
			}
			XmlHelper.WriteAttribute(sw, "w:id", base.id);
			sw.Write("/>");
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06001EE4 RID: 7908 RVA: 0x00049359 File Offset: 0x00047559
		// (set) Token: 0x06001EE5 RID: 7909 RVA: 0x00049361 File Offset: 0x00047561
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_DisplacedByCustomXml displacedByCustomXml
		{
			get
			{
				return this.displacedByCustomXmlField;
			}
			set
			{
				this.displacedByCustomXmlField = value;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06001EE6 RID: 7910 RVA: 0x0004936A File Offset: 0x0004756A
		// (set) Token: 0x06001EE7 RID: 7911 RVA: 0x00049372 File Offset: 0x00047572
		[XmlIgnore]
		public bool displacedByCustomXmlSpecified
		{
			get
			{
				return this.displacedByCustomXmlFieldSpecified;
			}
			set
			{
				this.displacedByCustomXmlFieldSpecified = value;
			}
		}

		// Token: 0x04000FA2 RID: 4002
		private ST_DisplacedByCustomXml displacedByCustomXmlField;

		// Token: 0x04000FA3 RID: 4003
		private bool displacedByCustomXmlFieldSpecified;
	}
}
