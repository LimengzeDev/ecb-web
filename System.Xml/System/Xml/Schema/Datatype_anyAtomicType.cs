using System;

namespace System.Xml.Schema
{
	// Token: 0x02000208 RID: 520
	internal class Datatype_anyAtomicType : Datatype_anySimpleType
	{
		// Token: 0x0600216E RID: 8558 RVA: 0x000B6C7A File Offset: 0x000B4E7A
		internal override XmlValueConverter CreateValueConverter(XmlSchemaType schemaType)
		{
			return XmlAnyConverter.AnyAtomic;
		}

		// Token: 0x170006FB RID: 1787
		// (get) Token: 0x0600216F RID: 8559 RVA: 0x000B6C81 File Offset: 0x000B4E81
		internal override XmlSchemaWhiteSpace BuiltInWhitespaceFacet
		{
			get
			{
				return XmlSchemaWhiteSpace.Preserve;
			}
		}

		// Token: 0x170006FC RID: 1788
		// (get) Token: 0x06002170 RID: 8560 RVA: 0x000B6C84 File Offset: 0x000B4E84
		public override XmlTypeCode TypeCode
		{
			get
			{
				return XmlTypeCode.AnyAtomicType;
			}
		}
	}
}
