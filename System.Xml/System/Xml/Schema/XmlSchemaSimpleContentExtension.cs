using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x020002AC RID: 684
	public class XmlSchemaSimpleContentExtension : XmlSchemaContent
	{
		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060027CF RID: 10191 RVA: 0x000D220A File Offset: 0x000D040A
		// (set) Token: 0x060027D0 RID: 10192 RVA: 0x000D2212 File Offset: 0x000D0412
		[XmlAttribute("base")]
		public XmlQualifiedName BaseTypeName
		{
			get
			{
				return this.baseTypeName;
			}
			set
			{
				this.baseTypeName = ((value == null) ? XmlQualifiedName.Empty : value);
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060027D1 RID: 10193 RVA: 0x000D222B File Offset: 0x000D042B
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x1700092C RID: 2348
		// (get) Token: 0x060027D2 RID: 10194 RVA: 0x000D2233 File Offset: 0x000D0433
		// (set) Token: 0x060027D3 RID: 10195 RVA: 0x000D223B File Offset: 0x000D043B
		[XmlElement("anyAttribute")]
		public XmlSchemaAnyAttribute AnyAttribute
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

		// Token: 0x060027D4 RID: 10196 RVA: 0x000D2244 File Offset: 0x000D0444
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this.attributes = newAttributes;
		}

		// Token: 0x04001147 RID: 4423
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x04001148 RID: 4424
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x04001149 RID: 4425
		private XmlQualifiedName baseTypeName = XmlQualifiedName.Empty;
	}
}
