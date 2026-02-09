using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A6 RID: 166
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_AxPos
	{
		// Token: 0x0600064F RID: 1615 RVA: 0x0000E954 File Offset: 0x0000CB54
		public static CT_AxPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_AxPos ct_AxPos = new CT_AxPos();
			if (node.Attributes["val"] != null)
			{
				ct_AxPos.val = (ST_AxPos)Enum.Parse(typeof(ST_AxPos), node.Attributes["val"].Value);
			}
			return ct_AxPos;
		}

		// Token: 0x06000650 RID: 1616 RVA: 0x0000E9B0 File Offset: 0x0000CBB0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700028B RID: 651
		// (get) Token: 0x06000651 RID: 1617 RVA: 0x0000EA05 File Offset: 0x0000CC05
		// (set) Token: 0x06000652 RID: 1618 RVA: 0x0000EA0D File Offset: 0x0000CC0D
		[XmlAttribute]
		public ST_AxPos val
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

		// Token: 0x0400039C RID: 924
		private ST_AxPos valField;
	}
}
