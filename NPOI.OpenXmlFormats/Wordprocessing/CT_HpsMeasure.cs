using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002A5 RID: 677
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_HpsMeasure
	{
		// Token: 0x06001E97 RID: 7831 RVA: 0x00048B14 File Offset: 0x00046D14
		public static CT_HpsMeasure Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_HpsMeasure
			{
				val = XmlHelper.ReadULong(node.Attributes["w:val"])
			};
		}

		// Token: 0x06001E98 RID: 7832 RVA: 0x00048B48 File Offset: 0x00046D48
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:val", this.val, true);
			sw.Write("/>");
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06001E99 RID: 7833 RVA: 0x00048B7A File Offset: 0x00046D7A
		// (set) Token: 0x06001E9A RID: 7834 RVA: 0x00048B82 File Offset: 0x00046D82
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong val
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

		// Token: 0x04000F93 RID: 3987
		private ulong valField;
	}
}
