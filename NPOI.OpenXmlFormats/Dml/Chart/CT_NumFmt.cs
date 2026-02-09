using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000AE RID: 174
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_NumFmt
	{
		// Token: 0x0600068B RID: 1675 RVA: 0x0000F46C File Offset: 0x0000D66C
		public static CT_NumFmt Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_NumFmt
			{
				formatCode = XmlHelper.ReadString(node.Attributes["formatCode"]),
				sourceLinked = XmlHelper.ReadBool(node.Attributes["sourceLinked"])
			};
		}

		// Token: 0x0600068C RID: 1676 RVA: 0x0000F4BC File Offset: 0x0000D6BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "formatCode", this.formatCode);
			XmlHelper.WriteAttribute(sw, "sourceLinked", this.sourceLinked, false);
			sw.Write("/>");
		}

		// Token: 0x1700029D RID: 669
		// (get) Token: 0x0600068D RID: 1677 RVA: 0x0000F508 File Offset: 0x0000D708
		// (set) Token: 0x0600068E RID: 1678 RVA: 0x0000F510 File Offset: 0x0000D710
		[XmlAttribute]
		public string formatCode
		{
			get
			{
				return this.formatCodeField;
			}
			set
			{
				this.formatCodeField = value;
			}
		}

		// Token: 0x1700029E RID: 670
		// (get) Token: 0x0600068F RID: 1679 RVA: 0x0000F519 File Offset: 0x0000D719
		// (set) Token: 0x06000690 RID: 1680 RVA: 0x0000F521 File Offset: 0x0000D721
		[XmlAttribute]
		public bool sourceLinked
		{
			get
			{
				return this.sourceLinkedField;
			}
			set
			{
				this.sourceLinkedField = value;
			}
		}

		// Token: 0x040003B3 RID: 947
		private string formatCodeField;

		// Token: 0x040003B4 RID: 948
		private bool sourceLinkedField;
	}
}
