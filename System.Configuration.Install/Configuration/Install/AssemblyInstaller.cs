using System;
using System.Collections;
using System.ComponentModel;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text;
using System.Xml;

namespace System.Configuration.Install
{
	// Token: 0x0200000A RID: 10
	public class AssemblyInstaller : Installer
	{
		// Token: 0x06000029 RID: 41 RVA: 0x00002D70 File Offset: 0x00000F70
		public AssemblyInstaller()
		{
		}

		// Token: 0x0600002A RID: 42 RVA: 0x00002D78 File Offset: 0x00000F78
		public AssemblyInstaller(string fileName, string[] commandLine)
		{
			this.Path = System.IO.Path.GetFullPath(fileName);
			this.commandLine = commandLine;
			this.useNewContext = true;
		}

		// Token: 0x0600002B RID: 43 RVA: 0x00002D9A File Offset: 0x00000F9A
		public AssemblyInstaller(Assembly assembly, string[] commandLine)
		{
			this.Assembly = assembly;
			this.commandLine = commandLine;
			this.useNewContext = true;
		}

		// Token: 0x1700000D RID: 13
		// (get) Token: 0x0600002C RID: 44 RVA: 0x00002DB7 File Offset: 0x00000FB7
		// (set) Token: 0x0600002D RID: 45 RVA: 0x00002DBF File Offset: 0x00000FBF
		[ResDescription("Desc_AssemblyInstaller_Assembly")]
		public Assembly Assembly
		{
			get
			{
				return this.assembly;
			}
			set
			{
				this.assembly = value;
			}
		}

		// Token: 0x1700000E RID: 14
		// (get) Token: 0x0600002E RID: 46 RVA: 0x00002DC8 File Offset: 0x00000FC8
		// (set) Token: 0x0600002F RID: 47 RVA: 0x00002DD0 File Offset: 0x00000FD0
		[ResDescription("Desc_AssemblyInstaller_CommandLine")]
		public string[] CommandLine
		{
			get
			{
				return this.commandLine;
			}
			set
			{
				this.commandLine = value;
			}
		}

		// Token: 0x1700000F RID: 15
		// (get) Token: 0x06000030 RID: 48 RVA: 0x00002DDC File Offset: 0x00000FDC
		public override string HelpText
		{
			get
			{
				if (this.Path != null && this.Path.Length > 0)
				{
					base.Context = new InstallContext(null, new string[0]);
					if (!this.initialized)
					{
						this.InitializeFromAssembly();
					}
				}
				if (AssemblyInstaller.helpPrinted)
				{
					return base.HelpText;
				}
				AssemblyInstaller.helpPrinted = true;
				return Res.GetString("InstallAssemblyHelp") + "\r\n" + base.HelpText;
			}
		}

		// Token: 0x17000010 RID: 16
		// (get) Token: 0x06000031 RID: 49 RVA: 0x00002E4D File Offset: 0x0000104D
		// (set) Token: 0x06000032 RID: 50 RVA: 0x00002E6A File Offset: 0x0000106A
		[ResDescription("Desc_AssemblyInstaller_Path")]
		public string Path
		{
			get
			{
				if (this.assembly == null)
				{
					return null;
				}
				return this.assembly.Location;
			}
			set
			{
				if (value == null)
				{
					this.assembly = null;
				}
				this.assembly = Assembly.LoadFrom(value);
			}
		}

		// Token: 0x17000011 RID: 17
		// (get) Token: 0x06000033 RID: 51 RVA: 0x00002E82 File Offset: 0x00001082
		// (set) Token: 0x06000034 RID: 52 RVA: 0x00002E8A File Offset: 0x0000108A
		[ResDescription("Desc_AssemblyInstaller_UseNewContext")]
		public bool UseNewContext
		{
			get
			{
				return this.useNewContext;
			}
			set
			{
				this.useNewContext = value;
			}
		}

		// Token: 0x06000035 RID: 53 RVA: 0x00002E94 File Offset: 0x00001094
		public static void CheckIfInstallable(string assemblyName)
		{
			AssemblyInstaller assemblyInstaller = new AssemblyInstaller();
			assemblyInstaller.UseNewContext = false;
			assemblyInstaller.Path = assemblyName;
			assemblyInstaller.CommandLine = new string[0];
			assemblyInstaller.Context = new InstallContext(null, new string[0]);
			assemblyInstaller.InitializeFromAssembly();
			if (assemblyInstaller.Installers.Count == 0)
			{
				throw new InvalidOperationException(Res.GetString("InstallNoPublicInstallers", new object[]
				{
					assemblyName
				}));
			}
		}

		// Token: 0x06000036 RID: 54 RVA: 0x00002F00 File Offset: 0x00001100
		private InstallContext CreateAssemblyContext()
		{
			InstallContext installContext = new InstallContext(System.IO.Path.ChangeExtension(this.Path, ".InstallLog"), this.CommandLine);
			if (base.Context != null)
			{
				installContext.Parameters["logtoconsole"] = base.Context.Parameters["logtoconsole"];
			}
			installContext.Parameters["assemblypath"] = this.Path;
			return installContext;
		}

