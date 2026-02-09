using System;
using System.Xml.Schema;
using System.Xml.Serialization;

namespace NPOI.OpenXmlFormats.Wordprocessing
{
	// Token: 0x020002E2 RID: 738
	[XmlType(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main")]
	[XmlRoot(Namespace = "http://schemas.openxmlformats.org/wordprocessingml/2006/main", IsNullable = true)]
	[Serializable]
	public class CT_Font
	{
		// Token: 0x06001FD5 RID: 8149 RVA: 0x0004FC48 File Offset: 0x0004DE48
		public CT_Font()
		{
			this.embedBoldItalicField = new CT_FontRel();
			this.embedItalicField = new CT_FontRel();
			this.embedBoldField = new CT_FontRel();
			this.embedRegularField = new CT_FontRel();
			this.sigField = new CT_FontSig();
			this.pitchField = new CT_Pitch();
			this.notTrueTypeField = new CT_OnOff();
			this.familyField = new CT_FontFamily();
			this.charsetField = new CT_UcharHexNumber();
			this.panose1Field = new CT_Panose();
			this.altNameField = new CT_String();
		}

		// Token: 0x17000BA6 RID: 2982
		// (get) Token: 0x06001FD6 RID: 8150 RVA: 0x0004FCD4 File Offset: 0x0004DED4
		// (set) Token: 0x06001FD7 RID: 8151 RVA: 0x0004FCDC File Offset: 0x0004DEDC
		[XmlElement(Order = 0)]
		public CT_String altName
		{
			get
			{
				return this.altNameField;
			}
			set
			{
				this.altNameField = value;
			}
		}

		// Token: 0x17000BA7 RID: 2983
		// (get) Token: 0x06001FD8 RID: 8152 RVA: 0x0004FCE5 File Offset: 0x0004DEE5
		// (set) Token: 0x06001FD9 RID: 8153 RVA: 0x0004FCED File Offset: 0x0004DEED
		[XmlElement(Order = 1)]
		public CT_Panose panose1
		{
			get
			{
				return this.panose1Field;
			}
			set
			{
				this.panose1Field = value;
			}
		}

		// Token: 0x17000BA8 RID: 2984
		// (get) Token: 0x06001FDA RID: 8154 RVA: 0x0004FCF6 File Offset: 0x0004DEF6
		// (set) Token: 0x06001FDB RID: 8155 RVA: 0x0004FCFE File Offset: 0x0004DEFE
		[XmlElement(Order = 2)]
		public CT_UcharHexNumber charset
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

		// Token: 0x17000BA9 RID: 2985
		// (get) Token: 0x06001FDC RID: 8156 RVA: 0x0004FD07 File Offset: 0x0004DF07
		// (set) Token: 0x06001FDD RID: 8157 RVA: 0x0004FD0F File Offset: 0x0004DF0F
		[XmlElement(Order = 3)]
		public CT_FontFamily family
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

		// Token: 0x17000BAA RID: 2986
		// (get) Token: 0x06001FDE RID: 8158 RVA: 0x0004FD18 File Offset: 0x0004DF18
		// (set) Token: 0x06001FDF RID: 8159 RVA: 0x0004FD20 File Offset: 0x0004DF20
		[XmlElement(Order = 4)]
		public CT_OnOff notTrueType
		{
			get
			{
				return this.notTrueTypeField;
			}
			set
			{
				this.notTrueTypeField = value;
			}
		}

		// Token: 0x17000BAB RID: 2987
		// (get) Token: 0x06001FE0 RID: 8160 RVA: 0x0004FD29 File Offset: 0x0004DF29
		// (set) Token: 0x06001FE1 RID: 8161 RVA: 0x0004FD31 File Offset: 0x0004DF31
		[XmlElement(Order = 5)]
		public CT_Pitch pitch
		{
			get
			{
				return this.pitchField;
			}
			set
			{
				this.pitchField = value;
			}
		}

		// Token: 0x17000BAC RID: 2988
		// (get) Token: 0x06001FE2 RID: 8162 RVA: 0x0004FD3A File Offset: 0x0004DF3A
		// (set) Token: 0x06001FE3 RID: 8163 RVA: 0x0004FD42 File Offset: 0x0004DF42
		[XmlElement(Order = 6)]
		public CT_FontSig sig
		{
			get
			{
				return this.sigField;
			}
			set
			{
				this.sigField = value;
			}
		}

		// Token: 0x17000BAD RID: 2989
		// (get) Token: 0x06001FE4 RID: 8164 RVA: 0x0004FD4B File Offset: 0x0004DF4B
		// (set) Token: 0x06001FE5 RID: 8165 RVA: 0x0004FD53 File Offset: 0x0004DF53
		[XmlElement(Order = 7)]
		public CT_FontRel embedRegular
		{
			get
			{
				return this.embedRegularField;
			}
			set
			{
				this.embedRegularField = value;
			}
		}

		// Token: 0x17000BAE RID: 2990
		// (get) Token: 0x06001FE6 RID: 8166 RVA: 0x0004FD5C File Offset: 0x0004DF5C
		// (set) Token: 0x06001FE7 RID: 8167 RVA: 0x0004FD64 File Offset: 0x0004DF64
		[XmlElement(Order = 8)]
		public CT_FontRel embedBold
		{
			get
			{
				return this.embedBoldField;
			}
			set
			{
				this.embedBoldField = value;
			}
		}

		// Token: 0x17000BAF RID: 2991
		// (get) Token: 0x06001FE8 RID: 8168 RVA: 0x0004FD6D File Offset: 0x0004DF6D
		// (set) Token: 0x06001FE9 RID: 8169 RVA: 0x0004FD75 File Offset: 0x0004DF75
		[XmlElement(Order = 9)]
		public CT_FontRel embedItalic
		{
			get
			{
				return this.embedItalicField;
			}
			set
			{
				this.embedItalicField = value;
			}
		}

		// Token: 0x17000BB0 RID: 2992
		// (get) Token: 0x06001FEA RID: 8170 RVA: 0x0004FD7E File Offset: 0x0004DF7E
		// (set) Token: 0x06001FEB RID: 8171 RVA: 0x0004FD86 File Offset: 0x0004DF86
		[XmlElement(Order = 10)]
		public CT_FontRel embedBoldItalic
		{
			get
			{
				return this.embedBoldItalicField;
			}
			set
			{
				this.embedBoldItalicField = value;
			}
		}

		// Token: 0x17000BB1 RID: 2993
		// (get) Token: 0x06001FEC RID: 8172 RVA: 0x0004FD8F File Offset: 0x0004DF8F
		// (set) Token: 0x06001FED RID: 8173 RVA: 0x0004FD97 File Offset: 0x0004DF97
		[XmlAttribute(Form = XmlSchemaForm.Qualified)]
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

		// Token: 0x0400113E RID: 4414
		private CT_String altNameField;

		// Token: 0x0400113F RID: 4415
		private CT_Panose panose1Field;

		// Token: 0x04001140 RID: 4416
		private CT_UcharHexNumber charsetField;

		// Token: 0x04001141 RID: 4417
		private CT_FontFamily familyField;

		// Token: 0x04001142 RID: 4418
		private CT_OnOff notTrueTypeField;

		// Token: 0x04001143 RID: 4419
		private CT_Pitch pitchField;

		// Token: 0x04001144 RID: 4420
		private CT_FontSig sigField;

		// Token: 0x04001145 RID: 4421
		private CT_FontRel embedRegularField;

		// Token: 0x04001146 RID: 4422
		private CT_FontRel embedBoldField;

		// Token: 0x04001147 RID: 4423
		private CT_FontRel embedItalicField;

		// Token: 0x04001148 RID: 4424
		private CT_FontRel embedBoldItalicField;

		// Token: 0x04001149 RID: 4425
		private string nameField;
	}
}
