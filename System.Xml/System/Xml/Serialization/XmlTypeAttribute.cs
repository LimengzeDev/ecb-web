using System;

namespace System.Xml.Serialization
{
	// Token: 0x020001BF RID: 447
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct | AttributeTargets.Enum | AttributeTargets.Interface)]
	[__DynamicallyInvokable]
	public class XmlTypeAttribute : Attribute
	{
		// Token: 0x06001EE7 RID: 7911 RVA: 0x000A93C2 File Offset: 0x000A75C2
		[__DynamicallyInvokable]
		public XmlTypeAttribute()
		{
		}

		// Token: 0x06001EE8 RID: 7912 RVA: 0x000A93D1 File Offset: 0x000A75D1
		[__DynamicallyInvokable]
		public XmlTypeAttribute(string typeName)
		{
			this.typeName = typeName;
		}

		// Token: 0x17000650 RID: 1616
		// (get) Token: 0x06001EE9 RID: 7913 RVA: 0x000A93E7 File Offset: 0x000A75E7
		// (set) Token: 0x06001EEA RID: 7914 RVA: 0x000A93EF File Offset: 0x000A75EF
		[__DynamicallyInvokable]
		public bool AnonymousType
		{
			[__DynamicallyInvokable]
			get
			{
				return this.anonymousType;
			}
			[__DynamicallyInvokable]
			set
			{
				this.anonymousType = value;
			}
		}

		// Token: 0x17000651 RID: 1617
		// (get) Token: 0x06001EEB RID: 7915 RVA: 0x000A93F8 File Offset: 0x000A75F8
		// (set) Token: 0x06001EEC RID: 7916 RVA: 0x000A9400 File Offset: 0x000A7600
		[__DynamicallyInvokable]
		public bool IncludeInSchema
		{
			[__DynamicallyInvokable]
			get
			{
				return this.includeInSchema;
			}
			[__DynamicallyInvokable]
			set
			{
				this.includeInSchema = value;
			}
		}

		// Token: 0x17000652 RID: 1618
		// (get) Token: 0x06001EED RID: 7917 RVA: 0x000A9409 File Offset: 0x000A7609
		// (set) Token: 0x06001EEE RID: 7918 RVA: 0x000A941F File Offset: 0x000A761F
		[__DynamicallyInvokable]
		public string TypeName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.typeName != null)
				{
					return this.typeName;
				}
				return string.Empty;
			}
			[__DynamicallyInvokable]
			set
			{
				this.typeName = value;
			}
		}

		// Token: 0x17000653 RID: 1619
		// (get) Token: 0x06001EEF RID: 7919 RVA: 0x000A9428 File Offset: 0x000A7628
		// (set) Token: 0x06001EF0 RID: 7920 RVA: 0x000A9430 File Offset: 0x000A7630
		[__DynamicallyInvokable]
		public string Namespace
		{
			[__DynamicallyInvokable]
			get
			{
				return this.ns;
			}
			[__DynamicallyInvokable]
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x04000CF0 RID: 3312
		private bool includeInSchema = true;

		// Token: 0x04000CF1 RID: 3313
		private bool anonymousType;

		// Token: 0x04000CF2 RID: 3314
		private string ns;

		// Token: 0x04000CF3 RID: 3315
		private string typeName;
	}
}
