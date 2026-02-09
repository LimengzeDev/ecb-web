using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000144 RID: 324
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextBulletSizePoint
	{
		// Token: 0x06000CB9 RID: 3257 RVA: 0x0001BEB4 File Offset: 0x0001A0B4
		public static CT_TextBulletSizePoint Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextBulletSizePoint
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x06000CBA RID: 3258 RVA: 0x0001BEE8 File Offset: 0x0001A0E8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004D3 RID: 1235
		// (get) Token: 0x06000CBB RID: 3259 RVA: 0x0001BF28 File Offset: 0x0001A128
		// (set) Token: 0x06000CBC RID: 3260 RVA: 0x0001BF30 File Offset: 0x0001A130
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
				this.valFieldSpecified = true;
			}
		}

		// Token: 0x170004D4 RID: 1236
		// (get) Token: 0x06000CBD RID: 3261 RVA: 0x0001BF40 File Offset: 0x0001A140
		// (set) Token: 0x06000CBE RID: 3262 RVA: 0x0001BF48 File Offset: 0x0001A148
		[XmlIgnore]
		public bool valSpecified
		{
			get
			{
				return this.valFieldSpecified;
			}
			set
			{
				this.valFieldSpecified = value;
			}
		}

		// Token: 0x04000664 RID: 1636
		private int valField;

		// Token: 0x04000665 RID: 1637
		private bool valFieldSpecified;
	}
}
