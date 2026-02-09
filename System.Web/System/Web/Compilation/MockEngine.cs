using System;
using System.Collections;
using System.Collections.Generic;
using Microsoft.Build.Framework;

namespace System.Web.Compilation
{
	// Token: 0x020007F9 RID: 2041
	internal class MockEngine : IBuildEngine
	{
		// Token: 0x06006159 RID: 24921 RVA: 0x00150A73 File Offset: 0x0014EC73
		internal MockEngine()
		{
		}

		// Token: 0x17001BA9 RID: 7081
		// (get) Token: 0x0600615A RID: 24922 RVA: 0x00150AA7 File Offset: 0x0014ECA7
		internal ICollection<BuildMessageEventArgs> Messages
		{
			get
			{
				return this.messages;
			}
		}

		// Token: 0x17001BAA RID: 7082
		// (get) Token: 0x0600615B RID: 24923 RVA: 0x00150AAF File Offset: 0x0014ECAF
		internal ICollection<BuildWarningEventArgs> Warnings
		{
			get
			{
				return this.warnings;
			}
		}

		// Token: 0x17001BAB RID: 7083
		// (get) Token: 0x0600615C RID: 24924 RVA: 0x00150AB7 File Offset: 0x0014ECB7
		internal ICollection<BuildErrorEventArgs> Errors
		{
			get
			{
				return this.errors;
			}
		}

		// Token: 0x17001BAC RID: 7084
		// (get) Token: 0x0600615D RID: 24925 RVA: 0x00150ABF File Offset: 0x0014ECBF
		internal ICollection<CustomBuildEventArgs> CustomEvents
		{
			get
			{
				return this.customEvents;
			}
		}

		// Token: 0x0600615E RID: 24926 RVA: 0x00150AC7 File Offset: 0x0014ECC7
		public virtual void LogErrorEvent(BuildErrorEventArgs eventArgs)
		{
			this.errors.Add(eventArgs);
		}

		// Token: 0x0600615F RID: 24927 RVA: 0x00150AD5 File Offset: 0x0014ECD5
		public virtual void LogWarningEvent(BuildWarningEventArgs eventArgs)
		{
			this.warnings.Add(eventArgs);
		}

		// Token: 0x06006160 RID: 24928 RVA: 0x00150AE3 File Offset: 0x0014ECE3
		public virtual void LogCustomEvent(CustomBuildEventArgs eventArgs)
		{
			this.customEvents.Add(eventArgs);
		}

		// Token: 0x06006161 RID: 24929 RVA: 0x00150AF1 File Offset: 0x0014ECF1
		public virtual void LogMessageEvent(BuildMessageEventArgs eventArgs)
		{
			this.messages.Add(eventArgs);
		}

		// Token: 0x17001BAD RID: 7085
		// (get) Token: 0x06006162 RID: 24930 RVA: 0x0000782E File Offset: 0x00005A2E
		public bool ContinueOnError
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17001BAE RID: 7086
		// (get) Token: 0x06006163 RID: 24931 RVA: 0x00028862 File Offset: 0x00026A62
		public string ProjectFileOfTaskNode
		{
			get
			{
				return string.Empty;
			}
		}

		// Token: 0x17001BAF RID: 7087
		// (get) Token: 0x06006164 RID: 24932 RVA: 0x0000782E File Offset: 0x00005A2E
		public int LineNumberOfTaskNode
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x17001BB0 RID: 7088
		// (get) Token: 0x06006165 RID: 24933 RVA: 0x0000782E File Offset: 0x00005A2E
		public int ColumnNumberOfTaskNode
		{
			get
			{
				return 0;
			}
		}

		// Token: 0x06006166 RID: 24934 RVA: 0x00003BC7 File Offset: 0x00001DC7
		public bool BuildProjectFile(string projectFileName, string[] targetNames, IDictionary globalProperties, IDictionary targetOutputs)
		{
			throw new NotImplementedException();
		}

		// Token: 0x04003298 RID: 12952
		private List<BuildMessageEventArgs> messages = new List<BuildMessageEventArgs>();

		// Token: 0x04003299 RID: 12953
		private List<BuildWarningEventArgs> warnings = new List<BuildWarningEventArgs>();

		// Token: 0x0400329A RID: 12954
		private List<BuildErrorEventArgs> errors = new List<BuildErrorEventArgs>();

		// Token: 0x0400329B RID: 12955
		private List<CustomBuildEventArgs> customEvents = new List<CustomBuildEventArgs>();
	}
}
