using System;
using System.IO;
using System.Xml;
using System.Xml.Schema;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x020001F0 RID: 496
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", IsNullable = true)]
	public class CT_RangeSet
	{
		// Token: 0x06001267 RID: 4711 RVA: 0x0002BDDC File Offset: 0x00029FDC
		public static CT_RangeSet Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_RangeSet ct_RangeSet = new CT_RangeSet();
			if (node.Attributes["i1"] != null)
			{
				ct_RangeSet.i1 = XmlHelper.ReadUInt(node.Attributes["i1"]);
			}
			if (node.Attributes["i2"] != null)
			{
				ct_RangeSet.i2 = XmlHelper.ReadUInt(node.Attributes["i2"]);
			}
			if (node.Attributes["i3"] != null)
			{
				ct_RangeSet.i3 = XmlHelper.ReadUInt(node.Attributes["i3"]);
			}
			if (node.Attributes["i4"] != null)
			{
				ct_RangeSet.i4 = XmlHelper.ReadUInt(node.Attributes["i4"]);
			}
			ct_RangeSet.@ref = XmlHelper.ReadString(node.Attributes["ref"]);
			ct_RangeSet.name = XmlHelper.ReadString(node.Attributes["name"]);
			ct_RangeSet.sheet = XmlHelper.ReadString(node.Attributes["sheet"]);
			ct_RangeSet.id = XmlHelper.ReadString(node.Attributes["r:id"]);
			return ct_RangeSet;
		}

		// Token: 0x06001268 RID: 4712 RVA: 0x0002BF18 File Offset: 0x0002A118
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "i1", this.i1);
			XmlHelper.WriteAttribute(sw, "i2", this.i2);
			XmlHelper.WriteAttribute(sw, "i3", this.i3);
			XmlHelper.WriteAttribute(sw, "i4", this.i4);
			XmlHelper.WriteAttribute(sw, "ref", this.@ref);
			XmlHelper.WriteAttribute(sw, "name", this.name);
			XmlHelper.WriteAttribute(sw, "sheet", this.sheet);
			XmlHelper.WriteAttribute(sw, "r:id", this.id);
			sw.Write(">");
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x170006DD RID: 1757
		// (get) Token: 0x06001269 RID: 4713 RVA: 0x0002BFDA File Offset: 0x0002A1DA
		// (set) Token: 0x0600126A RID: 4714 RVA: 0x0002BFE2 File Offset: 0x0002A1E2
		[XmlAttribute]
		public uint i1
		{
			get
			{
				return this.i1Field;
			}
			set
			{
				this.i1Field = value;
			}
		}

		// Token: 0x170006DE RID: 1758
		// (get) Token: 0x0600126B RID: 4715 RVA: 0x0002BFEB File Offset: 0x0002A1EB
		// (set) Token: 0x0600126C RID: 4716 RVA: 0x0002BFF3 File Offset: 0x0002A1F3
		[XmlIgnore]
		public bool i1Specified
		{
			get
			{
				return this.i1FieldSpecified;
			}
			set
			{
				this.i1FieldSpecified = value;
			}
		}

		// Token: 0x170006DF RID: 1759
		// (get) Token: 0x0600126D RID: 4717 RVA: 0x0002BFFC File Offset: 0x0002A1FC
		// (set) Token: 0x0600126E RID: 4718 RVA: 0x0002C004 File Offset: 0x0002A204
		[XmlAttribute]
		public uint i2
		{
			get
			{
				return this.i2Field;
			}
			set
			{
				this.i2Field = value;
			}
		}

		// Token: 0x170006E0 RID: 1760
		// (get) Token: 0x0600126F RID: 4719 RVA: 0x0002C00D File Offset: 0x0002A20D
		// (set) Token: 0x06001270 RID: 4720 RVA: 0x0002C015 File Offset: 0x0002A215
		[XmlIgnore]
		public bool i2Specified
		{
			get
			{
				return this.i2FieldSpecified;
			}
			set
			{
				this.i2FieldSpecified = value;
			}
		}

		// Token: 0x170006E1 RID: 1761
		// (get) Token: 0x06001271 RID: 4721 RVA: 0x0002C01E File Offset: 0x0002A21E
		// (set) Token: 0x06001272 RID: 4722 RVA: 0x0002C026 File Offset: 0x0002A226
		[XmlAttribute]
		public uint i3
		{
			get
			{
				return this.i3Field;
			}
			set
			{
				this.i3Field = value;
			}
		}

		// Token: 0x170006E2 RID: 1762
		// (get) Token: 0x06001273 RID: 4723 RVA: 0x0002C02F File Offset: 0x0002A22F
		// (set) Token: 0x06001274 RID: 4724 RVA: 0x0002C037 File Offset: 0x0002A237
		[XmlIgnore]
		public bool i3Specified
		{
			get
			{
				return this.i3FieldSpecified;
			}
			set
			{
				this.i3FieldSpecified = value;
			}
		}

		// Token: 0x170006E3 RID: 1763
		// (get) Token: 0x06001275 RID: 4725 RVA: 0x0002C040 File Offset: 0x0002A240
		// (set) Token: 0x06001276 RID: 4726 RVA: 0x0002C048 File Offset: 0x0002A248
		[XmlAttribute]
		public uint i4
		{
			get
			{
				return this.i4Field;
			}
			set
			{
				this.i4Field = value;
			}
		}

		// Token: 0x170006E4 RID: 1764
		// (get) Token: 0x06001277 RID: 4727 RVA: 0x0002C051 File Offset: 0x0002A251
		// (set) Token: 0x06001278 RID: 4728 RVA: 0x0002C059 File Offset: 0x0002A259
		[XmlIgnore]
		public bool i4Specified
		{
			get
			{
				return this.i4FieldSpecified;
			}
			set
			{
				this.i4FieldSpecified = value;
			}
		}

		// Token: 0x170006E5 RID: 1765
		// (get) Token: 0x06001279 RID: 4729 RVA: 0x0002C062 File Offset: 0x0002A262
		// (set) Token: 0x0600127A RID: 4730 RVA: 0x0002C06A File Offset: 0x0002A26A
		[XmlAttribute]
		public string @ref
		{
			get
			{
				return this.refField;
			}
			set
			{
				this.refField = value;
			}
		}

		// Token: 0x170006E6 RID: 1766
		// (get) Token: 0x0600127B RID: 4731 RVA: 0x0002C073 File Offset: 0x0002A273
		// (set) Token: 0x0600127C RID: 4732 RVA: 0x0002C07B File Offset: 0x0002A27B
		[XmlAttribute]
		public string name
		{
			get
			{
				return this.nameField;
			}
			set
			{
				this.nameField = value;
			}
		}

		// Token: 0x170006E7 RID: 1767
		// (get) Token: 0x0600127D RID: 4733 RVA: 0x0002C084 File Offset: 0x0002A284
		// (set) Token: 0x0600127E RID: 4734 RVA: 0x0002C08C File Offset: 0x0002A28C
		[XmlAttribute]
		public string sheet
		{
			get
			{
				return this.sheetField;
			}
			set
			{
				this.sheetField = value;
			}
		}

		// Token: 0x170006E8 RID: 1768
		// (get) Token: 0x0600127F RID: 4735 RVA: 0x0002C095 File Offset: 0x0002A295
		// (set) Token: 0x06001280 RID: 4736 RVA: 0x0002C09D File Offset: 0x0002A29D
		[XmlAttribute(Form = XmlSchemaForm.Qualified, Namespace = "http://schemas.openxmlformats.org/officeDocument/2006/relationships")]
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

		// Token: 0x04000A4C RID: 2636
		private uint i1Field;

		// Token: 0x04000A4D RID: 2637
		private bool i1FieldSpecified;

		// Token: 0x04000A4E RID: 2638
		private uint i2Field;

		// Token: 0x04000A4F RID: 2639
		private bool i2FieldSpecified;

		// Token: 0x04000A50 RID: 2640
		private uint i3Field;

		// Token: 0x04000A51 RID: 2641
		private bool i3FieldSpecified;

		// Token: 0x04000A52 RID: 2642
		private uint i4Field;

		// Token: 0x04000A53 RID: 2643
		private bool i4FieldSpecified;

		// Token: 0x04000A54 RID: 2644
		private string refField;

		// Token: 0x04000A55 RID: 2645
		private string nameField;

		// Token: 0x04000A56 RID: 2646
		private string sheetField;

		// Token: 0x04000A57 RID: 2647
		private string idField;
	}
}
