using System;

namespace System.ComponentModel
{
	// Token: 0x020005A9 RID: 1449
	[AttributeUsage(AttributeTargets.Property)]
	public sealed class SettingsBindableAttribute : Attribute
	{
		// Token: 0x0600360C RID: 13836 RVA: 0x000EBA51 File Offset: 0x000E9C51
		public SettingsBindableAttribute(bool bindable)
		{
			this._bindable = bindable;
		}

		// Token: 0x17000D29 RID: 3369
		// (get) Token: 0x0600360D RID: 13837 RVA: 0x000EBA60 File Offset: 0x000E9C60
		public bool Bindable
		{
			get
			{
				return this._bindable;
			}
		}

		// Token: 0x0600360E RID: 13838 RVA: 0x000EBA68 File Offset: 0x000E9C68
		public override bool Equals(object obj)
		{
			return obj == this || (obj != null && obj is SettingsBindableAttribute && ((SettingsBindableAttribute)obj).Bindable == this._bindable);
		}

		// Token: 0x0600360F RID: 13839 RVA: 0x000EBA90 File Offset: 0x000E9C90
		public override int GetHashCode()
		{
			return this._bindable.GetHashCode();
		}

		// Token: 0x04002A76 RID: 10870
		public static readonly SettingsBindableAttribute Yes = new SettingsBindableAttribute(true);

		// Token: 0x04002A77 RID: 10871
		public static readonly SettingsBindableAttribute No = new SettingsBindableAttribute(false);

		// Token: 0x04002A78 RID: 10872
		private bool _bindable;
	}
}
