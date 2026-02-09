using System;
using System.Collections;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004E1 RID: 1249
	internal class PerformanceCounterLib
	{
		// Token: 0x17000B77 RID: 2935
		// (get) Token: 0x06002F30 RID: 12080 RVA: 0x000D3C0C File Offset: 0x000D1E0C
		private static object InternalSyncObject
		{
			get
			{
				if (PerformanceCounterLib.s_InternalSyncObject == null)
				{
					object value = new object();
					Interlocked.CompareExchange(ref PerformanceCounterLib.s_InternalSyncObject, value, null);
				}
				return PerformanceCounterLib.s_InternalSyncObject;
			}
		}

		// Token: 0x06002F31 RID: 12081 RVA: 0x000D3C38 File Offset: 0x000D1E38
		internal PerformanceCounterLib(string machineName, string lcid)
		{
			this.machineName = machineName;
			this.perfLcid = lcid;
		}

		// Token: 0x17000B78 RID: 2936
		// (get) Token: 0x06002F32 RID: 12082 RVA: 0x000D3C70 File Offset: 0x000D1E70
		internal static string ComputerName
		{
			get
			{
				if (PerformanceCounterLib.computerName == null)
				{
					object internalSyncObject = PerformanceCounterLib.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (PerformanceCounterLib.computerName == null)
						{
							StringBuilder stringBuilder = new StringBuilder(256);
							SafeNativeMethods.GetComputerName(stringBuilder, new int[]
							{
								stringBuilder.Capacity
							});
							PerformanceCounterLib.computerName = stringBuilder.ToString();
						}
					}
				}
				return PerformanceCounterLib.computerName;
			}
		}

		// Token: 0x17000B79 RID: 2937
		// (get) Token: 0x06002F33 RID: 12083 RVA: 0x000D3CF0 File Offset: 0x000D1EF0
		private unsafe Hashtable CategoryTable
		{
			get
			{
				if (this.categoryTable == null)
				{
					object categoryTableLock = this.CategoryTableLock;
					lock (categoryTableLock)
					{
						if (this.categoryTable == null)
						{
							byte[] performanceData = this.GetPerformanceData("Global");
							fixed (byte* ptr = performanceData)
							{
								IntPtr intPtr = new IntPtr((void*)ptr);
								NativeMethods.PERF_DATA_BLOCK perf_DATA_BLOCK = new NativeMethods.PERF_DATA_BLOCK();
								Marshal.PtrToStructure(intPtr, perf_DATA_BLOCK);
								intPtr = (IntPtr)((long)intPtr + (long)perf_DATA_BLOCK.HeaderLength);
								int numObjectTypes = perf_DATA_BLOCK.NumObjectTypes;
								long num = (long)new IntPtr((void*)ptr) + (long)perf_DATA_BLOCK.TotalByteLength;
								Hashtable hashtable = new Hashtable(numObjectTypes, StringComparer.OrdinalIgnoreCase);
								int num2 = 0;
								while (num2 < numObjectTypes && (long)intPtr < num)
								{
									NativeMethods.PERF_OBJECT_TYPE perf_OBJECT_TYPE = new NativeMethods.PERF_OBJECT_TYPE();
									Marshal.PtrToStructure(intPtr, perf_OBJECT_TYPE);
									CategoryEntry categoryEntry = new CategoryEntry(perf_OBJECT_TYPE);
									IntPtr intPtr2 = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.TotalByteLength);
									intPtr = (IntPtr)((long)intPtr + (long)perf_OBJECT_TYPE.HeaderLength);
									int num3 = 0;
									int num4 = -1;
									for (int i = 0; i < categoryEntry.CounterIndexes.Length; i++)
									{
										NativeMethods.PERF_COUNTER_DEFINITION perf_COUNTER_DEFINITION = new NativeMethods.PERF_COUNTER_DEFINITION();
										Marshal.PtrToStructure(intPtr, perf_COUNTER_DEFINITION);
										if (perf_COUNTER_DEFINITION.CounterNameTitleIndex != num4)
										{
											categoryEntry.CounterIndexes[num3] = perf_COUNTER_DEFINITION.CounterNameTitleIndex;
											categoryEntry.HelpIndexes[num3] = perf_COUNTER_DEFINITION.CounterHelpTitleIndex;
											num4 = perf_COUNTER_DEFINITION.CounterNameTitleIndex;
											num3++;
										}
										intPtr = (IntPtr)((long)intPtr + (long)perf_COUNTER_DEFINITION.ByteLength);
									}
									if (num3 < categoryEntry.CounterIndexes.Length)
									{
										int[] array = new int[num3];
										int[] array2 = new int[num3];
										Array.Copy(categoryEntry.CounterIndexes, array, num3);
										Array.Copy(categoryEntry.HelpIndexes, array2, num3);
										categoryEntry.CounterIndexes = array;
										categoryEntry.HelpIndexes = array2;
									}
									string text = (string)this.NameTable[categoryEntry.NameIndex];
									if (text != null)
									{
										hashtable[text] = categoryEntry;
									}
									intPtr = intPtr2;
									num2++;
								}
								this.categoryTable = hashtable;
							}
						}
					}
				}
				return this.categoryTable;
			}
		}

		// Token: 0x17000B7A RID: 2938
		// (get) Token: 0x06002F34 RID: 12084 RVA: 0x000D3F50 File Offset: 0x000D2150
		internal Hashtable HelpTable
		{
			get
			{
				if (this.helpTable == null)
				{
					object helpTableLock = this.HelpTableLock;
					lock (helpTableLock)
					{
						if (this.helpTable == null)
						{
							this.helpTable = this.GetStringTable(true);
						}
					}
				}
				return this.helpTable;
			}
		}

		// Token: 0x17000B7B RID: 2939
		// (get) Token: 0x06002F35 RID: 12085 RVA: 0x000D3FB0 File Offset: 0x000D21B0
		private static string IniFilePath
		{
			get
			{
				if (PerformanceCounterLib.iniFilePath == null)
				{
					object internalSyncObject = PerformanceCounterLib.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (PerformanceCounterLib.iniFilePath == null)
						{
							EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);
							environmentPermission.Assert();
							try
							{
								PerformanceCounterLib.iniFilePath = Path.GetTempFileName();
							}
							finally
							{
								CodeAccessPermission.RevertAssert();
							}
						}
					}
				}
				return PerformanceCounterLib.iniFilePath;
			}
		}

		// Token: 0x17000B7C RID: 2940
		// (get) Token: 0x06002F36 RID: 12086 RVA: 0x000D4030 File Offset: 0x000D2230
		internal Hashtable NameTable
		{
			get
			{
				if (this.nameTable == null)
				{
					object nameTableLock = this.NameTableLock;
					lock (nameTableLock)
					{
						if (this.nameTable == null)
						{
							this.nameTable = this.GetStringTable(false);
						}
					}
				}
				return this.nameTable;
			}
		}

		// Token: 0x17000B7D RID: 2941
		// (get) Token: 0x06002F37 RID: 12087 RVA: 0x000D4090 File Offset: 0x000D2290
		private static string SymbolFilePath
		{
			get
			{
				if (PerformanceCounterLib.symbolFilePath == null)
				{
					object internalSyncObject = PerformanceCounterLib.InternalSyncObject;
					lock (internalSyncObject)
					{
						if (PerformanceCounterLib.symbolFilePath == null)
						{
							EnvironmentPermission environmentPermission = new EnvironmentPermission(PermissionState.Unrestricted);
							environmentPermission.Assert();
							string tempPath = Path.GetTempPath();
							CodeAccessPermission.RevertAssert();
							PermissionSet permissionSet = new PermissionSet(PermissionState.None);
							permissionSet.AddPermission(new EnvironmentPermission(PermissionState.Unrestricted));
							permissionSet.AddPermission(new FileIOPermission(FileIOPermissionAccess.Write, tempPath));
							permissionSet.Assert();
							try
							{
								PerformanceCounterLib.symbolFilePath = Path.GetTempFileName();
							}
							finally
							{
								PermissionSet.RevertAssert();
							}
						}
					}
				}
				return PerformanceCounterLib.symbolFilePath;
			}
		}

		// Token: 0x06002F38 RID: 12088 RVA: 0x000D4148 File Offset: 0x000D2348
		internal static bool CategoryExists(string machine, string category)
		{
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			if (performanceCounterLib.CategoryExists(category))
			{
				return true;
			}
			if (CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					if (performanceCounterLib.CategoryExists(category))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002F39 RID: 12089 RVA: 0x000D41AC File Offset: 0x000D23AC
		internal bool CategoryExists(string category)
		{
			return this.CategoryTable.ContainsKey(category);
		}

		// Token: 0x06002F3A RID: 12090 RVA: 0x000D41BC File Offset: 0x000D23BC
		internal static void CloseAllLibraries()
		{
			if (PerformanceCounterLib.libraryTable != null)
			{
				foreach (object obj in PerformanceCounterLib.libraryTable.Values)
				{
					PerformanceCounterLib performanceCounterLib = (PerformanceCounterLib)obj;
					performanceCounterLib.Close();
				}
				PerformanceCounterLib.libraryTable = null;
			}
		}

		// Token: 0x06002F3B RID: 12091 RVA: 0x000D422C File Offset: 0x000D242C
		internal static void CloseAllTables()
		{
			if (PerformanceCounterLib.libraryTable != null)
			{
				foreach (object obj in PerformanceCounterLib.libraryTable.Values)
				{
					PerformanceCounterLib performanceCounterLib = (PerformanceCounterLib)obj;
					performanceCounterLib.CloseTables();
				}
			}
		}

		// Token: 0x06002F3C RID: 12092 RVA: 0x000D4294 File Offset: 0x000D2494
		internal void CloseTables()
		{
			this.nameTable = null;
			this.helpTable = null;
			this.categoryTable = null;
			this.customCategoryTable = null;
		}

		// Token: 0x06002F3D RID: 12093 RVA: 0x000D42B2 File Offset: 0x000D24B2
		internal void Close()
		{
			if (this.performanceMonitor != null)
			{
				this.performanceMonitor.Close();
				this.performanceMonitor = null;
			}
			this.CloseTables();
		}

		// Token: 0x06002F3E RID: 12094 RVA: 0x000D42D4 File Offset: 0x000D24D4
		internal static bool CounterExists(string machine, string category, string counter)
		{
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			bool flag = false;
			bool flag2 = performanceCounterLib.CounterExists(category, counter, ref flag);
			if (!flag && CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					flag2 = performanceCounterLib.CounterExists(category, counter, ref flag);
					if (flag2)
					{
						break;
					}
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(SR.GetString("MissingCategory"));
			}
			return flag2;
		}

		// Token: 0x06002F3F RID: 12095 RVA: 0x000D4354 File Offset: 0x000D2554
		private bool CounterExists(string category, string counter, ref bool categoryExists)
		{
			categoryExists = false;
			if (!this.CategoryTable.ContainsKey(category))
			{
				return false;
			}
			categoryExists = true;
			CategoryEntry categoryEntry = (CategoryEntry)this.CategoryTable[category];
			for (int i = 0; i < categoryEntry.CounterIndexes.Length; i++)
			{
				int num = categoryEntry.CounterIndexes[i];
				string text = (string)this.NameTable[num];
				if (text == null)
				{
					text = string.Empty;
				}
				if (string.Compare(text, counter, StringComparison.OrdinalIgnoreCase) == 0)
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x06002F40 RID: 12096 RVA: 0x000D43D4 File Offset: 0x000D25D4
		private static void CreateIniFile(string categoryName, string categoryHelp, CounterCreationDataCollection creationData, string[] languageIds)
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			try
			{
				StreamWriter streamWriter = new StreamWriter(PerformanceCounterLib.IniFilePath, false, Encoding.Unicode);
				try
				{
					streamWriter.WriteLine("");
					streamWriter.WriteLine("[info]");
					streamWriter.Write("drivername");
					streamWriter.Write("=");
					streamWriter.WriteLine(categoryName);
					streamWriter.Write("symbolfile");
					streamWriter.Write("=");
					streamWriter.WriteLine(Path.GetFileName(PerformanceCounterLib.SymbolFilePath));
					streamWriter.WriteLine("");
					streamWriter.WriteLine("[languages]");
					foreach (string value in languageIds)
					{
						streamWriter.Write(value);
						streamWriter.Write("=");
						streamWriter.Write("language");
						streamWriter.WriteLine(value);
					}
					streamWriter.WriteLine("");
					streamWriter.WriteLine("[objects]");
					foreach (string value2 in languageIds)
					{
						streamWriter.Write("OBJECT_");
						streamWriter.Write("1_");
						streamWriter.Write(value2);
						streamWriter.Write("_NAME");
						streamWriter.Write("=");
						streamWriter.WriteLine(categoryName);
					}
					streamWriter.WriteLine("");
					streamWriter.WriteLine("[text]");
					foreach (string value3 in languageIds)
					{
						streamWriter.Write("OBJECT_");
						streamWriter.Write("1_");
						streamWriter.Write(value3);
						streamWriter.Write("_NAME");
						streamWriter.Write("=");
						streamWriter.WriteLine(categoryName);
						streamWriter.Write("OBJECT_");
						streamWriter.Write("1_");
						streamWriter.Write(value3);
						streamWriter.Write("_HELP");
						streamWriter.Write("=");
						if (categoryHelp == null || categoryHelp == string.Empty)
						{
							streamWriter.WriteLine(SR.GetString("HelpNotAvailable"));
						}
						else
						{
							streamWriter.WriteLine(categoryHelp);
						}
						int num = 0;
						foreach (object obj in creationData)
						{
							CounterCreationData counterCreationData = (CounterCreationData)obj;
							num++;
							streamWriter.WriteLine("");
							streamWriter.Write("DEVICE_COUNTER_");
							streamWriter.Write(num.ToString(CultureInfo.InvariantCulture));
							streamWriter.Write("_");
							streamWriter.Write(value3);
							streamWriter.Write("_NAME");
							streamWriter.Write("=");
							streamWriter.WriteLine(counterCreationData.CounterName);
							streamWriter.Write("DEVICE_COUNTER_");
							streamWriter.Write(num.ToString(CultureInfo.InvariantCulture));
							streamWriter.Write("_");
							streamWriter.Write(value3);
							streamWriter.Write("_HELP");
							streamWriter.Write("=");
							streamWriter.WriteLine(counterCreationData.CounterHelp);
						}
					}
					streamWriter.WriteLine("");
				}
				finally
				{
					streamWriter.Close();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06002F41 RID: 12097 RVA: 0x000D4748 File Offset: 0x000D2948
		private static void CreateRegistryEntry(string categoryName, PerformanceCounterCategoryType categoryType, CounterCreationDataCollection creationData, ref bool iniRegistered)
		{
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			RegistryKey registryKey3 = null;
			RegistryPermission registryPermission = new RegistryPermission(PermissionState.Unrestricted);
			registryPermission.Assert();
			try
			{
				registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", true);
				registryKey2 = registryKey.OpenSubKey(categoryName + "\\Performance", true);
				if (registryKey2 == null)
				{
					registryKey2 = registryKey.CreateSubKey(categoryName + "\\Performance");
				}
				registryKey2.SetValue("Open", "OpenPerformanceData");
				registryKey2.SetValue("Collect", "CollectPerformanceData");
				registryKey2.SetValue("Close", "ClosePerformanceData");
				registryKey2.SetValue("Library", "netfxperf.dll");
				registryKey2.SetValue("IsMultiInstance", (int)categoryType, RegistryValueKind.DWord);
				registryKey2.SetValue("CategoryOptions", 3, RegistryValueKind.DWord);
				string[] array = new string[creationData.Count];
				string[] array2 = new string[creationData.Count];
				for (int i = 0; i < creationData.Count; i++)
				{
					array[i] = creationData[i].CounterName;
					array2[i] = ((int)creationData[i].CounterType).ToString(CultureInfo.InvariantCulture);
				}
				registryKey3 = registryKey.OpenSubKey(categoryName + "\\Linkage", true);
				if (registryKey3 == null)
				{
					registryKey3 = registryKey.CreateSubKey(categoryName + "\\Linkage");
				}
				registryKey3.SetValue("Export", new string[]
				{
					categoryName
				});
				registryKey2.SetValue("Counter Types", array2);
				registryKey2.SetValue("Counter Names", array);
				object value = registryKey2.GetValue("First Counter");
				if (value != null)
				{
					iniRegistered = true;
				}
				else
				{
					iniRegistered = false;
				}
			}
			finally
			{
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
				if (registryKey3 != null)
				{
					registryKey3.Close();
				}
				if (registryKey != null)
				{
					registryKey.Close();
				}
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06002F42 RID: 12098 RVA: 0x000D4918 File Offset: 0x000D2B18
		private static void CreateSymbolFile(CounterCreationDataCollection creationData)
		{
			FileIOPermission fileIOPermission = new FileIOPermission(PermissionState.Unrestricted);
			fileIOPermission.Assert();
			try
			{
				StreamWriter streamWriter = new StreamWriter(PerformanceCounterLib.SymbolFilePath);
				try
				{
					streamWriter.Write("#define");
					streamWriter.Write(" ");
					streamWriter.Write("OBJECT_");
					streamWriter.WriteLine("1 0;");
					for (int i = 1; i <= creationData.Count; i++)
					{
						streamWriter.Write("#define");
						streamWriter.Write(" ");
						streamWriter.Write("DEVICE_COUNTER_");
						streamWriter.Write(i.ToString(CultureInfo.InvariantCulture));
						streamWriter.Write(" ");
						streamWriter.Write((i * 2).ToString(CultureInfo.InvariantCulture));
						streamWriter.WriteLine(";");
					}
					streamWriter.WriteLine("");
				}
				finally
				{
					streamWriter.Close();
				}
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06002F43 RID: 12099 RVA: 0x000D4A10 File Offset: 0x000D2C10
		private static void DeleteRegistryEntry(string categoryName)
		{
			RegistryKey registryKey = null;
			RegistryPermission registryPermission = new RegistryPermission(PermissionState.Unrestricted);
			registryPermission.Assert();
			try
			{
				registryKey = Registry.LocalMachine.OpenSubKey("SYSTEM\\CurrentControlSet\\Services", true);
				bool flag = false;
				using (RegistryKey registryKey2 = registryKey.OpenSubKey(categoryName, true))
				{
					if (registryKey2 != null)
					{
						if (registryKey2.GetValueNames().Length == 0)
						{
							flag = true;
						}
						else
						{
							registryKey2.DeleteSubKeyTree("Linkage");
							registryKey2.DeleteSubKeyTree("Performance");
						}
					}
				}
				if (flag)
				{
					registryKey.DeleteSubKeyTree(categoryName);
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
				CodeAccessPermission.RevertAssert();
			}
		}

		// Token: 0x06002F44 RID: 12100 RVA: 0x000D4AB4 File Offset: 0x000D2CB4
		private static void DeleteTemporaryFiles()
		{
			try
			{
				File.Delete(PerformanceCounterLib.IniFilePath);
			}
			catch
			{
			}
			try
			{
				File.Delete(PerformanceCounterLib.SymbolFilePath);
			}
			catch
			{
			}
		}

		// Token: 0x06002F45 RID: 12101 RVA: 0x000D4AFC File Offset: 0x000D2CFC
		internal bool FindCustomCategory(string category, out PerformanceCounterCategoryType categoryType)
		{
			RegistryKey registryKey = null;
			RegistryKey registryKey2 = null;
			categoryType = PerformanceCounterCategoryType.Unknown;
			if (this.customCategoryTable == null)
			{
				Interlocked.CompareExchange<Hashtable>(ref this.customCategoryTable, new Hashtable(StringComparer.OrdinalIgnoreCase), null);
			}
			if (this.customCategoryTable.ContainsKey(category))
			{
				categoryType = (PerformanceCounterCategoryType)this.customCategoryTable[category];
				return true;
			}
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new RegistryPermission(PermissionState.Unrestricted));
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Assert();
			try
			{
				string name = "SYSTEM\\CurrentControlSet\\Services\\" + category + "\\Performance";
				if (this.machineName == "." || string.Compare(this.machineName, PerformanceCounterLib.ComputerName, StringComparison.OrdinalIgnoreCase) == 0)
				{
					registryKey = Registry.LocalMachine.OpenSubKey(name);
				}
				else
				{
					registryKey2 = RegistryKey.OpenRemoteBaseKey(RegistryHive.LocalMachine, "\\\\" + this.machineName);
					if (registryKey2 != null)
					{
						try
						{
							registryKey = registryKey2.OpenSubKey(name);
						}
						catch (SecurityException)
						{
							categoryType = PerformanceCounterCategoryType.Unknown;
							this.customCategoryTable[category] = categoryType;
							return false;
						}
					}
				}
				if (registryKey != null)
				{
					object value = registryKey.GetValue("Library", null, RegistryValueOptions.DoNotExpandEnvironmentNames);
					if (value != null && value is string && (string.Compare((string)value, "netfxperf.dll", StringComparison.OrdinalIgnoreCase) == 0 || ((string)value).EndsWith("\\netfxperf.dll", StringComparison.OrdinalIgnoreCase)))
					{
						object value2 = registryKey.GetValue("IsMultiInstance");
						if (value2 != null)
						{
							categoryType = (PerformanceCounterCategoryType)value2;
							if (categoryType < PerformanceCounterCategoryType.Unknown || categoryType > PerformanceCounterCategoryType.MultiInstance)
							{
								categoryType = PerformanceCounterCategoryType.Unknown;
							}
						}
						else
						{
							categoryType = PerformanceCounterCategoryType.Unknown;
						}
						object value3 = registryKey.GetValue("First Counter");
						if (value3 != null)
						{
							int num = (int)value3;
							this.customCategoryTable[category] = categoryType;
							return true;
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
				if (registryKey2 != null)
				{
					registryKey2.Close();
				}
				PermissionSet.RevertAssert();
			}
			return false;
		}

		// Token: 0x06002F46 RID: 12102 RVA: 0x000D4D04 File Offset: 0x000D2F04
		internal static string[] GetCategories(string machineName)
		{
			PerformanceCounterLib performanceCounterLib;
			for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
			{
				performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machineName, cultureInfo);
				string[] categories = performanceCounterLib.GetCategories();
				if (categories.Length != 0)
				{
					return categories;
				}
			}
			performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machineName, new CultureInfo(9));
			return performanceCounterLib.GetCategories();
		}

		// Token: 0x06002F47 RID: 12103 RVA: 0x000D4D54 File Offset: 0x000D2F54
		internal string[] GetCategories()
		{
			ICollection keys = this.CategoryTable.Keys;
			string[] array = new string[keys.Count];
			keys.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06002F48 RID: 12104 RVA: 0x000D4D84 File Offset: 0x000D2F84
		internal static string GetCategoryHelp(string machine, string category)
		{
			PerformanceCounterLib performanceCounterLib;
			string categoryHelp;
			if (CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					categoryHelp = performanceCounterLib.GetCategoryHelp(category);
					if (categoryHelp != null)
					{
						return categoryHelp;
					}
				}
			}
			performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			categoryHelp = performanceCounterLib.GetCategoryHelp(category);
			if (categoryHelp == null)
			{
				throw new InvalidOperationException(SR.GetString("MissingCategory"));
			}
			return categoryHelp;
		}

		// Token: 0x06002F49 RID: 12105 RVA: 0x000D4DFC File Offset: 0x000D2FFC
		private string GetCategoryHelp(string category)
		{
			CategoryEntry categoryEntry = (CategoryEntry)this.CategoryTable[category];
			if (categoryEntry == null)
			{
				return null;
			}
			return (string)this.HelpTable[categoryEntry.HelpIndex];
		}

		// Token: 0x06002F4A RID: 12106 RVA: 0x000D4E3C File Offset: 0x000D303C
		internal static CategorySample GetCategorySample(string machine, string category)
		{
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			CategorySample categorySample = performanceCounterLib.GetCategorySample(category);
			if (categorySample == null && CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					categorySample = performanceCounterLib.GetCategorySample(category);
					if (categorySample != null)
					{
						return categorySample;
					}
				}
			}
			if (categorySample == null)
			{
				throw new InvalidOperationException(SR.GetString("MissingCategory"));
			}
			return categorySample;
		}

		// Token: 0x06002F4B RID: 12107 RVA: 0x000D4EB8 File Offset: 0x000D30B8
		private CategorySample GetCategorySample(string category)
		{
			CategoryEntry categoryEntry = (CategoryEntry)this.CategoryTable[category];
			if (categoryEntry == null)
			{
				return null;
			}
			byte[] performanceData = this.GetPerformanceData(categoryEntry.NameIndex.ToString(CultureInfo.InvariantCulture));
			if (performanceData == null)
			{
				throw new InvalidOperationException(SR.GetString("CantReadCategory", new object[]
				{
					category
				}));
			}
			return new CategorySample(performanceData, categoryEntry, this);
		}

		// Token: 0x06002F4C RID: 12108 RVA: 0x000D4F1C File Offset: 0x000D311C
		internal static string[] GetCounters(string machine, string category)
		{
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			bool flag = false;
			string[] counters = performanceCounterLib.GetCounters(category, ref flag);
			if (!flag && CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					counters = performanceCounterLib.GetCounters(category, ref flag);
					if (flag)
					{
						return counters;
					}
				}
			}
			if (!flag)
			{
				throw new InvalidOperationException(SR.GetString("MissingCategory"));
			}
			return counters;
		}

		// Token: 0x06002F4D RID: 12109 RVA: 0x000D4F9C File Offset: 0x000D319C
		private string[] GetCounters(string category, ref bool categoryExists)
		{
			categoryExists = false;
			CategoryEntry categoryEntry = (CategoryEntry)this.CategoryTable[category];
			if (categoryEntry == null)
			{
				return null;
			}
			categoryExists = true;
			int num = 0;
			string[] array = new string[categoryEntry.CounterIndexes.Length];
			for (int i = 0; i < array.Length; i++)
			{
				int num2 = categoryEntry.CounterIndexes[i];
				string text = (string)this.NameTable[num2];
				if (text != null && text != string.Empty)
				{
					array[num] = text;
					num++;
				}
			}
			if (num < array.Length)
			{
				string[] array2 = new string[num];
				Array.Copy(array, array2, num);
				array = array2;
			}
			return array;
		}

		// Token: 0x06002F4E RID: 12110 RVA: 0x000D5040 File Offset: 0x000D3240
		internal static string GetCounterHelp(string machine, string category, string counter)
		{
			bool flag = false;
			PerformanceCounterLib performanceCounterLib;
			string counterHelp;
			if (CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					counterHelp = performanceCounterLib.GetCounterHelp(category, counter, ref flag);
					if (flag)
					{
						return counterHelp;
					}
				}
			}
			performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			counterHelp = performanceCounterLib.GetCounterHelp(category, counter, ref flag);
			if (!flag)
			{
				throw new InvalidOperationException(SR.GetString("MissingCategoryDetail", new object[]
				{
					category
				}));
			}
			return counterHelp;
		}

		// Token: 0x06002F4F RID: 12111 RVA: 0x000D50C8 File Offset: 0x000D32C8
		private string GetCounterHelp(string category, string counter, ref bool categoryExists)
		{
			categoryExists = false;
			CategoryEntry categoryEntry = (CategoryEntry)this.CategoryTable[category];
			if (categoryEntry == null)
			{
				return null;
			}
			categoryExists = true;
			int num = -1;
			for (int i = 0; i < categoryEntry.CounterIndexes.Length; i++)
			{
				int num2 = categoryEntry.CounterIndexes[i];
				string text = (string)this.NameTable[num2];
				if (text == null)
				{
					text = string.Empty;
				}
				if (string.Compare(text, counter, StringComparison.OrdinalIgnoreCase) == 0)
				{
					num = categoryEntry.HelpIndexes[i];
					break;
				}
			}
			if (num == -1)
			{
				throw new InvalidOperationException(SR.GetString("MissingCounter", new object[]
				{
					counter
				}));
			}
			string text2 = (string)this.HelpTable[num];
			if (text2 == null)
			{
				return string.Empty;
			}
			return text2;
		}

		// Token: 0x06002F50 RID: 12112 RVA: 0x000D518A File Offset: 0x000D338A
		internal string GetCounterName(int index)
		{
			if (this.NameTable.ContainsKey(index))
			{
				return (string)this.NameTable[index];
			}
			return "";
		}

		// Token: 0x06002F51 RID: 12113 RVA: 0x000D51BC File Offset: 0x000D33BC
		private static string[] GetLanguageIds()
		{
			RegistryKey registryKey = null;
			string[] result = new string[0];
			new RegistryPermission(PermissionState.Unrestricted).Assert();
			try
			{
				registryKey = Registry.LocalMachine.OpenSubKey("SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Perflib");
				if (registryKey != null)
				{
					result = registryKey.GetSubKeyNames();
				}
			}
			finally
			{
				if (registryKey != null)
				{
					registryKey.Close();
				}
				CodeAccessPermission.RevertAssert();
			}
			return result;
		}

		// Token: 0x06002F52 RID: 12114 RVA: 0x000D521C File Offset: 0x000D341C
		internal static PerformanceCounterLib GetPerformanceCounterLib(string machineName, CultureInfo culture)
		{
			SharedUtils.CheckEnvironment();
			string text = culture.LCID.ToString("X3", CultureInfo.InvariantCulture);
			if (machineName.CompareTo(".") == 0)
			{
				machineName = PerformanceCounterLib.ComputerName.ToLower(CultureInfo.InvariantCulture);
			}
			else
			{
				machineName = machineName.ToLower(CultureInfo.InvariantCulture);
			}
			if (PerformanceCounterLib.libraryTable == null)
			{
				object internalSyncObject = PerformanceCounterLib.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (PerformanceCounterLib.libraryTable == null)
					{
						PerformanceCounterLib.libraryTable = new Hashtable();
					}
				}
			}
			string key = machineName + ":" + text;
			if (PerformanceCounterLib.libraryTable.Contains(key))
			{
				return (PerformanceCounterLib)PerformanceCounterLib.libraryTable[key];
			}
			PerformanceCounterLib performanceCounterLib = new PerformanceCounterLib(machineName, text);
			PerformanceCounterLib.libraryTable[key] = performanceCounterLib;
			return performanceCounterLib;
		}

		// Token: 0x06002F53 RID: 12115 RVA: 0x000D530C File Offset: 0x000D350C
		internal byte[] GetPerformanceData(string item)
		{
			if (this.performanceMonitor == null)
			{
				object internalSyncObject = PerformanceCounterLib.InternalSyncObject;
				lock (internalSyncObject)
				{
					if (this.performanceMonitor == null)
					{
						this.performanceMonitor = new PerformanceMonitor(this.machineName);
					}
				}
			}
			return this.performanceMonitor.GetData(item);
		}

		// Token: 0x06002F54 RID: 12116 RVA: 0x000D5374 File Offset: 0x000D3574
		private Hashtable GetStringTable(bool isHelp)
		{
			PermissionSet permissionSet = new PermissionSet(PermissionState.None);
			permissionSet.AddPermission(new RegistryPermission(PermissionState.Unrestricted));
			permissionSet.AddPermission(new SecurityPermission(SecurityPermissionFlag.UnmanagedCode));
			permissionSet.Assert();
			RegistryKey registryKey;
			if (string.Compare(this.machineName, PerformanceCounterLib.ComputerName, StringComparison.OrdinalIgnoreCase) == 0)
			{
				registryKey = Registry.PerformanceData;
			}
			else
			{
				registryKey = RegistryKey.OpenRemoteBaseKey(RegistryHive.PerformanceData, this.machineName);
			}
			Hashtable hashtable;
			try
			{
				string[] array = null;
				int i = 14;
				int num = 0;
				while (i > 0)
				{
					try
					{
						if (!isHelp)
						{
							array = (string[])registryKey.GetValue("Counter " + this.perfLcid);
						}
						else
						{
							array = (string[])registryKey.GetValue("Explain " + this.perfLcid);
						}
						if (array != null && array.Length != 0)
						{
							break;
						}
						i--;
						if (num == 0)
						{
							num = 10;
						}
						else
						{
							Thread.Sleep(num);
							num *= 2;
						}
					}
					catch (IOException)
					{
						array = null;
						break;
					}
					catch (InvalidCastException)
					{
						array = null;
						break;
					}
				}
				if (array == null)
				{
					hashtable = new Hashtable();
				}
				else
				{
					hashtable = new Hashtable(array.Length / 2);
					int j = 0;
					while (j < array.Length / 2)
					{
						string text = array[j * 2 + 1];
						if (text == null)
						{
							text = string.Empty;
						}
						int num2;
						if (!int.TryParse(array[j * 2], NumberStyles.Integer, CultureInfo.InvariantCulture, out num2))
						{
							if (isHelp)
							{
								throw new InvalidOperationException(SR.GetString("CategoryHelpCorrupt", new object[]
								{
									array[j * 2]
								}));
							}
							throw new InvalidOperationException(SR.GetString("CounterNameCorrupt", new object[]
							{
								array[j * 2]
							}));
						}
						else
						{
							hashtable[num2] = text;
							j++;
						}
					}
				}
			}
			finally
			{
				registryKey.Close();
			}
			return hashtable;
		}

		// Token: 0x06002F55 RID: 12117 RVA: 0x000D555C File Offset: 0x000D375C
		internal static bool IsCustomCategory(string machine, string category)
		{
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			if (performanceCounterLib.IsCustomCategory(category))
			{
				return true;
			}
			if (CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					if (performanceCounterLib.IsCustomCategory(category))
					{
						return true;
					}
				}
			}
			return false;
		}

		// Token: 0x06002F56 RID: 12118 RVA: 0x000D55C0 File Offset: 0x000D37C0
		internal static bool IsBaseCounter(int type)
		{
			return type == 1073939458 || type == 1107494144 || type == 1073939459 || type == 1073939712 || type == 1073939457;
		}

		// Token: 0x06002F57 RID: 12119 RVA: 0x000D55EC File Offset: 0x000D37EC
		private bool IsCustomCategory(string category)
		{
			PerformanceCounterCategoryType performanceCounterCategoryType;
			return this.FindCustomCategory(category, out performanceCounterCategoryType);
		}

		// Token: 0x06002F58 RID: 12120 RVA: 0x000D5604 File Offset: 0x000D3804
		internal static PerformanceCounterCategoryType GetCategoryType(string machine, string category)
		{
			PerformanceCounterCategoryType result = PerformanceCounterCategoryType.Unknown;
			PerformanceCounterLib performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, new CultureInfo(9));
			if (!performanceCounterLib.FindCustomCategory(category, out result) && CultureInfo.CurrentCulture.Parent.LCID != 9)
			{
				for (CultureInfo cultureInfo = CultureInfo.CurrentCulture; cultureInfo != CultureInfo.InvariantCulture; cultureInfo = cultureInfo.Parent)
				{
					performanceCounterLib = PerformanceCounterLib.GetPerformanceCounterLib(machine, cultureInfo);
					if (performanceCounterLib.FindCustomCategory(category, out result))
					{
						return result;
					}
				}
			}
			return result;
		}

		// Token: 0x06002F59 RID: 12121 RVA: 0x000D566C File Offset: 0x000D386C
		internal static void RegisterCategory(string categoryName, PerformanceCounterCategoryType categoryType, string categoryHelp, CounterCreationDataCollection creationData)
		{
			try
			{
				bool flag = false;
				PerformanceCounterLib.CreateRegistryEntry(categoryName, categoryType, creationData, ref flag);
				if (!flag)
				{
					string[] languageIds = PerformanceCounterLib.GetLanguageIds();
					PerformanceCounterLib.CreateIniFile(categoryName, categoryHelp, creationData, languageIds);
					PerformanceCounterLib.CreateSymbolFile(creationData);
					PerformanceCounterLib.RegisterFiles(PerformanceCounterLib.IniFilePath, false);
				}
				PerformanceCounterLib.CloseAllTables();
				PerformanceCounterLib.CloseAllLibraries();
			}
			finally
			{
				PerformanceCounterLib.DeleteTemporaryFiles();
			}
		}

		// Token: 0x06002F5A RID: 12122 RVA: 0x000D56CC File Offset: 0x000D38CC
		private static void RegisterFiles(string arg0, bool unregister)
		{
			ProcessStartInfo processStartInfo = new ProcessStartInfo();
			processStartInfo.UseShellExecute = false;
			processStartInfo.CreateNoWindow = true;
			processStartInfo.ErrorDialog = false;
			processStartInfo.WindowStyle = ProcessWindowStyle.Hidden;
			processStartInfo.WorkingDirectory = Environment.SystemDirectory;
			if (unregister)
			{
				processStartInfo.FileName = Environment.SystemDirectory + "\\unlodctr.exe";
			}
			else
			{
				processStartInfo.FileName = Environment.SystemDirectory + "\\lodctr.exe";
			}
			int num = 0;
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
			try
			{
				processStartInfo.Arguments = "\"" + arg0 + "\"";
				Process process = Process.Start(processStartInfo);
				process.WaitForExit();
				num = process.ExitCode;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (num == 5)
			{
				throw new UnauthorizedAccessException(SR.GetString("CantChangeCategoryRegistration", new object[]
				{
					arg0
				}));
			}
			if (unregister && num == 2)
			{
				num = 0;
			}
			if (num != 0)
			{
				throw SharedUtils.CreateSafeWin32Exception(num);
			}
		}

		// Token: 0x06002F5B RID: 12123 RVA: 0x000D57B8 File Offset: 0x000D39B8
		internal static void UnregisterCategory(string categoryName)
		{
			PerformanceCounterLib.RegisterFiles(categoryName, true);
			PerformanceCounterLib.DeleteRegistryEntry(categoryName);
			PerformanceCounterLib.CloseAllTables();
			PerformanceCounterLib.CloseAllLibraries();
		}

		// Token: 0x040027A6 RID: 10150
		internal const string PerfShimName = "netfxperf.dll";

		// Token: 0x040027A7 RID: 10151
		private const string PerfShimFullNameSuffix = "\\netfxperf.dll";

		// Token: 0x040027A8 RID: 10152
		private const string PerfShimPathExp = "%systemroot%\\system32\\netfxperf.dll";

		// Token: 0x040027A9 RID: 10153
		internal const string OpenEntryPoint = "OpenPerformanceData";

		// Token: 0x040027AA RID: 10154
		internal const string CollectEntryPoint = "CollectPerformanceData";

		// Token: 0x040027AB RID: 10155
		internal const string CloseEntryPoint = "ClosePerformanceData";

		// Token: 0x040027AC RID: 10156
		internal const string SingleInstanceName = "systemdiagnosticsperfcounterlibsingleinstance";

		// Token: 0x040027AD RID: 10157
		private const string PerflibPath = "SOFTWARE\\Microsoft\\Windows NT\\CurrentVersion\\Perflib";

		// Token: 0x040027AE RID: 10158
		internal const string ServicePath = "SYSTEM\\CurrentControlSet\\Services";

		// Token: 0x040027AF RID: 10159
		private const string categorySymbolPrefix = "OBJECT_";

		// Token: 0x040027B0 RID: 10160
		private const string conterSymbolPrefix = "DEVICE_COUNTER_";

		// Token: 0x040027B1 RID: 10161
		private const string helpSufix = "_HELP";

		// Token: 0x040027B2 RID: 10162
		private const string nameSufix = "_NAME";

		// Token: 0x040027B3 RID: 10163
		private const string textDefinition = "[text]";

		// Token: 0x040027B4 RID: 10164
		private const string infoDefinition = "[info]";

		// Token: 0x040027B5 RID: 10165
		private const string languageDefinition = "[languages]";

		// Token: 0x040027B6 RID: 10166
		private const string objectDefinition = "[objects]";

		// Token: 0x040027B7 RID: 10167
		private const string driverNameKeyword = "drivername";

		// Token: 0x040027B8 RID: 10168
		private const string symbolFileKeyword = "symbolfile";

		// Token: 0x040027B9 RID: 10169
		private const string defineKeyword = "#define";

		// Token: 0x040027BA RID: 10170
		private const string languageKeyword = "language";

		// Token: 0x040027BB RID: 10171
		private const string DllName = "netfxperf.dll";

		// Token: 0x040027BC RID: 10172
		private const int EnglishLCID = 9;

		// Token: 0x040027BD RID: 10173
		private static volatile string computerName;

		// Token: 0x040027BE RID: 10174
		private static volatile string iniFilePath;

		// Token: 0x040027BF RID: 10175
		private static volatile string symbolFilePath;

		// Token: 0x040027C0 RID: 10176
		private PerformanceMonitor performanceMonitor;

		// Token: 0x040027C1 RID: 10177
		private string machineName;

		// Token: 0x040027C2 RID: 10178
		private string perfLcid;

		// Token: 0x040027C3 RID: 10179
		private Hashtable customCategoryTable;

		// Token: 0x040027C4 RID: 10180
		private static volatile Hashtable libraryTable;

		// Token: 0x040027C5 RID: 10181
		private Hashtable categoryTable;

		// Token: 0x040027C6 RID: 10182
		private Hashtable nameTable;

		// Token: 0x040027C7 RID: 10183
		private Hashtable helpTable;

		// Token: 0x040027C8 RID: 10184
		private readonly object CategoryTableLock = new object();

		// Token: 0x040027C9 RID: 10185
		private readonly object NameTableLock = new object();

		// Token: 0x040027CA RID: 10186
		private readonly object HelpTableLock = new object();

		// Token: 0x040027CB RID: 10187
		private static object s_InternalSyncObject;
	}
}
