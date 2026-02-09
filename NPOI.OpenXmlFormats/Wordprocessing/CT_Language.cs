using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200035A RID: 858
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Language
	{
		// Token: 0x06002326 RID: 8998 RVA: 0x0005A894 File Offset: 0x00058A94
		public static CT_Language Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Language
			{
				val = XmlHelper.ReadString(node.Attributes["w:val"]),
				eastAsia = XmlHelper.ReadString(node.Attributes["w:eastAsia"]),
				bidi = XmlHelper.ReadString(node.Attributes["w:bidi"])
			};
		}

		// Token: 0x06002327 RID: 8999 RVA: 0x0005A900 File Offset: 0x00058B00
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val);
			XmlHelper.WriteAttribute(sw, "w:eastAsia", this.eastAsia);
			XmlHelper.WriteAttribute(sw, "w:bidi", this.bidi);
			sw.Write("/>");
		}

		// Token: 0x17000CCD RID: 3277
		// (get) Token: 0x06002328 RID: 9000 RVA: 0x0005A95C File Offset: 0x00058B5C
		// (set) Token: 0x06002329 RID: 9001 RVA: 0x0005A964 File Offset: 0x00058B64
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

		// Token: 0x17000CCE RID: 3278
		// (get) Token: 0x0600232A RID: 9002 RVA: 0x0005A96D File Offset: 0x00058B6D
		// (set) Token: 0x0600232B RID: 9003 RVA: 0x0005A975 File Offset: 0x00058B75
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string eastAsia
		{
			get
			{
				return this.eastAsiaField;
			}
			set
			{
				this.eastAsiaField = value;
			}
		}

		// Token: 0x17000CCF RID: 3279
		// (get) Token: 0x0600232C RID: 9004 RVA: 0x0005A97E File Offset: 0x00058B7E
		// (set) Token: 0x0600232D RID: 9005 RVA: 0x0005A986 File Offset: 0x00058B86
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string bidi
		{
			get
			{
				return this.bidiField;
			}
			set
			{
				this.bidiField = value;
			}
		}

		// Token: 0x0400141D RID: 5149
		private string valField;

		// Token: 0x0400141E RID: 5150
		private string eastAsiaField;

		// Token: 0x0400141F RID: 5151
		private string bidiField;
	}
}
