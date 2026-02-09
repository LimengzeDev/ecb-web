using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x02000089 RID: 137
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Boolean
	{
		// Token: 0x06000523 RID: 1315 RVA: 0x0000BB6C File Offset: 0x00009D6C
		public CT_Boolean()
		{
			this.valField = true;
		}

		// Token: 0x1700022A RID: 554
		// (get) Token: 0x06000524 RID: 1316 RVA: 0x0000BB7B File Offset: 0x00009D7B
		// (set) Token: 0x06000525 RID: 1317 RVA: 0x0000BB88 File Offset: 0x00009D88
		[XmlAttribute]
		public int val
		{
			get
			{
				if (!this.valField)
				{
					return 0;
				}
				return 1;
			}
			set
			{
				this.valField = (value == 1);
			}
		}

		// Token: 0x06000526 RID: 1318 RVA: 0x0000BB98 File Offset: 0x00009D98
		public static CT_Boolean Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Boolean
			{
				val = XmlHelper.ReadInt(node.Attributes["val"])
			};
		}

		// Token: 0x06000527 RID: 1319 RVA: 0x0000BBCC File Offset: 0x00009DCC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x04000324 RID: 804
		private bool valField;
	}
}
