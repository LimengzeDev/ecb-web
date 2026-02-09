using System;
using System.Collections.Specialized;
using System.Globalization;
using System.IO;
using System.Text;

namespace System.Configuration.Install
{
	// Token: 0x0200000D RID: 13
	public class InstallContext
	{
		// Token: 0x06000044 RID: 68 RVA: 0x000036B1 File Offset: 0x000018B1
		public InstallContext() : this(null, null)
		{
		}

		// Token: 0x06000045 RID: 69 RVA: 0x000036BB File Offset: 0x000018BB
		public InstallContext(string logFilePath, string[] commandLine)
		{
			this.parameters = InstallContext.ParseCommandLine(commandLine);
			if (this.Parameters["logfile"] == null && logFilePath != null)
			{
				this.Parameters["logfile"] = logFilePath;
			}
		}

		// Token: 0x17000012 RID: 18
		// (get) Token: 0x06000046 RID: 70 RVA: 0x000036F5 File Offset: 0x000018F5
		public StringDictionary Parameters
		{
			get
			{
				return this.parameters;
			}
		}

		// Token: 0x06000047 RID: 71 RVA: 0x00003700 File Offset: 0x00001900
		public bool IsParameterTrue(string paramName)
		{
			string text = this.Parameters[paramName.ToLower(CultureInfo.InvariantCulture)];
			return text != null && (string.Compare(text, "true", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "yes", StringComparison.OrdinalIgnoreCase) == 0 || string.Compare(text, "1", StringComparison.OrdinalIgnoreCase) == 0 || "".Equals(text));
		}

		// Token: 0x06000048 RID: 72 RVA: 0x00003760 File Offset: 0x00001960
		internal void LogMessageHelper(string message)
		{
			StreamWriter streamWriter = null;
			try
			{
				if (!string.IsNullOrEmpty(this.Parameters["logfile"]))
				{
					streamWriter = new StreamWriter(this.Parameters["logfile"], true, Encoding.UTF8);
					streamWriter.WriteLine(message);
				}
			}
			finally
			{
				if (streamWriter != null)
				{
					streamWriter.Close();
				}
			}
		}

		// Token: 0x06000049 RID: 73 RVA: 0x000037C8 File Offset: 0x000019C8
		public void LogMessage(string message)
		{
			try
			{
				this.LogMessageHelper(message);
			}
			catch (Exception)
			{
				try
				{
					this.Parameters["logfile"] = Path.Combine(Path.GetTempPath(), Path.GetFileName(this.Parameters["logfile"]));
					this.LogMessageHelper(message);
				}
				catch (Exception)
				{
					this.Parameters["logfile"] = null;
				}
			}
			if (this.IsParameterTrue("LogToConsole") || this.Parameters["logtoconsole"] == null)
			{
				Console.WriteLine(message);
			}
		}

		// Token: 0x0600004A RID: 74 RVA: 0x00003870 File Offset: 0x00001A70
		protected static StringDictionary ParseCommandLine(string[] args)
		{
			StringDictionary stringDictionary = new StringDictionary();
			if (args == null)
			{
				return stringDictionary;
			}
			for (int i = 0; i < args.Length; i++)
			{
				if (args[i].StartsWith("/", StringComparison.Ordinal) || args[i].StartsWith("-", StringComparison.Ordinal))
				{
					args[i] = args[i].Substring(1);
				}
				int num = args[i].IndexOf('=');
				if (num < 0)
				{
					stringDictionary[args[i].ToLower(CultureInfo.InvariantCulture)] = "";
				}
				else
				{
					stringDictionary[args[i].Substring(0, num).ToLower(CultureInfo.InvariantCulture)] = args[i].Substring(num + 1);
				}
			}
			return stringDictionary;
		}

		// Token: 0x040000B5 RID: 181
		private StringDictionary parameters;
	}
}
