using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.Configuration;
using System.Globalization;
using System.Security.Principal;
using System.Web.Util;
using System.Xml;

namespace System.Web.Configuration
{
	// Token: 0x0200069F RID: 1695
	public sealed class AuthorizationRule : ConfigurationElement
	{
		// Token: 0x1700175C RID: 5980
		// (get) Token: 0x06005172 RID: 20850 RVA: 0x00117F1F File Offset: 0x0011611F
		internal bool Everyone
		{
			get
			{
				return this._Everyone;
			}
		}

		// Token: 0x06005173 RID: 20851 RVA: 0x00117F28 File Offset: 0x00116128
		static AuthorizationRule()
		{
			AuthorizationRule._properties = new ConfigurationPropertyCollection();
			AuthorizationRule._properties.Add(AuthorizationRule._propVerbs);
			AuthorizationRule._properties.Add(AuthorizationRule._propUsers);
			AuthorizationRule._properties.Add(AuthorizationRule._propRoles);
		}

		// Token: 0x06005174 RID: 20852 RVA: 0x00117FDC File Offset: 0x001161DC
		internal AuthorizationRule()
		{
		}

		// Token: 0x06005175 RID: 20853 RVA: 0x00118027 File Offset: 0x00116227
		public AuthorizationRule(AuthorizationRuleAction action) : this()
		{
			this.Action = action;
		}

