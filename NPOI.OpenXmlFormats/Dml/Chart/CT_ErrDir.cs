using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000DA RID: 218
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_ErrDir
	{
		// Token: 0x0600085B RID: 2139 RVA: 0x00013C14 File Offset: 0x00011E14
		public static CT_ErrDir Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ErrDir ct_ErrDir = new CT_ErrDir();
			if (node.Attributes["val"] != null)
			{
				ct_ErrDir.val = (ST_ErrDir)Enum.Parse(typeof(ST_ErrDir), node.Attributes["val"].Value);
			}
			return ct_ErrDir;
		}

		// Token: 0x0600085C RID: 2140 RVA: 0x00013C70 File Offset: 0x00011E70
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000348 RID: 840
		// (get) Token: 0x0600085D RID: 2141 RVA: 0x00013CC5 File Offset: 0x00011EC5
		// (set) Token: 0x0600085E RID: 2142 RVA: 0x00013CCD File Offset: 0x00011ECD
		[XmlAttribute]
		public ST_ErrDir val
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

		// Token: 0x040004A2 RID: 1186
		private ST_ErrDir valField;
	}
}
