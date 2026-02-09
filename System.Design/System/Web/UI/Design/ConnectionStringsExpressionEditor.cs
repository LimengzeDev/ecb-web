using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration;
using System.Design;
using System.Globalization;

namespace System.Web.UI.Design
{
	// Token: 0x02000014 RID: 20
	public class ConnectionStringsExpressionEditor : ExpressionEditor
	{
		// Token: 0x0600003C RID: 60 RVA: 0x00003944 File Offset: 0x00001B44
		private ConnectionStringSettingsCollection GetConnectionStringSettingsCollection(IServiceProvider serviceProvider)
		{
			if (serviceProvider != null)
			{
				IWebApplication webApplication = (IWebApplication)serviceProvider.GetService(typeof(IWebApplication));
				if (webApplication != null)
				{
					Configuration configuration = webApplication.OpenWebConfiguration(true);
					if (configuration != null)
					{
						ConnectionStringsSection connectionStringsSection = (ConnectionStringsSection)configuration.GetSection("connectionStrings");
						if (connectionStringsSection != null)
						{
							return connectionStringsSection.ConnectionStrings;
						}
					}
				}
			}
			return null;
		}

		// Token: 0x0600003D RID: 61 RVA: 0x00003994 File Offset: 0x00001B94
		public override ExpressionEditorSheet GetExpressionEditorSheet(string expression, IServiceProvider serviceProvider)
		{
			return new ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet(expression, this, serviceProvider);
		}

		// Token: 0x0600003E RID: 62 RVA: 0x000039A0 File Offset: 0x00001BA0
		public override object EvaluateExpression(string expression, object parseTimeData, Type propertyType, IServiceProvider serviceProvider)
		{
			Pair pair = (Pair)parseTimeData;
			string a = (string)pair.First;
			bool flag = (bool)pair.Second;
			ConnectionStringSettingsCollection connectionStringSettingsCollection = this.GetConnectionStringSettingsCollection(serviceProvider);
			ConnectionStringSettings connectionStringSettings = null;
			foreach (object obj in connectionStringSettingsCollection)
			{
				ConnectionStringSettings connectionStringSettings2 = (ConnectionStringSettings)obj;
				if (string.Equals(a, connectionStringSettings2.Name, StringComparison.OrdinalIgnoreCase))
				{
					connectionStringSettings = connectionStringSettings2;
					break;
				}
			}
			if (connectionStringSettings == null)
			{
				return null;
			}
			if (flag)
			{
				return connectionStringSettings.ConnectionString;
			}
			return connectionStringSettings.ProviderName;
		}

		// Token: 0x0600003F RID: 63 RVA: 0x00003A50 File Offset: 0x00001C50
		private static string ParseExpression(string expression, out bool isConnectionString)
		{
			isConnectionString = true;
			expression = expression.Trim();
			if (expression.EndsWith(".connectionstring", StringComparison.OrdinalIgnoreCase))
			{
				return expression.Substring(0, expression.Length - ".connectionstring".Length);
			}
			if (expression.EndsWith(".providername", StringComparison.OrdinalIgnoreCase))
			{
				isConnectionString = false;
				return expression.Substring(0, expression.Length - ".providername".Length);
			}
			return expression;
		}

		// Token: 0x020003A1 RID: 929
		private class ConnectionStringsExpressionEditorSheet : ExpressionEditorSheet
		{
			// Token: 0x060025AB RID: 9643 RVA: 0x000EBB44 File Offset: 0x000E9D44
			public ConnectionStringsExpressionEditorSheet(string expression, ConnectionStringsExpressionEditor owner, IServiceProvider serviceProvider) : base(serviceProvider)
			{
				this._owner = owner;
				bool flag;
				this._connectionName = ConnectionStringsExpressionEditor.ParseExpression(expression, out flag);
				this._connectionType = (flag ? ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType.ConnectionString : ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType.ProviderName);
			}

			// Token: 0x170007EC RID: 2028
			// (get) Token: 0x060025AC RID: 9644 RVA: 0x000EBB7A File Offset: 0x000E9D7A
			// (set) Token: 0x060025AD RID: 9645 RVA: 0x000EBB82 File Offset: 0x000E9D82
			[DefaultValue("")]
			[SRDescription("ConnectionStringsExpressionEditor_ConnectionName")]
			[TypeConverter(typeof(ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionStringsTypeConverter))]
			public string ConnectionName
			{
				get
				{
					return this._connectionName;
				}
				set
				{
					this._connectionName = value;
				}
			}

			// Token: 0x170007ED RID: 2029
			// (get) Token: 0x060025AE RID: 9646 RVA: 0x000EBB8B File Offset: 0x000E9D8B
			public override bool IsValid
			{
				get
				{
					return !string.IsNullOrEmpty(this.ConnectionName);
				}
			}

			// Token: 0x170007EE RID: 2030
			// (get) Token: 0x060025AF RID: 9647 RVA: 0x000EBB9B File Offset: 0x000E9D9B
			// (set) Token: 0x060025B0 RID: 9648 RVA: 0x000EBBA3 File Offset: 0x000E9DA3
			[DefaultValue(ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType.ConnectionString)]
			[SRDescription("ConnectionStringsExpressionEditor_ConnectionType")]
			public ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType Type
			{
				get
				{
					return this._connectionType;
				}
				set
				{
					this._connectionType = value;
				}
			}

