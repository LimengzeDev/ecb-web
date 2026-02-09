using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000DE RID: 222
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_ErrValType
	{
		// Token: 0x06000865 RID: 2149 RVA: 0x00013DB1 File Offset: 0x00011FB1
		public CT_ErrValType()
		{
			this.valField = ST_ErrValType.fixedVal;
		}

		// Token: 0x06000866 RID: 2150 RVA: 0x00013DC0 File Offset: 0x00011FC0
		public static CT_ErrValType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ErrValType ct_ErrValType = new CT_ErrValType();
			if (node.Attributes["val"] != null)
			{
				ct_ErrValType.val = (ST_ErrValType)Enum.Parse(typeof(ST_ErrValType), node.Attributes["val"].Value);
			}
			return ct_ErrValType;
		}

		// Token: 0x06000867 RID: 2151 RVA: 0x00013E1C File Offset: 0x0001201C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700034A RID: 842
		// (get) Token: 0x06000868 RID: 2152 RVA: 0x00013E71 File Offset: 0x00012071
		// (set) Token: 0x06000869 RID: 2153 RVA: 0x00013E79 File Offset: 0x00012079
		[XmlAttribute]
		[DefaultValue(ST_ErrValType.fixedVal)]
		public ST_ErrValType val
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

		// Token: 0x040004AB RID: 1195
		private ST_ErrValType valField;
	}
}
