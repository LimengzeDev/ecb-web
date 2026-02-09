using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033F RID: 831
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_CalendarType
	{
		// Token: 0x060022AA RID: 8874 RVA: 0x00059874 File Offset: 0x00057A74
		public static CT_CalendarType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_CalendarType ct_CalendarType = new CT_CalendarType();
			if (node.Attributes["w:val"] != null)
			{
				ct_CalendarType.val = (ST_CalendarType)Enum.Parse(typeof(ST_CalendarType), node.Attributes["w:val"].Value);
			}
			return ct_CalendarType;
		}

		// Token: 0x060022AB RID: 8875 RVA: 0x000598D0 File Offset: 0x00057AD0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CA2 RID: 3234
		// (get) Token: 0x060022AC RID: 8876 RVA: 0x00059925 File Offset: 0x00057B25
		// (set) Token: 0x060022AD RID: 8877 RVA: 0x0005992D File Offset: 0x00057B2D
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_CalendarType val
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

		// Token: 0x17000CA3 RID: 3235
		// (get) Token: 0x060022AE RID: 8878 RVA: 0x00059936 File Offset: 0x00057B36
		// (set) Token: 0x060022AF RID: 8879 RVA: 0x0005993E File Offset: 0x00057B3E
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x0400137A RID: 4986
		private ST_CalendarType valField;

		// Token: 0x0400137B RID: 4987
		private bool valFieldSpecified;
	}
}
