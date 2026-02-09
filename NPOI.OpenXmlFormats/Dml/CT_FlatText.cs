using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml
{
	// Token: 0x02000176 RID: 374
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main", IsNullable = true)]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/main")]
	[Serializable]
	public class CT_FlatText
	{
		// Token: 0x06000E83 RID: 3715 RVA: 0x00020178 File Offset: 0x0001E378
		public CT_FlatText()
		{
			this.zField = 0L;
		}

		// Token: 0x06000E84 RID: 3716 RVA: 0x00020188 File Offset: 0x0001E388
		public static CT_FlatText Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FlatText
			{
				z = XmlHelper.ReadLong(node.Attributes["z"])
			};
		}

		// Token: 0x06000E85 RID: 3717 RVA: 0x000201BC File Offset: 0x0001E3BC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<a:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "z", (double)this.z);
			sw.Write(">");
			sw.Write(string.Format("</a:{0}>", nodeName));
		}

		// Token: 0x17000581 RID: 1409
		// (get) Token: 0x06000E86 RID: 3718 RVA: 0x00020208 File Offset: 0x0001E408
		// (set) Token: 0x06000E87 RID: 3719 RVA: 0x00020210 File Offset: 0x0001E410
		[DefaultValue(typeof(long), "0")]
		[XmlAttribute]
		public long z
		{
			get
			{
				return this.zField;
			}
			set
			{
				this.zField = value;
			}
		}

		// Token: 0x040007B0 RID: 1968
		private long zField;
	}
}
