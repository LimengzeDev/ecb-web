using System;

namespace System.ComponentModel
{
	// Token: 0x02000593 RID: 1427
	[AttributeUsage(AttributeTargets.All)]
	public sealed class PasswordPropertyTextAttribute : Attribute
	{
		// Token: 0x0600350B RID: 13579 RVA: 0x000E709E File Offset: 0x000E529E
		public PasswordPropertyTextAttribute() : this(false)
		{
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x000E70A7 File Offset: 0x000E52A7
		public PasswordPropertyTextAttribute(bool password)
		{
			this._password = password;
		}

		// Token: 0x17000CF2 RID: 3314
		// (get) Token: 0x0600350D RID: 13581 RVA: 0x000E70B6 File Offset: 0x000E52B6
		public bool Password
		{
			get
			{
				return this._password;
			}
		}

		// Token: 0x0600350E RID: 13582 RVA: 0x000E70BE File Offset: 0x000E52BE
		public override bool Equals(object o)
		{
			return o is PasswordPropertyTextAttribute && ((PasswordPropertyTextAttribute)o).Password == this._password;
		}

		// Token: 0x0600350F RID: 13583 RVA: 0x000E70DD File Offset: 0x000E52DD
		public override int GetHashCode()
		{
			return base.GetHashCode();
		}

		// Token: 0x06003510 RID: 13584 RVA: 0x000E70E5 File Offset: 0x000E52E5
		public override bool IsDefaultAttribute()
		{
			return this.Equals(PasswordPropertyTextAttribute.Default);
		}

		// Token: 0x04002A18 RID: 10776
		public static readonly PasswordPropertyTextAttribute Yes = new PasswordPropertyTextAttribute(true);

		// Token: 0x04002A19 RID: 10777
		public static readonly PasswordPropertyTextAttribute No = new PasswordPropertyTextAttribute(false);

		// Token: 0x04002A1A RID: 10778
		public static readonly PasswordPropertyTextAttribute Default = PasswordPropertyTextAttribute.No;

		// Token: 0x04002A1B RID: 10779
		private bool _password;
	}
}
