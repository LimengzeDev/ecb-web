using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000028 RID: 40
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[Serializable]
	public class CT_HoleSize
	{
		// Token: 0x060001AB RID: 427 RVA: 0x000065AE File Offset: 0x000047AE
		public CT_HoleSize()
		{
			this.valField = 10;
		}

		// Token: 0x060001AC RID: 428 RVA: 0x000065C0 File Offset: 0x000047C0
		public static CT_HoleSize Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_HoleSize ct_HoleSize = new CT_HoleSize();
			if (node.Attributes["val"] != null)
			{
				ct_HoleSize.val = XmlHelper.ReadByte(node.Attributes["val"]);
			}
			return ct_HoleSize;
		}

		// Token: 0x060001AD RID: 429 RVA: 0x00006606 File Offset: 0x00004806
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x060001AE RID: 430 RVA: 0x00006646 File Offset: 0x00004846
		// (set) Token: 0x060001AF RID: 431 RVA: 0x0000664E File Offset: 0x0000484E
		[DefaultValue(typeof(byte), "10")]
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

		// Token: 0x040000BF RID: 191
		private byte valField;
	}
}
