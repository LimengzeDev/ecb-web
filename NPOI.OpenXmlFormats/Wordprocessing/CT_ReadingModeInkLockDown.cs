using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x0200064D RID: 1613
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_ReadingModeInkLockDown
	{
		// Token: 0x06004415 RID: 17429 RVA: 0x000A2330 File Offset: 0x000A0530
		public static CT_ReadingModeInkLockDown Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_ReadingModeInkLockDown ct_ReadingModeInkLockDown = new CT_ReadingModeInkLockDown();
			if (node.Attributes["w:actualPg"] != null)
			{
				ct_ReadingModeInkLockDown.actualPg = (ST_OnOff)Enum.Parse(typeof(ST_OnOff), node.Attributes["w:actualPg"].Value);
			}
			ct_ReadingModeInkLockDown.w = XmlHelper.ReadULong(node.Attributes["w:w"]);
			ct_ReadingModeInkLockDown.h = XmlHelper.ReadULong(node.Attributes["w:h"]);
			ct_ReadingModeInkLockDown.fontSz = XmlHelper.ReadString(node.Attributes["w:fontSz"]);
			return ct_ReadingModeInkLockDown;
		}

		// Token: 0x06004416 RID: 17430 RVA: 0x000A23DC File Offset: 0x000A05DC
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<w:{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "w:actualPg", this.actualPg.ToString());
			XmlHelper.WriteAttribute(sw, "w:w", this.w);
			XmlHelper.WriteAttribute(sw, "w:h", this.h);
			XmlHelper.WriteAttribute(sw, "w:fontSz", this.fontSz);
			sw.Write(">");
			sw.Write(string.Format("</w:{0}>", nodeName));
		}

		// Token: 0x170019F2 RID: 6642
		// (get) Token: 0x06004417 RID: 17431 RVA: 0x000A2468 File Offset: 0x000A0668
		// (set) Token: 0x06004418 RID: 17432 RVA: 0x000A2470 File Offset: 0x000A0670
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ST_OnOff actualPg
		{
			get
			{
				return this.actualPgField;
			}
			set
			{
				this.actualPgField = value;
			}
		}

		// Token: 0x170019F3 RID: 6643
		// (get) Token: 0x06004419 RID: 17433 RVA: 0x000A2479 File Offset: 0x000A0679
		// (set) Token: 0x0600441A RID: 17434 RVA: 0x000A2481 File Offset: 0x000A0681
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

		// Token: 0x170019F4 RID: 6644
		// (get) Token: 0x0600441B RID: 17435 RVA: 0x000A248A File Offset: 0x000A068A
		// (set) Token: 0x0600441C RID: 17436 RVA: 0x000A2492 File Offset: 0x000A0692
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
		public ulong h
		{
			get
			{
				return this.hField;
			}
			set
			{
				this.hField = value;
			}
		}

		// Token: 0x170019F5 RID: 6645
		// (get) Token: 0x0600441D RID: 17437 RVA: 0x000A249B File Offset: 0x000A069B
		// (set) Token: 0x0600441E RID: 17438 RVA: 0x000A24A3 File Offset: 0x000A06A3
		[XmlAttribute(Form = XmlSchemaForm.Qualified, DataType = "integer")]
		public string fontSz
		{
			get
			{
				return this.fontSzField;
			}
			set
			{
				this.fontSzField = value;
			}
		}

		// Token: 0x04002B13 RID: 11027
		private ST_OnOff actualPgField;

		// Token: 0x04002B14 RID: 11028
		private ulong wField;

		// Token: 0x04002B15 RID: 11029
		private ulong hField;

		// Token: 0x04002B16 RID: 11030
		private string fontSzField;
	}
}
