using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000D1 RID: 209
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_DLblPos
	{
		// Token: 0x17000329 RID: 809
		// (get) Token: 0x06000808 RID: 2056 RVA: 0x00012E07 File Offset: 0x00011007
		// (set) Token: 0x06000809 RID: 2057 RVA: 0x00012E0F File Offset: 0x0001100F
		[XmlAttribute]
		public ST_DLblPos val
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

		// Token: 0x0600080A RID: 2058 RVA: 0x00012E18 File Offset: 0x00011018
		public static CT_DLblPos Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_DLblPos ct_DLblPos = new CT_DLblPos();
			if (node.Attributes["val"] != null)
			{
				ct_DLblPos.val = (ST_DLblPos)Enum.Parse(typeof(ST_DLblPos), node.Attributes["val"].Value);
			}
			return ct_DLblPos;
		}

		// Token: 0x0600080B RID: 2059 RVA: 0x00012E74 File Offset: 0x00011074
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val.ToString());
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x04000472 RID: 1138
		private ST_DLblPos valField;
	}
}
