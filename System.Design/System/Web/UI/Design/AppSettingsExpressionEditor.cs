using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design
{
	// Token: 0x0200000E RID: 14
	public class AppSettingsExpressionEditor : ExpressionEditor
	{
		// Token: 0x06000024 RID: 36 RVA: 0x00003460 File Offset: 0x00001660
		private KeyValueConfigurationCollection GetAppSettings(IServiceProvider serviceProvider)
		{
			if (serviceProvider != null)
			{
				IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
				if (webApplication != null)
				{
					Configuration configuration = webApplication.OpenWebConfiguration(true);
					if (configuration != null)
					{
						AppSettingsSection appSettings = configuration.AppSettings;
						if (appSettings != null)
						{
							return appSettings.Settings;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x06000025 RID: 37 RVA: 0x000034A6 File Offset: 0x000016A6
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet(expression, this, serviceProvider);
		}

		// Token: 0x06000026 RID: 38 RVA: 0x000034B0 File Offset: 0x000016B0
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			KeyValueConfigurationCollection appSettings = this.GetAppSettings(serviceProvider);
			if (appSettings != null)
			{
				KeyValueConfigurationElement keyValueConfigurationElement = appSettings[expression];
				if (keyValueConfigurationElement != null)
				{
					return keyValueConfigurationElement.Value;
				}
			}
			return null;
		}

		// Token: 0x0200039E RID: 926
		private class AppSettingsExpressionEditorSheet : ExpressionEditorSheet
		{
			// Token: 0x06002595 RID: 9621 RVA: 0x000EB5A6 File Offset: 0x000E97A6
			public AppSettingsExpressionEditorSheet(string expression, AppSettingsExpressionEditor owner, IServiceProvider serviceProvider) : base(serviceProvider)
			{
				this._owner = owner;
				this._appSetting = expression;
			}

			// Token: 0x170007E6 RID: 2022
			// (get) Token: 0x06002596 RID: 9622 RVA: 0x000EB5BD File Offset: 0x000E97BD
			// (set) Token: 0x06002597 RID: 9623 RVA: 0x000EB5C5 File Offset: 0x000E97C5
			[DefaultValue("")]
			[SRDescription("AppSettingExpressionEditor_AppSetting")]
			[TypeConverter(typeof(AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet.AppSettingsTypeConverter))]
			public string AppSetting
			{
				get
				{
					return this._appSetting;
				}
				set
				{
					this._appSetting = value;
				}
			}

			// Token: 0x170007E7 RID: 2023
			// (get) Token: 0x06002598 RID: 9624 RVA: 0x000EB5CE File Offset: 0x000E97CE
			public override bool IsValid
			{
				get
				{
					return !string.IsNullOrEmpty(this.AppSetting);
				}
			}

			// Token: 0x06002599 RID: 9625 RVA: 0x000EB5BD File Offset: 0x000E97BD
			public override string GetExpression()
			{
				return this._appSetting;
			}

			// Token: 0x04001B72 RID: 7026
			private AppSettingsExpressionEditor _owner;

			// Token: 0x04001B73 RID: 7027
			private string _appSetting;

			// Token: 0x020005BB RID: 1467
			private class AppSettingsTypeConverter : TypeConverter
			{
				// Token: 0x060033CE RID: 13262 RVA: 0x0001060D File Offset: 0x0000E80D
				public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
				{
					return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
				}

				// Token: 0x060033CF RID: 13263 RVA: 0x0011B44C File Offset: 0x0011964C
				public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
				{
					if (!(value is string))
					{
						return base.ConvertFrom(context, culture, value);
					}
					if (string.Equals((string)value, AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet.AppSettingsTypeConverter.NoAppSetting, StringComparison.OrdinalIgnoreCase))
					{
						return string.Empty;
					}
					return value;
				}

				// Token: 0x060033D0 RID: 13264 RVA: 0x00010640 File Offset: 0x0000E840
				public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
				{
					return destType == typeof(string) || base.CanConvertTo(context, destType);
				}

				// Token: 0x060033D1 RID: 13265 RVA: 0x0011B47A File Offset: 0x0011967A
				public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
				{
					if (!(value is string))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					if (((string)value).Length == 0)
					{
						return AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet.AppSettingsTypeConverter.NoAppSetting;
					}
					return value;
				}

				// Token: 0x060033D2 RID: 13266 RVA: 0x00004443 File Offset: 0x00002643
				public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
				{
					return false;
				}

				// Token: 0x060033D3 RID: 13267 RVA: 0x0011B4A4 File Offset: 0x001196A4
				public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
				{
					if (context != null)
					{
						AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet appSettingsExpressionEditorSheet = (AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet)context.Instance;
						AppSettingsExpressionEditor owner = appSettingsExpressionEditorSheet._owner;
						KeyValueConfigurationCollection appSettings = owner.GetAppSettings(appSettingsExpressionEditorSheet.ServiceProvider);
						if (appSettings != null)
						{
							return appSettings.Count > 0;
						}
					}
					return base.GetStandardValuesSupported(context);
				}

				// Token: 0x060033D4 RID: 13268 RVA: 0x0011B4E8 File Offset: 0x001196E8
				public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
				{
					if (context != null)
					{
						AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet appSettingsExpressionEditorSheet = (AppSettingsExpressionEditor.AppSettingsExpressionEditorSheet)context.Instance;
						AppSettingsExpressionEditor owner = appSettingsExpressionEditorSheet._owner;
						KeyValueConfigurationCollection appSettings = owner.GetAppSettings(appSettingsExpressionEditorSheet.ServiceProvider);
						if (appSettings != null)
						{
							ArrayList arrayList = new ArrayList(appSettings.AllKeys);
							arrayList.Sort();
							arrayList.Add(string.Empty);
							return new TypeConverter.StandardValuesCollection(arrayList);
						}
					}
					return base.GetStandardValues(context);
				}

				// Token: 0x040022BB RID: 8891
				private static readonly string NoAppSetting = "(None)";
			}
		}
	}
}
