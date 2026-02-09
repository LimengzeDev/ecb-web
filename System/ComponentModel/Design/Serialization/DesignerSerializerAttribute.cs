using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000605 RID: 1541
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = true)]
	public sealed class DesignerSerializerAttribute : Attribute
	{
		// Token: 0x06003899 RID: 14489 RVA: 0x000F1053 File Offset: 0x000EF253
		public DesignerSerializerAttribute(Type serializerType, Type baseSerializerType)
		{
			this.serializerTypeName = serializerType.AssemblyQualifiedName;
			this.serializerBaseTypeName = baseSerializerType.AssemblyQualifiedName;
		}

		// Token: 0x0600389A RID: 14490 RVA: 0x000F1073 File Offset: 0x000EF273
		public DesignerSerializerAttribute(string serializerTypeName, Type baseSerializerType)
		{
			this.serializerTypeName = serializerTypeName;
			this.serializerBaseTypeName = baseSerializerType.AssemblyQualifiedName;
		}

		// Token: 0x0600389B RID: 14491 RVA: 0x000F108E File Offset: 0x000EF28E
		public DesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName)
		{
			this.serializerTypeName = serializerTypeName;
			this.serializerBaseTypeName = baseSerializerTypeName;
		}

		// Token: 0x17000D84 RID: 3460
		// (get) Token: 0x0600389C RID: 14492 RVA: 0x000F10A4 File Offset: 0x000EF2A4
		public string SerializerTypeName
		{
			get
			{
				return this.serializerTypeName;
			}
		}

		// Token: 0x17000D85 RID: 3461
		// (get) Token: 0x0600389D RID: 14493 RVA: 0x000F10AC File Offset: 0x000EF2AC
		public string SerializerBaseTypeName
		{
			get
			{
				return this.serializerBaseTypeName;
			}
		}

		// Token: 0x17000D86 RID: 3462
		// (get) Token: 0x0600389E RID: 14494 RVA: 0x000F10B4 File Offset: 0x000EF2B4
		public override object TypeId
		{
			get
			{
				if (this.typeId == null)
				{
					string text = this.serializerBaseTypeName;
					int num = text.IndexOf(',');
					if (num != -1)
					{
						text = text.Substring(0, num);
					}
					this.typeId = base.GetType().FullName + text;
				}
				return this.typeId;
			}
		}

		// Token: 0x04002B52 RID: 11090
		private string serializerTypeName;

		// Token: 0x04002B53 RID: 11091
		private string serializerBaseTypeName;

		// Token: 0x04002B54 RID: 11092
		private string typeId;
	}
}