		// Token: 0x06000037 RID: 55 RVA: 0x00002F70 File Offset: 0x00001170
		private void InitializeFromAssembly()
		{
			Type[] array = null;
			try
			{
				array = AssemblyInstaller.GetInstallerTypes(this.assembly);
			}
			catch (Exception ex)
			{
				base.Context.LogMessage(Res.GetString("InstallException", new object[]
				{
					this.Path
				}));
				Installer.LogException(ex, base.Context);
				base.Context.LogMessage(Res.GetString("InstallAbort", new object[]
				{
					this.Path
				}));
				throw new InvalidOperationException(Res.GetString("InstallNoInstallerTypes", new object[]
				{
					this.Path
				}), ex);
			}
			if (array == null || array.Length == 0)
			{
				base.Context.LogMessage(Res.GetString("InstallNoPublicInstallers", new object[]
				{
					this.Path
				}));
				return;
			}
			for (int i = 0; i < array.Length; i++)
			{
				try
				{
					Installer value = (Installer)Activator.CreateInstance(array[i], BindingFlags.Instance | BindingFlags.Public | BindingFlags.CreateInstance, null, new object[0], null);
					base.Installers.Add(value);
				}
				catch (Exception ex2)
				{
					base.Context.LogMessage(Res.GetString("InstallCannotCreateInstance", new object[]
					{
						array[i].FullName
					}));
					Installer.LogException(ex2, base.Context);
					throw new InvalidOperationException(Res.GetString("InstallCannotCreateInstance", new object[]
					{
						array[i].FullName
					}), ex2);
				}
			}
			this.initialized = true;
		}

		// Token: 0x06000038 RID: 56 RVA: 0x000030E8 File Offset: 0x000012E8
		private string GetInstallStatePath(string assemblyPath)
		{
			string text = base.Context.Parameters["InstallStateDir"];
			assemblyPath = System.IO.Path.ChangeExtension(assemblyPath, ".InstallState");
			string result;
			if (!string.IsNullOrEmpty(text))
			{
				result = System.IO.Path.Combine(text, System.IO.Path.GetFileName(assemblyPath));
			}
			else
			{
				result = assemblyPath;
			}
			return result;
		}

