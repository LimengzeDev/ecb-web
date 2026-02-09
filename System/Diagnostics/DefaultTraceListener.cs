using System;
using System.IO;
using System.Security.Permissions;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x02000495 RID: 1173
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public class DefaultTraceListener : TraceListener
	{
		// Token: 0x06002B7E RID: 11134 RVA: 0x000C4C19 File Offset: 0x000C2E19
		public DefaultTraceListener() : base("Default")
		{
		}

		// Token: 0x17000A7B RID: 2683
		// (get) Token: 0x06002B7F RID: 11135 RVA: 0x000C4C26 File Offset: 0x000C2E26
		// (set) Token: 0x06002B80 RID: 11136 RVA: 0x000C4C3C File Offset: 0x000C2E3C
		public bool AssertUiEnabled
		{
			get
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				return this.assertUIEnabled;
			}
			set
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				this.assertUIEnabled = value;
			}
		}

		// Token: 0x17000A7C RID: 2684
		// (get) Token: 0x06002B81 RID: 11137 RVA: 0x000C4C53 File Offset: 0x000C2E53
		// (set) Token: 0x06002B82 RID: 11138 RVA: 0x000C4C69 File Offset: 0x000C2E69
		public string LogFileName
		{
			get
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				return this.logFileName;
			}
			set
			{
				if (!this.settingsInitialized)
				{
					this.InitializeSettings();
				}
				this.logFileName = value;
			}
		}

		// Token: 0x06002B83 RID: 11139 RVA: 0x000C4C80 File Offset: 0x000C2E80
		public override void Fail(string message)
		{
			this.Fail(message, null);
		}

		// Token: 0x06002B84 RID: 11140 RVA: 0x000C4C8C File Offset: 0x000C2E8C
		public override void Fail(string message, string detailMessage)
		{
			StackTrace stackTrace = new StackTrace(true);
			int index = 0;
			bool uiPermission = DefaultTraceListener.UiPermission;
			string stackTrace2;
			try
			{
				stackTrace2 = stackTrace.ToString();
			}
			catch
			{
				stackTrace2 = "";
			}
			this.WriteAssert(stackTrace2, message, detailMessage);
			if (this.AssertUiEnabled && uiPermission)
			{
				AssertWrapper.ShowAssert(stackTrace2, stackTrace.GetFrame(index), message, detailMessage);
			}
		}

		// Token: 0x06002B85 RID: 11141 RVA: 0x000C4CEC File Offset: 0x000C2EEC
		private void InitializeSettings()
		{
			this.assertUIEnabled = DiagnosticsConfiguration.AssertUIEnabled;
			this.logFileName = DiagnosticsConfiguration.LogFileName;
			this.settingsInitialized = true;
		}

		// Token: 0x06002B86 RID: 11142 RVA: 0x000C4D0C File Offset: 0x000C2F0C
		private void WriteAssert(string stackTrace, string message, string detailMessage)
		{
			string message2 = string.Concat(new string[]
			{
				SR.GetString("DebugAssertBanner"),
				Environment.NewLine,
				SR.GetString("DebugAssertShortMessage"),
				Environment.NewLine,
				message,
				Environment.NewLine,
				SR.GetString("DebugAssertLongMessage"),
				Environment.NewLine,
				detailMessage,
				Environment.NewLine,
				stackTrace
			});
			this.WriteLine(message2);
		}

		// Token: 0x06002B87 RID: 11143 RVA: 0x000C4D8C File Offset: 0x000C2F8C
		private void WriteToLogFile(string message, bool useWriteLine)
		{
			try
			{
				FileInfo fileInfo = new FileInfo(this.LogFileName);
				using (Stream stream = fileInfo.Open(FileMode.OpenOrCreate))
				{
					using (StreamWriter streamWriter = new StreamWriter(stream))
					{
						stream.Position = stream.Length;
						if (useWriteLine)
						{
							streamWriter.WriteLine(message);
						}
						else
						{
							streamWriter.Write(message);
						}
					}
				}
			}
			catch (Exception ex)
			{
				this.WriteLine(SR.GetString("ExceptionOccurred", new object[]
				{
					this.LogFileName,
					ex.ToString()
				}), false);
			}
		}

		// Token: 0x06002B88 RID: 11144 RVA: 0x000C4E44 File Offset: 0x000C3044
		public override void Write(string message)
		{
			this.Write(message, true);
		}

		// Token: 0x06002B89 RID: 11145 RVA: 0x000C4E50 File Offset: 0x000C3050
		private void Write(string message, bool useLogFile)
		{
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			if (message == null || message.Length <= 16384)
			{
				this.internalWrite(message);
			}
			else
			{
				int i;
				for (i = 0; i < message.Length - 16384; i += 16384)
				{
					this.internalWrite(message.Substring(i, 16384));
				}
				this.internalWrite(message.Substring(i));
			}
			if (useLogFile && this.LogFileName.Length != 0)
			{
				this.WriteToLogFile(message, false);
			}
		}

		// Token: 0x06002B8A RID: 11146 RVA: 0x000C4ED6 File Offset: 0x000C30D6
		private void internalWrite(string message)
		{
			if (Debugger.IsLogging())
			{
				Debugger.Log(0, null, message);
				return;
			}
			if (message == null)
			{
				SafeNativeMethods.OutputDebugString(string.Empty);
				return;
			}
			SafeNativeMethods.OutputDebugString(message);
		}

		// Token: 0x06002B8B RID: 11147 RVA: 0x000C4EFC File Offset: 0x000C30FC
		public override void WriteLine(string message)
		{
			this.WriteLine(message, true);
		}

		// Token: 0x06002B8C RID: 11148 RVA: 0x000C4F06 File Offset: 0x000C3106
		private void WriteLine(string message, bool useLogFile)
		{
			if (base.NeedIndent)
			{
				this.WriteIndent();
			}
			this.Write(message + Environment.NewLine, useLogFile);
			base.NeedIndent = true;
		}

		// Token: 0x17000A7D RID: 2685
		// (get) Token: 0x06002B8D RID: 11149 RVA: 0x000C4F30 File Offset: 0x000C3130
		private static bool UiPermission
		{
			get
			{
				bool result = false;
				try
				{
					new UIPermission(UIPermissionWindow.SafeSubWindows).Demand();
					result = true;
				}
				catch
				{
				}
				return result;
			}
		}

		// Token: 0x04002668 RID: 9832
		private bool assertUIEnabled;

		// Token: 0x04002669 RID: 9833
		private string logFileName;

		// Token: 0x0400266A RID: 9834
		private bool settingsInitialized;

		// Token: 0x0400266B RID: 9835
		private const int internalWriteSize = 16384;
	}
}
