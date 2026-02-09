using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000135 RID: 309
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextSpacingPercent
	{
		// Token: 0x06000BE2 RID: 3042 RVA: 0x0001A63C File Offset: 0x0001883C
		public static CT_TextSpacingPercent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextSpacingPercent
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x06000BE3 RID: 3043 RVA: 0x0001A670 File Offset: 0x00018870
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write("/>");
		}

		// Token: 0x17000495 RID: 1173
		// (get) Token: 0x06000BE4 RID: 3044 RVA: 0x0001A69F File Offset: 0x0001889F
		// (set) Token: 0x06000BE5 RID: 3045 RVA: 0x0001A6A7 File Offset: 0x000188A7
		[XmlAttribute]
		public int val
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

		// Token: 0x04000613 RID: 1555
		private int valField;
	}
}
