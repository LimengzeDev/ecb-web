using System;

namespace System.Windows.Forms
{
	// Token: 0x020001B1 RID: 433
	[AttributeUsage(AttributeTargets.Class)]
	public sealed class DataGridViewColumnDesignTimeVisibleAttribute : Attribute
	{
		// Token: 0x06001C58 RID: 7256 RVA: 0x0008D954 File Offset: 0x0008BB54
		public DataGridViewColumnDesignTimeVisibleAttribute(bool visible)
		{
			this.visible = visible;
		}

		// Token: 0x06001C59 RID: 7257 RVA: 0x0008D963 File Offset: 0x0008BB63
		public DataGridViewColumnDesignTimeVisibleAttribute()
		{
		}

		// Token: 0x170006A1 RID: 1697
		// (get) Token: 0x06001C5A RID: 7258 RVA: 0x0008D96B File Offset: 0x0008BB6B
		public bool Visible
		{
			get
			{
				return this.visible;
			}
		}

		// Token: 0x06001C5B RID: 7259 RVA: 0x0008D974 File Offset: 0x0008BB74
		public override bool Equals(object obj)
		{
			if (obj == this)
			{
				return true;
			}
			DataGridViewColumnDesignTimeVisibleAttribute dataGridViewColumnDesignTimeVisibleAttribute = obj as DataGridViewColumnDesignTimeVisibleAttribute;
			return dataGridViewColumnDesignTimeVisibleAttribute != null && dataGridViewColumnDesignTimeVisibleAttribute.Visible == this.visible;
		}

		// Token: 0x06001C5C RID: 7260 RVA: 0x0008D9A1 File Offset: 0x0008BBA1
		public override int GetHashCode()
		{
			return typeof(DataGridViewColumnDesignTimeVisibleAttribute).GetHashCode() ^ (this.visible ? -1 : 0);
		}

		// Token: 0x06001C5D RID: 7261 RVA: 0x0008D9BF File Offset: 0x0008BBBF
		public override bool IsDefaultAttribute()
		{
			return this.Visible == DataGridViewColumnDesignTimeVisibleAttribute.Default.Visible;
		}

		// Token: 0x04000C94 RID: 3220
		private bool visible;

		// Token: 0x04000C95 RID: 3221
		public static readonly DataGridViewColumnDesignTimeVisibleAttribute Yes = new DataGridViewColumnDesignTimeVisibleAttribute(true);

		// Token: 0x04000C96 RID: 3222
		public static readonly DataGridViewColumnDesignTimeVisibleAttribute No = new DataGridViewColumnDesignTimeVisibleAttribute(false);

		// Token: 0x04000C97 RID: 3223
		public static readonly DataGridViewColumnDesignTimeVisibleAttribute Default = DataGridViewColumnDesignTimeVisibleAttribute.Yes;
	}
}
