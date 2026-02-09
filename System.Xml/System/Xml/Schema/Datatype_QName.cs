using System;

namespace System.Xml.Schema
{
	// Token: 0x02000222 RID: 546
	internal class Datatype_QName : Datatype_anySimpleType
	{
		// Token: 0x060021FC RID: 8700 RVA: 0x000B7626 File Offset: 0x000B5826
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlMiscConverter.Create(schemaType);
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x060021FD RID: 8701 RVA: 0x000B762E File Offset: 0x000B582E
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.qnameFacetsChecker;
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x060021FE RID: 8702 RVA: 0x000B7635 File Offset: 0x000B5835
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.QName;
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x060021FF RID: 8703 RVA: 0x000B7639 File Offset: 0x000B5839
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.QName;
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06002200 RID: 8704 RVA: 0x000B763D File Offset: 0x000B583D
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return RestrictionFlags.Length | RestrictionFlags.MinLength | RestrictionFlags.MaxLength | RestrictionFlags.Pattern | RestrictionFlags.Enumeration | RestrictionFlags.WhiteSpace;
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06002201 RID: 8705 RVA: 0x000B7641 File Offset: 0x000B5841
		public override Type ValueType
		{
			get
			{
				return Datatype_QName.atomicValueType;
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06002202 RID: 8706 RVA: 0x000B7648 File Offset: 0x000B5848
		internal override Type ListValueType
		{
			get
			{
				return Datatype_QName.listValueType;
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06002203 RID: 8707 RVA: 0x000B764F File Offset: 0x000B584F
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x06002204 RID: 8708 RVA: 0x000B7654 File Offset: 0x000B5854
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = null;
			if (s == null || s.Length == 0)
			{
				return new XmlSchemaException("Sch_EmptyAttributeValue", string.Empty);
			}
			Exception ex = DatatypeImplementation.qnameFacetsChecker.CheckLexicalFacets(ref s, this);
			if (ex == null)
			{
				XmlQualifiedName xmlQualifiedName = null;
				try
				{
					string text;
					xmlQualifiedName = XmlQualifiedName.Parse(s, nsmgr, out text);
				}
				catch (ArgumentException result)
				{
					return result;
				}
				catch (XmlException result2)
				{
					return result2;
				}
				ex = DatatypeImplementation.qnameFacetsChecker.CheckValueFacets(xmlQualifiedName, this);
				if (ex == null)
				{
					typedValue = xmlQualifiedName;
					return null;
				}
			}
			return ex;
		}

		// Token: 0x04000E80 RID: 3712
		private static readonly Type atomicValueType = typeof(XmlQualifiedName);

		// Token: 0x04000E81 RID: 3713
		private static readonly Type listValueType = typeof(XmlQualifiedName[]);
	}
}
