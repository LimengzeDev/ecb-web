using System;
using System.ComponentModel;

namespace System.Configuration
{
	// Token: 0x0200007D RID: 125
	public class SettingChangingEventArgs : CancelEventArgs
	{
		// Token: 0x060004FD RID: 1277 RVA: 0x00020C68 File Offset: 0x0001EE68
		public SettingChangingEventArgs(string settingName, string settingClass, string settingKey, object newValue, bool cancel) : base(cancel)
		{
			this._settingName = settingName;
			this._settingClass = settingClass;
			this._settingKey = settingKey;
			this._newValue = newValue;
		}

		// Token: 0x170000AD RID: 173
		// (get) Token: 0x060004FE RID: 1278 RVA: 0x00020C8F File Offset: 0x0001EE8F
		public object NewValue
		{
			get
			{
				return this._newValue;
			}
		}

		// Token: 0x170000AE RID: 174
		// (get) Token: 0x060004FF RID: 1279 RVA: 0x00020C97 File Offset: 0x0001EE97
		public string SettingClass
		{
			get
			{
				return this._settingClass;
			}
		}

		// Token: 0x170000AF RID: 175
		// (get) Token: 0x06000500 RID: 1280 RVA: 0x00020C9F File Offset: 0x0001EE9F
		public string SettingName
		{
			get
			{
				return this._settingName;
			}
		}

		// Token: 0x170000B0 RID: 176
		// (get) Token: 0x06000501 RID: 1281 RVA: 0x00020CA7 File Offset: 0x0001EEA7
		public string SettingKey
		{
			get
			{
				return this._settingKey;
			}
		}

		// Token: 0x04000C09 RID: 3081
		private string _settingClass;

		// Token: 0x04000C0A RID: 3082
		private string _settingName;

		// Token: 0x04000C0B RID: 3083
		private string _settingKey;

		// Token: 0x04000C0C RID: 3084
		private object _newValue;
	}
}