			// Token: 0x060025B1 RID: 9649 RVA: 0x000EBBAC File Offset: 0x000E9DAC
			public override string GetExpression()
			{
				if (string.IsNullOrEmpty(this._connectionName))
				{
					return string.Empty;
				}
				string text = this._connectionName;
				if (this.Type == ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType.ProviderName)
				{
					text += ".ProviderName";
				}
				return text;
			}

			// Token: 0x04001B7D RID: 7037
			private string _connectionName;

			// Token: 0x04001B7E RID: 7038
			private ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionType _connectionType;

			// Token: 0x04001B7F RID: 7039
			private ConnectionStringsExpressionEditor _owner;

			// Token: 0x020005BD RID: 1469
			public enum ConnectionType
			{
				// Token: 0x040022BE RID: 8894
				ConnectionString,
				// Token: 0x040022BF RID: 8895
				ProviderName
			}

			// Token: 0x020005BE RID: 1470
			private class ConnectionStringsTypeConverter : TypeConverter
			{
				// Token: 0x060033DB RID: 13275 RVA: 0x0001060D File Offset: 0x0000E80D
				public override bool CanConvertFrom(ITypeDescriptorContext context, Type sourceType)
				{
					return sourceType == typeof(string) || base.CanConvertFrom(context, sourceType);
				}

				// Token: 0x060033DC RID: 13276 RVA: 0x0011B58A File Offset: 0x0011978A
				public override object ConvertFrom(ITypeDescriptorContext context, CultureInfo culture, object value)
				{
					if (!(value is string))
					{
						return base.ConvertFrom(context, culture, value);
					}
					if (string.Equals((string)value, ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionStringsTypeConverter.NoConnectionName, StringComparison.OrdinalIgnoreCase))
					{
						return string.Empty;
					}
					return value;
				}

				// Token: 0x060033DD RID: 13277 RVA: 0x00010640 File Offset: 0x0000E840
				public override bool CanConvertTo(ITypeDescriptorContext context, Type destType)
				{
					return destType == typeof(string) || base.CanConvertTo(context, destType);
				}

				// Token: 0x060033DE RID: 13278 RVA: 0x0011B5B8 File Offset: 0x001197B8
				public override object ConvertTo(ITypeDescriptorContext context, CultureInfo culture, object value, Type destinationType)
				{
					if (!(value is string))
					{
						return base.ConvertTo(context, culture, value, destinationType);
					}
					if (((string)value).Length == 0)
					{
						return ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet.ConnectionStringsTypeConverter.NoConnectionName;
					}
					return value;
				}

				// Token: 0x060033DF RID: 13279 RVA: 0x00004443 File Offset: 0x00002643
				public override bool GetStandardValuesExclusive(ITypeDescriptorContext context)
				{
					return false;
				}

				// Token: 0x060033E0 RID: 13280 RVA: 0x0011B5E4 File Offset: 0x001197E4
				public override bool GetStandardValuesSupported(ITypeDescriptorContext context)
				{
					if (context != null)
					{
						ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet connectionStringsExpressionEditorSheet = (ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet)context.Instance;
						ConnectionStringsExpressionEditor owner = connectionStringsExpressionEditorSheet._owner;
						ConnectionStringSettingsCollection connectionStringSettingsCollection = owner.GetConnectionStringSettingsCollection(connectionStringsExpressionEditorSheet.ServiceProvider);
						if (connectionStringSettingsCollection != null)
						{
							return connectionStringSettingsCollection.Count > 0;
						}
					}
					return base.GetStandardValuesSupported(context);
				}

				// Token: 0x060033E1 RID: 13281 RVA: 0x0011B628 File Offset: 0x00119828
				public override TypeConverter.StandardValuesCollection GetStandardValues(ITypeDescriptorContext context)
				{
					if (context != null)
					{
						ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet connectionStringsExpressionEditorSheet = (ConnectionStringsExpressionEditor.ConnectionStringsExpressionEditorSheet)context.Instance;
						ConnectionStringsExpressionEditor owner = connectionStringsExpressionEditorSheet._owner;
						ConnectionStringSettingsCollection connectionStringSettingsCollection = owner.GetConnectionStringSettingsCollection(connectionStringsExpressionEditorSheet.ServiceProvider);
						if (connectionStringSettingsCollection != null)
						{
							ArrayList arrayList = new ArrayList();
							foreach (object obj in connectionStringSettingsCollection)
							{
								ConnectionStringSettings connectionStringSettings = (ConnectionStringSettings)obj;
								arrayList.Add(connectionStringSettings.Name);
							}
							arrayList.Sort();
							arrayList.Add(string.Empty);
							return new TypeConverter.StandardValuesCollection(arrayList);
						}
					}
					return base.GetStandardValues(context);
				}

				// Token: 0x040022C0 RID: 8896
				private static readonly string NoConnectionName = "(None)";
			}
		}
	}
}
