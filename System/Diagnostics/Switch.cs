using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.Configuration;
using System.Globalization;
using System.Xml.Serialization;

namespace System.Diagnostics
{
	// Token: 0x020004A4 RID: 1188
	public abstract class Switch
	{
		// Token: 0x06002BFB RID: 11259 RVA: 0x000C67DD File Offset: 0x000C49DD
		protected Switch(string displayName, string description) : this(displayName, description, "0")
		{
		}

		// Token: 0x06002BFC RID: 11260 RVA: 0x000C67EC File Offset: 0x000C49EC
		protected Switch(string displayName, string description, string defaultSwitchValue)
		{
			if (displayName == null)
			{
				displayName = string.Empty;
			}
			this.displayName = displayName;
			this.description = description;
			List<WeakReference> obj = Switch.switches;
			lock (obj)
			{
				Switch._pruneCachedSwitches();
				Switch.switches.Add(new WeakReference(this));
			}
			this.defaultValue = defaultSwitchValue;
		}

		// Token: 0x06002BFD RID: 11261 RVA: 0x000C686C File Offset: 0x000C4A6C
		private static void _pruneCachedSwitches()
		{
			List<WeakReference> obj = Switch.switches;
			lock (obj)
			{
				if (Switch.s_LastCollectionCount != GC.CollectionCount(2))
				{
					List<WeakReference> list = new List<WeakReference>(Switch.switches.Count);
					for (int i = 0; i < Switch.switches.Count; i++)
					{
						Switch @switch = (Switch)Switch.switches[i].Target;
						if (@switch != null)
						{
							list.Add(Switch.switches[i]);
						}
					}
					if (list.Count < Switch.switches.Count)
					{
						Switch.switches.Clear();
						Switch.switches.AddRange(list);
						Switch.switches.TrimExcess();
					}
					Switch.s_LastCollectionCount = GC.CollectionCount(2);
				}
			}
		}

		// Token: 0x17000AA2 RID: 2722
		// (get) Token: 0x06002BFE RID: 11262 RVA: 0x000C6944 File Offset: 0x000C4B44
		[XmlIgnore]
		public StringDictionary Attributes
		{
			get
			{
				this.Initialize();
				if (this.attributes == null)
				{
					this.attributes = new StringDictionary();
				}
				return this.attributes;
			}
		}

		// Token: 0x17000AA3 RID: 2723
		// (get) Token: 0x06002BFF RID: 11263 RVA: 0x000C6965 File Offset: 0x000C4B65
		public string DisplayName
		{
			get
			{
				return this.displayName;
			}
		}

