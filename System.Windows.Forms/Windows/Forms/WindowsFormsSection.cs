using System;
using System.Configuration;

namespace System.Windows.Forms
{
	// Token: 0x02000435 RID: 1077
	public sealed class WindowsFormsSection : ConfigurationSection
	{
		// Token: 0x06004B04 RID: 19204 RVA: 0x00135F04 File Offset: 0x00134104
		internal static WindowsFormsSection GetSection()
		{
			WindowsFormsSection result = null;
			try
			{
				result = (WindowsFormsSection)PrivilegedConfigurationManager.GetSection("system.windows.forms");
			}
			catch
			{
				result = new WindowsFormsSection();
			}
			return result;
		}

		// Token: 0x06004B05 RID: 19205 RVA: 0x00135F40 File Offset: 0x00134140
		private static ConfigurationPropertyCollection EnsureStaticPropertyBag()
		{
			if (WindowsFormsSection.s_properties == null)
			{
				WindowsFormsSection.s_propJitDebugging = new ConfigurationProperty("jitDebugging", typeof(bool), false, ConfigurationPropertyOptions.None);
				WindowsFormsSection.s_properties = new ConfigurationPropertyCollection
				{
					WindowsFormsSection.s_propJitDebugging
				};
			}
			return WindowsFormsSection.s_properties;
		}

		// Token: 0x06004B06 RID: 19206 RVA: 0x00135F90 File Offset: 0x00134190
		public WindowsFormsSection()
		{
			WindowsFormsSection.EnsureStaticPropertyBag();
		}

		// Token: 0x1700124D RID: 4685
		// (get) Token: 0x06004B07 RID: 19207 RVA: 0x00135F9E File Offset: 0x0013419E
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return WindowsFormsSection.EnsureStaticPropertyBag();
			}
		}

		// Token: 0x1700124E RID: 4686
		// (get) Token: 0x06004B08 RID: 19208 RVA: 0x00135FA5 File Offset: 0x001341A5
		// (set) Token: 0x06004B09 RID: 19209 RVA: 0x00135FB7 File Offset: 0x001341B7
		[ConfigurationProperty("jitDebugging", DefaultValue = false)]
		public bool JitDebugging
		{
			get
			{
				return (bool)base[WindowsFormsSection.s_propJitDebugging];
			}
			set
			{
				base[WindowsFormsSection.s_propJitDebugging] = value;
			}
		}

		// Token: 0x04002757 RID: 10071
		internal const bool JitDebuggingDefault = false;

		// Token: 0x04002758 RID: 10072
		private static ConfigurationPropertyCollection s_properties;

		// Token: 0x04002759 RID: 10073
		private static ConfigurationProperty s_propJitDebugging;
	}
}
