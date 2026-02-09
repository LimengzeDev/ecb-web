using System;

namespace System.ComponentModel
{
	// Token: 0x02000533 RID: 1331
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class DataObjectFieldAttribute : Attribute
	{
		// Token: 0x06003247 RID: 12871 RVA: 0x000E0EC9 File Offset: 0x000DF0C9
		public DataObjectFieldAttribute(bool primaryKey) : this(primaryKey, false, false, -1)
		{
		}

		// Token: 0x06003248 RID: 12872 RVA: 0x000E0ED5 File Offset: 0x000DF0D5
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity) : this(primaryKey, isIdentity, false, -1)
		{
		}

		// Token: 0x06003249 RID: 12873 RVA: 0x000E0EE1 File Offset: 0x000DF0E1
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable) : this(primaryKey, isIdentity, isNullable, -1)
		{
		}

		// Token: 0x0600324A RID: 12874 RVA: 0x000E0EED File Offset: 0x000DF0ED
		public DataObjectFieldAttribute(bool primaryKey, bool isIdentity, bool isNullable, int length)
		{
			this._primaryKey = primaryKey;
			this._isIdentity = isIdentity;
			this._isNullable = isNullable;
			this._length = length;
		}

		// Token: 0x17000C4D RID: 3149
		// (get) Token: 0x0600324B RID: 12875 RVA: 0x000E0F12 File Offset: 0x000DF112
		public bool IsIdentity
		{
			get
			{
				return this._isIdentity;
			}
		}

		// Token: 0x17000C4E RID: 3150
		// (get) Token: 0x0600324C RID: 12876 RVA: 0x000E0F1A File Offset: 0x000DF11A
		public bool IsNullable
		{
			get
			{
				return this._isNullable;
			}
		}

		// Token: 0x17000C4F RID: 3151
		// (get) Token: 0x0600324D RID: 12877 RVA: 0x000E0F22 File Offset: 0x000DF122
		public int Length
		{
			get
			{
				return this._length;
			}
		}

		// Token: 0x17000C50 RID: 3152
		// (get) Token: 0x0600324E RID: 12878 RVA: 0x000E0F2A File Offset: 0x000DF12A
		public bool PrimaryKey
		{
			get
			{
				return this._primaryKey;
			}
		}

		// Token: 0x0600324F RID: 12879 RVA: 0x000E0F34 File Offset: 0x000DF134
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataObjectFieldAttribute dataObjectFieldAttribute = obj as DataObjectFieldAttribute;
			return dataObjectFieldAttribute != null && dataObjectFieldAttribute.IsIdentity == this.IsIdentity && dataObjectFieldAttribute.IsNullable == this.IsNullable && dataObjectFieldAttribute.Length == this.Length && dataObjectFieldAttribute.PrimaryKey == this.PrimaryKey;
		}

		// Token: 0x06003250 RID: 12880 RVA: 0x000E0F8B File Offset: 0x000DF18B
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x0400294F RID: 10575
		private bool _primaryKey;

		// Token: 0x04002950 RID: 10576
		private bool _isIdentity;

		// Token: 0x04002951 RID: 10577
		private bool _isNullable;

		// Token: 0x04002952 RID: 10578
		private int _length;
	}
}
