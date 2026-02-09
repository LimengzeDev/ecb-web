using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200033D RID: 829
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_SdtDateMappingType
	{
		// Token: 0x060022A3 RID: 8867 RVA: 0x00059798 File Offset: 0x00057998
		public static CT_SdtDateMappingType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_SdtDateMappingType ct_SdtDateMappingType = new CT_SdtDateMappingType();
			if (node.Attributes["w:val"] != null)
			{
				ct_SdtDateMappingType.val = (ST_SdtDateMappingType)Enum.Parse(typeof(ST_SdtDateMappingType), node.Attributes["w:val"].Value);
			}
			return ct_SdtDateMappingType;
		}

		// Token: 0x060022A4 RID: 8868 RVA: 0x000597F4 File Offset: 0x000579F4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000CA0 RID: 3232
		// (get) Token: 0x060022A5 RID: 8869 RVA: 0x00059849 File Offset: 0x00057A49
		// (set) Token: 0x060022A6 RID: 8870 RVA: 0x00059851 File Offset: 0x00057A51
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_SdtDateMappingType val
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

		// Token: 0x17000CA1 RID: 3233
		// (get) Token: 0x060022A7 RID: 8871 RVA: 0x0005985A File Offset: 0x00057A5A
		// (set) Token: 0x060022A8 RID: 8872 RVA: 0x00059862 File Offset: 0x00057A62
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

		// Token: 0x04001374 RID: 4980
		private ST_SdtDateMappingType valField;

		// Token: 0x04001375 RID: 4981
		private bool valFieldSpecified;
	}
}
