using System;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000381 RID: 897
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_FtnEdnSepRef
	{
		// Token: 0x06002429 RID: 9257 RVA: 0x0005FA98 File Offset: 0x0005DC98
		public static CT_FtnEdnSepRef Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_FtnEdnSepRef
			{
				id = XmlHelper.ReadString(node.Attributes["w:id"])
			};
		}

		// Token: 0x0600242A RID: 9258 RVA: 0x0005FACC File Offset: 0x0005DCCC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:id", this.id);
			sw.Write("/>");
		}

		// Token: 0x17000D19 RID: 3353
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x0005FAFB File Offset: 0x0005DCFB
		// (set) Token: 0x0600242C RID: 9260 RVA: 0x0005FB03 File Offset: 0x0005DD03
		[XmlAttribute(DataType = "integer")]
		public string id
		{
			get
			{
				return this.idField;
			}
			set
			{
				this.idField = value;
			}
		}

		// Token: 0x04001514 RID: 5396
		private string idField;
	}
}
