using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000CC RID: 204
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_PictureFormat
	{
		// Token: 0x060007BC RID: 1980 RVA: 0x00012154 File Offset: 0x00010354
		public static CT_PictureFormat Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_PictureFormat ct_PictureFormat = new CT_PictureFormat();
			if (node.Attributes["val"] != null)
			{
				ct_PictureFormat.val = (ST_PictureFormat)Enum.Parse(typeof(ST_PictureFormat), node.Attributes["val"].Value);
			}
			return ct_PictureFormat;
		}

		// Token: 0x060007BD RID: 1981 RVA: 0x000121B0 File Offset: 0x000103B0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000309 RID: 777
		// (get) Token: 0x060007BE RID: 1982 RVA: 0x00012205 File Offset: 0x00010405
		// (set) Token: 0x060007BF RID: 1983 RVA: 0x0001220D File Offset: 0x0001040D
		[XmlAttribute]
		public ST_PictureFormat val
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

		// Token: 0x0400044E RID: 1102
		private ST_PictureFormat valField;
	}
}
