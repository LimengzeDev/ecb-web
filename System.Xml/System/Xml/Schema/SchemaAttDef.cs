using System;

namespace System.Xml.Schema
{
	// Token: 0x02000256 RID: 598
	internal sealed class SchemaAttDef : SchemaDeclBase, IDtdDefaultAttributeInfo, IDtdAttributeInfo
	{
		// Token: 0x06002363 RID: 9059 RVA: 0x000BED0C File Offset: 0x000BCF0C
		public SchemaAttDef(XmlQualifiedName name, string prefix) : base(name, prefix)
		{
		}

		// Token: 0x06002364 RID: 9060 RVA: 0x000BED16 File Offset: 0x000BCF16
		public SchemaAttDef(XmlQualifiedName name) : base(name, null)
		{
		}

		// Token: 0x06002365 RID: 9061 RVA: 0x000BED20 File Offset: 0x000BCF20
		private SchemaAttDef()
		{
		}

		// Token: 0x170007AF RID: 1967
		// (get) Token: 0x06002366 RID: 9062 RVA: 0x000BED28 File Offset: 0x000BCF28
		string IDtdAttributeInfo.Prefix
		{
			get
			{
				return base.Prefix;
			}
		}

		// Token: 0x170007B0 RID: 1968
		// (get) Token: 0x06002367 RID: 9063 RVA: 0x000BED30 File Offset: 0x000BCF30
		string IDtdAttributeInfo.LocalName
		{
			get
			{
				return base.Name.Name;
			}
		}

		// Token: 0x170007B1 RID: 1969
		// (get) Token: 0x06002368 RID: 9064 RVA: 0x000BED3D File Offset: 0x000BCF3D
		int IDtdAttributeInfo.LineNumber
		{
			get
			{
				return this.LineNumber;
			}
		}

		// Token: 0x170007B2 RID: 1970
		// (get) Token: 0x06002369 RID: 9065 RVA: 0x000BED45 File Offset: 0x000BCF45
		int IDtdAttributeInfo.LinePosition
		{
			get
			{
				return this.LinePosition;
			}
		}

		// Token: 0x170007B3 RID: 1971
		// (get) Token: 0x0600236A RID: 9066 RVA: 0x000BED4D File Offset: 0x000BCF4D
		bool IDtdAttributeInfo.IsNonCDataType
		{
			get
			{
				return this.TokenizedType > XmlTokenizedType.CDATA;
			}
		}

		// Token: 0x170007B4 RID: 1972
		// (get) Token: 0x0600236B RID: 9067 RVA: 0x000BED58 File Offset: 0x000BCF58
		bool IDtdAttributeInfo.IsDeclaredInExternal
		{
			get
			{
				return base.IsDeclaredInExternal;
			}
		}

		// Token: 0x170007B5 RID: 1973
		// (get) Token: 0x0600236C RID: 9068 RVA: 0x000BED60 File Offset: 0x000BCF60
		bool IDtdAttributeInfo.IsXmlAttribute
		{
			get
			{
				return this.Reserved > SchemaAttDef.Reserve.None;
			}
		}

		// Token: 0x170007B6 RID: 1974
		// (get) Token: 0x0600236D RID: 9069 RVA: 0x000BED6B File Offset: 0x000BCF6B
		string IDtdDefaultAttributeInfo.DefaultValueExpanded
		{
			get
			{
				return this.DefaultValueExpanded;
			}
		}

		// Token: 0x170007B7 RID: 1975
		// (get) Token: 0x0600236E RID: 9070 RVA: 0x000BED73 File Offset: 0x000BCF73
		object IDtdDefaultAttributeInfo.DefaultValueTyped
		{
			get
			{
				return base.DefaultValueTyped;
			}
		}

		// Token: 0x170007B8 RID: 1976
		// (get) Token: 0x0600236F RID: 9071 RVA: 0x000BED7B File Offset: 0x000BCF7B
		int IDtdDefaultAttributeInfo.ValueLineNumber
		{
			get
			{
				return this.ValueLineNumber;
			}
		}

		// Token: 0x170007B9 RID: 1977
		// (get) Token: 0x06002370 RID: 9072 RVA: 0x000BED83 File Offset: 0x000BCF83
		int IDtdDefaultAttributeInfo.ValueLinePosition
		{
			get
			{
				return this.ValueLinePosition;
			}
		}

		// Token: 0x170007BA RID: 1978
		// (get) Token: 0x06002371 RID: 9073 RVA: 0x000BED8B File Offset: 0x000BCF8B
		// (set) Token: 0x06002372 RID: 9074 RVA: 0x000BED93 File Offset: 0x000BCF93
		internal int LinePosition
		{
			get
			{
				return this.linePos;
			}
			set
			{
				this.linePos = value;
			}
		}

		// Token: 0x170007BB RID: 1979
		// (get) Token: 0x06002373 RID: 9075 RVA: 0x000BED9C File Offset: 0x000BCF9C
		// (set) Token: 0x06002374 RID: 9076 RVA: 0x000BEDA4 File Offset: 0x000BCFA4
		internal int LineNumber
		{
			get
			{
				return this.lineNum;
			}
			set
			{
				this.lineNum = value;
			}
		}

		// Token: 0x170007BC RID: 1980
		// (get) Token: 0x06002375 RID: 9077 RVA: 0x000BEDAD File Offset: 0x000BCFAD
		// (set) Token: 0x06002376 RID: 9078 RVA: 0x000BEDB5 File Offset: 0x000BCFB5
		internal int ValueLinePosition
		{
			get
			{
				return this.valueLinePos;
			}
			set
			{
				this.valueLinePos = value;
			}
		}

