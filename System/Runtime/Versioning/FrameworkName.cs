using System;
using System.Text;

namespace System.Runtime.Versioning
{
	// Token: 0x020003D8 RID: 984
	[__DynamicallyInvokable]
	[Serializable]
	public sealed class FrameworkName : IEquatable<FrameworkName>
	{
		// Token: 0x17000965 RID: 2405
		// (get) Token: 0x060025D7 RID: 9687 RVA: 0x000AFA25 File Offset: 0x000ADC25
		[__DynamicallyInvokable]
		public string Identifier
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_identifier;
			}
		}

		// Token: 0x17000966 RID: 2406
		// (get) Token: 0x060025D8 RID: 9688 RVA: 0x000AFA2D File Offset: 0x000ADC2D
		[__DynamicallyInvokable]
		public Version Version
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_version;
			}
		}

		// Token: 0x17000967 RID: 2407
		// (get) Token: 0x060025D9 RID: 9689 RVA: 0x000AFA35 File Offset: 0x000ADC35
		[__DynamicallyInvokable]
		public string Profile
		{
			[__DynamicallyInvokable]
			get
			{
				return this.m_profile;
			}
		}

		// Token: 0x17000968 RID: 2408
		// (get) Token: 0x060025DA RID: 9690 RVA: 0x000AFA40 File Offset: 0x000ADC40
		[__DynamicallyInvokable]
		public string FullName
		{
			[__DynamicallyInvokable]
			get
			{
				if (this.m_fullName == null)
				{
					StringBuilder stringBuilder = new StringBuilder();
					stringBuilder.Append(this.Identifier);
					stringBuilder.Append(',');
					stringBuilder.Append("Version").Append('=');
					stringBuilder.Append('v');
					stringBuilder.Append(this.Version);
					if (!string.IsNullOrEmpty(this.Profile))
					{
						stringBuilder.Append(',');
						stringBuilder.Append("Profile").Append('=');
						stringBuilder.Append(this.Profile);
					}
					this.m_fullName = stringBuilder.ToString();
				}
				return this.m_fullName;
			}
		}

		// Token: 0x060025DB RID: 9691 RVA: 0x000AFAE5 File Offset: 0x000ADCE5
		[__DynamicallyInvokable]
		public override bool Equals(object obj)
		{
			return this.Equals(obj as FrameworkName);
		}

		// Token: 0x060025DC RID: 9692 RVA: 0x000AFAF3 File Offset: 0x000ADCF3
		[__DynamicallyInvokable]
		public bool Equals(FrameworkName other)
		{
			return other != null && (this.Identifier == other.Identifier && this.Version == other.Version) && this.Profile == other.Profile;
		}

		// Token: 0x060025DD RID: 9693 RVA: 0x000AFB33 File Offset: 0x000ADD33
		[__DynamicallyInvokable]
		public override int GetHashCode()
		{
			return this.Identifier.GetHashCode() ^ this.Version.GetHashCode() ^ this.Profile.GetHashCode();
		}

		// Token: 0x060025DE RID: 9694 RVA: 0x000AFB58 File Offset: 0x000ADD58
		[__DynamicallyInvokable]
		public override string ToString()
		{
			return this.FullName;
		}

		// Token: 0x060025DF RID: 9695 RVA: 0x000AFB60 File Offset: 0x000ADD60
		[__DynamicallyInvokable]
		public FrameworkName(string identifier, Version version) : this(identifier, version, null)
		{
		}

		// Token: 0x060025E0 RID: 9696 RVA: 0x000AFB6C File Offset: 0x000ADD6C
		[__DynamicallyInvokable]
		public FrameworkName(string identifier, Version version, string profile)
		{
			if (identifier == null)
			{
				throw new ArgumentNullException("identifier");
			}
			if (identifier.Trim().Length == 0)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"identifier"
				}), "identifier");
			}
			if (version == null)
			{
				throw new ArgumentNullException("version");
			}
			this.m_identifier = identifier.Trim();
			this.m_version = (Version)version.Clone();
			this.m_profile = ((profile == null) ? string.Empty : profile.Trim());
		}

		// Token: 0x060025E1 RID: 9697 RVA: 0x000AFC04 File Offset: 0x000ADE04
		[__DynamicallyInvokable]
		public FrameworkName(string frameworkName)
		{
			if (frameworkName == null)
			{
				throw new ArgumentNullException("frameworkName");
			}
			if (frameworkName.Length == 0)
			{
				throw new ArgumentException(SR.GetString("net_emptystringcall", new object[]
				{
					"frameworkName"
				}), "frameworkName");
			}
			string[] array = frameworkName.Split(new char[]
			{
				','
			});
			if (array.Length < 2 || array.Length > 3)
			{
				throw new ArgumentException(SR.GetString("Argument_FrameworkNameTooShort"), "frameworkName");
			}
			this.m_identifier = array[0].Trim();
			if (this.m_identifier.Length == 0)
			{
				throw new ArgumentException(SR.GetString("Argument_FrameworkNameInvalid"), "frameworkName");
			}
			bool flag = false;
			this.m_profile = string.Empty;
			int i = 1;
			while (i < array.Length)
			{
				string[] array2 = array[i].Split(new char[]
				{
					'='
				});
				if (array2.Length != 2)
				{
					throw new ArgumentException(SR.GetString("Argument_FrameworkNameInvalid"), "frameworkName");
				}
				string text = array2[0].Trim();
				string text2 = array2[1].Trim();
				if (text.Equals("Version", StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					if (text2.Length > 0 && (text2[0] == 'v' || text2[0] == 'V'))
					{
						text2 = text2.Substring(1);
					}
					try
					{
						this.m_version = new Version(text2);
						goto IL_196;
					}
					catch (Exception innerException)
					{
						throw new ArgumentException(SR.GetString("Argument_FrameworkNameInvalidVersion"), "frameworkName", innerException);
					}
					goto IL_15F;
				}
				goto IL_15F;
				IL_196:
				i++;
				continue;
				IL_15F:
				if (!text.Equals("Profile", StringComparison.OrdinalIgnoreCase))
				{
					throw new ArgumentException(SR.GetString("Argument_FrameworkNameInvalid"), "frameworkName");
				}
				if (!string.IsNullOrEmpty(text2))
				{
					this.m_profile = text2;
					goto IL_196;
				}
				goto IL_196;
			}
			if (!flag)
			{
				throw new ArgumentException(SR.GetString("Argument_FrameworkNameMissingVersion"), "frameworkName");
			}
		}

		// Token: 0x060025E2 RID: 9698 RVA: 0x000AFDDC File Offset: 0x000ADFDC
		[__DynamicallyInvokable]
		public static bool operator ==(FrameworkName left, FrameworkName right)
		{
			if (left == null)
			{
				return right == null;
			}
			return left.Equals(right);
		}

		// Token: 0x060025E3 RID: 9699 RVA: 0x000AFDED File Offset: 0x000ADFED
		[__DynamicallyInvokable]
		public static bool operator !=(FrameworkName left, FrameworkName right)
		{
			return !(left == right);
		}

		// Token: 0x04002054 RID: 8276
		private readonly string m_identifier;

		// Token: 0x04002055 RID: 8277
		private readonly Version m_version;

		// Token: 0x04002056 RID: 8278
		private readonly string m_profile;

		// Token: 0x04002057 RID: 8279
		private string m_fullName;

		// Token: 0x04002058 RID: 8280
		private const char c_componentSeparator = ',';

		// Token: 0x04002059 RID: 8281
		private const char c_keyValueSeparator = '=';

		// Token: 0x0400205A RID: 8282
		private const char c_versionValuePrefix = 'v';

		// Token: 0x0400205B RID: 8283
		private const string c_versionKey = "Version";

		// Token: 0x0400205C RID: 8284
		private const string c_profileKey = "Profile";
	}
}
