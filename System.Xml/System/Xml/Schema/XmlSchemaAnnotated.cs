using System;
using System.Xml.Serialization;

namespace System.Xml.Schema
{
	// Token: 0x0200026C RID: 620
	public class XmlSchemaAnnotated : XmlSchemaObject
	{
		// Token: 0x17000840 RID: 2112
		// (get) Token: 0x06002569 RID: 9577 RVA: 0x000CD036 File Offset: 0x000CB236
		// (set) Token: 0x0600256A RID: 9578 RVA: 0x000CD03E File Offset: 0x000CB23E
		[XmlAttribute("id", DataType = "ID")]
		public string Id
		{
			get
			{
				return this.id;
			}
			set
			{
				this.id = value;
			}
		}

		// Token: 0x17000841 RID: 2113
		// (get) Token: 0x0600256B RID: 9579 RVA: 0x000CD047 File Offset: 0x000CB247
		// (set) Token: 0x0600256C RID: 9580 RVA: 0x000CD04F File Offset: 0x000CB24F
		[XmlElement("annotation", typeof(XmlSchemaAnnotation))]
		public XmlSchemaAnnotation Annotation
		{
			get
			{
				return this.annotation;
			}
			set
			{
				this.annotation = value;
			}
		}

		// Token: 0x17000842 RID: 2114
		// (get) Token: 0x0600256D RID: 9581 RVA: 0x000CD058 File Offset: 0x000CB258
		// (set) Token: 0x0600256E RID: 9582 RVA: 0x000CD060 File Offset: 0x000CB260
		[XmlAnyAttribute]
		public XmlAttribute[] UnhandledAttributes
		{
			get
			{
				return this.moreAttributes;
			}
			set
			{
				this.moreAttributes = value;
			}
		}

		// Token: 0x17000843 RID: 2115
		// (get) Token: 0x0600256F RID: 9583 RVA: 0x000CD069 File Offset: 0x000CB269
		// (set) Token: 0x06002570 RID: 9584 RVA: 0x000CD071 File Offset: 0x000CB271
		[XmlIgnore]
		internal override string IdAttribute
		{
			get
			{
				return this.Id;
			}
			set
			{
				this.Id = value;
			}
		}

		// Token: 0x06002571 RID: 9585 RVA: 0x000CD07A File Offset: 0x000CB27A
		internal override void SetUnhandledAttributes(XmlAttribute[] moreAttributes)
		{
			this.moreAttributes = moreAttributes;
		}

		// Token: 0x06002572 RID: 9586 RVA: 0x000CD083 File Offset: 0x000CB283
		internal override void AddAnnotation(XmlSchemaAnnotation annotation)
		{
			this.annotation = annotation;
		}

		// Token: 0x04001066 RID: 4198
		private string id;

		// Token: 0x04001067 RID: 4199
		private XmlSchemaAnnotation annotation;

		// Token: 0x04001068 RID: 4200
		private XmlAttribute[] moreAttributes;
	}
}
