using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000169 RID: 361
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[Serializable]
	public class CT_LineJoinMiterProperties
	{
		// Token: 0x06000E20 RID: 3616 RVA: 0x0001F3B0 File Offset: 0x0001D5B0
		public static CT_LineJoinMiterProperties Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_LineJoinMiterProperties
			{
				lim = XmlHelper.ReadInt(node.Attributes["lim"])
			};
		}

		// Token: 0x06000E21 RID: 3617 RVA: 0x0001F3E4 File Offset: 0x0001D5E4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "lim", this.lim);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x1700055A RID: 1370
		// (get) Token: 0x06000E22 RID: 3618 RVA: 0x0001F424 File Offset: 0x0001D624
		// (set) Token: 0x06000E23 RID: 3619 RVA: 0x0001F42C File Offset: 0x0001D62C
		[XmlAttribute]
		public int lim
		{
			get
			{
				return this.limField;
			}
			set
			{
				this.limField = value;
			}
		}

		// Token: 0x1700055B RID: 1371
		// (get) Token: 0x06000E24 RID: 3620 RVA: 0x0001F435 File Offset: 0x0001D635
		// (set) Token: 0x06000E25 RID: 3621 RVA: 0x0001F43D File Offset: 0x0001D63D
		[XmlIgnore]
		public bool limSpecified
		{
			get
			{
				return this.limFieldSpecified;
			}
			set
			{
				this.limFieldSpecified = value;
			}
		}

		// Token: 0x04000750 RID: 1872
		private int limField;

		// Token: 0x04000751 RID: 1873
		private bool limFieldSpecified;
	}
}
