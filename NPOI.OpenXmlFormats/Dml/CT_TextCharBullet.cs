using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000148 RID: 328
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TextCharBullet
	{
		// Token: 0x06000CCD RID: 3277 RVA: 0x0001C0A4 File Offset: 0x0001A2A4
		public static CT_TextCharBullet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextCharBullet
			{
				@char = XmlHelper.ReadString(node.Attributes["char"])
			};
		}

		// Token: 0x06000CCE RID: 3278 RVA: 0x0001C0D8 File Offset: 0x0001A2D8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "char", this.@char);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004D9 RID: 1241
		// (get) Token: 0x06000CCF RID: 3279 RVA: 0x0001C118 File Offset: 0x0001A318
		// (set) Token: 0x06000CD0 RID: 3280 RVA: 0x0001C120 File Offset: 0x0001A320
		[XmlAttribute]
		public string @char
		{
			get
			{
				return this.charField;
			}
			set
			{
				this.charField = value;
			}
		}

		// Token: 0x04000694 RID: 1684
		private string charField;
	}
}
