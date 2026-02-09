using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000655 RID: 1621
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_TblGridCol
	{
		// Token: 0x06004470 RID: 17520 RVA: 0x000A3DA4 File Offset: 0x000A1FA4
		public static CT_TblGridCol Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_TblGridCol
			{
				w = XmlHelper.ReadULong(node.Attributes["w:w"])
			};
		}

		// Token: 0x06004471 RID: 17521 RVA: 0x000A3DD8 File Offset: 0x000A1FD8
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			sw.Write("/>");
		}

		// Token: 0x17001A0F RID: 6671
		// (get) Token: 0x06004472 RID: 17522 RVA: 0x000A3E09 File Offset: 0x000A2009
		// (set) Token: 0x06004473 RID: 17523 RVA: 0x000A3E11 File Offset: 0x000A2011
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong w
		{
			get
			{
				return this.wField;
			}
			set
			{
				this.wField = value;
			}
		}

		// Token: 0x17001A10 RID: 6672
		// (get) Token: 0x06004474 RID: 17524 RVA: 0x000A3E1A File Offset: 0x000A201A
		// (set) Token: 0x06004475 RID: 17525 RVA: 0x000A3E22 File Offset: 0x000A2022
		public bool wSpecified
		{
			get
			{
				return this.wFieldSpecified;
			}
			set
			{
				this.wFieldSpecified = value;
			}
		}

		// Token: 0x04002B41 RID: 11073
		private ulong wField;

		// Token: 0x04002B42 RID: 11074
		private bool wFieldSpecified;
	}
}
