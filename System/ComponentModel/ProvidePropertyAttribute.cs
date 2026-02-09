using System;

namespace System.ComponentModel
{
	// Token: 0x0200059C RID: 1436
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public sealed class ProvidePropertyAttribute : Attribute
	{
		// Token: 0x06003576 RID: 13686 RVA: 0x000E802E File Offset: 0x000E622E
		public ProvidePropertyAttribute(string propertyName, Type receiverType)
		{
			this.propertyName = propertyName;
			this.receiverTypeName = receiverType.AssemblyQualifiedName;
		}

		// Token: 0x06003577 RID: 13687 RVA: 0x000E8049 File Offset: 0x000E6249
		public ProvidePropertyAttribute(string propertyName, string receiverTypeName)
		{
			this.propertyName = propertyName;
			this.receiverTypeName = receiverTypeName;
		}

		// Token: 0x17000D0C RID: 3340
		// (get) Token: 0x06003578 RID: 13688 RVA: 0x000E805F File Offset: 0x000E625F
		public string PropertyName
		{
			get
			{
				return this.propertyName;
			}
		}

		// Token: 0x17000D0D RID: 3341
		// (get) Token: 0x06003579 RID: 13689 RVA: 0x000E8067 File Offset: 0x000E6267
		public string ReceiverTypeName
		{
			get
			{
				return this.receiverTypeName;
			}
		}

		// Token: 0x17000D0E RID: 3342
		// (get) Token: 0x0600357A RID: 13690 RVA: 0x000E806F File Offset: 0x000E626F
		public override object TypeId
		{
			get
			{
				return base.GetType().FullName + this.propertyName;
			}
		}

		// Token: 0x0600357B RID: 13691 RVA: 0x000E8088 File Offset: 0x000E6288
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			ProvidePropertyAttribute providePropertyAttribute = obj as ProvidePropertyAttribute;
			return providePropertyAttribute != null && providePropertyAttribute.propertyName == this.propertyName && providePropertyAttribute.receiverTypeName == this.receiverTypeName;
		}

		// Token: 0x0600357C RID: 13692 RVA: 0x000E80CB File Offset: 0x000E62CB
		public override int GetHashCode()
		{
			return this.propertyName.GetHashCode() ^ this.receiverTypeName.GetHashCode();
		}

		// Token: 0x04002A2F RID: 10799
		private readonly string propertyName;

		// Token: 0x04002A30 RID: 10800
		private readonly string receiverTypeName;
	}
}
