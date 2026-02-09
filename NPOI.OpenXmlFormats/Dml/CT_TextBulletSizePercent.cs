using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000143 RID: 323
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_TextBulletSizePercent
	{
		// Token: 0x06000CB2 RID: 3250 RVA: 0x0001BE0C File Offset: 0x0001A00C
		public static CT_TextBulletSizePercent Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TextBulletSizePercent
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x06000CB3 RID: 3251 RVA: 0x0001BE40 File Offset: 0x0001A040
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x170004D1 RID: 1233
		// (get) Token: 0x06000CB4 RID: 3252 RVA: 0x0001BE80 File Offset: 0x0001A080
		// (set) Token: 0x06000CB5 RID: 3253 RVA: 0x0001BE88 File Offset: 0x0001A088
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

		// Token: 0x170004D2 RID: 1234
		// (get) Token: 0x06000CB6 RID: 3254 RVA: 0x0001BE98 File Offset: 0x0001A098
		// (set) Token: 0x06000CB7 RID: 3255 RVA: 0x0001BEA0 File Offset: 0x0001A0A0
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

		// Token: 0x04000662 RID: 1634
		private int valField;

		// Token: 0x04000663 RID: 1635
		private bool valFieldSpecified;
	}
}
