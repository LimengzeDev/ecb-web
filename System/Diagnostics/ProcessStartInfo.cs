using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.ComponentModel;
using System.IO;
using System.Security;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004FD RID: 1277
	[TypeConverter(typeof(ExpandableObjectConverter))]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true, SelfAffectingProcessMgmt = true)]
	public sealed class ProcessStartInfo
	{
		// Token: 0x0600305A RID: 12378 RVA: 0x000DAF3B File Offset: 0x000D913B
		public ProcessStartInfo()
		{
		}

		// Token: 0x0600305B RID: 12379 RVA: 0x000DAF4A File Offset: 0x000D914A
		internal ProcessStartInfo(Process parent)
		{
			this.weakParentProcess = new WeakReference(parent);
		}

		// Token: 0x0600305C RID: 12380 RVA: 0x000DAF65 File Offset: 0x000D9165
		public ProcessStartInfo(string fileName)
		{
			this.fileName = fileName;
		}

		// Token: 0x0600305D RID: 12381 RVA: 0x000DAF7B File Offset: 0x000D917B
		public ProcessStartInfo(string fileName, string arguments)
		{
			this.fileName = fileName;
			this.arguments = arguments;
		}

		// Token: 0x17000BCA RID: 3018
		// (get) Token: 0x0600305E RID: 12382 RVA: 0x000DAF98 File Offset: 0x000D9198
		// (set) Token: 0x0600305F RID: 12383 RVA: 0x000DAFAE File Offset: 0x000D91AE
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.VerbConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("ProcessVerb")]
		[NotifyParentProperty(true)]
		public string Verb
		{
			get
			{
				if (this.verb == null)
				{
					return string.Empty;
				}
				return this.verb;
			}
			set
			{
				this.verb = value;
			}
		}

		// Token: 0x17000BCB RID: 3019
		// (get) Token: 0x06003060 RID: 12384 RVA: 0x000DAFB7 File Offset: 0x000D91B7
		// (set) Token: 0x06003061 RID: 12385 RVA: 0x000DAFCD File Offset: 0x000D91CD
		[DefaultValue("")]
		[MonitoringDescription("ProcessArguments")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string Arguments
		{
			get
			{
				if (this.arguments == null)
				{
					return string.Empty;
				}
				return this.arguments;
			}
			set
			{
				this.arguments = value;
			}
		}

		// Token: 0x17000BCC RID: 3020
		// (get) Token: 0x06003062 RID: 12386 RVA: 0x000DAFD6 File Offset: 0x000D91D6
		// (set) Token: 0x06003063 RID: 12387 RVA: 0x000DAFDE File Offset: 0x000D91DE
		[DefaultValue(false)]
		[MonitoringDescription("ProcessCreateNoWindow")]
		[NotifyParentProperty(true)]
		public bool CreateNoWindow
		{
			get
			{
				return this.createNoWindow;
			}
			set
			{
				this.createNoWindow = value;
			}
		}

		// Token: 0x17000BCD RID: 3021
		// (get) Token: 0x06003064 RID: 12388 RVA: 0x000DAFE8 File Offset: 0x000D91E8
		[Editor("System.Diagnostics.Design.StringDictionaryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
		[DefaultValue(null)]
		[MonitoringDescription("ProcessEnvironmentVariables")]
		[NotifyParentProperty(true)]
		public StringDictionary EnvironmentVariables
		{
			get
			{
				if (this.environmentVariables == null)
				{
					this.environmentVariables = new StringDictionaryWithComparer();
					if (this.weakParentProcess == null || !this.weakParentProcess.IsAlive || ((Component)this.weakParentProcess.Target).Site == null || !((Component)this.weakParentProcess.Target).Site.DesignMode)
					{
						foreach (object obj in System.Environment.GetEnvironmentVariables())
						{
							DictionaryEntry dictionaryEntry = (DictionaryEntry)obj;
							this.environmentVariables.Add((string)dictionaryEntry.Key, (string)dictionaryEntry.Value);
						}
					}
				}
				return this.environmentVariables;
			}
		}

		// Token: 0x17000BCE RID: 3022
		// (get) Token: 0x06003065 RID: 12389 RVA: 0x000DB0C0 File Offset: 0x000D92C0
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[DefaultValue(null)]
		[NotifyParentProperty(true)]
		public IDictionary<string, string> Environment
		{
			get
			{
				if (this.environment == null)
				{
					this.environment = this.EnvironmentVariables.AsGenericDictionary();
				}
				return this.environment;
			}
		}

		// Token: 0x17000BCF RID: 3023
		// (get) Token: 0x06003066 RID: 12390 RVA: 0x000DB0E1 File Offset: 0x000D92E1
		// (set) Token: 0x06003067 RID: 12391 RVA: 0x000DB0E9 File Offset: 0x000D92E9
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardInput")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardInput
		{
			get
			{
				return this.redirectStandardInput;
			}
			set
			{
				this.redirectStandardInput = value;
			}
		}

		// Token: 0x17000BD0 RID: 3024
		// (get) Token: 0x06003068 RID: 12392 RVA: 0x000DB0F2 File Offset: 0x000D92F2
		// (set) Token: 0x06003069 RID: 12393 RVA: 0x000DB0FA File Offset: 0x000D92FA
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardOutput")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardOutput
		{
			get
			{
				return this.redirectStandardOutput;
			}
			set
			{
				this.redirectStandardOutput = value;
			}
		}

		// Token: 0x17000BD1 RID: 3025
		// (get) Token: 0x0600306A RID: 12394 RVA: 0x000DB103 File Offset: 0x000D9303
		// (set) Token: 0x0600306B RID: 12395 RVA: 0x000DB10B File Offset: 0x000D930B
		[DefaultValue(false)]
		[MonitoringDescription("ProcessRedirectStandardError")]
		[NotifyParentProperty(true)]
		public bool RedirectStandardError
		{
			get
			{
				return this.redirectStandardError;
			}
			set
			{
				this.redirectStandardError = value;
			}
		}

		// Token: 0x17000BD2 RID: 3026
		// (get) Token: 0x0600306C RID: 12396 RVA: 0x000DB114 File Offset: 0x000D9314
		// (set) Token: 0x0600306D RID: 12397 RVA: 0x000DB11C File Offset: 0x000D931C
		public Encoding StandardErrorEncoding
		{
			get
			{
				return this.standardErrorEncoding;
			}
			set
			{
				this.standardErrorEncoding = value;
			}
		}

		// Token: 0x17000BD3 RID: 3027
		// (get) Token: 0x0600306E RID: 12398 RVA: 0x000DB125 File Offset: 0x000D9325
		// (set) Token: 0x0600306F RID: 12399 RVA: 0x000DB12D File Offset: 0x000D932D
		public Encoding StandardOutputEncoding
		{
			get
			{
				return this.standardOutputEncoding;
			}
			set
			{
				this.standardOutputEncoding = value;
			}
		}

		// Token: 0x17000BD4 RID: 3028
		// (get) Token: 0x06003070 RID: 12400 RVA: 0x000DB136 File Offset: 0x000D9336
		// (set) Token: 0x06003071 RID: 12401 RVA: 0x000DB13E File Offset: 0x000D933E
		[DefaultValue(true)]
		[MonitoringDescription("ProcessUseShellExecute")]
		[NotifyParentProperty(true)]
		public bool UseShellExecute
		{
			get
			{
				return this.useShellExecute;
			}
			set
			{
				this.useShellExecute = value;
			}
		}

		// Token: 0x17000BD5 RID: 3029
		// (get) Token: 0x06003072 RID: 12402 RVA: 0x000DB148 File Offset: 0x000D9348
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string[] Verbs
		{
			get
			{
				ArrayList arrayList = new ArrayList();
				RegistryKey registryKey = null;
				string extension = Path.GetExtension(this.FileName);
				try
				{
					if (extension != null && extension.Length > 0)
					{
						registryKey = Registry.ClassesRoot.OpenSubKey(extension);
						if (registryKey != null)
						{
							string str = (string)registryKey.GetValue(string.Empty);
							registryKey.Close();
							registryKey = Registry.ClassesRoot.OpenSubKey(str + "\\shell");
							if (registryKey != null)
							{
								string[] subKeyNames = registryKey.GetSubKeyNames();
								for (int i = 0; i < subKeyNames.Length; i++)
								{
									if (string.Compare(subKeyNames[i], "new", StringComparison.OrdinalIgnoreCase) != 0)
									{
										arrayList.Add(subKeyNames[i]);
									}
								}
								registryKey.Close();
								registryKey = null;
							}
						}
					}
				}
				finally
				{
					if (registryKey != null)
					{
						registryKey.Close();
					}
				}
				string[] array = new string[arrayList.Count];
				arrayList.CopyTo(array, 0);
				return array;
			}
		}

		// Token: 0x17000BD6 RID: 3030
		// (get) Token: 0x06003073 RID: 12403 RVA: 0x000DB230 File Offset: 0x000D9430
		// (set) Token: 0x06003074 RID: 12404 RVA: 0x000DB246 File Offset: 0x000D9446
		[NotifyParentProperty(true)]
		public string UserName
		{
			get
			{
				if (this.userName == null)
				{
					return string.Empty;
				}
				return this.userName;
			}
			set
			{
				this.userName = value;
			}
		}

		// Token: 0x17000BD7 RID: 3031
		// (get) Token: 0x06003075 RID: 12405 RVA: 0x000DB24F File Offset: 0x000D944F
		// (set) Token: 0x06003076 RID: 12406 RVA: 0x000DB257 File Offset: 0x000D9457
		public SecureString Password
		{
			get
			{
				return this.password;
			}
			set
			{
				this.password = value;
			}
		}

		// Token: 0x17000BD8 RID: 3032
		// (get) Token: 0x06003077 RID: 12407 RVA: 0x000DB260 File Offset: 0x000D9460
		// (set) Token: 0x06003078 RID: 12408 RVA: 0x000DB268 File Offset: 0x000D9468
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public string PasswordInClearText
		{
			get
			{
				return this.passwordInClearText;
			}
			set
			{
				this.passwordInClearText = value;
			}
		}

		// Token: 0x17000BD9 RID: 3033
		// (get) Token: 0x06003079 RID: 12409 RVA: 0x000DB271 File Offset: 0x000D9471
		// (set) Token: 0x0600307A RID: 12410 RVA: 0x000DB287 File Offset: 0x000D9487
		[NotifyParentProperty(true)]
		public string Domain
		{
			get
			{
				if (this.domain == null)
				{
					return string.Empty;
				}
				return this.domain;
			}
			set
			{
				this.domain = value;
			}
		}

		// Token: 0x17000BDA RID: 3034
		// (get) Token: 0x0600307B RID: 12411 RVA: 0x000DB290 File Offset: 0x000D9490
		// (set) Token: 0x0600307C RID: 12412 RVA: 0x000DB298 File Offset: 0x000D9498
		[NotifyParentProperty(true)]
		public bool LoadUserProfile
		{
			get
			{
				return this.loadUserProfile;
			}
			set
			{
				this.loadUserProfile = value;
			}
		}

		// Token: 0x17000BDB RID: 3035
		// (get) Token: 0x0600307D RID: 12413 RVA: 0x000DB2A1 File Offset: 0x000D94A1
		// (set) Token: 0x0600307E RID: 12414 RVA: 0x000DB2B7 File Offset: 0x000D94B7
		[DefaultValue("")]
		[Editor("System.Diagnostics.Design.StartFileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[MonitoringDescription("ProcessFileName")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string FileName
		{
			get
			{
				if (this.fileName == null)
				{
					return string.Empty;
				}
				return this.fileName;
			}
			set
			{
				this.fileName = value;
			}
		}

		// Token: 0x17000BDC RID: 3036
		// (get) Token: 0x0600307F RID: 12415 RVA: 0x000DB2C0 File Offset: 0x000D94C0
		// (set) Token: 0x06003080 RID: 12416 RVA: 0x000DB2D6 File Offset: 0x000D94D6
		[DefaultValue("")]
		[MonitoringDescription("ProcessWorkingDirectory")]
		[Editor("System.Diagnostics.Design.WorkingDirectoryEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[SettingsBindable(true)]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[NotifyParentProperty(true)]
		public string WorkingDirectory
		{
			get
			{
				if (this.directory == null)
				{
					return string.Empty;
				}
				return this.directory;
			}
			set
			{
				this.directory = value;
			}
		}

		// Token: 0x17000BDD RID: 3037
		// (get) Token: 0x06003081 RID: 12417 RVA: 0x000DB2DF File Offset: 0x000D94DF
		// (set) Token: 0x06003082 RID: 12418 RVA: 0x000DB2E7 File Offset: 0x000D94E7
		[DefaultValue(false)]
		[MonitoringDescription("ProcessErrorDialog")]
		[NotifyParentProperty(true)]
		public bool ErrorDialog
		{
			get
			{
				return this.errorDialog;
			}
			set
			{
				this.errorDialog = value;
			}
		}

		// Token: 0x17000BDE RID: 3038
		// (get) Token: 0x06003083 RID: 12419 RVA: 0x000DB2F0 File Offset: 0x000D94F0
		// (set) Token: 0x06003084 RID: 12420 RVA: 0x000DB2F8 File Offset: 0x000D94F8
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public IntPtr ErrorDialogParentHandle
		{
			get
			{
				return this.errorDialogParentHandle;
			}
			set
			{
				this.errorDialogParentHandle = value;
			}
		}

		// Token: 0x17000BDF RID: 3039
		// (get) Token: 0x06003085 RID: 12421 RVA: 0x000DB301 File Offset: 0x000D9501
		// (set) Token: 0x06003086 RID: 12422 RVA: 0x000DB309 File Offset: 0x000D9509
		[DefaultValue(ProcessWindowStyle.Normal)]
		[MonitoringDescription("ProcessWindowStyle")]
		[NotifyParentProperty(true)]
		public ProcessWindowStyle WindowStyle
		{
			get
			{
				return this.windowStyle;
			}
			set
			{
				if (!Enum.IsDefined(typeof(ProcessWindowStyle), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(ProcessWindowStyle));
				}
				this.windowStyle = value;
			}
		}

		// Token: 0x0400287B RID: 10363
		private string fileName;

		// Token: 0x0400287C RID: 10364
		private string arguments;

		// Token: 0x0400287D RID: 10365
		private string directory;

		// Token: 0x0400287E RID: 10366
		private string verb;

		// Token: 0x0400287F RID: 10367
		private ProcessWindowStyle windowStyle;

		// Token: 0x04002880 RID: 10368
		private bool errorDialog;

		// Token: 0x04002881 RID: 10369
		private IntPtr errorDialogParentHandle;

		// Token: 0x04002882 RID: 10370
		private bool useShellExecute = true;

		// Token: 0x04002883 RID: 10371
		private string userName;

		// Token: 0x04002884 RID: 10372
		private string domain;

		// Token: 0x04002885 RID: 10373
		private SecureString password;

		// Token: 0x04002886 RID: 10374
		private string passwordInClearText;

		// Token: 0x04002887 RID: 10375
		private bool loadUserProfile;

		// Token: 0x04002888 RID: 10376
		private bool redirectStandardInput;

		// Token: 0x04002889 RID: 10377
		private bool redirectStandardOutput;

		// Token: 0x0400288A RID: 10378
		private bool redirectStandardError;

		// Token: 0x0400288B RID: 10379
		private Encoding standardOutputEncoding;

		// Token: 0x0400288C RID: 10380
		private Encoding standardErrorEncoding;

		// Token: 0x0400288D RID: 10381
		private bool createNoWindow;

		// Token: 0x0400288E RID: 10382
		private WeakReference weakParentProcess;

		// Token: 0x0400288F RID: 10383
		internal StringDictionary environmentVariables;

		// Token: 0x04002890 RID: 10384
		private IDictionary<string, string> environment;
	}
}
