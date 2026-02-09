using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000400 RID: 1024
	[DesignerCategory("code")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_Connection
	{
		// Token: 0x060027A8 RID: 10152 RVA: 0x0006B270 File Offset: 0x00069470
		public static CT_Connection Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Connection
			{
				id = XmlHelper.ReadUInt(node.Attributes["id"]),
				idx = XmlHelper.ReadUInt(node.Attributes["idx"])
			};
		}

		// Token: 0x060027A9 RID: 10153 RVA: 0x0006B2BF File Offset: 0x000694BF
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "id", this.id);
			XmlHelper.WriteAttribute(sw, "idx", this.idx);
			sw.Write("/>");
		}

		// Token: 0x17000E3E RID: 3646
		// (get) Token: 0x060027AA RID: 10154 RVA: 0x0006B2FF File Offset: 0x000694FF
		// (set) Token: 0x060027AB RID: 10155 RVA: 0x0006B307 File Offset: 0x00069507
		[XmlAttribute]
		public uint id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x17000E3F RID: 3647
		// (get) Token: 0x060027AC RID: 10156 RVA: 0x0006B310 File Offset: 0x00069510
		// (set) Token: 0x060027AD RID: 10157 RVA: 0x0006B318 File Offset: 0x00069518
		[XmlAttribute]
		public uint idx
		{
			get
			{
				return this.idxField;
			}
			set
			{
				this.idxField = value;
			}
		}

		// Token: 0x04001A2D RID: 6701
		private uint idField;

		// Token: 0x04001A2E RID: 6702
		private uint idxField;
	}
}
