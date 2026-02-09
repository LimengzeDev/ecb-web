using System;
using System.Collections.Generic;
using System.IO;
using System.Xml;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Spreadsheet
{
	// Token: 0x02000273 RID: 627
	[XmlType(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/spreadsheetml/2006/main", ElementName = "font")]
	[Serializable]
	public class CT_Font
	{
		// Token: 0x06001AFD RID: 6909 RVA: 0x000406F8 File Offset: 0x0003E8F8
		public static CT_Font Parse(XmlNode node, XmlNamespaceManager namespaceManager)
		{
			if (node == null)
			{
				return null;
			}
			CT_Font ct_Font = new CT_Font();
			ct_Font.charset = new List<CT_IntProperty>();
			ct_Font.family = new List<CT_IntProperty>();
			ct_Font.b = new List<CT_BooleanProperty>();
			ct_Font.i = new List<CT_BooleanProperty>();
			ct_Font.strike = new List<CT_BooleanProperty>();
			ct_Font.color = new List<CT_Color>();
			ct_Font.sz = new List<CT_FontSize>();
			ct_Font.u = new List<CT_UnderlineProperty>();
			ct_Font.vertAlign = new List<CT_VerticalAlignFontProperty>();
			ct_Font.scheme = new List<CT_FontScheme>();
			foreach (object obj in node.ChildNodes)
			{
				XmlNode xmlNode = (XmlNode)obj;
				if (xmlNode.LocalName == "outline")
				{
					ct_Font.outline = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "shadow")
				{
					ct_Font.shadow = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "condense")
				{
					ct_Font.condense = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "extend")
				{
					ct_Font.extend = CT_BooleanProperty.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "name")
				{
					ct_Font.name = CT_FontName.Parse(xmlNode, namespaceManager);
				}
				else if (xmlNode.LocalName == "charset")
				{
					ct_Font.charset.Add(CT_IntProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "family")
				{
					ct_Font.family.Add(CT_IntProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "b")
				{
					ct_Font.b.Add(CT_BooleanProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "i")
				{
					ct_Font.i.Add(CT_BooleanProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "strike")
				{
					ct_Font.strike.Add(CT_BooleanProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "color")
				{
					ct_Font.color.Add(CT_Color.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "sz")
				{
					ct_Font.sz.Add(CT_FontSize.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "u")
				{
					ct_Font.u.Add(CT_UnderlineProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "vertAlign")
				{
					ct_Font.vertAlign.Add(CT_VerticalAlignFontProperty.Parse(xmlNode, namespaceManager));
				}
				else if (xmlNode.LocalName == "scheme")
				{
					ct_Font.scheme.Add(CT_FontScheme.Parse(xmlNode, namespaceManager));
				}
			}
			return ct_Font;
		}

		// Token: 0x06001AFE RID: 6910 RVA: 0x00040A18 File Offset: 0x0003EC18
		internal void Write(StreamWriter sw, string nodeName)
		{
			sw.Write(string.Format("<{0}", nodeName));
			sw.Write(">");
			if (this.b != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty in this.b)
				{
					ct_BooleanProperty.Write(sw, "b");
				}
			}
			if (this.i != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty2 in this.i)
				{
					ct_BooleanProperty2.Write(sw, "i");
				}
			}
			if (this.strike != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty3 in this.strike)
				{
					ct_BooleanProperty3.Write(sw, "strike");
				}
			}
			if (this.condense != null)
			{
				this.condense.Write(sw, "condense");
			}
			if (this.extend != null)
			{
				this.extend.Write(sw, "extend");
			}
			if (this.outline != null)
			{
				this.outline.Write(sw, "outline");
			}
			if (this.shadow != null)
			{
				this.shadow.Write(sw, "shadow");
			}
			if (this.u != null)
			{
				foreach (CT_UnderlineProperty ct_UnderlineProperty in this.u)
				{
					ct_UnderlineProperty.Write(sw, "u");
				}
			}
			if (this.vertAlign != null)
			{
				foreach (CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty in this.vertAlign)
				{
					ct_VerticalAlignFontProperty.Write(sw, "vertAlign");
				}
			}
			if (this.sz != null)
			{
				foreach (CT_FontSize ct_FontSize in this.sz)
				{
					ct_FontSize.Write(sw, "sz");
				}
			}
			if (this.color != null)
			{
				foreach (CT_Color ct_Color in this.color)
				{
					ct_Color.Write(sw, "color");
				}
			}
			if (this.name != null)
			{
				this.name.Write(sw, "name");
			}
			if (this.family != null)
			{
				foreach (CT_IntProperty ct_IntProperty in this.family)
				{
					ct_IntProperty.Write(sw, "family");
				}
			}
			if (this.charset != null)
			{
				foreach (CT_IntProperty ct_IntProperty2 in this.charset)
				{
					ct_IntProperty2.Write(sw, "charset");
				}
			}
			if (this.scheme != null)
			{
				foreach (CT_FontScheme ct_FontScheme in this.scheme)
				{
					ct_FontScheme.Write(sw, "scheme");
				}
			}
			sw.Write(string.Format("</{0}>", nodeName));
		}

		// Token: 0x17000A35 RID: 2613
		// (get) Token: 0x06001AFF RID: 6911 RVA: 0x00040E00 File Offset: 0x0003F000
		// (set) Token: 0x06001B00 RID: 6912 RVA: 0x00040E08 File Offset: 0x0003F008
		[XmlElement]
		public CT_FontName name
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

		// Token: 0x06001B01 RID: 6913 RVA: 0x00040E11 File Offset: 0x0003F011
		public int sizeOfNameArray()
		{
			if (this.nameField == null)
			{
				return 0;
			}
			return 1;
		}

		// Token: 0x06001B02 RID: 6914 RVA: 0x00040E1E File Offset: 0x0003F01E
		public CT_FontName AddNewName()
		{
			this.nameField = new CT_FontName();
			return this.nameField;
		}

		// Token: 0x17000A36 RID: 2614
		// (get) Token: 0x06001B03 RID: 6915 RVA: 0x00040E31 File Offset: 0x0003F031
		// (set) Token: 0x06001B04 RID: 6916 RVA: 0x00040E39 File Offset: 0x0003F039
		[XmlElement]
		public List<CT_IntProperty> charset
		{
			get
			{
				return this.charsetField;
			}
			set
			{
				this.charsetField = value;
			}
		}

		// Token: 0x06001B05 RID: 6917 RVA: 0x00040E42 File Offset: 0x0003F042
		public int sizeOfCharsetArray()
		{
			if (this.charsetField == null)
			{
				return 0;
			}
			return this.charsetField.Count;
		}

		// Token: 0x06001B06 RID: 6918 RVA: 0x00040E5C File Offset: 0x0003F05C
		public CT_IntProperty AddNewCharset()
		{
			if (this.charsetField == null)
			{
				this.charsetField = new List<CT_IntProperty>();
			}
			CT_IntProperty ct_IntProperty = new CT_IntProperty();
			this.charsetField.Add(ct_IntProperty);
			return ct_IntProperty;
		}

		// Token: 0x06001B07 RID: 6919 RVA: 0x00040E8F File Offset: 0x0003F08F
		public void SetCharsetArray(int index, CT_IntProperty value)
		{
			this.charsetField[index] = value;
		}

		// Token: 0x06001B08 RID: 6920 RVA: 0x00040E9E File Offset: 0x0003F09E
		public CT_IntProperty GetCharsetArray(int index)
		{
			return this.charsetField[index];
		}

		// Token: 0x17000A37 RID: 2615
		// (get) Token: 0x06001B09 RID: 6921 RVA: 0x00040EAC File Offset: 0x0003F0AC
		// (set) Token: 0x06001B0A RID: 6922 RVA: 0x00040EB4 File Offset: 0x0003F0B4
		[XmlElement]
		public List<CT_IntProperty> family
		{
			get
			{
				return this.familyField;
			}
			set
			{
				this.familyField = value;
			}
		}

		// Token: 0x06001B0B RID: 6923 RVA: 0x00040EBD File Offset: 0x0003F0BD
		public int sizeOfFamilyArray()
		{
			if (this.familyField == null)
			{
				return 0;
			}
			return this.familyField.Count;
		}

		// Token: 0x06001B0C RID: 6924 RVA: 0x00040ED4 File Offset: 0x0003F0D4
		public CT_IntProperty AddNewFamily()
		{
			if (this.familyField == null)
			{
				this.familyField = new List<CT_IntProperty>();
			}
			CT_IntProperty ct_IntProperty = new CT_IntProperty();
			this.familyField.Add(ct_IntProperty);
			return ct_IntProperty;
		}

		// Token: 0x06001B0D RID: 6925 RVA: 0x00040F07 File Offset: 0x0003F107
		public void SetFamilyArray(int index, CT_IntProperty value)
		{
			this.familyField[index] = value;
		}

		// Token: 0x06001B0E RID: 6926 RVA: 0x00040F16 File Offset: 0x0003F116
		public CT_IntProperty GetFamilyArray(int index)
		{
			return this.familyField[index];
		}

		// Token: 0x17000A38 RID: 2616
		// (get) Token: 0x06001B0F RID: 6927 RVA: 0x00040F24 File Offset: 0x0003F124
		// (set) Token: 0x06001B10 RID: 6928 RVA: 0x00040F2C File Offset: 0x0003F12C
		[XmlElement]
		public List<CT_BooleanProperty> b
		{
			get
			{
				return this.bField;
			}
			set
			{
				this.bField = value;
			}
		}

		// Token: 0x06001B11 RID: 6929 RVA: 0x00040F35 File Offset: 0x0003F135
		public int SizeOfBArray()
		{
			if (this.bField == null)
			{
				return 0;
			}
			return this.bField.Count;
		}

		// Token: 0x06001B12 RID: 6930 RVA: 0x00040F4C File Offset: 0x0003F14C
		public CT_BooleanProperty AddNewB()
		{
			if (this.bField == null)
			{
				this.bField = new List<CT_BooleanProperty>();
			}
			CT_BooleanProperty ct_BooleanProperty = new CT_BooleanProperty();
			this.bField.Add(ct_BooleanProperty);
			return ct_BooleanProperty;
		}

		// Token: 0x06001B13 RID: 6931 RVA: 0x00040F7F File Offset: 0x0003F17F
		public void SetBArray(int index, CT_BooleanProperty value)
		{
			this.bField[index] = value;
		}

		// Token: 0x06001B14 RID: 6932 RVA: 0x00040F8E File Offset: 0x0003F18E
		public void SetBArray(List<CT_BooleanProperty> array)
		{
			this.bField = array;
		}

		// Token: 0x06001B15 RID: 6933 RVA: 0x00040F97 File Offset: 0x0003F197
		public CT_BooleanProperty GetBArray(int index)
		{
			return this.bField[index];
		}

		// Token: 0x17000A39 RID: 2617
		// (get) Token: 0x06001B16 RID: 6934 RVA: 0x00040FA5 File Offset: 0x0003F1A5
		// (set) Token: 0x06001B17 RID: 6935 RVA: 0x00040FAD File Offset: 0x0003F1AD
		[XmlElement]
		public List<CT_BooleanProperty> i
		{
			get
			{
				return this.iField;
			}
			set
			{
				this.iField = value;
			}
		}

		// Token: 0x06001B18 RID: 6936 RVA: 0x00040FB6 File Offset: 0x0003F1B6
		public int sizeOfIArray()
		{
			if (this.iField == null)
			{
				return 0;
			}
			return this.iField.Count;
		}

		// Token: 0x06001B19 RID: 6937 RVA: 0x00040FD0 File Offset: 0x0003F1D0
		public CT_BooleanProperty AddNewI()
		{
			if (this.iField == null)
			{
				this.iField = new List<CT_BooleanProperty>();
			}
			CT_BooleanProperty ct_BooleanProperty = new CT_BooleanProperty();
			this.iField.Add(ct_BooleanProperty);
			return ct_BooleanProperty;
		}

		// Token: 0x06001B1A RID: 6938 RVA: 0x00041003 File Offset: 0x0003F203
		public void SetIArray(int index, CT_BooleanProperty value)
		{
			this.iField[index] = value;
		}

		// Token: 0x06001B1B RID: 6939 RVA: 0x00041012 File Offset: 0x0003F212
		public void SetIArray(List<CT_BooleanProperty> array)
		{
			this.iField = array;
		}

		// Token: 0x06001B1C RID: 6940 RVA: 0x0004101B File Offset: 0x0003F21B
		public CT_BooleanProperty GetIArray(int index)
		{
			return this.iField[index];
		}

		// Token: 0x17000A3A RID: 2618
		// (get) Token: 0x06001B1D RID: 6941 RVA: 0x00041029 File Offset: 0x0003F229
		// (set) Token: 0x06001B1E RID: 6942 RVA: 0x00041031 File Offset: 0x0003F231
		[XmlElement]
		public List<CT_BooleanProperty> strike
		{
			get
			{
				return this.strikeField;
			}
			set
			{
				this.strikeField = value;
			}
		}

		// Token: 0x06001B1F RID: 6943 RVA: 0x0004103A File Offset: 0x0003F23A
		public int sizeOfStrikeArray()
		{
			if (this.strikeField == null)
			{
				return 0;
			}
			return this.strikeField.Count;
		}

		// Token: 0x06001B20 RID: 6944 RVA: 0x00041054 File Offset: 0x0003F254
		public CT_BooleanProperty AddNewStrike()
		{
			if (this.strikeField == null)
			{
				this.strikeField = new List<CT_BooleanProperty>();
			}
			CT_BooleanProperty ct_BooleanProperty = new CT_BooleanProperty();
			this.strikeField.Add(ct_BooleanProperty);
			return ct_BooleanProperty;
		}

		// Token: 0x06001B21 RID: 6945 RVA: 0x00041087 File Offset: 0x0003F287
		public void SetStrikeArray(int index, CT_BooleanProperty value)
		{
			this.strikeField[index] = value;
		}

		// Token: 0x06001B22 RID: 6946 RVA: 0x00041096 File Offset: 0x0003F296
		public void SetStrikeArray(List<CT_BooleanProperty> array)
		{
			this.strikeField = array;
		}

		// Token: 0x06001B23 RID: 6947 RVA: 0x0004109F File Offset: 0x0003F29F
		public CT_BooleanProperty GetStrikeArray(int index)
		{
			return this.strikeField[index];
		}

		// Token: 0x17000A3B RID: 2619
		// (get) Token: 0x06001B24 RID: 6948 RVA: 0x000410AD File Offset: 0x0003F2AD
		// (set) Token: 0x06001B25 RID: 6949 RVA: 0x000410B5 File Offset: 0x0003F2B5
		[XmlElement]
		public CT_BooleanProperty outline
		{
			get
			{
				return this.outlineField;
			}
			set
			{
				this.outlineField = value;
			}
		}

		// Token: 0x06001B26 RID: 6950 RVA: 0x000410BE File Offset: 0x0003F2BE
		public int sizeOfOutlineArray()
		{
			if (this.outlineField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001B27 RID: 6951 RVA: 0x000410CB File Offset: 0x0003F2CB
		public CT_BooleanProperty AddNewOutline()
		{
			this.outlineField = new CT_BooleanProperty();
			return this.outlineField;
		}

		// Token: 0x06001B28 RID: 6952 RVA: 0x000410DE File Offset: 0x0003F2DE
		public void SetOutlineArray(CT_BooleanProperty[] array)
		{
			this.outlineField = ((array.Length > 0) ? array[0] : null);
		}

		// Token: 0x06001B29 RID: 6953 RVA: 0x000410F2 File Offset: 0x0003F2F2
		public CT_BooleanProperty GetOutlineArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.outlineField;
		}

		// Token: 0x17000A3C RID: 2620
		// (get) Token: 0x06001B2A RID: 6954 RVA: 0x00041108 File Offset: 0x0003F308
		// (set) Token: 0x06001B2B RID: 6955 RVA: 0x00041110 File Offset: 0x0003F310
		[XmlElement]
		public CT_BooleanProperty shadow
		{
			get
			{
				return this.shadowField;
			}
			set
			{
				this.shadowField = value;
			}
		}

		// Token: 0x06001B2C RID: 6956 RVA: 0x00041119 File Offset: 0x0003F319
		public int sizeOfShadowArray()
		{
			if (this.shadowField == null)
			{
				return 0;
			}
			if (this.shadowField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001B2D RID: 6957 RVA: 0x00041130 File Offset: 0x0003F330
		public CT_BooleanProperty AddNewShadow()
		{
			this.shadowField = new CT_BooleanProperty();
			return this.shadowField;
		}

		// Token: 0x06001B2E RID: 6958 RVA: 0x00041143 File Offset: 0x0003F343
		public CT_BooleanProperty GetShadowArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.shadowField;
		}

		// Token: 0x17000A3D RID: 2621
		// (get) Token: 0x06001B2F RID: 6959 RVA: 0x00041159 File Offset: 0x0003F359
		// (set) Token: 0x06001B30 RID: 6960 RVA: 0x00041161 File Offset: 0x0003F361
		[XmlElement]
		public CT_BooleanProperty condense
		{
			get
			{
				return this.condenseField;
			}
			set
			{
				this.condenseField = value;
			}
		}

		// Token: 0x06001B31 RID: 6961 RVA: 0x0004116A File Offset: 0x0003F36A
		public int sizeOfCondenseArray()
		{
			if (this.condenseField == null)
			{
				return 0;
			}
			if (this.condenseField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001B32 RID: 6962 RVA: 0x00041181 File Offset: 0x0003F381
		public CT_BooleanProperty AddNewCondense()
		{
			this.condenseField = new CT_BooleanProperty();
			return this.condenseField;
		}

		// Token: 0x06001B33 RID: 6963 RVA: 0x00041194 File Offset: 0x0003F394
		public CT_BooleanProperty GetCondenseArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.condenseField;
		}

		// Token: 0x17000A3E RID: 2622
		// (get) Token: 0x06001B34 RID: 6964 RVA: 0x000411AA File Offset: 0x0003F3AA
		// (set) Token: 0x06001B35 RID: 6965 RVA: 0x000411B2 File Offset: 0x0003F3B2
		[XmlElement]
		public CT_BooleanProperty extend
		{
			get
			{
				return this.extendField;
			}
			set
			{
				this.extendField = value;
			}
		}

		// Token: 0x06001B36 RID: 6966 RVA: 0x000411BB File Offset: 0x0003F3BB
		public int sizeOfExtendArray()
		{
			if (this.extendField != null)
			{
				return 1;
			}
			return 0;
		}

		// Token: 0x06001B37 RID: 6967 RVA: 0x000411C8 File Offset: 0x0003F3C8
		public CT_BooleanProperty AddNewExtend()
		{
			this.extendField = new CT_BooleanProperty();
			return this.extendField;
		}

		// Token: 0x06001B38 RID: 6968 RVA: 0x000411DB File Offset: 0x0003F3DB
		public CT_BooleanProperty GetExtendArray(int index)
		{
			if (index != 0)
			{
				throw new IndexOutOfRangeException("Only an index of 0 is supported");
			}
			return this.extendField;
		}

		// Token: 0x17000A3F RID: 2623
		// (get) Token: 0x06001B39 RID: 6969 RVA: 0x000411F1 File Offset: 0x0003F3F1
		// (set) Token: 0x06001B3A RID: 6970 RVA: 0x000411F9 File Offset: 0x0003F3F9
		[XmlElement]
		public List<CT_Color> color
		{
			get
			{
				return this.colorField;
			}
			set
			{
				this.colorField = value;
			}
		}

		// Token: 0x06001B3B RID: 6971 RVA: 0x00041202 File Offset: 0x0003F402
		public int sizeOfColorArray()
		{
			if (this.colorField == null)
			{
				return 0;
			}
			return this.colorField.Count;
		}

		// Token: 0x06001B3C RID: 6972 RVA: 0x00041219 File Offset: 0x0003F419
		public CT_Color GetColorArray(int index)
		{
			return this.colorField[index];
		}

		// Token: 0x06001B3D RID: 6973 RVA: 0x00041227 File Offset: 0x0003F427
		public void SetColorArray(int index, CT_Color value)
		{
			this.colorField[index] = value;
		}

		// Token: 0x06001B3E RID: 6974 RVA: 0x00041236 File Offset: 0x0003F436
		public void SetColorArray(List<CT_Color> array)
		{
			this.colorField = array;
		}

		// Token: 0x06001B3F RID: 6975 RVA: 0x00041240 File Offset: 0x0003F440
		public CT_Color AddNewColor()
		{
			if (this.colorField == null)
			{
				this.colorField = new List<CT_Color>();
			}
			CT_Color ct_Color = new CT_Color();
			this.colorField.Add(ct_Color);
			return ct_Color;
		}

		// Token: 0x17000A40 RID: 2624
		// (get) Token: 0x06001B40 RID: 6976 RVA: 0x00041273 File Offset: 0x0003F473
		// (set) Token: 0x06001B41 RID: 6977 RVA: 0x0004127B File Offset: 0x0003F47B
		[XmlElement]
		public List<CT_FontSize> sz
		{
			get
			{
				return this.szField;
			}
			set
			{
				this.szField = value;
			}
		}

		// Token: 0x06001B42 RID: 6978 RVA: 0x00041284 File Offset: 0x0003F484
		public int sizeOfSzArray()
		{
			if (this.szField == null)
			{
				return 0;
			}
			return this.szField.Count;
		}

		// Token: 0x06001B43 RID: 6979 RVA: 0x0004129C File Offset: 0x0003F49C
		public CT_FontSize AddNewSz()
		{
			if (this.szField == null)
			{
				this.szField = new List<CT_FontSize>();
			}
			CT_FontSize ct_FontSize = new CT_FontSize();
			this.szField.Add(ct_FontSize);
			return ct_FontSize;
		}

		// Token: 0x06001B44 RID: 6980 RVA: 0x000412CF File Offset: 0x0003F4CF
		public void SetSzArray(int index, CT_FontSize value)
		{
			this.szField[index] = value;
		}

		// Token: 0x06001B45 RID: 6981 RVA: 0x000412DE File Offset: 0x0003F4DE
		public void SetSzArray(List<CT_FontSize> array)
		{
			this.szField = array;
		}

		// Token: 0x06001B46 RID: 6982 RVA: 0x000412E7 File Offset: 0x0003F4E7
		public CT_FontSize GetSzArray(int index)
		{
			return this.szField[index];
		}

		// Token: 0x17000A41 RID: 2625
		// (get) Token: 0x06001B47 RID: 6983 RVA: 0x000412F5 File Offset: 0x0003F4F5
		// (set) Token: 0x06001B48 RID: 6984 RVA: 0x000412FD File Offset: 0x0003F4FD
		[XmlElement]
		public List<CT_UnderlineProperty> u
		{
			get
			{
				return this.uField;
			}
			set
			{
				this.uField = value;
			}
		}

		// Token: 0x06001B49 RID: 6985 RVA: 0x00041306 File Offset: 0x0003F506
		public int sizeOfUArray()
		{
			if (this.uField == null)
			{
				return 0;
			}
			return this.uField.Count;
		}

		// Token: 0x06001B4A RID: 6986 RVA: 0x00041320 File Offset: 0x0003F520
		public CT_UnderlineProperty AddNewU()
		{
			if (this.uField == null)
			{
				this.uField = new List<CT_UnderlineProperty>();
			}
			CT_UnderlineProperty ct_UnderlineProperty = new CT_UnderlineProperty();
			this.uField.Add(ct_UnderlineProperty);
			return ct_UnderlineProperty;
		}

		// Token: 0x06001B4B RID: 6987 RVA: 0x00041353 File Offset: 0x0003F553
		public void SetUArray(int index, CT_UnderlineProperty value)
		{
			if (this.uField[index] != null)
			{
				this.uField[index] = value;
				return;
			}
			this.uField.Insert(index, value);
		}

		// Token: 0x06001B4C RID: 6988 RVA: 0x0004137E File Offset: 0x0003F57E
		public void SetUArray(List<CT_UnderlineProperty> array)
		{
			this.uField = array;
		}

		// Token: 0x06001B4D RID: 6989 RVA: 0x00041387 File Offset: 0x0003F587
		public CT_UnderlineProperty GetUArray(int index)
		{
			return this.uField[index];
		}

		// Token: 0x17000A42 RID: 2626
		// (get) Token: 0x06001B4E RID: 6990 RVA: 0x00041395 File Offset: 0x0003F595
		// (set) Token: 0x06001B4F RID: 6991 RVA: 0x0004139D File Offset: 0x0003F59D
		[XmlElement]
		public List<CT_VerticalAlignFontProperty> vertAlign
		{
			get
			{
				return this.vertAlignField;
			}
			set
			{
				this.vertAlignField = value;
			}
		}

		// Token: 0x06001B50 RID: 6992 RVA: 0x000413A6 File Offset: 0x0003F5A6
		public int sizeOfVertAlignArray()
		{
			if (this.vertAlignField == null)
			{
				return 0;
			}
			return this.vertAlignField.Count;
		}

		// Token: 0x06001B51 RID: 6993 RVA: 0x000413C0 File Offset: 0x0003F5C0
		public CT_VerticalAlignFontProperty AddNewVertAlign()
		{
			if (this.vertAlignField == null)
			{
				this.vertAlignField = new List<CT_VerticalAlignFontProperty>();
			}
			CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty = new CT_VerticalAlignFontProperty();
			this.vertAlignField.Add(ct_VerticalAlignFontProperty);
			return ct_VerticalAlignFontProperty;
		}

		// Token: 0x06001B52 RID: 6994 RVA: 0x000413F3 File Offset: 0x0003F5F3
		public void SetVertAlignArray(int index, CT_VerticalAlignFontProperty value)
		{
			this.vertAlignField[index] = value;
		}

		// Token: 0x06001B53 RID: 6995 RVA: 0x00041402 File Offset: 0x0003F602
		public void SetVertAlignArray(List<CT_VerticalAlignFontProperty> array)
		{
			this.vertAlignField = array;
		}

		// Token: 0x06001B54 RID: 6996 RVA: 0x0004140B File Offset: 0x0003F60B
		public CT_VerticalAlignFontProperty GetVertAlignArray(int index)
		{
			return this.vertAlignField[index];
		}

		// Token: 0x17000A43 RID: 2627
		// (get) Token: 0x06001B55 RID: 6997 RVA: 0x00041419 File Offset: 0x0003F619
		// (set) Token: 0x06001B56 RID: 6998 RVA: 0x00041421 File Offset: 0x0003F621
		[XmlElement]
		public List<CT_FontScheme> scheme
		{
			get
			{
				return this.schemeField;
			}
			set
			{
				this.schemeField = value;
			}
		}

		// Token: 0x06001B57 RID: 6999 RVA: 0x0004142A File Offset: 0x0003F62A
		public int sizeOfSchemeArray()
		{
			if (this.schemeField == null)
			{
				return 0;
			}
			return this.schemeField.Count;
		}

		// Token: 0x06001B58 RID: 7000 RVA: 0x00041444 File Offset: 0x0003F644
		public CT_FontScheme AddNewScheme()
		{
			if (this.schemeField == null)
			{
				this.schemeField = new List<CT_FontScheme>();
			}
			CT_FontScheme ct_FontScheme = new CT_FontScheme();
			this.schemeField.Add(ct_FontScheme);
			return ct_FontScheme;
		}

		// Token: 0x06001B59 RID: 7001 RVA: 0x00041477 File Offset: 0x0003F677
		public void SetSchemeArray(int index, CT_FontScheme value)
		{
			this.schemeField[index] = value;
		}

		// Token: 0x06001B5A RID: 7002 RVA: 0x00041486 File Offset: 0x0003F686
		public CT_FontScheme GetSchemeArray(int index)
		{
			return this.schemeField[index];
		}

		// Token: 0x06001B5B RID: 7003 RVA: 0x00041494 File Offset: 0x0003F694
		public override string ToString()
		{
			string result;
			using (MemoryStream memoryStream = new MemoryStream())
			{
				StreamWriter streamWriter = new StreamWriter(memoryStream);
				this.Write(streamWriter, "font");
				streamWriter.Flush();
				memoryStream.Position = 0L;
				StreamReader streamReader = new StreamReader(memoryStream);
				string text = streamReader.ReadToEnd();
				result = text;
			}
			return result;
		}

		// Token: 0x06001B5C RID: 7004 RVA: 0x000414F8 File Offset: 0x0003F6F8
		public CT_Font Clone()
		{
			CT_Font ct_Font = new CT_Font();
			if (this.name != null)
			{
				CT_FontName ct_FontName = ct_Font.AddNewName();
				ct_FontName.val = this.name.val;
			}
			if (this.charset != null)
			{
				foreach (CT_IntProperty ct_IntProperty in this.charset)
				{
					CT_IntProperty ct_IntProperty2 = ct_Font.AddNewCharset();
					ct_IntProperty2.val = ct_IntProperty.val;
				}
			}
			if (this.family != null)
			{
				foreach (CT_IntProperty ct_IntProperty3 in this.family)
				{
					CT_IntProperty ct_IntProperty4 = ct_Font.AddNewFamily();
					ct_IntProperty4.val = ct_IntProperty3.val;
				}
			}
			if (this.b != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty in this.b)
				{
					CT_BooleanProperty ct_BooleanProperty2 = ct_Font.AddNewB();
					ct_BooleanProperty2.val = ct_BooleanProperty.val;
				}
			}
			if (this.i != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty3 in this.i)
				{
					CT_BooleanProperty ct_BooleanProperty4 = ct_Font.AddNewB();
					ct_BooleanProperty4.val = ct_BooleanProperty3.val;
				}
			}
			if (this.strike != null)
			{
				foreach (CT_BooleanProperty ct_BooleanProperty5 in this.strike)
				{
					CT_BooleanProperty ct_BooleanProperty6 = ct_Font.AddNewStrike();
					ct_BooleanProperty6.val = ct_BooleanProperty5.val;
				}
			}
			if (this.outline != null)
			{
				ct_Font.outline = new CT_BooleanProperty();
				ct_Font.outline.val = this.outline.val;
			}
			if (this.shadow != null)
			{
				ct_Font.shadow = new CT_BooleanProperty();
				ct_Font.shadow.val = this.shadow.val;
			}
			if (this.condense != null)
			{
				ct_Font.condense = new CT_BooleanProperty();
				ct_Font.condense.val = this.condense.val;
			}
			if (this.extend != null)
			{
				ct_Font.extend = new CT_BooleanProperty();
				ct_Font.extend.val = this.extend.val;
			}
			if (this.color != null)
			{
				foreach (CT_Color ct_Color in this.color)
				{
					CT_Color ct_Color2 = ct_Font.AddNewColor();
					ct_Color2.theme = ct_Color.theme;
				}
			}
			if (this.sz != null)
			{
				foreach (CT_FontSize ct_FontSize in this.sz)
				{
					CT_FontSize ct_FontSize2 = ct_Font.AddNewSz();
					ct_FontSize2.val = ct_FontSize.val;
				}
			}
			if (this.u != null)
			{
				foreach (CT_UnderlineProperty ct_UnderlineProperty in this.u)
				{
					CT_UnderlineProperty ct_UnderlineProperty2 = ct_Font.AddNewU();
					ct_UnderlineProperty2.val = ct_UnderlineProperty.val;
				}
			}
			if (this.vertAlign != null)
			{
				foreach (CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty in this.vertAlign)
				{
					CT_VerticalAlignFontProperty ct_VerticalAlignFontProperty2 = ct_Font.AddNewVertAlign();
					ct_VerticalAlignFontProperty2.val = ct_VerticalAlignFontProperty.val;
				}
			}
			if (this.scheme != null)
			{
				foreach (CT_FontScheme ct_FontScheme in this.scheme)
				{
					CT_FontScheme ct_FontScheme2 = ct_Font.AddNewScheme();
					ct_FontScheme2.val = ct_FontScheme.val;
				}
			}
			return ct_Font;
		}

		// Token: 0x04000E54 RID: 3668
		private CT_FontName nameField;

		// Token: 0x04000E55 RID: 3669
		private List<CT_IntProperty> charsetField;

		// Token: 0x04000E56 RID: 3670
		private List<CT_IntProperty> familyField;

		// Token: 0x04000E57 RID: 3671
		private List<CT_BooleanProperty> bField;

		// Token: 0x04000E58 RID: 3672
		private List<CT_BooleanProperty> iField;

		// Token: 0x04000E59 RID: 3673
		private List<CT_BooleanProperty> strikeField;

		// Token: 0x04000E5A RID: 3674
		private CT_BooleanProperty outlineField;

		// Token: 0x04000E5B RID: 3675
		private CT_BooleanProperty shadowField;

		// Token: 0x04000E5C RID: 3676
		private CT_BooleanProperty condenseField;

		// Token: 0x04000E5D RID: 3677
		private CT_BooleanProperty extendField;

		// Token: 0x04000E5E RID: 3678
		private List<CT_Color> colorField;

		// Token: 0x04000E5F RID: 3679
		private List<CT_FontSize> szField;

		// Token: 0x04000E60 RID: 3680
		private List<CT_UnderlineProperty> uField;

		// Token: 0x04000E61 RID: 3681
		private List<CT_VerticalAlignFontProperty> vertAlignField;

		// Token: 0x04000E62 RID: 3682
		private List<CT_FontScheme> schemeField;
	}
}
