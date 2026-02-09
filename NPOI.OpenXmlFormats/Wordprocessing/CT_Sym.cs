using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000310 RID: 784
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Sym
	{
		// Token: 0x06002128 RID: 8488 RVA: 0x00052AFC File Offset: 0x00050CFC
		public static CT_Sym Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Sym
			{
				font = XmlHelper.ReadString(node.Attributes["w:font"]),
				@char = XmlHelper.ReadBytes(node.Attributes["w:char"])
			};
		}

		// Token: 0x06002129 RID: 8489 RVA: 0x00052B4C File Offset: 0x00050D4C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:font", this.font);
			XmlHelper.WriteAttribute(sw, "w:char", this.@char);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x17000C24 RID: 3108
		// (get) Token: 0x0600212A RID: 8490 RVA: 0x00052BA8 File Offset: 0x00050DA8
		// (set) Token: 0x0600212B RID: 8491 RVA: 0x00052BB0 File Offset: 0x00050DB0
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public string font
		{
			get
			{
				return this.fontField;
			}
			set
			{
				this.fontField = value;
			}
		}

		// Token: 0x17000C25 RID: 3109
		// (get) Token: 0x0600212C RID: 8492 RVA: 0x00052BB9 File Offset: 0x00050DB9
		// (set) Token: 0x0600212D RID: 8493 RVA: 0x00052BC1 File Offset: 0x00050DC1
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "hexBinary")]
		public byte[] @char
		{
			get
			{
				return this.charField;
			}
			set
			{
				this.charField = value;
			}
		}

		// Token: 0x0400125A RID: 4698
		private string fontField;

		// Token: 0x0400125B RID: 4699
		private byte[] charField;
	}
}
