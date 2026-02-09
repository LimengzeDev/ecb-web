using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x02000615 RID: 1557
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[Serializable]
	public class CT_Ind
	{
		// Token: 0x06003FE6 RID: 16358 RVA: 0x00096968 File Offset: 0x00094B68
		public CT_Ind()
		{
			this.firstLineField = -1L;
		}

		// Token: 0x06003FE7 RID: 16359 RVA: 0x00096978 File Offset: 0x00094B78
		public static CT_Ind Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Ind ct_Ind = new CT_Ind();
			ct_Ind.left = XmlHelper.ReadString(node.Attributes["w:left"]);
			ct_Ind.leftChars = XmlHelper.ReadString(node.Attributes["w:leftChars"]);
			ct_Ind.right = XmlHelper.ReadString(node.Attributes["w:right"]);
			ct_Ind.rightChars = XmlHelper.ReadString(node.Attributes["w:rightChars"]);
			ct_Ind.hanging = XmlHelper.ReadULong(node.Attributes["w:hanging"]);
			ct_Ind.hangingChars = XmlHelper.ReadString(node.Attributes["w:hangingChars"]);
			if (node.Attributes["w:firstLine"] != null)
			{
				ct_Ind.firstLine = XmlHelper.ReadLong(node.Attributes["w:firstLine"]);
			}
			ct_Ind.firstLineChars = XmlHelper.ReadString(node.Attributes["w:firstLineChars"]);
			return ct_Ind;
		}

		// Token: 0x06003FE8 RID: 16360 RVA: 0x00096A7C File Offset: 0x00094C7C
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:leftChars", this.leftChars);
			XmlHelper.WriteAttribute(sw, "w:left", this.left);
			XmlHelper.WriteAttribute(sw, "w:rightChars", this.rightChars);
			XmlHelper.WriteAttribute(sw, "w:right", this.right);
			XmlHelper.WriteAttribute(sw, "w:hangingChars", this.hangingChars);
			XmlHelper.WriteAttribute(sw, "w:hanging", this.hanging);
			XmlHelper.WriteAttribute(sw, "w:firstLineChars", this.firstLineChars);
			if (this.firstLineField >= 0L)
			{
				XmlHelper.WriteAttribute(sw, "w:firstLine", (double)this.firstLine, true);
			}
			sw.Write("/>");
		}

		// Token: 0x17001829 RID: 6185
		// (get) Token: 0x06003FE9 RID: 16361 RVA: 0x00096B3B File Offset: 0x00094D3B
		// (set) Token: 0x06003FEA RID: 16362 RVA: 0x00096B43 File Offset: 0x00094D43
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string left
		{
			get
			{
				return this.leftField;
			}
			set
			{
				this.leftField = value;
			}
		}

		// Token: 0x1700182A RID: 6186
		// (get) Token: 0x06003FEB RID: 16363 RVA: 0x00096B4C File Offset: 0x00094D4C
		// (set) Token: 0x06003FEC RID: 16364 RVA: 0x00096B54 File Offset: 0x00094D54
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string leftChars
		{
			get
			{
				return this.leftCharsField;
			}
			set
			{
				this.leftCharsField = value;
			}
		}

		// Token: 0x1700182B RID: 6187
		// (get) Token: 0x06003FED RID: 16365 RVA: 0x00096B5D File Offset: 0x00094D5D
		// (set) Token: 0x06003FEE RID: 16366 RVA: 0x00096B65 File Offset: 0x00094D65
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string right
		{
			get
			{
				return this.rightField;
			}
			set
			{
				this.rightField = value;
			}
		}

		// Token: 0x1700182C RID: 6188
		// (get) Token: 0x06003FEF RID: 16367 RVA: 0x00096B6E File Offset: 0x00094D6E
		// (set) Token: 0x06003FF0 RID: 16368 RVA: 0x00096B76 File Offset: 0x00094D76
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string rightChars
		{
			get
			{
				return this.rightCharsField;
			}
			set
			{
				this.rightCharsField = value;
			}
		}

		// Token: 0x1700182D RID: 6189
		// (get) Token: 0x06003FF1 RID: 16369 RVA: 0x00096B7F File Offset: 0x00094D7F
		// (set) Token: 0x06003FF2 RID: 16370 RVA: 0x00096B87 File Offset: 0x00094D87
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong hanging
		{
			get
			{
				return this.hangingField;
			}
			set
			{
				this.hangingField = value;
				this.hangingFieldSpecified = true;
			}
		}

		// Token: 0x1700182E RID: 6190
		// (get) Token: 0x06003FF3 RID: 16371 RVA: 0x00096B97 File Offset: 0x00094D97
		// (set) Token: 0x06003FF4 RID: 16372 RVA: 0x00096B9F File Offset: 0x00094D9F
		[XmlIgnore]
		public bool hangingSpecified
		{
			get
			{
				return this.hangingFieldSpecified;
			}
			set
			{
				this.hangingFieldSpecified = value;
			}
		}

		// Token: 0x1700182F RID: 6191
		// (get) Token: 0x06003FF5 RID: 16373 RVA: 0x00096BA8 File Offset: 0x00094DA8
		// (set) Token: 0x06003FF6 RID: 16374 RVA: 0x00096BB0 File Offset: 0x00094DB0
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string hangingChars
		{
			get
			{
				return this.hangingCharsField;
			}
			set
			{
				this.hangingCharsField = value;
			}
		}

		// Token: 0x17001830 RID: 6192
		// (get) Token: 0x06003FF7 RID: 16375 RVA: 0x00096BB9 File Offset: 0x00094DB9
		// (set) Token: 0x06003FF8 RID: 16376 RVA: 0x00096BC1 File Offset: 0x00094DC1
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public long firstLine
		{
			get
			{
				return this.firstLineField;
			}
			set
			{
				this.firstLineField = value;
			}
		}

		// Token: 0x17001831 RID: 6193
		// (get) Token: 0x06003FF9 RID: 16377 RVA: 0x00096BCA File Offset: 0x00094DCA
		// (set) Token: 0x06003FFA RID: 16378 RVA: 0x00096BD2 File Offset: 0x00094DD2
		[XmlIgnore]
		public bool firstLineSpecified
		{
			get
			{
				return this.firstLineFieldSpecified;
			}
			set
			{
				this.firstLineFieldSpecified = value;
			}
		}

		// Token: 0x17001832 RID: 6194
		// (get) Token: 0x06003FFB RID: 16379 RVA: 0x00096BDB File Offset: 0x00094DDB
		// (set) Token: 0x06003FFC RID: 16380 RVA: 0x00096BE3 File Offset: 0x00094DE3
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string firstLineChars
		{
			get
			{
				return this.firstLineCharsField;
			}
			set
			{
				this.firstLineCharsField = value;
			}
		}

		// Token: 0x06003FFD RID: 16381 RVA: 0x00096BEC File Offset: 0x00094DEC
		public bool IsSetLeft()
		{
			return !string.IsNullOrEmpty(this.leftField);
		}

		// Token: 0x06003FFE RID: 16382 RVA: 0x00096BFC File Offset: 0x00094DFC
		public bool IsSetRight()
		{
			return !string.IsNullOrEmpty(this.rightField);
		}

		// Token: 0x06003FFF RID: 16383 RVA: 0x00096C0C File Offset: 0x00094E0C
		public bool IsSetHanging()
		{
			return this.hangingField != 0UL;
		}

		// Token: 0x06004000 RID: 16384 RVA: 0x00096C1B File Offset: 0x00094E1B
		public bool IsSetFirstLine()
		{
			return this.firstLineField != 0L;
		}

		// Token: 0x040028B5 RID: 10421
		private string leftField;

		// Token: 0x040028B6 RID: 10422
		private string leftCharsField;

		// Token: 0x040028B7 RID: 10423
		private string rightField;

		// Token: 0x040028B8 RID: 10424
		private string rightCharsField;

		// Token: 0x040028B9 RID: 10425
		private ulong hangingField;

		// Token: 0x040028BA RID: 10426
		private bool hangingFieldSpecified;

		// Token: 0x040028BB RID: 10427
		private string hangingCharsField;

		// Token: 0x040028BC RID: 10428
		private long firstLineField;

		// Token: 0x040028BD RID: 10429
		private bool firstLineFieldSpecified;

		// Token: 0x040028BE RID: 10430
		private string firstLineCharsField;
	}
}
