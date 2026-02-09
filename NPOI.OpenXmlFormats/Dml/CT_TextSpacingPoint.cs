using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000136 RID: 310
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextSpacingPoint
	{
		// Token: 0x06000BE7 RID: 3047 RVA: 0x0001A6B8 File Offset: 0x000188B8
		public static CT_TextSpacingPoint Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextSpacingPoint
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x06000BE8 RID: 3048 RVA: 0x0001A6EC File Offset: 0x000188EC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x17000496 RID: 1174
		// (get) Token: 0x06000BE9 RID: 3049 RVA: 0x0001A71C File Offset: 0x0001891C
		// (set) Token: 0x06000BEA RID: 3050 RVA: 0x0001A724 File Offset: 0x00018924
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

		// Token: 0x04000614 RID: 1556
		private int valField;
	}
}
