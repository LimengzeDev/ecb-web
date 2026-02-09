using System;
using System.ComponentModel;
using System.Security.Principal;

namespace System.Web.UI.WebControls
{
	// Token: 0x020004BB RID: 1211
	public sealed class RoleGroup
	{
		// Token: 0x170011AC RID: 4524
		// (get) Token: 0x06003C78 RID: 15480 RVA: 0x000C4178 File Offset: 0x000C2378
		// (set) Token: 0x06003C79 RID: 15481 RVA: 0x000C4180 File Offset: 0x000C2380
		[Browsable(false)]
		[DefaultValue(null)]
		[PersistenceMode(PersistenceMode.InnerProperty)]
		[TemplateContainer(typeof(LoginView))]
		public ITemplate ContentTemplate
		{
			get
			{
				return this._contentTemplate;
			}
			set
			{
				this._contentTemplate = value;
			}
		}

		// Token: 0x170011AD RID: 4525
		// (get) Token: 0x06003C7A RID: 15482 RVA: 0x000C4189 File Offset: 0x000C2389
		// (set) Token: 0x06003C7B RID: 15483 RVA: 0x000C41AA File Offset: 0x000C23AA
		[TypeConverter(typeof(StringArrayConverter))]
		public string[] Roles
		{
			get
			{
				if (this._roles == null)
				{
					return new string[0];
				}
				return (string[])this._roles.Clone();
			}
			set
			{
				if (value == null)
				{
					this._roles = value;
					return;
				}
				this._roles = (string[])value.Clone();
			}
		}

		// Token: 0x06003C7C RID: 15484 RVA: 0x000C41C8 File Offset: 0x000C23C8
		public bool ContainsUser(IPrincipal user)
		{
			if (user == null)
			{
				throw new ArgumentNullException("user");
			}
			if (this._roles == null)
			{
				return false;
			}
			foreach (string role in this._roles)
			{
				if (user.IsInRole(role))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06003C7D RID: 15485 RVA: 0x000C4214 File Offset: 0x000C2414
		public override string ToString()
		{
			StringArrayConverter stringArrayConverter = new StringArrayConverter();
			return stringArrayConverter.ConvertToString(this.Roles);
		}

		// Token: 0x04002383 RID: 9091
		private ITemplate _contentTemplate;

		// Token: 0x04002384 RID: 9092
		private string[] _roles;
	}
}
