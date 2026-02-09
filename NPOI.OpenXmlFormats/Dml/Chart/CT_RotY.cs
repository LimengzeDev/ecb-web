using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Dml.Chart
{
	// Token: 0x020000F5 RID: 245
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/drawingml/2006/chart")]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_RotY
	{
		// Token: 0x0600092D RID: 2349 RVA: 0x000166F9 File Offset: 0x000148F9
		public CT_RotY()
		{
			this.valField = 0;
		}

		// Token: 0x0600092E RID: 2350 RVA: 0x00016708 File Offset: 0x00014908
		public static CT_RotY Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_RotY
			{
				val = XmlHelper.ReadUShort(node.Attributes["val"])
			};
		}

		// Token: 0x0600092F RID: 2351 RVA: 0x0001673C File Offset: 0x0001493C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<c:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "val", (int)this.val);
			sw.Write(">");
			sw.Write(string.Format("</c:{0}>", nodeName));
		}

		// Token: 0x17000389 RID: 905
		// (get) Token: 0x06000930 RID: 2352 RVA: 0x0001677C File Offset: 0x0001497C
		// (set) Token: 0x06000931 RID: 2353 RVA: 0x00016784 File Offset: 0x00014984
		[XmlAttribute]
		[DefaultValue(typeof(ushort), "0")]
		public ushort val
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

		// Token: 0x04000501 RID: 1281
		private ushort valField;
	}
}