		// Token: 0x06000039 RID: 57 RVA: 0x00003134 File Offset: 0x00001334
		public override void Commit(IDictionary savedState)
		{
			this.PrintStartText(Res.GetString("InstallActivityCommitting"));
			if (!this.initialized)
			{
				this.InitializeFromAssembly();
			}
			string installStatePath = this.GetInstallStatePath(this.Path);
			FileStream fileStream = new FileStream(installStatePath, FileMode.Open, FileAccess.Read);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CheckCharacters = false;
			xmlReaderSettings.CloseInput = false;
			XmlReader xmlReader = null;
			if (fileStream != null)
			{
				xmlReader = XmlReader.Create(fileStream, xmlReaderSettings);
			}
			try
			{
				if (xmlReader != null)
				{
					NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
					savedState = (Hashtable)netDataContractSerializer.ReadObject(xmlReader);
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
				if (base.Installers.Count == 0)
				{
					base.Context.LogMessage(Res.GetString("RemovingInstallState"));
					File.Delete(installStatePath);
				}
			}
			base.Commit(savedState);
		}

		// Token: 0x0600003A RID: 58 RVA: 0x00003204 File Offset: 0x00001404
		private static Type[] GetInstallerTypes(Assembly assem)
		{
			ArrayList arrayList = new ArrayList();
			Module[] modules = assem.GetModules();
			for (int i = 0; i < modules.Length; i++)
			{
				Type[] types = modules[i].GetTypes();
				for (int j = 0; j < types.Length; j++)
				{
					if (typeof(Installer).IsAssignableFrom(types[j]) && !types[j].IsAbstract && types[j].IsPublic && ((RunInstallerAttribute)TypeDescriptor.GetAttributes(types[j])[typeof(RunInstallerAttribute)]).RunInstaller)
					{
						arrayList.Add(types[j]);
					}
				}
			}
			return (Type[])arrayList.ToArray(typeof(Type));
		}

		// Token: 0x0600003B RID: 59 RVA: 0x000032B8 File Offset: 0x000014B8
		public override void Install(IDictionary savedState)
		{
			this.PrintStartText(Res.GetString("InstallActivityInstalling"));
			if (!this.initialized)
			{
				this.InitializeFromAssembly();
			}
			Hashtable hashtable = new Hashtable();
			savedState = hashtable;
			try
			{
				base.Install(savedState);
			}
			finally
			{
				FileStream fileStream = new FileStream(this.GetInstallStatePath(this.Path), FileMode.Create);
				XmlWriter xmlWriter = XmlWriter.Create(fileStream, new XmlWriterSettings
				{
					Encoding = Encoding.UTF8,
					CheckCharacters = false,
					CloseOutput = false
				});
				try
				{
					NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
					netDataContractSerializer.WriteObject(xmlWriter, savedState);
				}
				finally
				{
					xmlWriter.Close();
					fileStream.Close();
				}
			}
		}

		// Token: 0x0600003C RID: 60 RVA: 0x0000336C File Offset: 0x0000156C
		private void PrintStartText(string activity)
		{
			if (this.UseNewContext)
			{
				InstallContext installContext = this.CreateAssemblyContext();
				if (base.Context != null)
				{
					base.Context.LogMessage(Res.GetString("InstallLogContent", new object[]
					{
						this.Path
					}));
					base.Context.LogMessage(Res.GetString("InstallFileLocation", new object[]
					{
						installContext.Parameters["logfile"]
					}));
				}
				base.Context = installContext;
			}
			base.Context.LogMessage(string.Format(CultureInfo.InvariantCulture, activity, new object[]
			{
				this.Path
			}));
			base.Context.LogMessage(Res.GetString("InstallLogParameters"));
			if (base.Context.Parameters.Count == 0)
			{
				base.Context.LogMessage("   " + Res.GetString("InstallLogNone"));
			}
			IDictionaryEnumerator dictionaryEnumerator = (IDictionaryEnumerator)base.Context.Parameters.GetEnumerator();
			while (dictionaryEnumerator.MoveNext())
			{
				string text = (string)dictionaryEnumerator.Key;
				string str = (string)dictionaryEnumerator.Value;
				if (text.Equals("password", StringComparison.InvariantCultureIgnoreCase))
				{
					str = "********";
				}
				base.Context.LogMessage("   " + text + " = " + str);
			}
		}

		// Token: 0x0600003D RID: 61 RVA: 0x000034BC File Offset: 0x000016BC
		public override void Rollback(IDictionary savedState)
		{
			this.PrintStartText(Res.GetString("InstallActivityRollingBack"));
			if (!this.initialized)
			{
				this.InitializeFromAssembly();
			}
			string installStatePath = this.GetInstallStatePath(this.Path);
			FileStream fileStream = new FileStream(installStatePath, FileMode.Open, FileAccess.Read);
			XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
			xmlReaderSettings.CheckCharacters = false;
			xmlReaderSettings.CloseInput = false;
			XmlReader xmlReader = null;
			if (fileStream != null)
			{
				xmlReader = XmlReader.Create(fileStream, xmlReaderSettings);
			}
			try
			{
				if (xmlReader != null)
				{
					NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
					savedState = (Hashtable)netDataContractSerializer.ReadObject(xmlReader);
				}
			}
			finally
			{
				if (xmlReader != null)
				{
					xmlReader.Close();
				}
				if (fileStream != null)
				{
					fileStream.Close();
				}
			}
			try
			{
				base.Rollback(savedState);
			}
			finally
			{
				File.Delete(installStatePath);
			}
		}

		// Token: 0x0600003E RID: 62 RVA: 0x0000357C File Offset: 0x0000177C
		public override void Uninstall(IDictionary savedState)
		{
			this.PrintStartText(Res.GetString("InstallActivityUninstalling"));
			if (!this.initialized)
			{
				this.InitializeFromAssembly();
			}
			string installStatePath = this.GetInstallStatePath(this.Path);
			if (installStatePath != null && File.Exists(installStatePath))
			{
				FileStream fileStream = new FileStream(installStatePath, FileMode.Open, FileAccess.Read);
				XmlReaderSettings xmlReaderSettings = new XmlReaderSettings();
				xmlReaderSettings.CheckCharacters = false;
				xmlReaderSettings.CloseInput = false;
				XmlReader xmlReader = null;
				if (fileStream != null)
				{
					xmlReader = XmlReader.Create(fileStream, xmlReaderSettings);
				}
				try
				{
					if (xmlReader != null)
					{
						NetDataContractSerializer netDataContractSerializer = new NetDataContractSerializer();
						savedState = (Hashtable)netDataContractSerializer.ReadObject(xmlReader);
					}
					goto IL_C6;
				}
				catch
				{
					base.Context.LogMessage(Res.GetString("InstallSavedStateFileCorruptedWarning", new object[]
					{
						this.Path,
						installStatePath
					}));
					savedState = null;
					goto IL_C6;
				}
				finally
				{
					if (xmlReader != null)
					{
						xmlReader.Close();
					}
					if (fileStream != null)
					{
						fileStream.Close();
					}
				}
			}
			savedState = null;
			IL_C6:
			base.Uninstall(savedState);
			if (installStatePath != null && installStatePath.Length != 0)
			{
				try
				{
					File.Delete(installStatePath);
				}
				catch
				{
					throw new InvalidOperationException(Res.GetString("InstallUnableDeleteFile", new object[]
					{
						installStatePath
					}));
				}
			}
		}

		// Token: 0x040000B0 RID: 176
		private Assembly assembly;

		// Token: 0x040000B1 RID: 177
		private string[] commandLine;

		// Token: 0x040000B2 RID: 178
		private bool useNewContext;

		// Token: 0x040000B3 RID: 179
		private static bool helpPrinted;

		// Token: 0x040000B4 RID: 180
		private bool initialized;
	}
}
