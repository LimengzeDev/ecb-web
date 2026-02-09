using System;
using System.Collections;
using System.ComponentModel;
using System.Configuration.Install;
using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000007 RID: 7
	public class EventLogInstaller : ComponentInstaller
	{
		// Token: 0x17000001 RID: 1
		// (get) Token: 0x06000001 RID: 1 RVA: 0x00002050 File Offset: 0x00000250
		// (set) Token: 0x06000002 RID: 2 RVA: 0x0000205D File Offset: 0x0000025D
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_CategoryResourceFile")]
		public string CategoryResourceFile
		{
			get
			{
				return this.sourceData.CategoryResourceFile;
			}
			set
			{
				this.sourceData.CategoryResourceFile = value;
			}
		}

		// Token: 0x17000002 RID: 2
		// (get) Token: 0x06000003 RID: 3 RVA: 0x0000206B File Offset: 0x0000026B
		// (set) Token: 0x06000004 RID: 4 RVA: 0x00002078 File Offset: 0x00000278
		[ComVisible(false)]
		[ResDescription("Desc_CategoryCount")]
		public int CategoryCount
		{
			get
			{
				return this.sourceData.CategoryCount;
			}
			set
			{
				this.sourceData.CategoryCount = value;
			}
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x06000005 RID: 5 RVA: 0x00002088 File Offset: 0x00000288
		// (set) Token: 0x06000006 RID: 6 RVA: 0x000020DA File Offset: 0x000002DA
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("Desc_Log")]
		public string Log
		{
			get
			{
				if (this.sourceData.LogName == null && this.sourceData.Source != null)
				{
					this.sourceData.LogName = EventLog.LogNameFromSourceName(this.sourceData.Source, ".");
				}
				return this.sourceData.LogName;
			}
			set
			{
				this.sourceData.LogName = value;
			}
		}

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x06000007 RID: 7 RVA: 0x000020E8 File Offset: 0x000002E8
		// (set) Token: 0x06000008 RID: 8 RVA: 0x000020F5 File Offset: 0x000002F5
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_MessageResourceFile")]
		public string MessageResourceFile
		{
			get
			{
				return this.sourceData.MessageResourceFile;
			}
			set
			{
				this.sourceData.MessageResourceFile = value;
			}
		}

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000009 RID: 9 RVA: 0x00002103 File Offset: 0x00000303
		// (set) Token: 0x0600000A RID: 10 RVA: 0x00002110 File Offset: 0x00000310
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[Editor("System.Windows.Forms.Design.FileNameEditor, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a", "System.Drawing.Design.UITypeEditor, System.Drawing, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ComVisible(false)]
		[ResDescription("Desc_ParameterResourceFile")]
		public string ParameterResourceFile
		{
			get
			{
				return this.sourceData.ParameterResourceFile;
			}
			set
			{
				this.sourceData.ParameterResourceFile = value;
			}
		}

		// Token: 0x17000006 RID: 6
		// (get) Token: 0x0600000B RID: 11 RVA: 0x0000211E File Offset: 0x0000031E
		// (set) Token: 0x0600000C RID: 12 RVA: 0x0000212B File Offset: 0x0000032B
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		[ResDescription("Desc_Source")]
		public string Source
		{
			get
			{
				return this.sourceData.Source;
			}
			set
			{
				this.sourceData.Source = value;
			}
		}

		// Token: 0x17000007 RID: 7
		// (get) Token: 0x0600000D RID: 13 RVA: 0x00002139 File Offset: 0x00000339
		// (set) Token: 0x0600000E RID: 14 RVA: 0x00002141 File Offset: 0x00000341
		[DefaultValue(UninstallAction.Remove)]
		[ResDescription("Desc_UninstallAction")]
		public UninstallAction UninstallAction
		{
			get
			{
				return this.uninstallAction;
			}
			set
			{
				if (!Enum.IsDefined(typeof(UninstallAction), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(UninstallAction));
				}
				this.uninstallAction = value;
			}
		}

		// Token: 0x0600000F RID: 15 RVA: 0x00002178 File Offset: 0x00000378
		public override void CopyFromComponent(IComponent component)
		{
			EventLog eventLog = component as EventLog;
			if (eventLog == null)
			{
				throw new ArgumentException(Res.GetString("NotAnEventLog"));
			}
			if (eventLog.Log == null || eventLog.Log == string.Empty || eventLog.Source == null || eventLog.Source == string.Empty)
			{
				throw new ArgumentException(Res.GetString("IncompleteEventLog"));
			}
			this.Log = eventLog.Log;
			this.Source = eventLog.Source;
		}

		// Token: 0x06000010 RID: 16 RVA: 0x000021FC File Offset: 0x000003FC
		public override void Install(IDictionary stateSaver)
		{
			base.Install(stateSaver);
			base.Context.LogMessage(Res.GetString("CreatingEventLog", new object[]
			{
				this.Source,
				this.Log
			}));
			if (Environment.OSVersion.Platform != PlatformID.Win32NT)
			{
				throw new PlatformNotSupportedException(Res.GetString("WinNTRequired"));
			}
			stateSaver["baseInstalledAndPlatformOK"] = true;
			bool flag = EventLog.Exists(this.Log, ".");
			stateSaver["logExists"] = flag;
			bool flag2 = EventLog.SourceExists(this.Source, ".");
			stateSaver["alreadyRegistered"] = flag2;
			if (flag2)
			{
				string a = EventLog.LogNameFromSourceName(this.Source, ".");
				if (a == this.Log)
				{
					return;
				}
			}
			EventLog.CreateEventSource(this.sourceData);
		}

		// Token: 0x06000011 RID: 17 RVA: 0x000022E0 File Offset: 0x000004E0
		public override bool IsEquivalentInstaller(ComponentInstaller otherInstaller)
		{
			EventLogInstaller eventLogInstaller = otherInstaller as EventLogInstaller;
			return eventLogInstaller != null && eventLogInstaller.Source == this.Source;
		}

		// Token: 0x06000012 RID: 18 RVA: 0x0000230C File Offset: 0x0000050C
		public override void Rollback(IDictionary savedState)
		{
			base.Rollback(savedState);
			base.Context.LogMessage(Res.GetString("RestoringEventLog", new object[]
			{
				this.Source
			}));
			if (savedState["baseInstalledAndPlatformOK"] != null)
			{
				if (!(bool)savedState["logExists"])
				{
					EventLog.Delete(this.Log, ".");
					return;
				}
				object obj = savedState["alreadyRegistered"];
				bool flag = obj != null && (bool)obj;
				if (!flag && EventLog.SourceExists(this.Source, "."))
				{
					EventLog.DeleteEventSource(this.Source, ".");
				}
			}
		}

		// Token: 0x06000013 RID: 19 RVA: 0x000023B8 File Offset: 0x000005B8
		public override void Uninstall(IDictionary savedState)
		{
			base.Uninstall(savedState);
			if (this.UninstallAction == UninstallAction.Remove)
			{
				base.Context.LogMessage(Res.GetString("RemovingEventLog", new object[]
				{
					this.Source
				}));
				if (EventLog.SourceExists(this.Source, "."))
				{
					if (string.Compare(this.Log, this.Source, StringComparison.OrdinalIgnoreCase) != 0)
					{
						EventLog.DeleteEventSource(this.Source, ".");
					}
				}
				else
				{
					base.Context.LogMessage(Res.GetString("LocalSourceNotRegisteredWarning", new object[]
					{
						this.Source
					}));
				}
				RegistryKey registryKey = Registry.LocalMachine;
				RegistryKey registryKey2 = null;
				try
				{
					registryKey = registryKey.OpenSubKey("SYSTEM\\CurrentControlSet\\Services\\EventLog", false);
					if (registryKey != null)
					{
						registryKey2 = registryKey.OpenSubKey(this.Log, false);
					}
					if (registryKey2 != null)
					{
						string[] subKeyNames = registryKey2.GetSubKeyNames();
						if (subKeyNames == null || subKeyNames.Length == 0 || (subKeyNames.Length == 1 && string.Compare(subKeyNames[0], this.Log, StringComparison.OrdinalIgnoreCase) == 0))
						{
							base.Context.LogMessage(Res.GetString("DeletingEventLog", new object[]
							{
								this.Log
							}));
							EventLog.Delete(this.Log, ".");
						}
					}
				}
				finally
				{
					if (registryKey != null)
					{
						registryKey.Close();
					}
					if (registryKey2 != null)
					{
						registryKey2.Close();
					}
				}
			}
		}

		// Token: 0x040000A1 RID: 161
		private EventSourceCreationData sourceData = new EventSourceCreationData(null, null);

		// Token: 0x040000A2 RID: 162
		private UninstallAction uninstallAction;
	}
}
