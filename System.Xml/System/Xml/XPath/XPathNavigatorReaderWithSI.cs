using System;
using System.Xml.Schema;

namespace System.Xml.XPath
{
	// Token: 0x020002ED RID: 749
	internal class XPathNavigatorReaderWithSI : XPathNavigatorReader, IXmlSchemaInfo
	{
		// Token: 0x06002D19 RID: 11545 RVA: 0x000EC349 File Offset: 0x000EA549
		internal XPathNavigatorReaderWithSI(XPathNavigator navToRead, IXmlLineInfo xli, IXmlSchemaInfo xsi) : base(navToRead, xli, xsi)
		{
		}

		// Token: 0x170009E5 RID: 2533
		// (get) Token: 0x06002D1A RID: 11546 RVA: 0x000EC354 File Offset: 0x000EA554
		public virtual XmlSchemaValidity Validity
		{
			get
			{
				if (!base.IsReading)
				{
					return XmlSchemaValidity.NotKnown;
				}
				return this.schemaInfo.Validity;
			}
		}

		// Token: 0x170009E6 RID: 2534
		// (get) Token: 0x06002D1B RID: 11547 RVA: 0x000EC36B File Offset: 0x000EA56B
		public override bool IsDefault
		{
			get
			{
				return base.IsReading && this.schemaInfo.IsDefault;
			}
		}

		// Token: 0x170009E7 RID: 2535
		// (get) Token: 0x06002D1C RID: 11548 RVA: 0x000EC382 File Offset: 0x000EA582
		public virtual bool IsNil
		{
			get
			{
				return base.IsReading && this.schemaInfo.IsNil;
			}
		}

		// Token: 0x170009E8 RID: 2536
		// (get) Token: 0x06002D1D RID: 11549 RVA: 0x000EC399 File Offset: 0x000EA599
		public virtual XmlSchemaSimpleType MemberType
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.MemberType;
			}
		}

		// Token: 0x170009E9 RID: 2537
		// (get) Token: 0x06002D1E RID: 11550 RVA: 0x000EC3B0 File Offset: 0x000EA5B0
		public virtual XmlSchemaType SchemaType
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaType;
			}
		}

		// Token: 0x170009EA RID: 2538
		// (get) Token: 0x06002D1F RID: 11551 RVA: 0x000EC3C7 File Offset: 0x000EA5C7
		public virtual XmlSchemaElement SchemaElement
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaElement;
			}
		}

		// Token: 0x170009EB RID: 2539
		// (get) Token: 0x06002D20 RID: 11552 RVA: 0x000EC3DE File Offset: 0x000EA5DE
		public virtual XmlSchemaAttribute SchemaAttribute
		{
			get
			{
				if (!base.IsReading)
				{
					return null;
				}
				return this.schemaInfo.SchemaAttribute;
			}
		}
	}
}
