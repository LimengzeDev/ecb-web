using System;

namespace System.Xml.Schema
{
	// Token: 0x020001DD RID: 477
	internal class AutoValidator : BaseValidator
	{
		// Token: 0x06001FBD RID: 8125 RVA: 0x000ABDD1 File Offset: 0x000A9FD1
		public AutoValidator(XmlValidatingReaderImpl reader, XmlSchemaCollection schemaCollection, IValidationEventHandling eventHandling) : base(reader, schemaCollection, eventHandling)
		{
			this.schemaInfo = new SchemaInfo();
		}

		// Token: 0x17000692 RID: 1682
		// (get) Token: 0x06001FBE RID: 8126 RVA: 0x000ABDE7 File Offset: 0x000A9FE7
		public override bool PreserveWhitespace
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06001FBF RID: 8127 RVA: 0x000ABDEC File Offset: 0x000A9FEC
		public override void Validate()
		{
			switch (this.DetectValidationType())
			{
			case ValidationType.Auto:
			case ValidationType.DTD:
				break;
			case ValidationType.XDR:
				this.reader.Validator = new XdrValidator(this);
				this.reader.Validator.Validate();
				return;
			case ValidationType.Schema:
				this.reader.Validator = new XsdValidator(this);
				this.reader.Validator.Validate();
				break;
			default:
				return;
			}
		}

		// Token: 0x06001FC0 RID: 8128 RVA: 0x000ABE5C File Offset: 0x000AA05C
		public override void CompleteValidation()
		{
		}

		// Token: 0x06001FC1 RID: 8129 RVA: 0x000ABE5E File Offset: 0x000AA05E
		public override object FindId(string name)
		{
			return null;
		}

		// Token: 0x06001FC2 RID: 8130 RVA: 0x000ABE64 File Offset: 0x000AA064
		private ValidationType DetectValidationType()
		{
			if (this.reader.Schemas != null && this.reader.Schemas.Count > 0)
			{
				XmlSchemaCollectionEnumerator enumerator = this.reader.Schemas.GetEnumerator();
				while (enumerator.MoveNext())
				{
					XmlSchemaCollectionNode currentNode = enumerator.CurrentNode;
					SchemaInfo schemaInfo = currentNode.SchemaInfo;
					if (schemaInfo.SchemaType == SchemaType.XSD)
					{
						return ValidationType.Schema;
					}
					if (schemaInfo.SchemaType == SchemaType.XDR)
					{
						return ValidationType.XDR;
					}
				}
			}
			if (this.reader.NodeType == XmlNodeType.Element)
			{
				SchemaType schemaType = base.SchemaNames.SchemaTypeFromRoot(this.reader.LocalName, this.reader.NamespaceURI);
				if (schemaType == SchemaType.XSD)
				{
					return ValidationType.Schema;
				}
				if (schemaType == SchemaType.XDR)
				{
					return ValidationType.XDR;
				}
				int attributeCount = this.reader.AttributeCount;
				for (int i = 0; i < attributeCount; i++)
				{
					this.reader.MoveToAttribute(i);
					string namespaceURI = this.reader.NamespaceURI;
					string localName = this.reader.LocalName;
					if (Ref.Equal(namespaceURI, base.SchemaNames.NsXmlNs))
					{
						if (XdrBuilder.IsXdrSchema(this.reader.Value))
						{
							this.reader.MoveToElement();
							return ValidationType.XDR;
						}
					}
					else
					{
						if (Ref.Equal(namespaceURI, base.SchemaNames.NsXsi))
						{
							this.reader.MoveToElement();
							return ValidationType.Schema;
						}
						if (Ref.Equal(namespaceURI, base.SchemaNames.QnDtDt.Namespace) && Ref.Equal(localName, base.SchemaNames.QnDtDt.Name))
						{
							this.reader.SchemaTypeObject = XmlSchemaDatatype.FromXdrName(this.reader.Value);
							this.reader.MoveToElement();
							return ValidationType.XDR;
						}
					}
				}
				if (attributeCount > 0)
				{
					this.reader.MoveToElement();
				}
			}
			return ValidationType.Auto;
		}

		// Token: 0x04000D64 RID: 3428
		private const string x_schema = "x-schema";
	}
}
