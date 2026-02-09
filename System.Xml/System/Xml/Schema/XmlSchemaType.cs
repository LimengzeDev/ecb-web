using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002B5 RID: 693
	public class XmlSchemaType : XmlSchemaAnnotated
	{
		// Token: 0x06002802 RID: 10242 RVA: 0x000D2576 File Offset: 0x000D0776
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlQualifiedName qualifiedName)
		{
			if (qualifiedName == null)
			{
				throw new ArgumentNullException("qualifiedName");
			}
			return DatatypeImplementation.GetSimpleTypeFromXsdType(qualifiedName);
		}

		// Token: 0x06002803 RID: 10243 RVA: 0x000D2592 File Offset: 0x000D0792
		public static XmlSchemaSimpleType GetBuiltInSimpleType(XmlTypeCode typeCode)
		{
			return DatatypeImplementation.GetSimpleTypeFromTypeCode(typeCode);
		}

		// Token: 0x06002804 RID: 10244 RVA: 0x000D259A File Offset: 0x000D079A
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlTypeCode typeCode)
		{
			if (typeCode == XmlTypeCode.Item)
			{
				return XmlSchemaComplexType.AnyType;
			}
			return null;
		}

		// Token: 0x06002805 RID: 10245 RVA: 0x000D25A8 File Offset: 0x000D07A8
		public static XmlSchemaComplexType GetBuiltInComplexType(XmlQualifiedName qualifiedName)
		{
			if (qualifiedName == null)
			{
				throw new ArgumentNullException("qualifiedName");
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.AnyType.QualifiedName))
			{
				return XmlSchemaComplexType.AnyType;
			}
			if (qualifiedName.Equals(XmlSchemaComplexType.UntypedAnyType.QualifiedName))
			{
				return XmlSchemaComplexType.UntypedAnyType;
			}
			return null;
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002806 RID: 10246 RVA: 0x000D25FA File Offset: 0x000D07FA
		// (set) Token: 0x06002807 RID: 10247 RVA: 0x000D2602 File Offset: 0x000D0802
		[XmlAttribute("name")]
		public string Name
		{
			get
			{
				return this.name;
			}
			set
			{
				this.name = value;
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x06002808 RID: 10248 RVA: 0x000D260B File Offset: 0x000D080B
		// (set) Token: 0x06002809 RID: 10249 RVA: 0x000D2613 File Offset: 0x000D0813
		[XmlAttribute("final")]
		[DefaultValue(XmlSchemaDerivationMethod.None)]
		public XmlSchemaDerivationMethod Final
		{
			get
			{
				return this.final;
			}
			set
			{
				this.final = value;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x0600280A RID: 10250 RVA: 0x000D261C File Offset: 0x000D081C
		[XmlIgnore]
		public XmlQualifiedName QualifiedName
		{
			get
			{
				return this.qname;
			}
		}

		// Token: 0x17000943 RID: 2371
		// (get) Token: 0x0600280B RID: 10251 RVA: 0x000D2626 File Offset: 0x000D0826
		[XmlIgnore]
		public XmlSchemaDerivationMethod FinalResolved
		{
			get
			{
				return this.finalResolved;
			}
		}

		// Token: 0x17000944 RID: 2372
		// (get) Token: 0x0600280C RID: 10252 RVA: 0x000D262E File Offset: 0x000D082E
		[XmlIgnore]
		[Obsolete("This property has been deprecated. Please use BaseXmlSchemaType property that returns a strongly typed base schema type. http://go.microsoft.com/fwlink/?linkid=14202")]
		public object BaseSchemaType
		{
			get
			{
				if (this.baseSchemaType == null)
				{
					return null;
				}
				if (this.baseSchemaType.QualifiedName.Namespace == "http://www.w3.org/2001/XMLSchema")
				{
					return this.baseSchemaType.Datatype;
				}
				return this.baseSchemaType;
			}
		}

		// Token: 0x17000945 RID: 2373
		// (get) Token: 0x0600280D RID: 10253 RVA: 0x000D2668 File Offset: 0x000D0868
		[XmlIgnore]
		public XmlSchemaType BaseXmlSchemaType
		{
			get
			{
				return this.baseSchemaType;
			}
		}

		// Token: 0x17000946 RID: 2374
		// (get) Token: 0x0600280E RID: 10254 RVA: 0x000D2670 File Offset: 0x000D0870
		[XmlIgnore]
		public XmlSchemaDerivationMethod DerivedBy
		{
			get
			{
				return this.derivedBy;
			}
		}

		// Token: 0x17000947 RID: 2375
		// (get) Token: 0x0600280F RID: 10255 RVA: 0x000D2678 File Offset: 0x000D0878
		[XmlIgnore]
		public XmlSchemaDatatype Datatype
		{
			get
			{
				return this.datatype;
			}
		}

		// Token: 0x17000948 RID: 2376
		// (get) Token: 0x06002810 RID: 10256 RVA: 0x000D2680 File Offset: 0x000D0880
		// (set) Token: 0x06002811 RID: 10257 RVA: 0x000D2683 File Offset: 0x000D0883
		[XmlIgnore]
		public virtual bool IsMixed
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		// Token: 0x17000949 RID: 2377
		// (get) Token: 0x06002812 RID: 10258 RVA: 0x000D2685 File Offset: 0x000D0885
		[XmlIgnore]
		public XmlTypeCode TypeCode
		{
			get
			{
				if (this == XmlSchemaComplexType.AnyType)
				{
					return XmlTypeCode.Item;
				}
				if (this.datatype == null)
				{
					return XmlTypeCode.None;
				}
				return this.datatype.TypeCode;
			}
		}

		// Token: 0x1700094A RID: 2378
		// (get) Token: 0x06002813 RID: 10259 RVA: 0x000D26A6 File Offset: 0x000D08A6
		[XmlIgnore]
		internal XmlValueConverter ValueConverter
		{
			get
			{
				if (this.datatype == null)
				{
					return XmlUntypedConverter.Untyped;
				}
				return this.datatype.ValueConverter;
			}
		}

		// Token: 0x06002814 RID: 10260 RVA: 0x000D26C4 File Offset: 0x000D08C4
		internal XmlReader Validate(XmlReader reader, XmlResolver resolver, XmlSchemaSet schemaSet, ValidationEventHandler valEventHandler)
		{
			if (schemaSet != null)
			{
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.ValidationType = ValidationType.Schema;
				xmlReaderSettings.Schemas = schemaSet;
				xmlReaderSettings.ValidationEventHandler += valEventHandler;
				return new XsdValidatingReader(reader, resolver, xmlReaderSettings, this);
			}
			return null;
		}

		// Token: 0x1700094B RID: 2379
		// (get) Token: 0x06002815 RID: 10261 RVA: 0x000D26FB File Offset: 0x000D08FB
		internal XmlSchemaContentType SchemaContentType
		{
			get
			{
				return this.contentType;
			}
		}

		// Token: 0x06002816 RID: 10262 RVA: 0x000D2703 File Offset: 0x000D0903
		internal void SetQualifiedName(XmlQualifiedName value)
		{
			this.qname = value;
		}

		// Token: 0x06002817 RID: 10263 RVA: 0x000D270E File Offset: 0x000D090E
		internal void SetFinalResolved(XmlSchemaDerivationMethod value)
		{
			this.finalResolved = value;
		}

		// Token: 0x06002818 RID: 10264 RVA: 0x000D2717 File Offset: 0x000D0917
		internal void SetBaseSchemaType(XmlSchemaType value)
		{
			this.baseSchemaType = value;
		}

		// Token: 0x06002819 RID: 10265 RVA: 0x000D2720 File Offset: 0x000D0920
		internal void SetDerivedBy(XmlSchemaDerivationMethod value)
		{
			this.derivedBy = value;
		}

		// Token: 0x0600281A RID: 10266 RVA: 0x000D2729 File Offset: 0x000D0929
		internal void SetDatatype(XmlSchemaDatatype value)
		{
			this.datatype = value;
		}

		// Token: 0x1700094C RID: 2380
		// (get) Token: 0x0600281B RID: 10267 RVA: 0x000D2732 File Offset: 0x000D0932
		// (set) Token: 0x0600281C RID: 10268 RVA: 0x000D273C File Offset: 0x000D093C
		internal SchemaElementDecl ElementDecl
		{
			get
			{
				return this.elementDecl;
			}
			set
			{
				this.elementDecl = value;
			}
		}

		// Token: 0x1700094D RID: 2381
		// (get) Token: 0x0600281D RID: 10269 RVA: 0x000D2747 File Offset: 0x000D0947
		// (set) Token: 0x0600281E RID: 10270 RVA: 0x000D274F File Offset: 0x000D094F
		[XmlIgnore]
		internal XmlSchemaType Redefined
		{
			get
			{
				return this.redefined;
			}
			set
			{
				this.redefined = value;
			}
		}

		// Token: 0x1700094E RID: 2382
		// (get) Token: 0x0600281F RID: 10271 RVA: 0x000D2758 File Offset: 0x000D0958
		internal virtual XmlQualifiedName DerivedFrom
		{
			get
			{
				return XmlQualifiedName.Empty;
			}
		}

		// Token: 0x06002820 RID: 10272 RVA: 0x000D275F File Offset: 0x000D095F
		internal void SetContentType(XmlSchemaContentType value)
		{
			this.contentType = value;
		}

		// Token: 0x06002821 RID: 10273 RVA: 0x000D2768 File Offset: 0x000D0968
		public static bool IsDerivedFrom(XmlSchemaType derivedType, XmlSchemaType baseType, XmlSchemaDerivationMethod except)
		{
			if (derivedType == null || baseType == null)
			{
				return false;
			}
			if (derivedType == baseType)
			{
				return true;
			}
			if (baseType == XmlSchemaComplexType.AnyType)
			{
				return true;
			}
			XmlSchemaSimpleType xmlSchemaSimpleType;
			XmlSchemaSimpleType xmlSchemaSimpleType2;
			for (;;)
			{
				xmlSchemaSimpleType = (derivedType as XmlSchemaSimpleType);
				xmlSchemaSimpleType2 = (baseType as XmlSchemaSimpleType);
				if (xmlSchemaSimpleType2 != null && xmlSchemaSimpleType != null)
				{
					break;
				}
				if ((except & derivedType.DerivedBy) != XmlSchemaDerivationMethod.Empty)
				{
					return false;
				}
				derivedType = derivedType.BaseXmlSchemaType;
				if (derivedType == baseType)
				{
					return true;
				}
				if (derivedType == null)
				{
					return false;
				}
			}
			return xmlSchemaSimpleType2 == DatatypeImplementation.AnySimpleType || ((except & derivedType.DerivedBy) == XmlSchemaDerivationMethod.Empty && xmlSchemaSimpleType.Datatype.IsDerivedFrom(xmlSchemaSimpleType2.Datatype));
		}

		// Token: 0x06002822 RID: 10274 RVA: 0x000D27EA File Offset: 0x000D09EA
		internal static bool IsDerivedFromDatatype(XmlSchemaDatatype derivedDataType, XmlSchemaDatatype baseDataType, XmlSchemaDerivationMethod except)
		{
			return DatatypeImplementation.AnySimpleType.Datatype == baseDataType || derivedDataType.IsDerivedFrom(baseDataType);
		}

		// Token: 0x1700094F RID: 2383
		// (get) Token: 0x06002823 RID: 10275 RVA: 0x000D2802 File Offset: 0x000D0A02
		// (set) Token: 0x06002824 RID: 10276 RVA: 0x000D280A File Offset: 0x000D0A0A
		[XmlIgnore]
		internal override string NameAttribute
		{
			get
			{
				return this.Name;
			}
			set
			{
				this.Name = value;
			}
		}

		// Token: 0x0400115C RID: 4444
		private string name;

		// Token: 0x0400115D RID: 4445
		private XmlSchemaDerivationMethod final = XmlSchemaDerivationMethod.None;

		// Token: 0x0400115E RID: 4446
		private XmlSchemaDerivationMethod derivedBy;

		// Token: 0x0400115F RID: 4447
		private XmlSchemaType baseSchemaType;

		// Token: 0x04001160 RID: 4448
		private XmlSchemaDatatype datatype;

		// Token: 0x04001161 RID: 4449
		private XmlSchemaDerivationMethod finalResolved;

		// Token: 0x04001162 RID: 4450
		private volatile SchemaElementDecl elementDecl;

		// Token: 0x04001163 RID: 4451
		private volatile XmlQualifiedName qname = XmlQualifiedName.Empty;

		// Token: 0x04001164 RID: 4452
		private XmlSchemaType redefined;

		// Token: 0x04001165 RID: 4453
		private XmlSchemaContentType contentType;
	}
}
