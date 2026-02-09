using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x020003F7 RID: 1015
	[DebuggerStepThrough]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_AdjPoint2D
	{
		// Token: 0x06002761 RID: 10081 RVA: 0x0006ABC8 File Offset: 0x00068DC8
		public static CT_AdjPoint2D Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_AdjPoint2D
			{
				x = XmlHelper.ReadString(node.Attributes["x"]),
				y = XmlHelper.ReadString(node.Attributes["y"])
			};
		}

		// Token: 0x06002762 RID: 10082 RVA: 0x0006AC18 File Offset: 0x00068E18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "x", this.x);
			XmlHelper.WriteAttribute(sw, "y", this.y);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000E24 RID: 3620
		// (get) Token: 0x06002763 RID: 10083 RVA: 0x0006AC74 File Offset: 0x00068E74
		// (set) Token: 0x06002764 RID: 10084 RVA: 0x0006AC7C File Offset: 0x00068E7C
		[XmlAttribute]
		public string x
		{
			get
			{
				return this.xField;
			}
			set
			{
				this.xField = value;
			}
		}

		// Token: 0x17000E25 RID: 3621
		// (get) Token: 0x06002765 RID: 10085 RVA: 0x0006AC85 File Offset: 0x00068E85
		// (set) Token: 0x06002766 RID: 10086 RVA: 0x0006AC8D File Offset: 0x00068E8D
		[XmlAttribute]
		public string y
		{
			get
			{
				return this.yField;
			}
			set
			{
				this.yField = value;
			}
		}

		// Token: 0x04001A13 RID: 6675
		private string xField;

		// Token: 0x04001A14 RID: 6676
		private string yField;
	}
}
