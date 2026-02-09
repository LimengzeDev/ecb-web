using System;
using System.ComponentModel;
using System.IO;
using System.Xml;
using System.Xml.Serialization;
using NPOI.OpenXml4Net.Util;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000270 RID: 624
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot("color", Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[Serializable]
	public class CT_Color
	{
		// Token: 0x17000A26 RID: 2598
		// (get) Token: 0x06001AC4 RID: 6852 RVA: 0x0003FE18 File Offset: 0x0003E018
		// (set) Token: 0x06001AC5 RID: 6853 RVA: 0x0003FE20 File Offset: 0x0003E020
		[XmlAttribute]
		public bool auto
		{
			get
			{
				return this.autoField;
			}
			set
			{
				this.autoField = value;
				this.autoSpecified = true;
			}
		}

		// Token: 0x17000A27 RID: 2599
		// (get) Token: 0x06001AC6 RID: 6854 RVA: 0x0003FE30 File Offset: 0x0003E030
		// (set) Token: 0x06001AC7 RID: 6855 RVA: 0x0003FE38 File Offset: 0x0003E038
		[XmlIgnore]
		public bool autoSpecified
		{
			get
			{
				return this.autoSpecifiedField;
			}
			set
			{
				this.autoSpecifiedField = value;
			}
		}

		// Token: 0x06001AC8 RID: 6856 RVA: 0x0003FE41 File Offset: 0x0003E041
		public bool IsSetAuto()
		{
			return this.autoSpecifiedField;
		}

		// Token: 0x17000A28 RID: 2600
		// (get) Token: 0x06001AC9 RID: 6857 RVA: 0x0003FE49 File Offset: 0x0003E049
		// (set) Token: 0x06001ACA RID: 6858 RVA: 0x0003FE51 File Offset: 0x0003E051
		[XmlAttribute]
		public uint indexed
		{
			get
			{
				return this.indexedField;
			}
			set
			{
				this.indexedField = value;
				this.indexedSpecifiedField = true;
			}
		}

		// Token: 0x17000A29 RID: 2601
		// (get) Token: 0x06001ACB RID: 6859 RVA: 0x0003FE61 File Offset: 0x0003E061
		// (set) Token: 0x06001ACC RID: 6860 RVA: 0x0003FE69 File Offset: 0x0003E069
		[XmlIgnore]
		public bool indexedSpecified
		{
			get
			{
				return this.indexedSpecifiedField;
			}
			set
			{
				this.indexedSpecifiedField = value;
			}
		}

		// Token: 0x06001ACD RID: 6861 RVA: 0x0003FE72 File Offset: 0x0003E072
		public bool IsSetIndexed()
		{
			return this.indexedSpecified;
		}

		// Token: 0x17000A2A RID: 2602
		// (get) Token: 0x06001ACE RID: 6862 RVA: 0x0003FE7A File Offset: 0x0003E07A
		// (set) Token: 0x06001ACF RID: 6863 RVA: 0x0003FE82 File Offset: 0x0003E082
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
				this.rgbSpecified = true;
			}
		}

		// Token: 0x17000A2B RID: 2603
		// (get) Token: 0x06001AD0 RID: 6864 RVA: 0x0003FE92 File Offset: 0x0003E092
		// (set) Token: 0x06001AD1 RID: 6865 RVA: 0x0003FE9A File Offset: 0x0003E09A
		[XmlIgnore]
		public bool rgbSpecified
		{
			get
			{
				return this.rgbSpecifiedField;
			}
			set
			{
				this.rgbSpecifiedField = value;
			}
		}

		// Token: 0x06001AD2 RID: 6866 RVA: 0x0003FEA3 File Offset: 0x0003E0A3
		public void SetRgb(byte R, byte G, byte B)
		{
			this.rgbField = new byte[4];
			this.rgbField[0] = 0;
			this.rgbField[1] = R;
			this.rgbField[2] = G;
			this.rgbField[3] = B;
			this.rgbSpecified = true;
		}

		// Token: 0x06001AD3 RID: 6867 RVA: 0x0003FEDC File Offset: 0x0003E0DC
		public bool IsSetRgb()
		{
			return this.rgbSpecified;
		}

		// Token: 0x06001AD4 RID: 6868 RVA: 0x0003FEE4 File Offset: 0x0003E0E4
		public void SetRgb(byte[] rgb)
		{
			this.rgbField = new byte[rgb.Length];
			Array.Copy(rgb, this.rgbField, rgb.Length);
			this.rgbSpecified = true;
		}

		// Token: 0x06001AD5 RID: 6869 RVA: 0x0003FF0C File Offset: 0x0003E10C
		public byte[] GetRgb()
		{
			if (this.rgbField == null)
			{
				return null;
			}
			byte[] array = new byte[this.rgbField.Length];
			Array.Copy(this.rgbField, array, this.rgbField.Length);
			return array;
		}

		// Token: 0x17000A2C RID: 2604
		// (get) Token: 0x06001AD6 RID: 6870 RVA: 0x0003FF46 File Offset: 0x0003E146
		// (set) Token: 0x06001AD7 RID: 6871 RVA: 0x0003FF4E File Offset: 0x0003E14E
		[XmlAttribute]
		public uint theme
		{
			get
			{
				return this.themeField;
			}
			set
			{
				this.themeField = value;
				this.themeSpecifiedField = true;
			}
		}

		// Token: 0x17000A2D RID: 2605
		// (get) Token: 0x06001AD8 RID: 6872 RVA: 0x0003FF5E File Offset: 0x0003E15E
		// (set) Token: 0x06001AD9 RID: 6873 RVA: 0x0003FF66 File Offset: 0x0003E166
		[XmlIgnore]
		public bool themeSpecified
		{
			get
			{
				return this.themeSpecifiedField;
			}
			set
			{
				this.themeSpecifiedField = value;
			}
		}

		// Token: 0x06001ADA RID: 6874 RVA: 0x0003FF6F File Offset: 0x0003E16F
		public bool IsSetTheme()
		{
			return this.themeSpecified;
		}

		// Token: 0x17000A2E RID: 2606
		// (get) Token: 0x06001ADB RID: 6875 RVA: 0x0003FF77 File Offset: 0x0003E177
		// (set) Token: 0x06001ADC RID: 6876 RVA: 0x0003FF7F File Offset: 0x0003E17F
		[DefaultValue(0.0)]
		[XmlAttribute]
		public double tint
		{
			get
			{
				return this.tintField;
			}
			set
			{
				this.tintField = value;
				this.tintSpecified = true;
			}
		}

		// Token: 0x17000A2F RID: 2607
		// (get) Token: 0x06001ADD RID: 6877 RVA: 0x0003FF8F File Offset: 0x0003E18F
		// (set) Token: 0x06001ADE RID: 6878 RVA: 0x0003FF97 File Offset: 0x0003E197
		[XmlIgnore]
		public bool tintSpecified
		{
			get
			{
				return this.tintSpecifiedField;
			}
			set
			{
				this.tintSpecifiedField = value;
			}
		}

		// Token: 0x06001ADF RID: 6879 RVA: 0x0003FFA0 File Offset: 0x0003E1A0
		public bool IsSetTint()
		{
			return this.tintSpecified;
		}

		// Token: 0x06001AE0 RID: 6880 RVA: 0x0003FFA8 File Offset: 0x0003E1A8
		public static CT_Color Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			return new CT_Color
			{
				auto = XmlHelper.ReadBool(node.Attributes["auto"]),
				autoSpecified = (node.Attributes["auto"] != null),
				indexed = XmlHelper.ReadUInt(node.Attributes["indexed"]),
				indexedSpecified = (node.Attributes["indexed"] != null),
				rgb = XmlHelper.ReadBytes(node.Attributes["rgb"]),
				rgbSpecified = (node.Attributes["rgb"] != null),
				theme = XmlHelper.ReadUInt(node.Attributes["theme"]),
				themeSpecified = (node.Attributes["theme"] != null),
				tint = XmlHelper.ReadDouble(node.Attributes["tint"]),
				tintSpecified = (node.Attributes["tint"] != null)
			};
		}

		// Token: 0x06001AE1 RID: 6881 RVA: 0x000400D4 File Offset: 0x0003E2D4
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			XmlHelper.WriteAttribute(sw, "auto", this.auto, false);
			if (this.indexedSpecified)
			{
				XmlHelper.WriteAttribute(sw, "indexed", this.indexed, true);
			}
			if (this.rgbSpecified)
			{
				XmlHelper.WriteAttribute(sw, "rgb", this.rgb);
			}
			if (this.themeSpecified)
			{
				XmlHelper.WriteAttribute(sw, "theme", this.theme, true);
			}
			if (this.tintSpecified)
			{
				XmlHelper.WriteAttribute(sw, "tint", this.tint);
			}
			sw.Write("/>");
		}

		// Token: 0x06001AE2 RID: 6882 RVA: 0x0004017C File Offset: 0x0003E37C
		public CT_Color Copy()
		{
			return new CT_Color
			{
				autoField = this.autoField,
				indexedField = this.indexedField,
				rgbField = ((this.rgbField == null) ? null : ((byte[])this.rgbField.Clone())),
				themeField = this.themeField,
				tintField = this.tintField
			};
		}

		// Token: 0x04000E45 RID: 3653
		private bool autoField;

		// Token: 0x04000E46 RID: 3654
		private uint indexedField;

		// Token: 0x04000E47 RID: 3655
		private byte[] rgbField;

		// Token: 0x04000E48 RID: 3656
		private uint themeField;

		// Token: 0x04000E49 RID: 3657
		private double tintField;

		// Token: 0x04000E4A RID: 3658
		private bool autoSpecifiedField;

		// Token: 0x04000E4B RID: 3659
		private bool indexedSpecifiedField;

		// Token: 0x04000E4C RID: 3660
		private bool rgbSpecifiedField;

		// Token: 0x04000E4D RID: 3661
		private bool themeSpecifiedField;

		// Token: 0x04000E4E RID: 3662
		private bool tintSpecifiedField;
	}
}
