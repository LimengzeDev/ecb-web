using System;

namespace System.Xml.Schema
{
	// Token: 0x02000207 RID: 519
	internal class Datatype_anySimpleType : DatatypeImplementation
	{
		// Token: 0x06002162 RID: 8546 RVA: 0x000B6C08 File Offset: 0x000B4E08
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlUntypedConverter.Untyped;
		}

		// Token: 0x170006F4 RID: 1780
		// (get) Token: 0x06002163 RID: 8547 RVA: 0x000B6C0F File Offset: 0x000B4E0F
		internal override FacetsChecker FacetsChecker
		{
			get
			{
				return DatatypeImplementation.miscFacetsChecker;
			}
		}

		// Token: 0x170006F5 RID: 1781
		// (get) Token: 0x06002164 RID: 8548 RVA: 0x000B6C16 File Offset: 0x000B4E16
		public override Type ValueType
		{
			get
			{
				return Datatype_anySimpleType.atomicValueType;
			}
		}

		// Token: 0x170006F6 RID: 1782
		// (get) Token: 0x06002165 RID: 8549 RVA: 0x000B6C1D File Offset: 0x000B4E1D
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}

		// Token: 0x170006F7 RID: 1783
		// (get) Token: 0x06002166 RID: 8550 RVA: 0x000B6C21 File Offset: 0x000B4E21
		internal override Type ListValueType
		{
			get
			{
				return Datatype_anySimpleType.listValueType;
			}
		}

		// Token: 0x170006F8 RID: 1784
		// (get) Token: 0x06002167 RID: 8551 RVA: 0x000B6C28 File Offset: 0x000B4E28
		public override XmlTokenizedType TokenizedType
		{
			get
			{
				return XmlTokenizedType.None;
			}
		}

		// Token: 0x170006F9 RID: 1785
		// (get) Token: 0x06002168 RID: 8552 RVA: 0x000B6C2C File Offset: 0x000B4E2C
		internal override RestrictionFlags ValidRestrictionFlags
		{
			get
			{
				return (RestrictionFlags)0;
			}
		}

		// Token: 0x170006FA RID: 1786
		// (get) Token: 0x06002169 RID: 8553 RVA: 0x000B6C2F File Offset: 0x000B4E2F
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Collapse;
			}
		}

		// Token: 0x0600216A RID: 8554 RVA: 0x000B6C32 File Offset: 0x000B4E32
		internal override int Compare(object value1, object value2)
		{
			return string.Compare(value1.ToString(), value2.ToString(), StringComparison.Ordinal);
		}

		// Token: 0x0600216B RID: 8555 RVA: 0x000B6C46 File Offset: 0x000B4E46
		internal override Exception TryParseValue(string s, XmlNameTable nameTable, IXmlNamespaceResolver nsmgr, out object typedValue)
		{
			typedValue = XmlComplianceUtil.NonCDataNormalize(s);
			return null;
		}

		// Token: 0x04000E6A RID: 3690
		private static readonly Type atomicValueType = typeof(string);

		// Token: 0x04000E6B RID: 3691
		private static readonly Type listValueType = typeof(string[]);
	}
}