		// Token: 0x170007BD RID: 1981
		// (get) Token: 0x06002377 RID: 9079 RVA: 0x000BEDBE File Offset: 0x000BCFBE
		// (set) Token: 0x06002378 RID: 9080 RVA: 0x000BEDC6 File Offset: 0x000BCFC6
		internal int ValueLineNumber
		{
			get
			{
				return this.valueLineNum;
			}
			set
			{
				this.valueLineNum = value;
			}
		}

		// Token: 0x170007BE RID: 1982
		// (get) Token: 0x06002379 RID: 9081 RVA: 0x000BEDCF File Offset: 0x000BCFCF
		// (set) Token: 0x0600237A RID: 9082 RVA: 0x000BEDE5 File Offset: 0x000BCFE5
		internal string DefaultValueExpanded
		{
			get
			{
				if (this.defExpanded == null)
				{
					return string.Empty;
				}
				return this.defExpanded;
			}
			set
			{
				this.defExpanded = value;
			}
		}

		// Token: 0x170007BF RID: 1983
		// (get) Token: 0x0600237B RID: 9083 RVA: 0x000BEDEE File Offset: 0x000BCFEE
		// (set) Token: 0x0600237C RID: 9084 RVA: 0x000BEDFB File Offset: 0x000BCFFB
		internal XmlTokenizedType TokenizedType
		{
			get
			{
				return base.Datatype.TokenizedType;
			}
			set
			{
				base.Datatype = XmlSchemaDatatype.FromXmlTokenizedType(value);
			}
		}

		// Token: 0x170007C0 RID: 1984
		// (get) Token: 0x0600237D RID: 9085 RVA: 0x000BEE09 File Offset: 0x000BD009
		// (set) Token: 0x0600237E RID: 9086 RVA: 0x000BEE11 File Offset: 0x000BD011
		internal SchemaAttDef.Reserve Reserved
		{
			get
			{
				return this.reserved;
			}
			set
			{
				this.reserved = value;
			}
		}

		// Token: 0x170007C1 RID: 1985
		// (get) Token: 0x0600237F RID: 9087 RVA: 0x000BEE1A File Offset: 0x000BD01A
		internal bool DefaultValueChecked
		{
			get
			{
				return this.defaultValueChecked;
			}
		}

		// Token: 0x170007C2 RID: 1986
		// (get) Token: 0x06002380 RID: 9088 RVA: 0x000BEE22 File Offset: 0x000BD022
		// (set) Token: 0x06002381 RID: 9089 RVA: 0x000BEE2A File Offset: 0x000BD02A
		internal bool HasEntityRef
		{
			get
			{
				return this.hasEntityRef;
			}
			set
			{
				this.hasEntityRef = value;
			}
		}

		// Token: 0x170007C3 RID: 1987
		// (get) Token: 0x06002382 RID: 9090 RVA: 0x000BEE33 File Offset: 0x000BD033
		// (set) Token: 0x06002383 RID: 9091 RVA: 0x000BEE3B File Offset: 0x000BD03B
		internal XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				return this.schemaAttribute;
			}
			set
			{
				this.schemaAttribute = value;
			}
		}

		// Token: 0x06002384 RID: 9092 RVA: 0x000BEE44 File Offset: 0x000BD044
		internal void CheckXmlSpace(IValidationEventHandling validationEventHandling)
		{
			if (this.datatype.TokenizedType == XmlTokenizedType.ENUMERATION && this.values != null && this.values.Count <= 2)
			{
				string a = this.values[0].ToString();
				if (this.values.Count == 2)
				{
					string a2 = this.values[1].ToString();
					if ((a == "default" || a2 == "default") && (a == "preserve" || a2 == "preserve"))
					{
						return;
					}
				}
				else if (a == "default" || a == "preserve")
				{
					return;
				}
			}
			validationEventHandling.SendEvent(new XmlSchemaException("Sch_XmlSpace", string.Empty), XmlSeverityType.Error);
		}

		// Token: 0x06002385 RID: 9093 RVA: 0x000BEF17 File Offset: 0x000BD117
		internal SchemaAttDef Clone()
		{
			return (SchemaAttDef)base.MemberwiseClone();
		}

		// Token: 0x04000EEA RID: 3818
		private string defExpanded;

		// Token: 0x04000EEB RID: 3819
		private int lineNum;

		// Token: 0x04000EEC RID: 3820
		private int linePos;

		// Token: 0x04000EED RID: 3821
		private int valueLineNum;

		// Token: 0x04000EEE RID: 3822
		private int valueLinePos;

		// Token: 0x04000EEF RID: 3823
		private SchemaAttDef.Reserve reserved;

		// Token: 0x04000EF0 RID: 3824
		private bool defaultValueChecked;

		// Token: 0x04000EF1 RID: 3825
		private bool hasEntityRef;

		// Token: 0x04000EF2 RID: 3826
		private XmlSchemaAttribute schemaAttribute;

		// Token: 0x04000EF3 RID: 3827
		public static readonly SchemaAttDef Empty = new SchemaAttDef();

		// Token: 0x02000494 RID: 1172
		internal enum Reserve
		{
			// Token: 0x04001E55 RID: 7765
			None,
			// Token: 0x04001E56 RID: 7766
			XmlSpace,
			// Token: 0x04001E57 RID: 7767
			XmlLang
		}
	}
}
