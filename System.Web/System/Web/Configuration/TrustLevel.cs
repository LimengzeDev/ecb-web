using System;
using System.Configuration;

namespace System.Web.Configuration
{
	// Token: 0x02000764 RID: 1892
	public sealed class TrustLevel : ConfigurationElement
	{
		// Token: 0x06005B3C RID: 23356 RVA: 0x0013CB24 File Offset: 0x0013AD24
		static TrustLevel()
		{
			TrustLevel._properties = new ConfigurationPropertyCollection();
			TrustLevel._properties.Add(TrustLevel._propName);
			TrustLevel._properties.Add(TrustLevel._propPolicyFile);
		}

		// Token: 0x06005B3D RID: 23357 RVA: 0x00117C72 File Offset: 0x00115E72
		internal TrustLevel()
		{
		}

		// Token: 0x06005B3E RID: 23358 RVA: 0x0013CB9D File Offset: 0x0013AD9D
		public TrustLevel(string name, string policyFile)
		{
			this.Name = name;
			this.PolicyFile = policyFile;
		}

		// Token: 0x17001AB5 RID: 6837
		// (get) Token: 0x06005B3F RID: 23359 RVA: 0x0013CBB3 File Offset: 0x0013ADB3
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return TrustLevel._properties;
			}
		}

		// Token: 0x17001AB6 RID: 6838
		// (get) Token: 0x06005B40 RID: 23360 RVA: 0x0013CBBA File Offset: 0x0013ADBA
		// (set) Token: 0x06005B41 RID: 23361 RVA: 0x0013CBCC File Offset: 0x0013ADCC
		[ConfigurationProperty("name", IsRequired = true, DefaultValue = "Full", IsKey = true)]
		[StringValidator(MinLength = 1)]
		public string Name
		{
			get
			{
				return (string)base[TrustLevel._propName];
			}
			set
			{
				base[TrustLevel._propName] = value;
			}
		}

		// Token: 0x17001AB7 RID: 6839
		// (get) Token: 0x06005B42 RID: 23362 RVA: 0x0013CBDA File Offset: 0x0013ADDA
		// (set) Token: 0x06005B43 RID: 23363 RVA: 0x0013CBEC File Offset: 0x0013ADEC
		[ConfigurationProperty("policyFile", IsRequired = true, DefaultValue = "internal")]
		public string PolicyFile
		{
			get
			{
				return (string)base[TrustLevel._propPolicyFile];
			}
			set
			{
				base[TrustLevel._propPolicyFile] = value;
			}
		}

		// Token: 0x17001AB8 RID: 6840
		// (get) Token: 0x06005B44 RID: 23364 RVA: 0x0013CBFC File Offset: 0x0013ADFC
		internal string PolicyFileExpanded
		{
			get
			{
				if (this._PolicyFileExpanded == null)
				{
					string source = base.ElementInformation.Properties["policyFile"].Source;
					string str = source.Substring(0, source.LastIndexOf('\\') + 1);
					bool flag = true;
					if (this.PolicyFile.Length > 1)
					{
						char c = this.PolicyFile[1];
						char c2 = this.PolicyFile[0];
						if (c == ':')
						{
							flag = false;
						}
						else if (c2 == '\\' && c == '\\')
						{
							flag = false;
						}
					}
					if (flag)
					{
						this._PolicyFileExpanded = str + this.PolicyFile;
					}
					else
					{
						this._PolicyFileExpanded = this.PolicyFile;
					}
				}
				return this._PolicyFileExpanded;
			}
		}

		// Token: 0x17001AB9 RID: 6841
		// (get) Token: 0x06005B45 RID: 23365 RVA: 0x0013CCAC File Offset: 0x0013AEAC
		internal string LegacyPolicyFileExpanded
		{
			get
			{
				if (this._LegacyPolicyFileExpanded == null)
				{
					string source = base.ElementInformation.Properties["policyFile"].Source;
					string str = source.Substring(0, source.LastIndexOf('\\') + 1);
					bool flag = true;
					if (this.PolicyFile.Length > 1)
					{
						char c = this.PolicyFile[1];
						char c2 = this.PolicyFile[0];
						if (c == ':')
						{
							flag = false;
						}
						else if (c2 == '\\' && c == '\\')
						{
							flag = false;
						}
					}
					if (flag)
					{
						this._LegacyPolicyFileExpanded = str + "legacy." + this.PolicyFile;
					}
					else
					{
						this._LegacyPolicyFileExpanded = this.PolicyFile;
					}
				}
				return this._LegacyPolicyFileExpanded;
			}
		}

		// Token: 0x04003027 RID: 12327
		private static ConfigurationPropertyCollection _properties;

		// Token: 0x04003028 RID: 12328
		private static readonly ConfigurationProperty _propName = new ConfigurationProperty("name", typeof(string), "Full", null, StdValidatorsAndConverters.NonEmptyStringValidator, ConfigurationPropertyOptions.IsRequired | ConfigurationPropertyOptions.IsKey);

		// Token: 0x04003029 RID: 12329
		private static readonly ConfigurationProperty _propPolicyFile = new ConfigurationProperty("policyFile", typeof(string), "internal", ConfigurationPropertyOptions.IsRequired);

		// Token: 0x0400302A RID: 12330
		private string _PolicyFileExpanded;

		// Token: 0x0400302B RID: 12331
		private string _LegacyPolicyFileExpanded;
	}
}
