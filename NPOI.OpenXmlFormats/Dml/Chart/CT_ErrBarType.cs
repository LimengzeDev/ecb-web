using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000DC RID: 220
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_ErrBarType
	{
		// Token: 0x06000860 RID: 2144 RVA: 0x00013CE0 File Offset: 0x00011EE0
		public static CT_ErrBarType Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ErrBarType ct_ErrBarType = new CT_ErrBarType();
			if (node.Attributes["val"] != null)
			{
				ct_ErrBarType.val = (ST_ErrBarType)Enum.Parse(typeof(ST_ErrBarType), node.Attributes["val"].Value);
			}
			return ct_ErrBarType;
		}

		// Token: 0x06000861 RID: 2145 RVA: 0x00013D3C File Offset: 0x00011F3C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x06000862 RID: 2146 RVA: 0x00013D91 File Offset: 0x00011F91
		public CT_ErrBarType()
		{
			this.valField = ST_ErrBarType.both;
		}

		// Token: 0x17000349 RID: 841
		// (get) Token: 0x06000863 RID: 2147 RVA: 0x00013DA0 File Offset: 0x00011FA0
		// (set) Token: 0x06000864 RID: 2148 RVA: 0x00013DA8 File Offset: 0x00011FA8
		[XmlAttribute]
		[DefaultValue(ST_ErrBarType.both)]
		public ST_ErrBarType val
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

		// Token: 0x040004A6 RID: 1190
		private ST_ErrBarType valField;
	}
}
