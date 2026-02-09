using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x0200016C RID: 364
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_DashStop
	{
		// Token: 0x06000E2E RID: 3630 RVA: 0x0001F52C File Offset: 0x0001D72C
		public static CT_DashStop Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_DashStop
			{
				d = XmlHelper.ReadInt(node.Attributes["d"]),
				sp = XmlHelper.ReadInt(node.Attributes["sp"])
			};
		}

		// Token: 0x06000E2F RID: 3631 RVA: 0x0001F57C File Offset: 0x0001D77C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "d", this.d);
			XmlHelper.WriteAttribute(sw, "sp", this.sp);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700055E RID: 1374
		// (get) Token: 0x06000E30 RID: 3632 RVA: 0x0001F5D8 File Offset: 0x0001D7D8
		// (set) Token: 0x06000E31 RID: 3633 RVA: 0x0001F5E0 File Offset: 0x0001D7E0
		[XmlAttribute]
		public int d
		{
			get
			{
				return this.dField;
			}
			set
			{
				this.dField = value;
			}
		}

		// Token: 0x1700055F RID: 1375
		// (get) Token: 0x06000E32 RID: 3634 RVA: 0x0001F5E9 File Offset: 0x0001D7E9
		// (set) Token: 0x06000E33 RID: 3635 RVA: 0x0001F5F1 File Offset: 0x0001D7F1
		[XmlAttribute]
		public int sp
		{
			get
			{
				return this.spField;
			}
			set
			{
				this.spField = value;
			}
		}

		// Token: 0x04000760 RID: 1888
		private int dField;

		// Token: 0x04000761 RID: 1889
		private int spField;
	}
}
