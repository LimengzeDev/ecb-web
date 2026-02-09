using System;
using System.ComponentModel;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x02000287 RID: 647
	public abstract class XmlSchemaFacet : XmlSchemaAnnotated
	{
		// Token: 0x170008D3 RID: 2259
		// (get) Token: 0x060026CD RID: 9933 RVA: 0x000CF5B1 File Offset: 0x000CD7B1
		// (set) Token: 0x060026CE RID: 9934 RVA: 0x000CF5B9 File Offset: 0x000CD7B9
		[XmlAttribute("value")]
		public string Value
		{
			get
			{
				return this.value;
			}
			set
			{
				this.value = value;
			}
		}

		// Token: 0x170008D4 RID: 2260
		// (get) Token: 0x060026CF RID: 9935 RVA: 0x000CF5C2 File Offset: 0x000CD7C2
		// (set) Token: 0x060026D0 RID: 9936 RVA: 0x000CF5CA File Offset: 0x000CD7CA
		[XmlAttribute("fixed")]
		[DefaultValue(false)]
		public virtual bool IsFixed
		{
			get
			{
				return this.isFixed;
			}
			set
			{
				if (!(this is XmlSchemaEnumerationFacet) && !(this is XmlSchemaPatternFacet))
				{
					this.isFixed = value;
				}
			}
		}

		// Token: 0x170008D5 RID: 2261
		// (get) Token: 0x060026D1 RID: 9937 RVA: 0x000CF5E3 File Offset: 0x000CD7E3
		// (set) Token: 0x060026D2 RID: 9938 RVA: 0x000CF5EB File Offset: 0x000CD7EB
		internal FacetType FacetType
		{
			get
			{
				return this.facetType;
			}
			set
			{
				this.facetType = value;
			}
		}

		// Token: 0x040010F8 RID: 4344
		private string value;

		// Token: 0x040010F9 RID: 4345
		private bool isFixed;

		// Token: 0x040010FA RID: 4346
		private FacetType facetType;
	}
}
