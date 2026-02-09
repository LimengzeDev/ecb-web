using System;
using System.Configuration;
using System.Security.Permissions;

namespace System.Web.Configuration.Common
{
	// Token: 0x0200077F RID: 1919
	internal class ModulesEntry
	{
		// Token: 0x06005C3B RID: 23611 RVA: 0x0013F238 File Offset: 0x0013D438
		internal ModulesEntry(string name, string typeName, string propertyName, ConfigurationElement configElement)
		{
			this._name = ((name != null) ? name : string.Empty);
			this._type = this.SecureGetType(typeName, propertyName, configElement);
			if (typeof(IHttpModule).IsAssignableFrom(this._type))
			{
				return;
			}
			if (configElement == null)
			{
				throw new ConfigurationErrorsException(SR.GetString("Type_not_module", new object[]
				{
					typeName
				}));
			}
			throw new ConfigurationErrorsException(SR.GetString("Type_not_module", new object[]
			{
				typeName
			}), configElement.ElementInformation.Properties["type"].Source, configElement.ElementInformation.Properties["type"].LineNumber);
		}

		// Token: 0x06005C3C RID: 23612 RVA: 0x0013F2F1 File Offset: 0x0013D4F1
		internal static bool IsTypeMatch(Type type, string typeName)
		{
			return type.Name.Equals(typeName) || type.FullName.Equals(typeName);
		}

		// Token: 0x17001AFF RID: 6911
		// (get) Token: 0x06005C3D RID: 23613 RVA: 0x0013F30F File Offset: 0x0013D50F
		internal string ModuleName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x06005C3E RID: 23614 RVA: 0x0013F317 File Offset: 0x0013D517
		internal IHttpModule Create()
		{
			return (IHttpModule)HttpRuntime.CreateNonPublicInstanceByWebObjectActivator(this._type);
		}

		// Token: 0x06005C3F RID: 23615 RVA: 0x0013F329 File Offset: 0x0013D529
		[PermissionSet(SecurityAction.Assert, Unrestricted = true)]
		private Type SecureGetType(string typeName, string propertyName, ConfigurationElement configElement)
		{
			return ConfigUtil.GetType(typeName, propertyName, configElement, false);
		}

		// Token: 0x04003086 RID: 12422
		private string _name;

		// Token: 0x04003087 RID: 12423
		private Type _type;
	}
}
