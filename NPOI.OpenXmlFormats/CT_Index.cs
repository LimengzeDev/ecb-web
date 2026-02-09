using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats
{
	// Token: 0x02000557 RID: 1367
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[DebuggerStepThrough]
	[DesignerCategory("code")]
	[Serializable]
	public class CT_Index
	{
		// Token: 0x06003640 RID: 13888 RVA: 0x0008601C File Offset: 0x0008421C
		public static CT_Index Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Index
			{
				v = XmlHelper.ReadUInt(node.Attributes["v"])
			};
		}

		// Token: 0x06003641 RID: 13889 RVA: 0x00086050 File Offset: 0x00084250
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "v", this.v);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17001405 RID: 5125
		// (get) Token: 0x06003642 RID: 13890 RVA: 0x00086090 File Offset: 0x00084290
		// (set) Token: 0x06003643 RID: 13891 RVA: 0x00086098 File Offset: 0x00084298
		[XmlAttribute]
		public uint v
		{
			get
			{
				return this.vField;
			}
			set
			{
				this.vField = value;
			}
		}

		// Token: 0x04002280 RID: 8832
		private uint vField;
	}
}
