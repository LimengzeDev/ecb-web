using System;

namespace System.ComponentModel.Design.Serialization
{
	// Token: 0x02000612 RID: 1554
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Interface, AllowMultiple = true, Inherited = true)]
	[Obsolete("This attribute has been deprecated. Use DesignerSerializerAttribute instead.  For example, to specify a root designer for CodeDom, use DesignerSerializerAttribute(...,typeof(TypeCodeDomSerializer)).  http://go.microsoft.com/fwlink/?linkid=14202")]
	public sealed class RootDesignerSerializerAttribute : Attribute
	{
		// Token: 0x060038DC RID: 14556 RVA: 0x000F167D File Offset: 0x000EF87D
		public RootDesignerSerializerAttribute(Type serializerType, Type baseSerializerType, bool reloadable)
		{
			this.serializerTypeName = serializerType.AssemblyQualifiedName;
			this.serializerBaseTypeName = baseSerializerType.AssemblyQualifiedName;
			this.reloadable = reloadable;
		}

		// Token: 0x060038DD RID: 14557 RVA: 0x000F16A4 File Offset: 0x000EF8A4
		public RootDesignerSerializerAttribute(string serializerTypeName, Type baseSerializerType, bool reloadable)
		{
			this.serializerTypeName = serializerTypeName;
			this.serializerBaseTypeName = baseSerializerType.AssemblyQualifiedName;
			this.reloadable = reloadable;
		}

		// Token: 0x060038DE RID: 14558 RVA: 0x000F16C6 File Offset: 0x000EF8C6
		public RootDesignerSerializerAttribute(string serializerTypeName, string baseSerializerTypeName, bool reloadable)
		{
			this.serializerTypeName = serializerTypeName;
			this.serializerBaseTypeName = baseSerializerTypeName;
			this.reloadable = reloadable;
		}

		// Token: 0x17000D95 RID: 3477
		// (get) Token: 0x060038DF RID: 14559 RVA: 0x000F16E3 File Offset: 0x000EF8E3
		public bool Reloadable
		{
			get
			{
				return this.reloadable;
			}
		}

		// Token: 0x17000D96 RID: 3478
		// (get) Token: 0x060038E0 RID: 14560 RVA: 0x000F16EB File Offset: 0x000EF8EB
		public string SerializerTypeName
		{
			get
			{
				return this.serializerTypeName;
			}
		}

		// Token: 0x17000D97 RID: 3479
		// (get) Token: 0x060038E1 RID: 14561 RVA: 0x000F16F3 File Offset: 0x000EF8F3
		public string SerializerBaseTypeName
		{
			get
			{
				return this.serializerBaseTypeName;
			}
		}

		// Token: 0x17000D98 RID: 3480
		// (get) Token: 0x060038E2 RID: 14562 RVA: 0x000F16FC File Offset: 0x000EF8FC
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

		// Token: 0x04002B5E RID: 11102
		private bool reloadable;

		// Token: 0x04002B5F RID: 11103
		private string serializerTypeName;

		// Token: 0x04002B60 RID: 11104
		private string serializerBaseTypeName;

		// Token: 0x04002B61 RID: 11105
		private string typeId;
	}
}