		// Token: 0x17000AA4 RID: 2724
		// (get) Token: 0x06002C00 RID: 11264 RVA: 0x000C696D File Offset: 0x000C4B6D
		public string Description
		{
			get
			{
				if (this.description != null)
				{
					return this.description;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000AA5 RID: 2725
		// (get) Token: 0x06002C01 RID: 11265 RVA: 0x000C6983 File Offset: 0x000C4B83
		// (set) Token: 0x06002C02 RID: 11266 RVA: 0x000C69A4 File Offset: 0x000C4BA4
		protected int SwitchSetting
		{
			get
			{
				if (!this.initialized && this.InitializeWithStatus())
				{
					this.OnSwitchSettingChanged();
				}
				return this.switchSetting;
			}
			set
			{
				bool flag = false;
				object critSec = TraceInternal.critSec;
				lock (critSec)
				{
					this.initialized = true;
					if (this.switchSetting != value)
					{
						this.switchSetting = value;
						flag = true;
					}
				}
				if (flag)
				{
					this.OnSwitchSettingChanged();
				}
			}
		}

		// Token: 0x17000AA6 RID: 2726
		// (get) Token: 0x06002C03 RID: 11267 RVA: 0x000C6A04 File Offset: 0x000C4C04
		// (set) Token: 0x06002C04 RID: 11268 RVA: 0x000C6A14 File Offset: 0x000C4C14
		protected string Value
		{
			get
			{
				this.Initialize();
				return this.switchValueString;
			}
			set
			{
				this.Initialize();
				this.switchValueString = value;
				try
				{
					this.OnValueChanged();
				}
				catch (ArgumentException inner)
				{
					throw new ConfigurationErrorsException(SR.GetString("BadConfigSwitchValue", new object[]
					{
						this.DisplayName
					}), inner);
				}
				catch (FormatException inner2)
				{
					throw new ConfigurationErrorsException(SR.GetString("BadConfigSwitchValue", new object[]
					{
						this.DisplayName
					}), inner2);
				}
				catch (OverflowException inner3)
				{
					throw new ConfigurationErrorsException(SR.GetString("BadConfigSwitchValue", new object[]
					{
						this.DisplayName
					}), inner3);
				}
			}
		}

		// Token: 0x06002C05 RID: 11269 RVA: 0x000C6AC4 File Offset: 0x000C4CC4
		private void Initialize()
		{
			this.InitializeWithStatus();
		}

		// Token: 0x06002C06 RID: 11270 RVA: 0x000C6AD0 File Offset: 0x000C4CD0
		private bool InitializeWithStatus()
		{
			if (!this.initialized)
			{
				object critSec = TraceInternal.critSec;
				lock (critSec)
				{
					if (this.initialized || this.initializing)
					{
						return false;
					}
					this.initializing = true;
					if (this.switchSettings == null && !this.InitializeConfigSettings())
					{
						this.initialized = true;
						this.initializing = false;
						return false;
					}
					if (this.switchSettings != null)
					{
						SwitchElement switchElement = this.switchSettings[this.displayName];
						if (switchElement != null)
						{
							string value = switchElement.Value;
							if (value != null)
							{
								this.Value = value;
							}
							else
							{
								this.Value = this.defaultValue;
							}
							try
							{
								TraceUtils.VerifyAttributes(switchElement.Attributes, this.GetSupportedAttributes(), this);
							}
							catch (ConfigurationException)
							{
								this.initialized = false;
								this.initializing = false;
								throw;
							}
							this.attributes = new StringDictionary();
							this.attributes.ReplaceHashtable(switchElement.Attributes);
						}
						else
						{
							this.switchValueString = this.defaultValue;
							this.OnValueChanged();
						}
					}
					else
					{
						this.switchValueString = this.defaultValue;
						this.OnValueChanged();
					}
					this.initialized = true;
					this.initializing = false;
				}
				return true;
			}
			return true;
		}

		// Token: 0x06002C07 RID: 11271 RVA: 0x000C6C48 File Offset: 0x000C4E48
		private bool InitializeConfigSettings()
		{
			if (this.switchSettings != null)
			{
				return true;
			}
			if (!DiagnosticsConfiguration.CanInitialize())
			{
				return false;
			}
			this.switchSettings = DiagnosticsConfiguration.SwitchSettings;
			return true;
		}

		// Token: 0x06002C08 RID: 11272 RVA: 0x000C6C69 File Offset: 0x000C4E69
		protected internal virtual string[] GetSupportedAttributes()
		{
			return null;
		}

		// Token: 0x06002C09 RID: 11273 RVA: 0x000C6C6C File Offset: 0x000C4E6C
		protected virtual void OnSwitchSettingChanged()
		{
		}

		// Token: 0x06002C0A RID: 11274 RVA: 0x000C6C6E File Offset: 0x000C4E6E
		protected virtual void OnValueChanged()
		{
			this.SwitchSetting = int.Parse(this.Value, CultureInfo.InvariantCulture);
		}

		// Token: 0x06002C0B RID: 11275 RVA: 0x000C6C88 File Offset: 0x000C4E88
		internal static void RefreshAll()
		{
			List<WeakReference> obj = Switch.switches;
			lock (obj)
			{
				Switch._pruneCachedSwitches();
				for (int i = 0; i < Switch.switches.Count; i++)
				{
					Switch @switch = (Switch)Switch.switches[i].Target;
					if (@switch != null)
					{
						@switch.Refresh();
					}
				}
			}
		}

		// Token: 0x06002C0C RID: 11276 RVA: 0x000C6CFC File Offset: 0x000C4EFC
		internal void Refresh()
		{
			object critSec = TraceInternal.critSec;
			lock (critSec)
			{
				this.initialized = false;
				this.switchSettings = null;
				this.Initialize();
			}
		}

		// Token: 0x04002690 RID: 9872
		private SwitchElementsCollection switchSettings;

		// Token: 0x04002691 RID: 9873
		private readonly string description;

		// Token: 0x04002692 RID: 9874
		private readonly string displayName;

		// Token: 0x04002693 RID: 9875
		private int switchSetting;

		// Token: 0x04002694 RID: 9876
		private volatile bool initialized;

		// Token: 0x04002695 RID: 9877
		private bool initializing;

		// Token: 0x04002696 RID: 9878
		private volatile string switchValueString = string.Empty;

		// Token: 0x04002697 RID: 9879
		private StringDictionary attributes;

		// Token: 0x04002698 RID: 9880
		private string defaultValue;

		// Token: 0x04002699 RID: 9881
		private static List<WeakReference> switches = new List<WeakReference>();

		// Token: 0x0400269A RID: 9882
		private static int s_LastCollectionCount;
	}
}
