using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x0200026F RID: 623
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_RgbColor
	{
		// Token: 0x06001ABF RID: 6847 RVA: 0x0003FD9C File Offset: 0x0003DF9C
		public static CT_RgbColor Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_RgbColor
			{
				rgb = XmlHelper.ReadBytes(node.Attributes["rgb"])
			};
		}

		// Token: 0x06001AC0 RID: 6848 RVA: 0x0003FDD0 File Offset: 0x0003DFD0
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "rgb", this.rgb);
			sw.Write("/>");
		}

		// Token: 0x17000A25 RID: 2597
		// (get) Token: 0x06001AC1 RID: 6849 RVA: 0x0003FDFF File Offset: 0x0003DFFF
		// (set) Token: 0x06001AC2 RID: 6850 RVA: 0x0003FE07 File Offset: 0x0003E007
		[XmlAttribute(DataType = "hexBinary")]
		public byte[] rgb
		{
			get
			{
				return this.rgbField;
			}
			set
			{
				this.rgbField = value;
			}
		}

		// Token: 0x04000E44 RID: 3652
		private byte[] rgbField;
	}
}
