using System;

namespace System.Xml.Serialization
{
	// Token: 0x020001BD RID: 445
	[AttributeUsage(AttributeTargets.Assembly)]
	public sealed class XmlSerializerVersionAttribute : Attribute
	{
		// Token: 0x06001ED7 RID: 7895 RVA: 0x000A9320 File Offset: 0x000A7520
		public XmlSerializerVersionAttribute()
		{
		}

		// Token: 0x06001ED8 RID: 7896 RVA: 0x000A9328 File Offset: 0x000A7528
		public XmlSerializerVersionAttribute(Type type)
		{
			this.type = type;
		}

		// Token: 0x1700064A RID: 1610
		// (get) Token: 0x06001ED9 RID: 7897 RVA: 0x000A9337 File Offset: 0x000A7537
		// (set) Token: 0x06001EDA RID: 7898 RVA: 0x000A933F File Offset: 0x000A753F
		public string ParentAssemblyId
		{
			get
			{
				return this.mvid;
			}
			set
			{
				this.mvid = value;
			}
		}

		// Token: 0x1700064B RID: 1611
		// (get) Token: 0x06001EDB RID: 7899 RVA: 0x000A9348 File Offset: 0x000A7548
		// (set) Token: 0x06001EDC RID: 7900 RVA: 0x000A9350 File Offset: 0x000A7550
		public string Version
		{
			get
			{
				return this.serializerVersion;
			}
			set
			{
				this.serializerVersion = value;
			}
		}

		// Token: 0x1700064C RID: 1612
		// (get) Token: 0x06001EDD RID: 7901 RVA: 0x000A9359 File Offset: 0x000A7559
		// (set) Token: 0x06001EDE RID: 7902 RVA: 0x000A9361 File Offset: 0x000A7561
		public string Namespace
		{
			get
			{
				return this.ns;
			}
			set
			{
				this.ns = value;
			}
		}

		// Token: 0x1700064D RID: 1613
		// (get) Token: 0x06001EDF RID: 7903 RVA: 0x000A936A File Offset: 0x000A756A
		// (set) Token: 0x06001EE0 RID: 7904 RVA: 0x000A9372 File Offset: 0x000A7572
		public Type Type
		{
			get
			{
				return this.type;
			}
			set
			{
				this.type = value;
			}
		}

		// Token: 0x04000CEA RID: 3306
		private string mvid;

		// Token: 0x04000CEB RID: 3307
		private string serializerVersion;

		// Token: 0x04000CEC RID: 3308
		private string ns;

		// Token: 0x04000CED RID: 3309
		private Type type;
	}
}
