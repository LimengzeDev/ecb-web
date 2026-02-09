using System;

namespace System.ComponentModel
{
	// Token: 0x02000534 RID: 1332
	[AttributeUsage(AttributeTargets.Method)]
	public sealed class DataObjectMethodAttribute : Attribute
	{
		// Token: 0x06003251 RID: 12881 RVA: 0x000E0F93 File Offset: 0x000DF193
		public DataObjectMethodAttribute(DataObjectMethodType methodType) : this(methodType, false)
		{
		}

		// Token: 0x06003252 RID: 12882 RVA: 0x000E0F9D File Offset: 0x000DF19D
		public DataObjectMethodAttribute(DataObjectMethodType methodType, bool isDefault)
		{
			this._methodType = methodType;
			this._isDefault = isDefault;
		}

		// Token: 0x17000C51 RID: 3153
		// (get) Token: 0x06003253 RID: 12883 RVA: 0x000E0FB3 File Offset: 0x000DF1B3
		public bool IsDefault
		{
			get
			{
				return this._isDefault;
			}
		}

		// Token: 0x17000C52 RID: 3154
		// (get) Token: 0x06003254 RID: 12884 RVA: 0x000E0FBB File Offset: 0x000DF1BB
		public DataObjectMethodType MethodType
		{
			get
			{
				return this._methodType;
			}
		}

		// Token: 0x06003255 RID: 12885 RVA: 0x000E0FC4 File Offset: 0x000DF1C4
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectMethodAttribute dataObjectMethodAttribute = obj as DataObjectMethodAttribute;
			return dataObjectMethodAttribute != null && dataObjectMethodAttribute.MethodType == this.MethodType && dataObjectMethodAttribute.IsDefault == this.IsDefault;
		}

		// Token: 0x06003256 RID: 12886 RVA: 0x000E1000 File Offset: 0x000DF200
		public override int GetHashCode()
		{
			int methodType = (int)this._methodType;
			return methodType.GetHashCode() ^ this._isDefault.GetHashCode();
		}

		// Token: 0x06003257 RID: 12887 RVA: 0x000E1028 File Offset: 0x000DF228
		public override bool Match(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectMethodAttribute dataObjectMethodAttribute = obj as DataObjectMethodAttribute;
			return dataObjectMethodAttribute != null && dataObjectMethodAttribute.MethodType == this.MethodType;
		}

		// Token: 0x04002953 RID: 10579
		private bool _isDefault;

		// Token: 0x04002954 RID: 10580
		private DataObjectMethodType _methodType;
	}
}
