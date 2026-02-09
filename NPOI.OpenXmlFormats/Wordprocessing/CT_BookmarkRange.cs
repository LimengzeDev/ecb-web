using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002B5 RID: 693
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlInclude(typeof(CT_Bookmark))]
	[XmlInclude(typeof(CT_MoveBookmark))]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_BookmarkRange : CT_MarkupRange
	{
		// Token: 0x17000B5E RID: 2910
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x00049383 File Offset: 0x00047583
		// (set) Token: 0x06001EEA RID: 7914 RVA: 0x0004938B File Offset: 0x0004758B
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string colFirst
		{
			get
			{
				return this.colFirstField;
			}
			set
			{
				this.colFirstField = value;
			}
		}

		// Token: 0x17000B5F RID: 2911
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x00049394 File Offset: 0x00047594
		// (set) Token: 0x06001EEC RID: 7916 RVA: 0x0004939C File Offset: 0x0004759C
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string colLast
		{
			get
			{
				return this.colLastField;
			}
			set
			{
				this.colLastField = value;
			}
		}

		// Token: 0x04000FA4 RID: 4004
		private string colFirstField;

		// Token: 0x04000FA5 RID: 4005
		private string colLastField;
	}
}
