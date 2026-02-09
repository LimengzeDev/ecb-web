using System;
using System.ComponentModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security.Permissions;
using System.Threading;

namespace System.Diagnostics
{
	// Token: 0x020004DC RID: 1244
	[InstallerType("System.Diagnostics.PerformanceCounterInstaller,System.Configuration.Install, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[SRDescription("PerformanceCounterDesc")]
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true, SharedState = true)]
	public sealed class PerformanceCounter : Component, ISupportInitialize
	{
		// Token: 0x17000B69 RID: 2921
		// (get) Token: 0x06002EE6 RID: 12006 RVA: 0x000D2650 File Offset: 0x000D0850
		private object InstanceLockObject
		{
			get
			{
				if (this.m_InstanceLockObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref this.m_InstanceLockObject, value, null);
				}
				return this.m_InstanceLockObject;
			}
		}

		// Token: 0x06002EE7 RID: 12007 RVA: 0x000D2680 File Offset: 0x000D0880
		public PerformanceCounter()
		{
			this.machineName = ".";
			this.categoryName = string.Empty;
			this.counterName = string.Empty;
			this.instanceName = string.Empty;
			this.isReadOnly = true;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002EE8 RID: 12008 RVA: 0x000D26E0 File Offset: 0x000D08E0
		public PerformanceCounter(string categoryName, string counterName, string instanceName, string machineName)
		{
			this.MachineName = machineName;
			this.CategoryName = categoryName;
			this.CounterName = counterName;
			this.InstanceName = instanceName;
			this.isReadOnly = true;
			this.Initialize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002EE9 RID: 12009 RVA: 0x000D2738 File Offset: 0x000D0938
		internal PerformanceCounter(string categoryName, string counterName, string instanceName, string machineName, bool skipInit)
		{
			this.MachineName = machineName;
			this.CategoryName = categoryName;
			this.CounterName = counterName;
			this.InstanceName = instanceName;
			this.isReadOnly = true;
			this.initialized = true;
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002EEA RID: 12010 RVA: 0x000D278E File Offset: 0x000D098E
		public PerformanceCounter(string categoryName, string counterName, string instanceName) : this(categoryName, counterName, instanceName, true)
		{
		}

		// Token: 0x06002EEB RID: 12011 RVA: 0x000D279C File Offset: 0x000D099C
		public PerformanceCounter(string categoryName, string counterName, string instanceName, bool readOnly)
		{
			if (!readOnly)
			{
				PerformanceCounter.VerifyWriteableCounterAllowed();
			}
			this.MachineName = ".";
			this.CategoryName = categoryName;
			this.CounterName = counterName;
			this.InstanceName = instanceName;
			this.isReadOnly = readOnly;
			this.Initialize();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002EEC RID: 12012 RVA: 0x000D27FE File Offset: 0x000D09FE
		public PerformanceCounter(string categoryName, string counterName) : this(categoryName, counterName, true)
		{
		}

		// Token: 0x06002EED RID: 12013 RVA: 0x000D2809 File Offset: 0x000D0A09
		public PerformanceCounter(string categoryName, string counterName, bool readOnly) : this(categoryName, counterName, "", readOnly)
		{
		}

		// Token: 0x17000B6A RID: 2922
		// (get) Token: 0x06002EEE RID: 12014 RVA: 0x000D2819 File Offset: 0x000D0A19
		// (set) Token: 0x06002EEF RID: 12015 RVA: 0x000D2821 File Offset: 0x000D0A21
		[ReadOnly(true)]
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.CategoryValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[SRDescription("PCCategoryName")]
		[SettingsBindable(true)]
		public string CategoryName
		{
			get
			{
				return this.categoryName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.categoryName == null || string.Compare(this.categoryName, value, StringComparison.OrdinalIgnoreCase) != 0)
				{
					this.categoryName = value;
					this.Close();
				}
			}
		}

		// Token: 0x17000B6B RID: 2923
		// (get) Token: 0x06002EF0 RID: 12016 RVA: 0x000D2858 File Offset: 0x000D0A58
		[ReadOnly(true)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MonitoringDescription("PC_CounterHelp")]
		public string CounterHelp
		{
			get
			{
				string category = this.categoryName;
				string machine = this.machineName;
				PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Browse, machine, category);
				performanceCounterPermission.Demand();
				this.Initialize();
				if (this.helpMsg == null)
				{
					this.helpMsg = PerformanceCounterLib.GetCounterHelp(machine, category, this.counterName);
				}
				return this.helpMsg;
			}
		}

		// Token: 0x17000B6C RID: 2924
		// (get) Token: 0x06002EF1 RID: 12017 RVA: 0x000D28A9 File Offset: 0x000D0AA9
		// (set) Token: 0x06002EF2 RID: 12018 RVA: 0x000D28B1 File Offset: 0x000D0AB1
		[ReadOnly(true)]
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.CounterNameConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[SRDescription("PCCounterName")]
		[SettingsBindable(true)]
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("value");
				}
				if (this.counterName == null || string.Compare(this.counterName, value, StringComparison.OrdinalIgnoreCase) != 0)
				{
					this.counterName = value;
					this.Close();
				}
			}
		}

		// Token: 0x17000B6D RID: 2925
		// (get) Token: 0x06002EF3 RID: 12019 RVA: 0x000D28E8 File Offset: 0x000D0AE8
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MonitoringDescription("PC_CounterType")]
		public PerformanceCounterType CounterType
		{
			get
			{
				if (this.counterType == -1)
				{
					string category = this.categoryName;
					string machine = this.machineName;
					PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Browse, machine, category);
					performanceCounterPermission.Demand();
					this.Initialize();
					CategorySample categorySample = PerformanceCounterLib.GetCategorySample(machine, category);
					CounterDefinitionSample counterDefinitionSample = categorySample.GetCounterDefinitionSample(this.counterName);
					this.counterType = counterDefinitionSample.CounterType;
				}
				return (PerformanceCounterType)this.counterType;
			}
		}

		// Token: 0x17000B6E RID: 2926
		// (get) Token: 0x06002EF4 RID: 12020 RVA: 0x000D294A File Offset: 0x000D0B4A
		// (set) Token: 0x06002EF5 RID: 12021 RVA: 0x000D2952 File Offset: 0x000D0B52
		[DefaultValue(PerformanceCounterInstanceLifetime.Global)]
		[SRDescription("PCInstanceLifetime")]
		public PerformanceCounterInstanceLifetime InstanceLifetime
		{
			get
			{
				return this.instanceLifetime;
			}
			set
			{
				if (value > PerformanceCounterInstanceLifetime.Process || value < PerformanceCounterInstanceLifetime.Global)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				if (this.initialized)
				{
					throw new InvalidOperationException(SR.GetString("CantSetLifetimeAfterInitialized"));
				}
				this.instanceLifetime = value;
			}
		}

		// Token: 0x17000B6F RID: 2927
		// (get) Token: 0x06002EF6 RID: 12022 RVA: 0x000D2986 File Offset: 0x000D0B86
		// (set) Token: 0x06002EF7 RID: 12023 RVA: 0x000D298E File Offset: 0x000D0B8E
		[ReadOnly(true)]
		[DefaultValue("")]
		[TypeConverter("System.Diagnostics.Design.InstanceNameConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[SRDescription("PCInstanceName")]
		[SettingsBindable(true)]
		public string InstanceName
		{
			get
			{
				return this.instanceName;
			}
			set
			{
				if (value == null && this.instanceName == null)
				{
					return;
				}
				if ((value == null && this.instanceName != null) || (value != null && this.instanceName == null) || string.Compare(this.instanceName, value, StringComparison.OrdinalIgnoreCase) != 0)
				{
					this.instanceName = value;
					this.Close();
				}
			}
		}

		// Token: 0x17000B70 RID: 2928
		// (get) Token: 0x06002EF8 RID: 12024 RVA: 0x000D29CE File Offset: 0x000D0BCE
		// (set) Token: 0x06002EF9 RID: 12025 RVA: 0x000D29D6 File Offset: 0x000D0BD6
		[Browsable(false)]
		[DefaultValue(true)]
		[MonitoringDescription("PC_ReadOnly")]
		public bool ReadOnly
		{
			get
			{
				return this.isReadOnly;
			}
			set
			{
				if (value != this.isReadOnly)
				{
					if (!value)
					{
						PerformanceCounter.VerifyWriteableCounterAllowed();
					}
					this.isReadOnly = value;
					this.Close();
				}
			}
		}

		// Token: 0x17000B71 RID: 2929
		// (get) Token: 0x06002EFA RID: 12026 RVA: 0x000D29F6 File Offset: 0x000D0BF6
		// (set) Token: 0x06002EFB RID: 12027 RVA: 0x000D2A00 File Offset: 0x000D0C00
		[Browsable(false)]
		[DefaultValue(".")]
		[SRDescription("PCMachineName")]
		[SettingsBindable(true)]
		public string MachineName
		{
			get
			{
				return this.machineName;
			}
			set
			{
				if (!SyntaxCheck.CheckMachineName(value))
				{
					throw new ArgumentException(SR.GetString("InvalidParameter", new object[]
					{
						"machineName",
						value
					}));
				}
				if (this.machineName != value)
				{
					this.machineName = value;
					this.Close();
				}
			}
		}

		// Token: 0x17000B72 RID: 2930
		// (get) Token: 0x06002EFC RID: 12028 RVA: 0x000D2A54 File Offset: 0x000D0C54
		// (set) Token: 0x06002EFD RID: 12029 RVA: 0x000D2A89 File Offset: 0x000D0C89
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[MonitoringDescription("PC_RawValue")]
		public long RawValue
		{
			get
			{
				if (this.ReadOnly)
				{
					return this.NextSample().RawValue;
				}
				this.Initialize();
				return this.sharedCounter.Value;
			}
			set
			{
				if (this.ReadOnly)
				{
					this.ThrowReadOnly();
				}
				this.Initialize();
				this.sharedCounter.Value = value;
			}
		}

		// Token: 0x06002EFE RID: 12030 RVA: 0x000D2AAB File Offset: 0x000D0CAB
		public void BeginInit()
		{
			this.Close();
		}

		// Token: 0x06002EFF RID: 12031 RVA: 0x000D2AB3 File Offset: 0x000D0CB3
		public void Close()
		{
			this.helpMsg = null;
			this.oldSample = CounterSample.Empty;
			this.sharedCounter = null;
			this.initialized = false;
			this.counterType = -1;
		}

		// Token: 0x06002F00 RID: 12032 RVA: 0x000D2ADC File Offset: 0x000D0CDC
		public static void CloseSharedResources()
		{
			PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Browse, ".", "*");
			performanceCounterPermission.Demand();
			PerformanceCounterLib.CloseAllLibraries();
		}

		// Token: 0x06002F01 RID: 12033 RVA: 0x000D2B05 File Offset: 0x000D0D05
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.Close();
			}
			base.Dispose(disposing);
		}

		// Token: 0x06002F02 RID: 12034 RVA: 0x000D2B17 File Offset: 0x000D0D17
		public long Decrement()
		{
			if (this.ReadOnly)
			{
				this.ThrowReadOnly();
			}
			this.Initialize();
			return this.sharedCounter.Decrement();
		}

		// Token: 0x06002F03 RID: 12035 RVA: 0x000D2B38 File Offset: 0x000D0D38
		public void EndInit()
		{
			this.Initialize();
		}

		// Token: 0x06002F04 RID: 12036 RVA: 0x000D2B40 File Offset: 0x000D0D40
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public long IncrementBy(long value)
		{
			if (this.isReadOnly)
			{
				this.ThrowReadOnly();
			}
			this.Initialize();
			return this.sharedCounter.IncrementBy(value);
		}

		// Token: 0x06002F05 RID: 12037 RVA: 0x000D2B62 File Offset: 0x000D0D62
		public long Increment()
		{
			if (this.isReadOnly)
			{
				this.ThrowReadOnly();
			}
			this.Initialize();
			return this.sharedCounter.Increment();
		}

		// Token: 0x06002F06 RID: 12038 RVA: 0x000D2B83 File Offset: 0x000D0D83
		private void ThrowReadOnly()
		{
			throw new InvalidOperationException(SR.GetString("ReadOnlyCounter"));
		}

		// Token: 0x06002F07 RID: 12039 RVA: 0x000D2B94 File Offset: 0x000D0D94
		private static void VerifyWriteableCounterAllowed()
		{
			if (EnvironmentHelpers.IsAppContainerProcess)
			{
				throw new NotSupportedException(SR.GetString("PCNotSupportedUnderAppContainer"));
			}
		}

		// Token: 0x06002F08 RID: 12040 RVA: 0x000D2BAD File Offset: 0x000D0DAD
		private void Initialize()
		{
			if (!this.initialized && !base.DesignMode)
			{
				this.InitializeImpl();
			}
		}

		// Token: 0x06002F09 RID: 12041 RVA: 0x000D2BC8 File Offset: 0x000D0DC8
		private void InitializeImpl()
		{
			bool flag = false;
			RuntimeHelpers.PrepareConstrainedRegions();
			try
			{
				Monitor.Enter(this.InstanceLockObject, ref flag);
				if (!this.initialized)
				{
					string text = this.categoryName;
					string text2 = this.machineName;
					if (text == string.Empty)
					{
						throw new InvalidOperationException(SR.GetString("CategoryNameMissing"));
					}
					if (this.counterName == string.Empty)
					{
						throw new InvalidOperationException(SR.GetString("CounterNameMissing"));
					}
					if (this.ReadOnly)
					{
						PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Browse, text2, text);
						performanceCounterPermission.Demand();
						if (!PerformanceCounterLib.CounterExists(text2, text, this.counterName))
						{
							throw new InvalidOperationException(SR.GetString("CounterExists", new object[]
							{
								text,
								this.counterName
							}));
						}
						PerformanceCounterCategoryType categoryType = PerformanceCounterLib.GetCategoryType(text2, text);
						if (categoryType == PerformanceCounterCategoryType.MultiInstance)
						{
							if (string.IsNullOrEmpty(this.instanceName))
							{
								throw new InvalidOperationException(SR.GetString("MultiInstanceOnly", new object[]
								{
									text
								}));
							}
						}
						else if (categoryType == PerformanceCounterCategoryType.SingleInstance && !string.IsNullOrEmpty(this.instanceName))
						{
							throw new InvalidOperationException(SR.GetString("SingleInstanceOnly", new object[]
							{
								text
							}));
						}
						if (this.instanceLifetime != PerformanceCounterInstanceLifetime.Global)
						{
							throw new InvalidOperationException(SR.GetString("InstanceLifetimeProcessonReadOnly"));
						}
						this.initialized = true;
					}
					else
					{
						PerformanceCounterPermission performanceCounterPermission2 = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Write, text2, text);
						performanceCounterPermission2.Demand();
						if (text2 != "." && string.Compare(text2, PerformanceCounterLib.ComputerName, StringComparison.OrdinalIgnoreCase) != 0)
						{
							throw new InvalidOperationException(SR.GetString("RemoteWriting"));
						}
						SharedUtils.CheckNtEnvironment();
						if (!PerformanceCounterLib.IsCustomCategory(text2, text))
						{
							throw new InvalidOperationException(SR.GetString("NotCustomCounter"));
						}
						PerformanceCounterCategoryType categoryType2 = PerformanceCounterLib.GetCategoryType(text2, text);
						if (categoryType2 == PerformanceCounterCategoryType.MultiInstance)
						{
							if (string.IsNullOrEmpty(this.instanceName))
							{
								throw new InvalidOperationException(SR.GetString("MultiInstanceOnly", new object[]
								{
									text
								}));
							}
						}
						else if (categoryType2 == PerformanceCounterCategoryType.SingleInstance && !string.IsNullOrEmpty(this.instanceName))
						{
							throw new InvalidOperationException(SR.GetString("SingleInstanceOnly", new object[]
							{
								text
							}));
						}
						if (string.IsNullOrEmpty(this.instanceName) && this.InstanceLifetime == PerformanceCounterInstanceLifetime.Process)
						{
							throw new InvalidOperationException(SR.GetString("InstanceLifetimeProcessforSingleInstance"));
						}
						this.sharedCounter = new SharedPerformanceCounter(text.ToLower(CultureInfo.InvariantCulture), this.counterName.ToLower(CultureInfo.InvariantCulture), this.instanceName.ToLower(CultureInfo.InvariantCulture), this.instanceLifetime);
						this.initialized = true;
					}
				}
			}
			finally
			{
				if (flag)
				{
					Monitor.Exit(this.InstanceLockObject);
				}
			}
		}

		// Token: 0x06002F0A RID: 12042 RVA: 0x000D2E64 File Offset: 0x000D1064
		public CounterSample NextSample()
		{
			string category = this.categoryName;
			string machine = this.machineName;
			PerformanceCounterPermission performanceCounterPermission = new PerformanceCounterPermission(PerformanceCounterPermissionAccess.Browse, machine, category);
			performanceCounterPermission.Demand();
			this.Initialize();
			CategorySample categorySample = PerformanceCounterLib.GetCategorySample(machine, category);
			CounterDefinitionSample counterDefinitionSample = categorySample.GetCounterDefinitionSample(this.counterName);
			this.counterType = counterDefinitionSample.CounterType;
			if (!categorySample.IsMultiInstance)
			{
				if (this.instanceName != null && this.instanceName.Length != 0)
				{
					throw new InvalidOperationException(SR.GetString("InstanceNameProhibited", new object[]
					{
						this.instanceName
					}));
				}
				return counterDefinitionSample.GetSingleValue();
			}
			else
			{
				if (this.instanceName == null || this.instanceName.Length == 0)
				{
					throw new InvalidOperationException(SR.GetString("InstanceNameRequired"));
				}
				return counterDefinitionSample.GetInstanceValue(this.instanceName);
			}
		}

		// Token: 0x06002F0B RID: 12043 RVA: 0x000D2F30 File Offset: 0x000D1130
		public float NextValue()
		{
			CounterSample nextCounterSample = this.NextSample();
			float result = CounterSample.Calculate(this.oldSample, nextCounterSample);
			this.oldSample = nextCounterSample;
			return result;
		}

		// Token: 0x06002F0C RID: 12044 RVA: 0x000D2F60 File Offset: 0x000D1160
		[ReliabilityContract(Consistency.WillNotCorruptState, Cer.MayFail)]
		public void RemoveInstance()
		{
			if (this.isReadOnly)
			{
				throw new InvalidOperationException(SR.GetString("ReadOnlyRemoveInstance"));
			}
			this.Initialize();
			this.sharedCounter.RemoveInstance(this.instanceName.ToLower(CultureInfo.InvariantCulture), this.instanceLifetime);
		}

		// Token: 0x04002788 RID: 10120
		private string machineName;

		// Token: 0x04002789 RID: 10121
		private string categoryName;

		// Token: 0x0400278A RID: 10122
		private string counterName;

		// Token: 0x0400278B RID: 10123
		private string instanceName;

		// Token: 0x0400278C RID: 10124
		private PerformanceCounterInstanceLifetime instanceLifetime;

		// Token: 0x0400278D RID: 10125
		private bool isReadOnly;

		// Token: 0x0400278E RID: 10126
		private bool initialized;

		// Token: 0x0400278F RID: 10127
		private string helpMsg;

		// Token: 0x04002790 RID: 10128
		private int counterType = -1;

		// Token: 0x04002791 RID: 10129
		private CounterSample oldSample = CounterSample.Empty;

		// Token: 0x04002792 RID: 10130
		private SharedPerformanceCounter sharedCounter;

		// Token: 0x04002793 RID: 10131
		[Obsolete("This field has been deprecated and is not used.  Use machine.config or an application configuration file to set the size of the PerformanceCounter file mapping.")]
		public static int DefaultFileMappingSize = 524288;

		// Token: 0x04002794 RID: 10132
		private object m_InstanceLockObject;
	}
}
