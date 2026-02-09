using System;

namespace System.Web
{
	// Token: 0x020000E7 RID: 231
	[AttributeUsage(AttributeTargets.Assembly, AllowMultiple = true)]
	public sealed class PreApplicationStartMethodAttribute : Attribute
	{
		// Token: 0x06000E5C RID: 3676 RVA: 0x00028DCE File Offset: 0x00026FCE
		public PreApplicationStartMethodAttribute(Type type, string methodName)
		{
			this._type = type;
			this._methodName = methodName;
		}

		// Token: 0x170004F7 RID: 1271
		// (get) Token: 0x06000E5D RID: 3677 RVA: 0x00028DE4 File Offset: 0x00026FE4
		public Type Type
		{
			get
			{
				return this._type;
			}
		}

		// Token: 0x170004F8 RID: 1272
		// (get) Token: 0x06000E5E RID: 3678 RVA: 0x00028DEC File Offset: 0x00026FEC
		public string MethodName
		{
			get
			{
				return this._methodName;
			}
		}

		// Token: 0x0400055E RID: 1374
		private readonly Type _type;

		// Token: 0x0400055F RID: 1375
		private readonly string _methodName;
	}
}
