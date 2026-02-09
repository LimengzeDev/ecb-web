using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000279 RID: 633
	public class XmlSchemaComplexContentExtension : XmlSchemaContent
	{
		// Token: 0x17000881 RID: 2177
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x000CDE18 File Offset: 0x000CC018
		// (set) Token: 0x06002607 RID: 9735 RVA: 0x000CDE20 File Offset: 0x000CC020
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

		// Token: 0x17000882 RID: 2178
		// (get) Token: 0x06002608 RID: 9736 RVA: 0x000CDE39 File Offset: 0x000CC039
		// (set) Token: 0x06002609 RID: 9737 RVA: 0x000CDE41 File Offset: 0x000CC041
		[XmlElement("group", typeof(XmlSchemaGroupRef))]
		[XmlElement("choice", typeof(XmlSchemaChoice))]
		[XmlElement("all", typeof(XmlSchemaAll))]
		[XmlElement("sequence", typeof(XmlSchemaSequence))]
		public XmlSchemaParticle Particle
		{
			get
			{
				return this.particle;
			}
			set
			{
				this.particle = value;
			}
		}

		// Token: 0x17000883 RID: 2179
		// (get) Token: 0x0600260A RID: 9738 RVA: 0x000CDE4A File Offset: 0x000CC04A
		[XmlElement("attribute", typeof(XmlSchemaAttribute))]
		[XmlElement("attributeGroup", typeof(XmlSchemaAttributeGroupRef))]
		public XmlSchemaObjectCollection Attributes
		{
			get
			{
				return this.attributes;
			}
		}

		// Token: 0x17000884 RID: 2180
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x000CDE52 File Offset: 0x000CC052
		// (set) Token: 0x0600260C RID: 9740 RVA: 0x000CDE5A File Offset: 0x000CC05A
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

		// Token: 0x0600260D RID: 9741 RVA: 0x000CDE63 File Offset: 0x000CC063
		internal void SetAttributes(XmlSchemaObjectCollection newAttributes)
		{
			this.attributes = newAttributes;
		}

		// Token: 0x04001098 RID: 4248
		private XmlSchemaParticle particle;

		// Token: 0x04001099 RID: 4249
		private XmlSchemaObjectCollection attributes = new XmlSchemaObjectCollection();

		// Token: 0x0400109A RID: 4250
		private XmlSchemaAnyAttribute anyAttribute;

		// Token: 0x0400109B RID: 4251
		private XmlQualifiedName baseTypeName = XmlQualifiedName.Empty;
	}
}
