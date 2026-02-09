using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Xml.Schema
{
	// Token: 0x0200025B RID: 603
	internal sealed class SchemaElementDecl : SchemaDeclBase, IDtdAttributeListInfo
	{
		// Token: 0x0600240D RID: 9229 RVA: 0x000C65AC File Offset: 0x000C47AC
		internal SchemaElementDecl()
		{
		}

		// Token: 0x0600240E RID: 9230 RVA: 0x000C65CA File Offset: 0x000C47CA
		internal SchemaElementDecl(XmlSchemaDatatype dtype)
		{
			base.Datatype = dtype;
			this.contentValidator = ContentValidator.TextOnly;
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x000C65FA File Offset: 0x000C47FA
		internal SchemaElementDecl(XmlQualifiedName name, string prefix) : base(name, prefix)
		{
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x000C661C File Offset: 0x000C481C
		internal static SchemaElementDecl CreateAnyTypeElementDecl()
		{
			return new SchemaElementDecl
			{
				Datatype = DatatypeImplementation.AnySimpleType.Datatype
			};
		}

		// Token: 0x170007D0 RID: 2000
		// (get) Token: 0x06002411 RID: 9233 RVA: 0x000C6640 File Offset: 0x000C4840
		string IDtdAttributeListInfo.Prefix
		{
			get
			{
				return base.Prefix;
			}
		}

		// Token: 0x170007D1 RID: 2001
		// (get) Token: 0x06002412 RID: 9234 RVA: 0x000C6648 File Offset: 0x000C4848
		string IDtdAttributeListInfo.LocalName
		{
			get
			{
				return base.Name.Name;
			}
		}

		// Token: 0x170007D2 RID: 2002
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x000C6655 File Offset: 0x000C4855
		bool IDtdAttributeListInfo.HasNonCDataAttributes
		{
			get
			{
				return this.hasNonCDataAttribute;
			}
		}

		// Token: 0x06002414 RID: 9236 RVA: 0x000C6660 File Offset: 0x000C4860
		IDtdAttributeInfo IDtdAttributeListInfo.LookupAttribute(string prefix, string localName)
		{
			XmlQualifiedName key = new XmlQualifiedName(localName, prefix);
			SchemaAttDef result;
			if (this.attdefs.TryGetValue(key, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x000C6688 File Offset: 0x000C4888
		IEnumerable<IDtdDefaultAttributeInfo> IDtdAttributeListInfo.LookupDefaultAttributes()
		{
			return this.defaultAttdefs;
		}

		// Token: 0x06002416 RID: 9238 RVA: 0x000C6690 File Offset: 0x000C4890
		IDtdAttributeInfo IDtdAttributeListInfo.LookupIdAttribute()
		{
			foreach (SchemaAttDef schemaAttDef in this.attdefs.Values)
			{
				if (schemaAttDef.TokenizedType == XmlTokenizedType.ID)
				{
					return schemaAttDef;
				}
			}
			return null;
		}

		// Token: 0x170007D3 RID: 2003
		// (get) Token: 0x06002417 RID: 9239 RVA: 0x000C66F4 File Offset: 0x000C48F4
		// (set) Token: 0x06002418 RID: 9240 RVA: 0x000C66FC File Offset: 0x000C48FC
		internal bool IsIdDeclared
		{
			get
			{
				return this.isIdDeclared;
			}
			set
			{
				this.isIdDeclared = value;
			}
		}

		// Token: 0x170007D4 RID: 2004
		// (get) Token: 0x06002419 RID: 9241 RVA: 0x000C6705 File Offset: 0x000C4905
		// (set) Token: 0x0600241A RID: 9242 RVA: 0x000C670D File Offset: 0x000C490D
		internal bool HasNonCDataAttribute
		{
			get
			{
				return this.hasNonCDataAttribute;
			}
			set
			{
				this.hasNonCDataAttribute = value;
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x000C6716 File Offset: 0x000C4916
		internal SchemaElementDecl Clone()
		{
			return (SchemaElementDecl)base.MemberwiseClone();
		}

		// Token: 0x170007D5 RID: 2005
		// (get) Token: 0x0600241C RID: 9244 RVA: 0x000C6723 File Offset: 0x000C4923
		// (set) Token: 0x0600241D RID: 9245 RVA: 0x000C672B File Offset: 0x000C492B
		internal bool IsAbstract
		{
			get
			{
				return this.isAbstract;
			}
			set
			{
				this.isAbstract = value;
			}
		}

		// Token: 0x170007D6 RID: 2006
		// (get) Token: 0x0600241E RID: 9246 RVA: 0x000C6734 File Offset: 0x000C4934
		// (set) Token: 0x0600241F RID: 9247 RVA: 0x000C673C File Offset: 0x000C493C
		internal bool IsNillable
		{
			get
			{
				return this.isNillable;
			}
			set
			{
				this.isNillable = value;
			}
		}

		// Token: 0x170007D7 RID: 2007
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x000C6745 File Offset: 0x000C4945
		// (set) Token: 0x06002421 RID: 9249 RVA: 0x000C674D File Offset: 0x000C494D
		internal XmlSchemaDerivationMethod Block
		{
			get
			{
				return this.block;
			}
			set
			{
				this.block = value;
			}
		}

		// Token: 0x170007D8 RID: 2008
		// (get) Token: 0x06002422 RID: 9250 RVA: 0x000C6756 File Offset: 0x000C4956
		// (set) Token: 0x06002423 RID: 9251 RVA: 0x000C675E File Offset: 0x000C495E
		internal bool IsNotationDeclared
		{
			get
			{
				return this.isNotationDeclared;
			}
			set
			{
				this.isNotationDeclared = value;
			}
		}

		// Token: 0x170007D9 RID: 2009
		// (get) Token: 0x06002424 RID: 9252 RVA: 0x000C6767 File Offset: 0x000C4967
		internal bool HasDefaultAttribute
		{
			get
			{
				return this.defaultAttdefs != null;
			}
		}

		// Token: 0x170007DA RID: 2010
		// (get) Token: 0x06002425 RID: 9253 RVA: 0x000C6772 File Offset: 0x000C4972
		// (set) Token: 0x06002426 RID: 9254 RVA: 0x000C677A File Offset: 0x000C497A
		internal bool HasRequiredAttribute
		{
			get
			{
				return this.hasRequiredAttribute;
			}
			set
			{
				this.hasRequiredAttribute = value;
			}
		}

		// Token: 0x170007DB RID: 2011
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x000C6783 File Offset: 0x000C4983
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x000C678B File Offset: 0x000C498B
		internal ContentValidator ContentValidator
		{
			get
			{
				return this.contentValidator;
			}
			set
			{
				this.contentValidator = value;
			}
		}

		// Token: 0x170007DC RID: 2012
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x000C6794 File Offset: 0x000C4994
		// (set) Token: 0x0600242A RID: 9258 RVA: 0x000C679C File Offset: 0x000C499C
		internal XmlSchemaAnyAttribute AnyAttribute
		{
			get
			{
				return this.anyAttribute;
			}
			set
			{
				this.anyAttribute = value;
			}
		}

		// Token: 0x170007DD RID: 2013
		// (get) Token: 0x0600242B RID: 9259 RVA: 0x000C67A5 File Offset: 0x000C49A5
		// (set) Token: 0x0600242C RID: 9260 RVA: 0x000C67AD File Offset: 0x000C49AD
		internal CompiledIdentityConstraint[] Constraints
		{
			get
			{
				return this.constraints;
			}
			set
			{
				this.constraints = value;
			}
		}

		// Token: 0x170007DE RID: 2014
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x000C67B6 File Offset: 0x000C49B6
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x000C67BE File Offset: 0x000C49BE
		internal XmlSchemaElement SchemaElement
		{
			get
			{
				return this.schemaElement;
			}
			set
			{
				this.schemaElement = value;
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x000C67C8 File Offset: 0x000C49C8
		internal void AddAttDef(SchemaAttDef attdef)
		{
			this.attdefs.Add(attdef.Name, attdef);
			if (attdef.Presence == SchemaDeclBase.Use.Required || attdef.Presence == SchemaDeclBase.Use.RequiredFixed)
			{
				this.hasRequiredAttribute = true;
			}
			if (attdef.Presence == SchemaDeclBase.Use.Default || attdef.Presence == SchemaDeclBase.Use.Fixed)
			{
				if (this.defaultAttdefs == null)
				{
					this.defaultAttdefs = new List<IDtdDefaultAttributeInfo>();
				}
				this.defaultAttdefs.Add(attdef);
			}
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x000C6830 File Offset: 0x000C4A30
		internal SchemaAttDef GetAttDef(XmlQualifiedName qname)
		{
			SchemaAttDef result;
			if (this.attdefs.TryGetValue(qname, out result))
			{
				return result;
			}
			return null;
		}

		// Token: 0x170007DF RID: 2015
		// (get) Token: 0x06002431 RID: 9265 RVA: 0x000C6850 File Offset: 0x000C4A50
		internal IList<IDtdDefaultAttributeInfo> DefaultAttDefs
		{
			get
			{
				return this.defaultAttdefs;
			}
		}

		// Token: 0x170007E0 RID: 2016
		// (get) Token: 0x06002432 RID: 9266 RVA: 0x000C6858 File Offset: 0x000C4A58
		internal Dictionary<XmlQualifiedName, SchemaAttDef> AttDefs
		{
			get
			{
				return this.attdefs;
			}
		}

		// Token: 0x170007E1 RID: 2017
		// (get) Token: 0x06002433 RID: 9267 RVA: 0x000C6860 File Offset: 0x000C4A60
		internal Dictionary<XmlQualifiedName, XmlQualifiedName> ProhibitedAttributes
		{
			get
			{
				return this.prohibitedAttributes;
			}
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000C6868 File Offset: 0x000C4A68
		internal void CheckAttributes(Hashtable presence, bool standalone)
		{
			foreach (SchemaAttDef schemaAttDef in this.attdefs.Values)
			{
				if (presence[schemaAttDef.Name] == null)
				{
					if (schemaAttDef.Presence == SchemaDeclBase.Use.Required)
					{
						throw new XmlSchemaException("Sch_MissRequiredAttribute", schemaAttDef.Name.ToString());
					}
					if (standalone && schemaAttDef.IsDeclaredInExternal && (schemaAttDef.Presence == SchemaDeclBase.Use.Default || schemaAttDef.Presence == SchemaDeclBase.Use.Fixed))
					{
						throw new XmlSchemaException("Sch_StandAlone", string.Empty);
					}
				}
			}
		}

		// Token: 0x04000F15 RID: 3861
		private Dictionary<XmlQualifiedName, SchemaAttDef> attdefs = new Dictionary<XmlQualifiedName, SchemaAttDef>();

		// Token: 0x04000F16 RID: 3862
		private List<IDtdDefaultAttributeInfo> defaultAttdefs;

		// Token: 0x04000F17 RID: 3863
		private bool isIdDeclared;

		// Token: 0x04000F18 RID: 3864
		private bool hasNonCDataAttribute;

		// Token: 0x04000F19 RID: 3865
		private bool isAbstract;

		// Token: 0x04000F1A RID: 3866
		private bool isNillable;

		// Token: 0x04000F1B RID: 3867
		private bool hasRequiredAttribute;

		// Token: 0x04000F1C RID: 3868
		private bool isNotationDeclared;

		// Token: 0x04000F1D RID: 3869
		private Dictionary<XmlQualifiedName, XmlQualifiedName> prohibitedAttributes = new Dictionary<XmlQualifiedName, XmlQualifiedName>();

		// Token: 0x04000F1E RID: 3870
		private ContentValidator contentValidator;

		// Token: 0x04000F1F RID: 3871
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04000F20 RID: 3872
		private XmlSchemaDerivationMethod block;

		// Token: 0x04000F21 RID: 3873
		private CompiledIdentityConstraint[] constraints;

		// Token: 0x04000F22 RID: 3874
		private XmlSchemaElement schemaElement;

		// Token: 0x04000F23 RID: 3875
		internal static readonly SchemaElementDecl Empty = new SchemaElementDecl();
	}
}
