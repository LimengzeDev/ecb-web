using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000FD RID: 253
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_Style
	{
		// Token: 0x06000995 RID: 2453 RVA: 0x00017810 File Offset: 0x00015A10
		public static CT_Style Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Style
			{
				val = XmlHelper.ReadByte(node.Attributes["val"])
			};
		}

		// Token: 0x06000996 RID: 2454 RVA: 0x00017844 File Offset: 0x00015A44
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170003AE RID: 942
		// (get) Token: 0x06000997 RID: 2455 RVA: 0x00017884 File Offset: 0x00015A84
		// (set) Token: 0x06000998 RID: 2456 RVA: 0x0001788C File Offset: 0x00015A8C
		[XmlAttribute]
		public byte val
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

		// Token: 0x04000526 RID: 1318
		private byte valField;
	}
}
