using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200065A RID: 1626
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblWidth
	{
		// Token: 0x06004485 RID: 17541 RVA: 0x000A40CC File Offset: 0x000A22CC
		public static CT_TblWidth Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_TblWidth ct_TblWidth = new CT_TblWidth();
			ct_TblWidth.w = XmlHelper.ReadString(node.Attributes["w:w"]);
			if (node.Attributes["w:type"] != null)
			{
				ct_TblWidth.type = (ST_TblWidth)Enum.Parse(typeof(ST_TblWidth), node.Attributes["w:type"].Value);
			}
			return ct_TblWidth;
		}

		// Token: 0x06004486 RID: 17542 RVA: 0x000A4144 File Offset: 0x000A2344
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			XmlHelper.WriteAttribute(sw, "w:type", this.type.ToString());
			sw.Write("/>");
		}

		// Token: 0x17001A14 RID: 6676
		// (get) Token: 0x06004487 RID: 17543 RVA: 0x000A4199 File Offset: 0x000A2399
		// (set) Token: 0x06004488 RID: 17544 RVA: 0x000A41A1 File Offset: 0x000A23A1
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17001A15 RID: 6677
		// (get) Token: 0x06004489 RID: 17545 RVA: 0x000A41AA File Offset: 0x000A23AA
		// (set) Token: 0x0600448A RID: 17546 RVA: 0x000A41B2 File Offset: 0x000A23B2
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_TblWidth type
		{
			get
			{
				return this.typeField;
			}
			set
			{
				this.typeField = value;
			}
		}

		// Token: 0x17001A16 RID: 6678
		// (get) Token: 0x0600448B RID: 17547 RVA: 0x000A41BB File Offset: 0x000A23BB
		// (set) Token: 0x0600448C RID: 17548 RVA: 0x000A41C3 File Offset: 0x000A23C3
		[XmlIgnore]
		public bool typeSpecified
		{
			get
			{
				return this.typeFieldSpecified;
			}
			set
			{
				this.typeFieldSpecified = value;
			}
		}

		// Token: 0x04002B49 RID: 11081
		private string wField;

		// Token: 0x04002B4A RID: 11082
		private ST_TblWidth typeField = ST_TblWidth.auto;

		// Token: 0x04002B4B RID: 11083
		private bool typeFieldSpecified = true;
	}
}