		// Token: 0x1700175D RID: 5981
		// (get) Token: 0x06005176 RID: 20854 RVA: 0x00118036 File Offset: 0x00116236
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return AuthorizationRule._properties;
			}
		}

		// Token: 0x06005177 RID: 20855 RVA: 0x00118040 File Offset: 0x00116240
		protected override void Unmerge(ConfigurationElement sourceElement, ConfigurationElement parentElement, ConfigurationSaveMode saveMode)
		{
			AuthorizationRule authorizationRule = parentElement as AuthorizationRule;
			AuthorizationRule authorizationRule2 = sourceElement as AuthorizationRule;
			if (authorizationRule != null)
			{
				authorizationRule.UpdateUsersRolesVerbs();
			}
			if (authorizationRule2 != null)
			{
				authorizationRule2.UpdateUsersRolesVerbs();
			}
			base.Unmerge(sourceElement, parentElement, saveMode);
		}

		// Token: 0x06005178 RID: 20856 RVA: 0x00118078 File Offset: 0x00116278
		protected override void Reset(ConfigurationElement parentElement)
		{
			AuthorizationRule authorizationRule = parentElement as AuthorizationRule;
			if (authorizationRule != null)
			{
				authorizationRule.UpdateUsersRolesVerbs();
			}
			base.Reset(parentElement);
			this.EvaluateData();
		}

		// Token: 0x06005179 RID: 20857 RVA: 0x001180A2 File Offset: 0x001162A2
		internal void AddRole(string role)
		{
			if (!string.IsNullOrEmpty(role))
			{
				role = role.ToLower(CultureInfo.InvariantCulture);
			}
			this.Roles.Add(role);
			this.RolesExpanded.Add(this.ExpandName(role));
		}

		// Token: 0x0600517A RID: 20858 RVA: 0x001180D9 File Offset: 0x001162D9
		internal void AddUser(string user)
		{
			if (!string.IsNullOrEmpty(user))
			{
				user = user.ToLower(CultureInfo.InvariantCulture);
			}
			this.Users.Add(user);
			this.UsersExpanded.Add(this.ExpandName(user));
		}

		// Token: 0x0600517B RID: 20859 RVA: 0x00118110 File Offset: 0x00116310
		private void UpdateUsersRolesVerbs()
		{
			CommaDelimitedStringCollection commaDelimitedStringCollection = (CommaDelimitedStringCollection)this.Roles;
			CommaDelimitedStringCollection commaDelimitedStringCollection2 = (CommaDelimitedStringCollection)this.Users;
			CommaDelimitedStringCollection commaDelimitedStringCollection3 = (CommaDelimitedStringCollection)this.Verbs;
			if (commaDelimitedStringCollection.IsModified)
			{
				this._RolesExpanded = null;
				base[AuthorizationRule._propRoles] = commaDelimitedStringCollection;
			}
			if (commaDelimitedStringCollection2.IsModified)
			{
				this._UsersExpanded = null;
				base[AuthorizationRule._propUsers] = commaDelimitedStringCollection2;
			}
			if (commaDelimitedStringCollection3.IsModified)
			{
				base[AuthorizationRule._propVerbs] = commaDelimitedStringCollection3;
			}
		}

		// Token: 0x0600517C RID: 20860 RVA: 0x0011818C File Offset: 0x0011638C
		protected override bool IsModified()
		{
			this.UpdateUsersRolesVerbs();
			return this._ActionModified || base.IsModified() || ((CommaDelimitedStringCollection)this.Users).IsModified || ((CommaDelimitedStringCollection)this.Roles).IsModified || ((CommaDelimitedStringCollection)this.Verbs).IsModified;
		}

		// Token: 0x0600517D RID: 20861 RVA: 0x001181E5 File Offset: 0x001163E5
		protected override void ResetModified()
		{
			this._ActionModified = false;
			base.ResetModified();
		}

		// Token: 0x0600517E RID: 20862 RVA: 0x001181F4 File Offset: 0x001163F4
		public override bool Equals(object obj)
		{
			AuthorizationRule authorizationRule = obj as AuthorizationRule;
			bool result = false;
			if (authorizationRule != null)
			{
				this.UpdateUsersRolesVerbs();
				result = (authorizationRule.Verbs.ToString() == this.Verbs.ToString() && authorizationRule.Roles.ToString() == this.Roles.ToString() && authorizationRule.Users.ToString() == this.Users.ToString() && authorizationRule.Action == this.Action);
			}
			return result;
		}

		// Token: 0x0600517F RID: 20863 RVA: 0x00118280 File Offset: 0x00116480
		public override int GetHashCode()
		{
			string text = this.Verbs.ToString();
			string text2 = this.Roles.ToString();
			string text3 = this.Users.ToString();
			if (text == null)
			{
				text = string.Empty;
			}
			if (text2 == null)
			{
				text2 = string.Empty;
			}
			if (text3 == null)
			{
				text3 = string.Empty;
			}
			return HashCodeCombiner.CombineHashCodes(text.GetHashCode(), text2.GetHashCode(), text3.GetHashCode(), (int)this.Action);
		}

		// Token: 0x06005180 RID: 20864 RVA: 0x001182EB File Offset: 0x001164EB
		protected override void SetReadOnly()
		{
			((CommaDelimitedStringCollection)this.Users).SetReadOnly();
			((CommaDelimitedStringCollection)this.Roles).SetReadOnly();
			((CommaDelimitedStringCollection)this.Verbs).SetReadOnly();
			base.SetReadOnly();
		}

		// Token: 0x1700175E RID: 5982
		// (get) Token: 0x06005181 RID: 20865 RVA: 0x00118323 File Offset: 0x00116523
		// (set) Token: 0x06005182 RID: 20866 RVA: 0x0011832C File Offset: 0x0011652C
		public AuthorizationRuleAction Action
		{
			get
			{
				return this._Action;
			}
			set
			{
				this._ElementName = value.ToString().ToLower(CultureInfo.InvariantCulture);
				this._Action = value;
				this._ActionString = this._Action.ToString();
				this._ActionModified = true;
			}
		}

		// Token: 0x1700175F RID: 5983
		// (get) Token: 0x06005183 RID: 20867 RVA: 0x0011837C File Offset: 0x0011657C
		[ConfigurationProperty("verbs")]
		[TypeConverter(typeof(CommaDelimitedStringCollectionConverter))]
		public StringCollection Verbs
		{
			get
			{
				if (this._Verbs == null)
				{
					CommaDelimitedStringCollection commaDelimitedStringCollection = (CommaDelimitedStringCollection)base[AuthorizationRule._propVerbs];
					if (commaDelimitedStringCollection == null)
					{
						this._Verbs = new CommaDelimitedStringCollection();
					}
					else
					{
						this._Verbs = commaDelimitedStringCollection.Clone();
					}
				}
				return this._Verbs;
			}
		}

		// Token: 0x17001760 RID: 5984
		// (get) Token: 0x06005184 RID: 20868 RVA: 0x001183C4 File Offset: 0x001165C4
		[ConfigurationProperty("users")]
		[TypeConverter(typeof(CommaDelimitedStringCollectionConverter))]
		public StringCollection Users
		{
			get
			{
				if (this._Users == null)
				{
					CommaDelimitedStringCollection commaDelimitedStringCollection = (CommaDelimitedStringCollection)base[AuthorizationRule._propUsers];
					if (commaDelimitedStringCollection == null)
					{
						this._Users = new CommaDelimitedStringCollection();
					}
					else
					{
						this._Users = commaDelimitedStringCollection.Clone();
					}
					this._UsersExpanded = null;
				}
				return this._Users;
			}
		}

		// Token: 0x17001761 RID: 5985
		// (get) Token: 0x06005185 RID: 20869 RVA: 0x00118414 File Offset: 0x00116614
		[ConfigurationProperty("roles")]
		[TypeConverter(typeof(CommaDelimitedStringCollectionConverter))]
		public StringCollection Roles
		{
			get
			{
				if (this._Roles == null)
				{
					CommaDelimitedStringCollection commaDelimitedStringCollection = (CommaDelimitedStringCollection)base[AuthorizationRule._propRoles];
					if (commaDelimitedStringCollection == null)
					{
						this._Roles = new CommaDelimitedStringCollection();
					}
					else
					{
						this._Roles = commaDelimitedStringCollection.Clone();
					}
					this._RolesExpanded = null;
				}
				return this._Roles;
			}
		}

		// Token: 0x17001762 RID: 5986
		// (get) Token: 0x06005186 RID: 20870 RVA: 0x00118463 File Offset: 0x00116663
		internal StringCollection UsersExpanded
		{
			get
			{
				if (this._UsersExpanded == null)
				{
					this._UsersExpanded = this.CreateExpandedCollection(this.Users);
				}
				return this._UsersExpanded;
			}
		}

		// Token: 0x17001763 RID: 5987
		// (get) Token: 0x06005187 RID: 20871 RVA: 0x00118485 File Offset: 0x00116685
		internal StringCollection RolesExpanded
		{
			get
			{
				if (this._RolesExpanded == null)
				{
					this._RolesExpanded = this.CreateExpandedCollection(this.Roles);
				}
				return this._RolesExpanded;
			}
		}

		// Token: 0x06005188 RID: 20872 RVA: 0x001184A8 File Offset: 0x001166A8
		protected override bool SerializeElement(XmlWriter writer, bool serializeCollectionKey)
		{
			bool flag = false;
			this.UpdateUsersRolesVerbs();
			if (base.SerializeElement(null, false))
			{
				if (writer != null)
				{
					writer.WriteStartElement(this._ElementName);
					flag |= base.SerializeElement(writer, false);
					writer.WriteEndElement();
				}
				else
				{
					flag |= base.SerializeElement(writer, false);
				}
			}
			return flag;
		}

		// Token: 0x06005189 RID: 20873 RVA: 0x001184F8 File Offset: 0x001166F8
		private string ExpandName(string name)
		{
			string result = name;
			if (StringUtil.StringStartsWith(name, ".\\"))
			{
				if (this.machineName == null)
				{
					this.machineName = HttpServerUtility.GetMachineNameInternal().ToLower(CultureInfo.InvariantCulture);
				}
				result = this.machineName + name.Substring(1);
			}
			return result;
		}

		// Token: 0x0600518A RID: 20874 RVA: 0x00118548 File Offset: 0x00116748
		private StringCollection CreateExpandedCollection(StringCollection collection)
		{
			StringCollection stringCollection = new StringCollection();
			foreach (string name in collection)
			{
				string value = this.ExpandName(name);
				stringCollection.Add(value);
			}
			return stringCollection;
		}

		// Token: 0x0600518B RID: 20875 RVA: 0x001185AC File Offset: 0x001167AC
		private void EvaluateData()
		{
			if (!this.DataReady)
			{
				if (this.Users.Count > 0)
				{
					foreach (string text in this.Users)
					{
						if (text.Length > 1)
						{
							int num = text.IndexOfAny(new char[]
							{
								'*',
								'?'
							});
							if (num >= 0)
							{
								throw new ConfigurationErrorsException(SR.GetString("Auth_rule_names_cant_contain_char", new object[]
								{
									text[num].ToString(CultureInfo.InvariantCulture)
								}));
							}
						}
						if (text.Equals("*"))
						{
							this._AllUsersSpecified = true;
						}
						if (text.Equals("?"))
						{
							this._AnonUserSpecified = true;
						}
					}
				}
				if (this.Roles.Count > 0)
				{
					foreach (string text2 in this.Roles)
					{
						if (text2.Length > 0)
						{
							int num2 = text2.IndexOfAny(new char[]
							{
								'*',
								'?'
							});
							if (num2 >= 0)
							{
								throw new ConfigurationErrorsException(SR.GetString("Auth_rule_names_cant_contain_char", new object[]
								{
									text2[num2].ToString(CultureInfo.InvariantCulture)
								}));
							}
						}
					}
				}
				this._Everyone = (this._AllUsersSpecified && this.Verbs.Count == 0);
				this._RolesExpanded = this.CreateExpandedCollection(this.Roles);
				this._UsersExpanded = this.CreateExpandedCollection(this.Users);
				if (this.Roles.Count == 0 && this.Users.Count == 0)
				{
					throw new ConfigurationErrorsException(SR.GetString("Auth_rule_must_specify_users_andor_roles"));
				}
				this.DataReady = true;
			}
		}

		// Token: 0x17001764 RID: 5988
		// (get) Token: 0x0600518C RID: 20876 RVA: 0x001187B8 File Offset: 0x001169B8
		internal bool IncludesAnonymous
		{
			get
			{
				this.EvaluateData();
				return this._AnonUserSpecified && this.Verbs.Count == 0;
			}
		}

		// Token: 0x0600518D RID: 20877 RVA: 0x001187D8 File Offset: 0x001169D8
		protected override void PreSerialize(XmlWriter writer)
		{
			this.EvaluateData();
		}

		// Token: 0x0600518E RID: 20878 RVA: 0x001187D8 File Offset: 0x001169D8
		protected override void PostDeserialize()
		{
			this.EvaluateData();
		}

		// Token: 0x0600518F RID: 20879 RVA: 0x001187E0 File Offset: 0x001169E0
		internal int IsUserAllowed(IPrincipal user, string verb)
		{
			this.EvaluateData();
			int result = (this.Action == AuthorizationRuleAction.Allow) ? 1 : -1;
			if (this.Everyone)
			{
				return result;
			}
			if (!this.FindVerb(verb))
			{
				return 0;
			}
			if (this._AllUsersSpecified)
			{
				return result;
			}
			if (this._AnonUserSpecified && !user.Identity.IsAuthenticated)
			{
				return result;
			}
			StringCollection stringCollection;
			StringCollection stringCollection2;
			if (user.Identity is WindowsIdentity)
			{
				stringCollection = this.UsersExpanded;
				stringCollection2 = this.RolesExpanded;
			}
			else
			{
				stringCollection = this.Users;
				stringCollection2 = this.Roles;
			}
			if (stringCollection.Count > 0 && this.FindUser(stringCollection, user.Identity.Name))
			{
				return result;
			}
			if (stringCollection2.Count > 0 && this.IsTheUserInAnyRole(stringCollection2, user))
			{
				return result;
			}
			return 0;
		}

		// Token: 0x06005190 RID: 20880 RVA: 0x00118898 File Offset: 0x00116A98
		private bool FindVerb(string verb)
		{
			if (this.Verbs.Count < 1)
			{
				return true;
			}
			foreach (string a in this.Verbs)
			{
				if (string.Equals(a, verb, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005191 RID: 20881 RVA: 0x00118908 File Offset: 0x00116B08
		private bool FindUser(StringCollection users, string principal)
		{
			foreach (string a in users)
			{
				if (string.Equals(a, principal, StringComparison.OrdinalIgnoreCase))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06005192 RID: 20882 RVA: 0x00118964 File Offset: 0x00116B64
		private bool IsTheUserInAnyRole(StringCollection roles, IPrincipal principal)
		{
			if (!HttpRuntime.DisableProcessRequestInApplicationTrust && HttpRuntime.NamedPermissionSet != null && HttpRuntime.ProcessRequestInApplicationTrust)
			{
				HttpRuntime.NamedPermissionSet.PermitOnly();
			}
			foreach (string role in roles)
			{
				if (principal.IsInRole(role))
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x04002B0E RID: 11022
		private static readonly TypeConverter s_PropConverter = new CommaDelimitedStringCollectionConverter();

		// Token: 0x04002B0F RID: 11023
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04002B10 RID: 11024
		private static readonly ConfigurationProperty _propVerbs = new ConfigurationProperty("verbs", typeof(CommaDelimitedStringCollection), null, AuthorizationRule.s_PropConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B11 RID: 11025
		private static readonly ConfigurationProperty _propUsers = new ConfigurationProperty("users", typeof(CommaDelimitedStringCollection), null, AuthorizationRule.s_PropConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B12 RID: 11026
		private static readonly ConfigurationProperty _propRoles = new ConfigurationProperty("roles", typeof(CommaDelimitedStringCollection), null, AuthorizationRule.s_PropConverter, null, ConfigurationPropertyOptions.None);

		// Token: 0x04002B13 RID: 11027
		private AuthorizationRuleAction _Action = AuthorizationRuleAction.Allow;

		// Token: 0x04002B14 RID: 11028
		internal string _ActionString = AuthorizationRuleAction.Allow.ToString();

		// Token: 0x04002B15 RID: 11029
		private string _ElementName = "allow";

		// Token: 0x04002B16 RID: 11030
		private CommaDelimitedStringCollection _Roles;

		// Token: 0x04002B17 RID: 11031
		private CommaDelimitedStringCollection _Verbs;

		// Token: 0x04002B18 RID: 11032
		private CommaDelimitedStringCollection _Users;

		// Token: 0x04002B19 RID: 11033
		private StringCollection _RolesExpanded;

		// Token: 0x04002B1A RID: 11034
		private StringCollection _UsersExpanded;

		// Token: 0x04002B1B RID: 11035
		private char[] _delimiters = new char[]
		{
			','
		};

		// Token: 0x04002B1C RID: 11036
		private string machineName;

		// Token: 0x04002B1D RID: 11037
		private const string _strAnonUserTag = "?";

		// Token: 0x04002B1E RID: 11038
		private const string _strAllUsersTag = "*";

		// Token: 0x04002B1F RID: 11039
		private bool _AllUsersSpecified;

		// Token: 0x04002B20 RID: 11040
		private bool _AnonUserSpecified;

		// Token: 0x04002B21 RID: 11041
		private bool DataReady;

		// Token: 0x04002B22 RID: 11042
		private bool _Everyone;

		// Token: 0x04002B23 RID: 11043
		private bool _ActionModified;
	}
}
