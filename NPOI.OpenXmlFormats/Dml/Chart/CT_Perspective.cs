using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F3 RID: 243
	[DesignerCategory("code")]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[Serializable]
	public class CT_Perspective
	{
		// Token: 0x06000923 RID: 2339 RVA: 0x0001657B File Offset: 0x0001477B
		public CT_Perspective()
		{
			this.valField = 30;
		}

		// Token: 0x06000924 RID: 2340 RVA: 0x0001658C File Offset: 0x0001478C
		public static CT_Perspective Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Perspective ct_Perspective = new CT_Perspective();
			if (node.Attributes["val"] != null)
			{
				ct_Perspective.val = XmlHelper.ReadByte(node.Attributes["val"]);
			}
			return ct_Perspective;
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x000165D4 File Offset: 0x000147D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			if (this.val != 30)
			{
				XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			}
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000387 RID: 903
		// (get) Token: 0x06000926 RID: 2342 RVA: 0x00016629 File Offset: 0x00014829
		// (set) Token: 0x06000927 RID: 2343 RVA: 0x00016631 File Offset: 0x00014831
		[XmlAttribute]
		[DefaultValue(typeof(byte), "30")]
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

		// Token: 0x040004FF RID: 1279
		private byte valField;
	}
}
