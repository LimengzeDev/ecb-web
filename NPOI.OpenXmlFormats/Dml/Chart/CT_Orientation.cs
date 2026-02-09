using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000A4 RID: 164
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Orientation
	{
		// Token: 0x0600064A RID: 1610 RVA: 0x0000E87F File Offset: 0x0000CA7F
		public CT_Orientation()
		{
			this.valField = ST_Orientation.minMax;
		}

		// Token: 0x0600064B RID: 1611 RVA: 0x0000E890 File Offset: 0x0000CA90
		public static CT_Orientation Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Orientation ct_Orientation = new CT_Orientation();
			if (node.Attributes["val"] != null)
			{
				ct_Orientation.val = (ST_Orientation)Enum.Parse(typeof(ST_Orientation), node.Attributes["val"].Value);
			}
			return ct_Orientation;
		}

		// Token: 0x0600064C RID: 1612 RVA: 0x0000E8EC File Offset: 0x0000CAEC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700028A RID: 650
		// (get) Token: 0x0600064D RID: 1613 RVA: 0x0000E941 File Offset: 0x0000CB41
		// (set) Token: 0x0600064E RID: 1614 RVA: 0x0000E949 File Offset: 0x0000CB49
		[XmlAttribute]
		public ST_Orientation val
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

		// Token: 0x04000398 RID: 920
		private ST_Orientation valField;
	}
}
