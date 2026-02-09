using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F7 RID: 247
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_RotX
	{
		// Token: 0x06000937 RID: 2359 RVA: 0x00016825 File Offset: 0x00014A25
		public CT_RotX()
		{
			this.valField = 0;
		}

		// Token: 0x06000938 RID: 2360 RVA: 0x00016834 File Offset: 0x00014A34
		public static CT_RotX Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_RotX
			{
				val = XmlHelper.ReadSByte(node.Attributes["val"])
			};
		}

		// Token: 0x06000939 RID: 2361 RVA: 0x00016868 File Offset: 0x00014A68
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x1700038B RID: 907
		// (get) Token: 0x0600093A RID: 2362 RVA: 0x000168A8 File Offset: 0x00014AA8
		// (set) Token: 0x0600093B RID: 2363 RVA: 0x000168B0 File Offset: 0x00014AB0
		[XmlAttribute]
		[DefaultValue(typeof(sbyte), "0")]
		public sbyte val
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

		// Token: 0x04000503 RID: 1283
		private sbyte valField;
	}
}
