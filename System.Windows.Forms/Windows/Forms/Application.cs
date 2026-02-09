using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Deployment.Application;
using System.Deployment.Internal.Isolation;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.ConstrainedExecution;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Windows.Forms.Layout;
using System.Windows.Forms.VisualStyles;
using Microsoft.Win32;

namespace System.Windows.Forms
{
	// Token: 0x02000111 RID: 273
	public sealed class Application
	{
		// Token: 0x060005A6 RID: 1446 RVA: 0x000027DB File Offset: 0x000009DB
		private Application()
		{
		}

		// Token: 0x170001E9 RID: 489
		// (get) Token: 0x060005A7 RID: 1447 RVA: 0x00010253 File Offset: 0x0000E453
		public static bool AllowQuit
		{
			get
			{
				return Application.ThreadContext.FromCurrent().GetAllowQuit();
			}
		}

		// Token: 0x170001EA RID: 490
		// (get) Token: 0x060005A8 RID: 1448 RVA: 0x0001025F File Offset: 0x0000E45F
		internal static bool CanContinueIdle
		{
			get
			{
				return Application.ThreadContext.FromCurrent().ComponentManager.FContinueIdle();
			}
		}

		// Token: 0x170001EB RID: 491
		// (get) Token: 0x060005A9 RID: 1449 RVA: 0x00010270 File Offset: 0x0000E470
		internal static bool ComCtlSupportsVisualStyles
		{
			get
			{
				if (!Application.comCtlSupportsVisualStylesInitialized)
				{
					Application.comCtlSupportsVisualStyles = Application.InitializeComCtlSupportsVisualStyles();
					Application.comCtlSupportsVisualStylesInitialized = true;
				}
				return Application.comCtlSupportsVisualStyles;
			}
		}

		// Token: 0x060005AA RID: 1450 RVA: 0x00010290 File Offset: 0x0000E490
		private static bool InitializeComCtlSupportsVisualStyles()
		{
			if (Application.useVisualStyles && OSFeature.Feature.IsPresent(OSFeature.Themes))
			{
				return true;
			}
			IntPtr intPtr = UnsafeNativeMethods.GetModuleHandle("comctl32.dll");
			if (intPtr != IntPtr.Zero)
			{
				try
				{
					IntPtr procAddress = UnsafeNativeMethods.GetProcAddress(new HandleRef(null, intPtr), "ImageList_WriteEx");
					return procAddress != IntPtr.Zero;
				}
				catch
				{
					return false;
				}
			}
			intPtr = UnsafeNativeMethods.LoadLibraryFromSystemPathIfAvailable("comctl32.dll");
			if (intPtr != IntPtr.Zero)
			{
				IntPtr procAddress2 = UnsafeNativeMethods.GetProcAddress(new HandleRef(null, intPtr), "ImageList_WriteEx");
				return procAddress2 != IntPtr.Zero;
			}
			return false;
		}

		// Token: 0x170001EC RID: 492
		// (get) Token: 0x060005AB RID: 1451 RVA: 0x0001033C File Offset: 0x0000E53C
		public static RegistryKey CommonAppDataRegistry
		{
			get
			{
				return Registry.LocalMachine.CreateSubKey(Application.CommonAppDataRegistryKeyName);
			}
		}

		// Token: 0x170001ED RID: 493
		// (get) Token: 0x060005AC RID: 1452 RVA: 0x00010350 File Offset: 0x0000E550
		internal static string CommonAppDataRegistryKeyName
		{
			get
			{
				string format = "Software\\{0}\\{1}\\{2}";
				return string.Format(CultureInfo.CurrentCulture, format, new object[]
				{
					Application.CompanyName,
					Application.ProductName,
					Application.ProductVersion
				});
			}
		}

		// Token: 0x170001EE RID: 494
		// (get) Token: 0x060005AD RID: 1453 RVA: 0x0001038C File Offset: 0x0000E58C
		internal static bool UseEverettThreadAffinity
		{
			get
			{
				if (!Application.checkedThreadAffinity)
				{
					Application.checkedThreadAffinity = true;
					try
					{
						new RegistryPermission(PermissionState.Unrestricted).Assert();
						RegistryKey registryKey = Registry.LocalMachine.OpenSubKey(Application.CommonAppDataRegistryKeyName);
						if (registryKey != null)
						{
							object value = registryKey.GetValue("EnableSystemEventsThreadAffinityCompatibility");
							registryKey.Close();
							if (value != null && (int)value != 0)
							{
								Application.useEverettThreadAffinity = true;
							}
						}
					}
					catch (SecurityException)
					{
					}
					catch (InvalidCastException)
					{
					}
				}
				return Application.useEverettThreadAffinity;
			}
		}

		// Token: 0x170001EF RID: 495
		// (get) Token: 0x060005AE RID: 1454 RVA: 0x00010410 File Offset: 0x0000E610
		public static string CommonAppDataPath
		{
			get
			{
				try
				{
					if (ApplicationDeployment.IsNetworkDeployed)
					{
						string text = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
						if (text != null)
						{
							return text;
						}
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return Application.GetDataPath(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData));
			}
		}

		// Token: 0x170001F0 RID: 496
		// (get) Token: 0x060005AF RID: 1455 RVA: 0x00010470 File Offset: 0x0000E670
		public static string CompanyName
		{
			get
			{
				object obj = Application.internalSyncObject;
				lock (obj)
				{
					if (Application.companyName == null)
					{
						Assembly entryAssembly = Assembly.GetEntryAssembly();
						if (entryAssembly != null)
						{
							object[] customAttributes = entryAssembly.GetCustomAttributes(typeof(AssemblyCompanyAttribute), false);
							if (customAttributes != null && customAttributes.Length != 0)
							{
								Application.companyName = ((AssemblyCompanyAttribute)customAttributes[0]).Company;
							}
						}
						if (Application.companyName == null || Application.companyName.Length == 0)
						{
							Application.companyName = Application.GetAppFileVersionInfo().CompanyName;
							if (Application.companyName != null)
							{
								Application.companyName = Application.companyName.Trim();
							}
						}
						if (Application.companyName == null || Application.companyName.Length == 0)
						{
							Type appMainType = Application.GetAppMainType();
							if (appMainType != null)
							{
								string @namespace = appMainType.Namespace;
								if (!string.IsNullOrEmpty(@namespace))
								{
									int num = @namespace.IndexOf(".");
									if (num != -1)
									{
										Application.companyName = @namespace.Substring(0, num);
									}
									else
									{
										Application.companyName = @namespace;
									}
								}
								else
								{
									Application.companyName = Application.ProductName;
								}
							}
						}
					}
				}
				return Application.companyName;
			}
		}

		// Token: 0x170001F1 RID: 497
		// (get) Token: 0x060005B0 RID: 1456 RVA: 0x00010598 File Offset: 0x0000E798
		// (set) Token: 0x060005B1 RID: 1457 RVA: 0x000105A4 File Offset: 0x0000E7A4
		public static CultureInfo CurrentCulture
		{
			get
			{
				return Thread.CurrentThread.CurrentCulture;
			}
			set
			{
				Thread.CurrentThread.CurrentCulture = value;
			}
		}

		// Token: 0x170001F2 RID: 498
		// (get) Token: 0x060005B2 RID: 1458 RVA: 0x000105B1 File Offset: 0x0000E7B1
		// (set) Token: 0x060005B3 RID: 1459 RVA: 0x000105B8 File Offset: 0x0000E7B8
		public static InputLanguage CurrentInputLanguage
		{
			get
			{
				return InputLanguage.CurrentInputLanguage;
			}
			set
			{
				IntSecurity.AffectThreadBehavior.Demand();
				InputLanguage.CurrentInputLanguage = value;
			}
		}

		// Token: 0x170001F3 RID: 499
		// (get) Token: 0x060005B4 RID: 1460 RVA: 0x000105CA File Offset: 0x0000E7CA
		internal static bool CustomThreadExceptionHandlerAttached
		{
			get
			{
				return Application.ThreadContext.FromCurrent().CustomThreadExceptionHandlerAttached;
			}
		}

		// Token: 0x170001F4 RID: 500
		// (get) Token: 0x060005B5 RID: 1461 RVA: 0x000105D8 File Offset: 0x0000E7D8
		public static string ExecutablePath
		{
			get
			{
				if (Application.executablePath == null)
				{
					Assembly entryAssembly = Assembly.GetEntryAssembly();
					if (entryAssembly == null)
					{
						StringBuilder moduleFileNameLongPath = UnsafeNativeMethods.GetModuleFileNameLongPath(NativeMethods.NullHandleRef);
						Application.executablePath = IntSecurity.UnsafeGetFullPath(moduleFileNameLongPath.ToString());
					}
					else
					{
						string codeBase = entryAssembly.CodeBase;
						Uri uri = new Uri(codeBase);
						if (uri.IsFile)
						{
							Application.executablePath = uri.LocalPath + Uri.UnescapeDataString(uri.Fragment);
						}
						else
						{
							Application.executablePath = uri.ToString();
						}
					}
				}
				Uri uri2 = new Uri(Application.executablePath);
				if (uri2.Scheme == "file")
				{
					new FileIOPermission(FileIOPermissionAccess.PathDiscovery, Application.executablePath).Demand();
				}
				return Application.executablePath;
			}
		}

		// Token: 0x170001F5 RID: 501
		// (get) Token: 0x060005B6 RID: 1462 RVA: 0x00010690 File Offset: 0x0000E890
		public static string LocalUserAppDataPath
		{
			get
			{
				try
				{
					if (ApplicationDeployment.IsNetworkDeployed)
					{
						string text = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
						if (text != null)
						{
							return text;
						}
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return Application.GetDataPath(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData));
			}
		}

		// Token: 0x170001F6 RID: 502
		// (get) Token: 0x060005B7 RID: 1463 RVA: 0x000106F0 File Offset: 0x0000E8F0
		public static bool MessageLoop
		{
			get
			{
				return Application.ThreadContext.FromCurrent().GetMessageLoop();
			}
		}

		// Token: 0x170001F7 RID: 503
		// (get) Token: 0x060005B8 RID: 1464 RVA: 0x000106FC File Offset: 0x0000E8FC
		public static FormCollection OpenForms
		{
			[UIPermission(SecurityAction.Demand, Window = UIPermissionWindow.AllWindows)]
			get
			{
				return Application.OpenFormsInternal;
			}
		}

		// Token: 0x170001F8 RID: 504
		// (get) Token: 0x060005B9 RID: 1465 RVA: 0x00010703 File Offset: 0x0000E903
		internal static FormCollection OpenFormsInternal
		{
			get
			{
				if (Application.forms == null)
				{
					Application.forms = new FormCollection();
				}
				return Application.forms;
			}
		}

		// Token: 0x060005BA RID: 1466 RVA: 0x0001071B File Offset: 0x0000E91B
		internal static void OpenFormsInternalAdd(Form form)
		{
			Application.OpenFormsInternal.Add(form);
		}

		// Token: 0x060005BB RID: 1467 RVA: 0x00010728 File Offset: 0x0000E928
		internal static void OpenFormsInternalRemove(Form form)
		{
			Application.OpenFormsInternal.Remove(form);
		}

		// Token: 0x170001F9 RID: 505
		// (get) Token: 0x060005BC RID: 1468 RVA: 0x00010738 File Offset: 0x0000E938
		public static string ProductName
		{
			get
			{
				object obj = Application.internalSyncObject;
				lock (obj)
				{
					if (Application.productName == null)
					{
						Assembly entryAssembly = Assembly.GetEntryAssembly();
						if (entryAssembly != null)
						{
							object[] customAttributes = entryAssembly.GetCustomAttributes(typeof(AssemblyProductAttribute), false);
							if (customAttributes != null && customAttributes.Length != 0)
							{
								Application.productName = ((AssemblyProductAttribute)customAttributes[0]).Product;
							}
						}
						if (Application.productName == null || Application.productName.Length == 0)
						{
							Application.productName = Application.GetAppFileVersionInfo().ProductName;
							if (Application.productName != null)
							{
								Application.productName = Application.productName.Trim();
							}
						}
						if (Application.productName == null || Application.productName.Length == 0)
						{
							Type appMainType = Application.GetAppMainType();
							if (appMainType != null)
							{
								string @namespace = appMainType.Namespace;
								if (!string.IsNullOrEmpty(@namespace))
								{
									int num = @namespace.LastIndexOf(".");
									if (num != -1 && num < @namespace.Length - 1)
									{
										Application.productName = @namespace.Substring(num + 1);
									}
									else
									{
										Application.productName = @namespace;
									}
								}
								else
								{
									Application.productName = appMainType.Name;
								}
							}
						}
					}
				}
				return Application.productName;
			}
		}

		// Token: 0x170001FA RID: 506
		// (get) Token: 0x060005BD RID: 1469 RVA: 0x0001087C File Offset: 0x0000EA7C
		public static string ProductVersion
		{
			get
			{
				object obj = Application.internalSyncObject;
				lock (obj)
				{
					if (Application.productVersion == null)
					{
						Assembly entryAssembly = Assembly.GetEntryAssembly();
						if (entryAssembly != null)
						{
							object[] customAttributes = entryAssembly.GetCustomAttributes(typeof(AssemblyInformationalVersionAttribute), false);
							if (customAttributes != null && customAttributes.Length != 0)
							{
								Application.productVersion = ((AssemblyInformationalVersionAttribute)customAttributes[0]).InformationalVersion;
							}
						}
						if (Application.productVersion == null || Application.productVersion.Length == 0)
						{
							Application.productVersion = Application.GetAppFileVersionInfo().ProductVersion;
							if (Application.productVersion != null)
							{
								Application.productVersion = Application.productVersion.Trim();
							}
						}
						if (Application.productVersion == null || Application.productVersion.Length == 0)
						{
							Application.productVersion = "1.0.0.0";
						}
					}
				}
				return Application.productVersion;
			}
		}

		// Token: 0x060005BE RID: 1470 RVA: 0x00010954 File Offset: 0x0000EB54
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void RegisterMessageLoop(Application.MessageLoopCallback callback)
		{
			Application.ThreadContext.FromCurrent().RegisterMessageLoop(callback);
		}

		// Token: 0x170001FB RID: 507
		// (get) Token: 0x060005BF RID: 1471 RVA: 0x00010961 File Offset: 0x0000EB61
		public static bool RenderWithVisualStyles
		{
			get
			{
				return Application.ComCtlSupportsVisualStyles && VisualStyleRenderer.IsSupported;
			}
		}

		// Token: 0x170001FC RID: 508
		// (get) Token: 0x060005C0 RID: 1472 RVA: 0x00010971 File Offset: 0x0000EB71
		// (set) Token: 0x060005C1 RID: 1473 RVA: 0x0001098E File Offset: 0x0000EB8E
		public static string SafeTopLevelCaptionFormat
		{
			get
			{
				if (Application.safeTopLevelCaptionSuffix == null)
				{
					Application.safeTopLevelCaptionSuffix = SR.GetString("SafeTopLevelCaptionFormat");
				}
				return Application.safeTopLevelCaptionSuffix;
			}
			set
			{
				IntSecurity.WindowAdornmentModification.Demand();
				if (value == null)
				{
					value = string.Empty;
				}
				Application.safeTopLevelCaptionSuffix = value;
			}
		}

		// Token: 0x170001FD RID: 509
		// (get) Token: 0x060005C2 RID: 1474 RVA: 0x000109AC File Offset: 0x0000EBAC
		public static string StartupPath
		{
			get
			{
				if (Application.startupPath == null)
				{
					StringBuilder moduleFileNameLongPath = UnsafeNativeMethods.GetModuleFileNameLongPath(NativeMethods.NullHandleRef);
					Application.startupPath = Path.GetDirectoryName(moduleFileNameLongPath.ToString());
				}
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, Application.startupPath).Demand();
				return Application.startupPath;
			}
		}

		// Token: 0x060005C3 RID: 1475 RVA: 0x000109F0 File Offset: 0x0000EBF0
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void UnregisterMessageLoop()
		{
			Application.ThreadContext.FromCurrent().RegisterMessageLoop(null);
		}

		// Token: 0x170001FE RID: 510
		// (get) Token: 0x060005C4 RID: 1476 RVA: 0x000109FD File Offset: 0x0000EBFD
		// (set) Token: 0x060005C5 RID: 1477 RVA: 0x00010A04 File Offset: 0x0000EC04
		public static bool UseWaitCursor
		{
			get
			{
				return Application.useWaitCursor;
			}
			set
			{
				object collectionSyncRoot = FormCollection.CollectionSyncRoot;
				lock (collectionSyncRoot)
				{
					Application.useWaitCursor = value;
					foreach (object obj in Application.OpenFormsInternal)
					{
						Form form = (Form)obj;
						form.UseWaitCursor = Application.useWaitCursor;
					}
				}
			}
		}

		// Token: 0x170001FF RID: 511
		// (get) Token: 0x060005C6 RID: 1478 RVA: 0x00010A90 File Offset: 0x0000EC90
		public static string UserAppDataPath
		{
			get
			{
				try
				{
					if (ApplicationDeployment.IsNetworkDeployed)
					{
						string text = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
						if (text != null)
						{
							return text;
						}
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return Application.GetDataPath(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData));
			}
		}

		// Token: 0x17000200 RID: 512
		// (get) Token: 0x060005C7 RID: 1479 RVA: 0x00010AF0 File Offset: 0x0000ECF0
		public static RegistryKey UserAppDataRegistry
		{
			get
			{
				string format = "Software\\{0}\\{1}\\{2}";
				return Registry.CurrentUser.CreateSubKey(string.Format(CultureInfo.CurrentCulture, format, new object[]
				{
					Application.CompanyName,
					Application.ProductName,
					Application.ProductVersion
				}));
			}
		}

		// Token: 0x17000201 RID: 513
		// (get) Token: 0x060005C8 RID: 1480 RVA: 0x00010B36 File Offset: 0x0000ED36
		internal static bool UseVisualStyles
		{
			get
			{
				return Application.useVisualStyles;
			}
		}

		// Token: 0x17000202 RID: 514
		// (get) Token: 0x060005C9 RID: 1481 RVA: 0x00010B3D File Offset: 0x0000ED3D
		internal static string WindowsFormsVersion
		{
			get
			{
				return "WindowsForms10";
			}
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x060005CA RID: 1482 RVA: 0x00010B44 File Offset: 0x0000ED44
		internal static string WindowMessagesVersion
		{
			get
			{
				return "WindowsForms12";
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x060005CB RID: 1483 RVA: 0x00010B4C File Offset: 0x0000ED4C
		// (set) Token: 0x060005CC RID: 1484 RVA: 0x00010B6C File Offset: 0x0000ED6C
		public static VisualStyleState VisualStyleState
		{
			get
			{
				if (!VisualStyleInformation.IsSupportedByOS)
				{
					return VisualStyleState.NoneEnabled;
				}
				return (VisualStyleState)SafeNativeMethods.GetThemeAppProperties();
			}
			set
			{
				if (VisualStyleInformation.IsSupportedByOS)
				{
					if (!ClientUtils.IsEnumValid(value, (int)value, 0, 3) && LocalAppContextSwitches.EnableVisualStyleValidation)
					{
						throw new InvalidEnumArgumentException("value", (int)value, typeof(VisualStyleState));
					}
					SafeNativeMethods.SetThemeAppProperties((int)value);
					SafeNativeMethods.EnumThreadWindowsCallback enumThreadWindowsCallback = new SafeNativeMethods.EnumThreadWindowsCallback(Application.SendThemeChanged);
					SafeNativeMethods.EnumWindows(enumThreadWindowsCallback, IntPtr.Zero);
					GC.KeepAlive(enumThreadWindowsCallback);
				}
			}
		}

		// Token: 0x060005CD RID: 1485 RVA: 0x00010BD4 File Offset: 0x0000EDD4
		private static bool SendThemeChanged(IntPtr handle, IntPtr extraParameter)
		{
			int currentProcessId = SafeNativeMethods.GetCurrentProcessId();
			int num;
			SafeNativeMethods.GetWindowThreadProcessId(new HandleRef(null, handle), out num);
			if (num == currentProcessId && SafeNativeMethods.IsWindowVisible(new HandleRef(null, handle)))
			{
				Application.SendThemeChangedRecursive(handle, IntPtr.Zero);
				SafeNativeMethods.RedrawWindow(new HandleRef(null, handle), null, NativeMethods.NullHandleRef, 1157);
			}
			return true;
		}

		// Token: 0x060005CE RID: 1486 RVA: 0x00010C2D File Offset: 0x0000EE2D
		private static bool SendThemeChangedRecursive(IntPtr handle, IntPtr lparam)
		{
			UnsafeNativeMethods.EnumChildWindows(new HandleRef(null, handle), new NativeMethods.EnumChildrenCallback(Application.SendThemeChangedRecursive), NativeMethods.NullHandleRef);
			UnsafeNativeMethods.SendMessage(new HandleRef(null, handle), 794, 0, 0);
			return true;
		}

		// Token: 0x14000003 RID: 3
		// (add) Token: 0x060005CF RID: 1487 RVA: 0x00010C62 File Offset: 0x0000EE62
		// (remove) Token: 0x060005D0 RID: 1488 RVA: 0x00010C6F File Offset: 0x0000EE6F
		public static event EventHandler ApplicationExit
		{
			add
			{
				Application.AddEventHandler(Application.EVENT_APPLICATIONEXIT, value);
			}
			remove
			{
				Application.RemoveEventHandler(Application.EVENT_APPLICATIONEXIT, value);
			}
		}

		// Token: 0x060005D1 RID: 1489 RVA: 0x00010C7C File Offset: 0x0000EE7C
		private static void AddEventHandler(object key, Delegate value)
		{
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (Application.eventHandlers == null)
				{
					Application.eventHandlers = new EventHandlerList();
				}
				Application.eventHandlers.AddHandler(key, value);
			}
		}

		// Token: 0x060005D2 RID: 1490 RVA: 0x00010CD4 File Offset: 0x0000EED4
		private static void RemoveEventHandler(object key, Delegate value)
		{
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (Application.eventHandlers != null)
				{
					Application.eventHandlers.RemoveHandler(key, value);
				}
			}
		}

		// Token: 0x060005D3 RID: 1491 RVA: 0x00010D24 File Offset: 0x0000EF24
		public static void AddMessageFilter(IMessageFilter value)
		{
			IntSecurity.UnmanagedCode.Demand();
			Application.ThreadContext.FromCurrent().AddMessageFilter(value);
		}

		// Token: 0x060005D4 RID: 1492 RVA: 0x00010D3C File Offset: 0x0000EF3C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static bool FilterMessage(ref Message message)
		{
			NativeMethods.MSG msg = default(NativeMethods.MSG);
			msg.hwnd = message.HWnd;
			msg.message = message.Msg;
			msg.wParam = message.WParam;
			msg.lParam = message.LParam;
			bool flag;
			bool result = Application.ThreadContext.FromCurrent().ProcessFilters(ref msg, out flag);
			if (flag)
			{
				message.HWnd = msg.hwnd;
				message.Msg = msg.message;
				message.WParam = msg.wParam;
				message.LParam = msg.lParam;
			}
			return result;
		}

		// Token: 0x14000004 RID: 4
		// (add) Token: 0x060005D5 RID: 1493 RVA: 0x00010DC8 File Offset: 0x0000EFC8
		// (remove) Token: 0x060005D6 RID: 1494 RVA: 0x00010E24 File Offset: 0x0000F024
		public static event EventHandler Idle
		{
			add
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.idleHandler = (EventHandler)Delegate.Combine(threadContext2.idleHandler, value);
					object componentManager = threadContext.ComponentManager;
				}
			}
			remove
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.idleHandler = (EventHandler)Delegate.Remove(threadContext2.idleHandler, value);
				}
			}
		}

		// Token: 0x14000005 RID: 5
		// (add) Token: 0x060005D7 RID: 1495 RVA: 0x00010E78 File Offset: 0x0000F078
		// (remove) Token: 0x060005D8 RID: 1496 RVA: 0x00010ECC File Offset: 0x0000F0CC
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static event EventHandler EnterThreadModal
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			add
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.enterModalHandler = (EventHandler)Delegate.Combine(threadContext2.enterModalHandler, value);
				}
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			remove
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.enterModalHandler = (EventHandler)Delegate.Remove(threadContext2.enterModalHandler, value);
				}
			}
		}

		// Token: 0x14000006 RID: 6
		// (add) Token: 0x060005D9 RID: 1497 RVA: 0x00010F20 File Offset: 0x0000F120
		// (remove) Token: 0x060005DA RID: 1498 RVA: 0x00010F74 File Offset: 0x0000F174
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static event EventHandler LeaveThreadModal
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			add
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.leaveModalHandler = (EventHandler)Delegate.Combine(threadContext2.leaveModalHandler, value);
				}
			}
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			remove
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.leaveModalHandler = (EventHandler)Delegate.Remove(threadContext2.leaveModalHandler, value);
				}
			}
		}

		// Token: 0x14000007 RID: 7
		// (add) Token: 0x060005DB RID: 1499 RVA: 0x00010FC8 File Offset: 0x0000F1C8
		// (remove) Token: 0x060005DC RID: 1500 RVA: 0x00011014 File Offset: 0x0000F214
		public static event ThreadExceptionEventHandler ThreadException
		{
			add
			{
				IntSecurity.AffectThreadBehavior.Demand();
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					threadContext.threadExceptionHandler = value;
				}
			}
			remove
			{
				Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
				Application.ThreadContext obj = threadContext;
				lock (obj)
				{
					Application.ThreadContext threadContext2 = threadContext;
					threadContext2.threadExceptionHandler = (ThreadExceptionEventHandler)Delegate.Remove(threadContext2.threadExceptionHandler, value);
				}
			}
		}

		// Token: 0x14000008 RID: 8
		// (add) Token: 0x060005DD RID: 1501 RVA: 0x00011068 File Offset: 0x0000F268
		// (remove) Token: 0x060005DE RID: 1502 RVA: 0x00011075 File Offset: 0x0000F275
		public static event EventHandler ThreadExit
		{
			add
			{
				Application.AddEventHandler(Application.EVENT_THREADEXIT, value);
			}
			remove
			{
				Application.RemoveEventHandler(Application.EVENT_THREADEXIT, value);
			}
		}

		// Token: 0x060005DF RID: 1503 RVA: 0x00011082 File Offset: 0x0000F282
		internal static void BeginModalMessageLoop()
		{
			Application.ThreadContext.FromCurrent().BeginModalMessageLoop(null);
		}

		// Token: 0x060005E0 RID: 1504 RVA: 0x0001108F File Offset: 0x0000F28F
		public static void DoEvents()
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(2, null);
		}

		// Token: 0x060005E1 RID: 1505 RVA: 0x0001109D File Offset: 0x0000F29D
		internal static void DoEventsModal()
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(-2, null);
		}

		// Token: 0x060005E2 RID: 1506 RVA: 0x000110AC File Offset: 0x0000F2AC
		public static void EnableVisualStyles()
		{
			string text = null;
			new FileIOPermission(PermissionState.None)
			{
				AllFiles = FileIOPermissionAccess.PathDiscovery
			}.Assert();
			try
			{
				text = typeof(Application).Assembly.Location;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			if (text != null)
			{
				Application.EnableVisualStylesInternal(text, 101);
			}
		}

		// Token: 0x060005E3 RID: 1507 RVA: 0x00011108 File Offset: 0x0000F308
		private static void EnableVisualStylesInternal(string assemblyFileName, int nativeResourceID)
		{
			Application.useVisualStyles = UnsafeNativeMethods.ThemingScope.CreateActivationContext(assemblyFileName, nativeResourceID);
		}

		// Token: 0x060005E4 RID: 1508 RVA: 0x00011116 File Offset: 0x0000F316
		internal static void EndModalMessageLoop()
		{
			Application.ThreadContext.FromCurrent().EndModalMessageLoop(null);
		}

		// Token: 0x060005E5 RID: 1509 RVA: 0x00011123 File Offset: 0x0000F323
		public static void Exit()
		{
			Application.Exit(null);
		}

		// Token: 0x060005E6 RID: 1510 RVA: 0x0001112C File Offset: 0x0000F32C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public static void Exit(CancelEventArgs e)
		{
			Assembly entryAssembly = Assembly.GetEntryAssembly();
			Assembly callingAssembly = Assembly.GetCallingAssembly();
			if (entryAssembly == null || callingAssembly == null || !entryAssembly.Equals(callingAssembly))
			{
				IntSecurity.AffectThreadBehavior.Demand();
			}
			bool cancel = Application.ExitInternal();
			if (e != null)
			{
				e.Cancel = cancel;
			}
		}

		// Token: 0x060005E7 RID: 1511 RVA: 0x0001117C File Offset: 0x0000F37C
		private static bool ExitInternal()
		{
			bool flag = false;
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (Application.exiting)
				{
					return false;
				}
				Application.exiting = true;
				try
				{
					if (Application.forms != null)
					{
						foreach (object obj2 in Application.OpenFormsInternal)
						{
							Form form = (Form)obj2;
							if (form.RaiseFormClosingOnAppExit())
							{
								flag = true;
								break;
							}
						}
					}
					if (!flag)
					{
						if (Application.forms != null)
						{
							while (Application.OpenFormsInternal.Count > 0)
							{
								Application.OpenFormsInternal[0].RaiseFormClosedOnAppExit();
							}
						}
						Application.ThreadContext.ExitApplication();
					}
				}
				finally
				{
					Application.exiting = false;
				}
			}
			return flag;
		}

		// Token: 0x060005E8 RID: 1512 RVA: 0x0001126C File Offset: 0x0000F46C
		public static void ExitThread()
		{
			IntSecurity.AffectThreadBehavior.Demand();
			Application.ExitThreadInternal();
		}

		// Token: 0x060005E9 RID: 1513 RVA: 0x00011280 File Offset: 0x0000F480
		private static void ExitThreadInternal()
		{
			Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
			if (threadContext.ApplicationContext != null)
			{
				threadContext.ApplicationContext.ExitThread();
				return;
			}
			threadContext.Dispose(true);
		}

		// Token: 0x060005EA RID: 1514 RVA: 0x000112AE File Offset: 0x0000F4AE
		internal static void FormActivated(bool modal, bool activated)
		{
			if (modal)
			{
				return;
			}
			Application.ThreadContext.FromCurrent().FormActivated(activated);
		}

		// Token: 0x060005EB RID: 1515 RVA: 0x000112C0 File Offset: 0x0000F4C0
		private static FileVersionInfo GetAppFileVersionInfo()
		{
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (Application.appFileVersion == null)
				{
					Type appMainType = Application.GetAppMainType();
					if (appMainType != null)
					{
						new FileIOPermission(PermissionState.None)
						{
							AllFiles = (FileIOPermissionAccess.Read | FileIOPermissionAccess.PathDiscovery)
						}.Assert();
						try
						{
							Application.appFileVersion = FileVersionInfo.GetVersionInfo(appMainType.Module.FullyQualifiedName);
							goto IL_73;
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
					}
					Application.appFileVersion = FileVersionInfo.GetVersionInfo(Application.ExecutablePath);
				}
			}
			IL_73:
			return (FileVersionInfo)Application.appFileVersion;
		}

		// Token: 0x060005EC RID: 1516 RVA: 0x00011368 File Offset: 0x0000F568
		private static Type GetAppMainType()
		{
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (Application.mainType == null)
				{
					Assembly entryAssembly = Assembly.GetEntryAssembly();
					if (entryAssembly != null)
					{
						Application.mainType = entryAssembly.EntryPoint.ReflectedType;
					}
				}
			}
			return Application.mainType;
		}

		// Token: 0x060005ED RID: 1517 RVA: 0x000113D4 File Offset: 0x0000F5D4
		private static Application.ThreadContext GetContextForHandle(HandleRef handle)
		{
			int num;
			int windowThreadProcessId = SafeNativeMethods.GetWindowThreadProcessId(handle, out num);
			return Application.ThreadContext.FromId(windowThreadProcessId);
		}

		// Token: 0x060005EE RID: 1518 RVA: 0x000113F4 File Offset: 0x0000F5F4
		private static string GetDataPath(string basePath)
		{
			string format = "{0}\\{1}\\{2}\\{3}";
			string text = Application.CompanyName;
			string text2 = Application.ProductName;
			string text3 = Application.ProductVersion;
			string text4 = string.Format(CultureInfo.CurrentCulture, format, new object[]
			{
				basePath,
				text,
				text2,
				text3
			});
			object obj = Application.internalSyncObject;
			lock (obj)
			{
				if (!Directory.Exists(text4))
				{
					Directory.CreateDirectory(text4);
				}
			}
			return text4;
		}

		// Token: 0x060005EF RID: 1519 RVA: 0x00011480 File Offset: 0x0000F680
		private static void RaiseExit()
		{
			if (Application.eventHandlers != null)
			{
				Delegate @delegate = Application.eventHandlers[Application.EVENT_APPLICATIONEXIT];
				if (@delegate != null)
				{
					((EventHandler)@delegate)(null, EventArgs.Empty);
				}
			}
		}

		// Token: 0x060005F0 RID: 1520 RVA: 0x000114B8 File Offset: 0x0000F6B8
		private static void RaiseThreadExit()
		{
			if (Application.eventHandlers != null)
			{
				Delegate @delegate = Application.eventHandlers[Application.EVENT_THREADEXIT];
				if (@delegate != null)
				{
					((EventHandler)@delegate)(null, EventArgs.Empty);
				}
			}
		}

		// Token: 0x060005F1 RID: 1521 RVA: 0x000114F0 File Offset: 0x0000F6F0
		internal static void ParkHandle(HandleRef handle, DpiAwarenessContext dpiAwarenessContext = DpiAwarenessContext.DPI_AWARENESS_CONTEXT_UNSPECIFIED)
		{
			Application.ThreadContext contextForHandle = Application.GetContextForHandle(handle);
			if (contextForHandle != null)
			{
				contextForHandle.GetParkingWindow(dpiAwarenessContext).ParkHandle(handle);
			}
		}

		// Token: 0x060005F2 RID: 1522 RVA: 0x00011514 File Offset: 0x0000F714
		internal static void ParkHandle(CreateParams cp, DpiAwarenessContext dpiAwarenessContext = DpiAwarenessContext.DPI_AWARENESS_CONTEXT_UNSPECIFIED)
		{
			Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
			if (threadContext != null)
			{
				cp.Parent = threadContext.GetParkingWindow(dpiAwarenessContext).Handle;
			}
		}

		// Token: 0x060005F3 RID: 1523 RVA: 0x0001153C File Offset: 0x0000F73C
		public static ApartmentState OleRequired()
		{
			return Application.ThreadContext.FromCurrent().OleRequired();
		}

		// Token: 0x060005F4 RID: 1524 RVA: 0x00011548 File Offset: 0x0000F748
		public static void OnThreadException(Exception t)
		{
			Application.ThreadContext.FromCurrent().OnThreadException(t);
		}

		// Token: 0x060005F5 RID: 1525 RVA: 0x00011558 File Offset: 0x0000F758
		internal static void UnparkHandle(HandleRef handle, DpiAwarenessContext context)
		{
			Application.ThreadContext contextForHandle = Application.GetContextForHandle(handle);
			if (contextForHandle != null)
			{
				contextForHandle.GetParkingWindow(context).UnparkHandle(handle);
			}
		}

		// Token: 0x060005F6 RID: 1526 RVA: 0x0001157C File Offset: 0x0000F77C
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void RaiseIdle(EventArgs e)
		{
			Application.ThreadContext threadContext = Application.ThreadContext.FromCurrent();
			if (threadContext.idleHandler != null)
			{
				threadContext.idleHandler(Thread.CurrentThread, e);
			}
		}

		// Token: 0x060005F7 RID: 1527 RVA: 0x000115A8 File Offset: 0x0000F7A8
		public static void RemoveMessageFilter(IMessageFilter value)
		{
			Application.ThreadContext.FromCurrent().RemoveMessageFilter(value);
		}

		// Token: 0x060005F8 RID: 1528 RVA: 0x000115B8 File Offset: 0x0000F7B8
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[SecurityPermission(SecurityAction.Demand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		public static void Restart()
		{
			if (Assembly.GetEntryAssembly() == null)
			{
				throw new NotSupportedException(SR.GetString("RestartNotSupported"));
			}
			bool flag = false;
			Process currentProcess = Process.GetCurrentProcess();
			if (string.Equals(currentProcess.MainModule.ModuleName, "ieexec.exe", StringComparison.OrdinalIgnoreCase))
			{
				string str = string.Empty;
				new FileIOPermission(PermissionState.Unrestricted).Assert();
				try
				{
					str = Path.GetDirectoryName(typeof(object).Module.FullyQualifiedName);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
				if (string.Equals(str + "\\ieexec.exe", currentProcess.MainModule.FileName, StringComparison.OrdinalIgnoreCase))
				{
					flag = true;
					Application.ExitInternal();
					string text = AppDomain.CurrentDomain.GetData("APP_LAUNCH_URL") as string;
					if (text != null)
					{
						Process.Start(currentProcess.MainModule.FileName, text);
					}
				}
			}
			if (!flag)
			{
				if (ApplicationDeployment.IsNetworkDeployed)
				{
					string updatedApplicationFullName = ApplicationDeployment.CurrentDeployment.UpdatedApplicationFullName;
					uint hostTypeFromMetaData = (uint)Application.ClickOnceUtility.GetHostTypeFromMetaData(updatedApplicationFullName);
					Application.ExitInternal();
					UnsafeNativeMethods.CorLaunchApplication(hostTypeFromMetaData, updatedApplicationFullName, 0, null, 0, null, new UnsafeNativeMethods.PROCESS_INFORMATION());
					return;
				}
				string[] commandLineArgs = Environment.GetCommandLineArgs();
				StringBuilder stringBuilder = new StringBuilder((commandLineArgs.Length - 1) * 16);
				for (int i = 1; i < commandLineArgs.Length - 1; i++)
				{
					stringBuilder.Append('"');
					stringBuilder.Append(commandLineArgs[i]);
					stringBuilder.Append("\" ");
				}
				if (commandLineArgs.Length > 1)
				{
					stringBuilder.Append('"');
					stringBuilder.Append(commandLineArgs[commandLineArgs.Length - 1]);
					stringBuilder.Append('"');
				}
				ProcessStartInfo startInfo = Process.GetCurrentProcess().StartInfo;
				startInfo.FileName = Application.ExecutablePath;
				if (stringBuilder.Length > 0)
				{
					startInfo.Arguments = stringBuilder.ToString();
				}
				Application.ExitInternal();
				Process.Start(startInfo);
			}
		}

		// Token: 0x060005F9 RID: 1529 RVA: 0x00011790 File Offset: 0x0000F990
		public static void Run()
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(-1, new ApplicationContext());
		}

		// Token: 0x060005FA RID: 1530 RVA: 0x000117A2 File Offset: 0x0000F9A2
		public static void Run(Form mainForm)
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(-1, new ApplicationContext(mainForm));
		}

		// Token: 0x060005FB RID: 1531 RVA: 0x000117B5 File Offset: 0x0000F9B5
		public static void Run(ApplicationContext context)
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(-1, context);
		}

		// Token: 0x060005FC RID: 1532 RVA: 0x000117C3 File Offset: 0x0000F9C3
		internal static void RunDialog(Form form)
		{
			Application.ThreadContext.FromCurrent().RunMessageLoop(4, new Application.ModalApplicationContext(form));
		}

		// Token: 0x060005FD RID: 1533 RVA: 0x000117D6 File Offset: 0x0000F9D6
		public static void SetCompatibleTextRenderingDefault(bool defaultValue)
		{
			if (NativeWindow.AnyHandleCreated)
			{
				throw new InvalidOperationException(SR.GetString("Win32WindowAlreadyCreated"));
			}
			Control.UseCompatibleTextRenderingDefault = defaultValue;
		}

		// Token: 0x060005FE RID: 1534 RVA: 0x000117F5 File Offset: 0x0000F9F5
		public static bool SetSuspendState(PowerState state, bool force, bool disableWakeEvent)
		{
			IntSecurity.AffectMachineState.Demand();
			return UnsafeNativeMethods.SetSuspendState(state == PowerState.Hibernate, force, disableWakeEvent);
		}

		// Token: 0x060005FF RID: 1535 RVA: 0x0001180C File Offset: 0x0000FA0C
		public static void SetUnhandledExceptionMode(UnhandledExceptionMode mode)
		{
			Application.SetUnhandledExceptionMode(mode, true);
		}

		// Token: 0x06000600 RID: 1536 RVA: 0x00011815 File Offset: 0x0000FA15
		public static void SetUnhandledExceptionMode(UnhandledExceptionMode mode, bool threadScope)
		{
			IntSecurity.AffectThreadBehavior.Demand();
			NativeWindow.SetUnhandledExceptionModeInternal(mode, threadScope);
		}

		// Token: 0x0400051F RID: 1311
		private static EventHandlerList eventHandlers;

		// Token: 0x04000520 RID: 1312
		private static string startupPath;

		// Token: 0x04000521 RID: 1313
		private static string executablePath;

		// Token: 0x04000522 RID: 1314
		private static object appFileVersion;

		// Token: 0x04000523 RID: 1315
		private static Type mainType;

		// Token: 0x04000524 RID: 1316
		private static string companyName;

		// Token: 0x04000525 RID: 1317
		private static string productName;

		// Token: 0x04000526 RID: 1318
		private static string productVersion;

		// Token: 0x04000527 RID: 1319
		private static string safeTopLevelCaptionSuffix;

		// Token: 0x04000528 RID: 1320
		private static bool useVisualStyles = false;

		// Token: 0x04000529 RID: 1321
		private static bool comCtlSupportsVisualStylesInitialized = false;

		// Token: 0x0400052A RID: 1322
		private static bool comCtlSupportsVisualStyles = false;

		// Token: 0x0400052B RID: 1323
		private static FormCollection forms = null;

		// Token: 0x0400052C RID: 1324
		private static object internalSyncObject = new object();

		// Token: 0x0400052D RID: 1325
		private static bool useWaitCursor = false;

		// Token: 0x0400052E RID: 1326
		private static bool useEverettThreadAffinity = false;

		// Token: 0x0400052F RID: 1327
		private static bool checkedThreadAffinity = false;

		// Token: 0x04000530 RID: 1328
		private const string everettThreadAffinityValue = "EnableSystemEventsThreadAffinityCompatibility";

		// Token: 0x04000531 RID: 1329
		private static bool exiting;

		// Token: 0x04000532 RID: 1330
		private static readonly object EVENT_APPLICATIONEXIT = new object();

		// Token: 0x04000533 RID: 1331
		private static readonly object EVENT_THREADEXIT = new object();

		// Token: 0x04000534 RID: 1332
		private const string IEEXEC = "ieexec.exe";

		// Token: 0x04000535 RID: 1333
		private const string CLICKONCE_APPS_DATADIRECTORY = "DataDirectory";

		// Token: 0x04000536 RID: 1334
		private static bool parkingWindowSupportsPMAv2 = true;

		// Token: 0x02000543 RID: 1347
		// (Invoke) Token: 0x060054FD RID: 21757
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public delegate bool MessageLoopCallback();

		// Token: 0x02000544 RID: 1348
		private class ClickOnceUtility
		{
			// Token: 0x06005500 RID: 21760 RVA: 0x000027DB File Offset: 0x000009DB
			private ClickOnceUtility()
			{
			}

			// Token: 0x06005501 RID: 21761 RVA: 0x00164B5C File Offset: 0x00162D5C
			public static Application.ClickOnceUtility.HostType GetHostTypeFromMetaData(string appFullName)
			{
				Application.ClickOnceUtility.HostType result = Application.ClickOnceUtility.HostType.Default;
				try
				{
					IDefinitionAppId appId = IsolationInterop.AppIdAuthority.TextToDefinition(0U, appFullName);
					result = (Application.ClickOnceUtility.GetPropertyBoolean(appId, "IsFullTrust") ? Application.ClickOnceUtility.HostType.CorFlag : Application.ClickOnceUtility.HostType.AppLaunch);
				}
				catch
				{
				}
				return result;
			}

			// Token: 0x06005502 RID: 21762 RVA: 0x00164BA4 File Offset: 0x00162DA4
			private static bool GetPropertyBoolean(IDefinitionAppId appId, string propName)
			{
				string propertyString = Application.ClickOnceUtility.GetPropertyString(appId, propName);
				if (string.IsNullOrEmpty(propertyString))
				{
					return false;
				}
				bool result;
				try
				{
					result = Convert.ToBoolean(propertyString, CultureInfo.InvariantCulture);
				}
				catch
				{
					result = false;
				}
				return result;
			}

			// Token: 0x06005503 RID: 21763 RVA: 0x00164BE8 File Offset: 0x00162DE8
			private static string GetPropertyString(IDefinitionAppId appId, string propName)
			{
				byte[] deploymentProperty = IsolationInterop.UserStore.GetDeploymentProperty(Store.GetPackagePropertyFlags.Nothing, appId, Application.ClickOnceUtility.InstallReference, new Guid("2ad613da-6fdb-4671-af9e-18ab2e4df4d8"), propName);
				int num = deploymentProperty.Length;
				if (num == 0 || deploymentProperty.Length % 2 != 0 || deploymentProperty[num - 2] != 0 || deploymentProperty[num - 1] != 0)
				{
					return null;
				}
				return Encoding.Unicode.GetString(deploymentProperty, 0, num - 2);
			}

			// Token: 0x17001465 RID: 5221
			// (get) Token: 0x06005504 RID: 21764 RVA: 0x00164C3F File Offset: 0x00162E3F
			private static StoreApplicationReference InstallReference
			{
				get
				{
					return new StoreApplicationReference(IsolationInterop.GUID_SXS_INSTALL_REFERENCE_SCHEME_OPAQUESTRING, "{3f471841-eef2-47d6-89c0-d028f03a4ad5}", null);
				}
			}

			// Token: 0x02000887 RID: 2183
			public enum HostType
			{
				// Token: 0x040043E0 RID: 17376
				Default,
				// Token: 0x040043E1 RID: 17377
				AppLaunch,
				// Token: 0x040043E2 RID: 17378
				CorFlag
			}
		}

		// Token: 0x02000545 RID: 1349
		private class ComponentManager : UnsafeNativeMethods.IMsoComponentManager
		{
			// Token: 0x17001466 RID: 5222
			// (get) Token: 0x06005505 RID: 21765 RVA: 0x00164C51 File Offset: 0x00162E51
			private Hashtable OleComponents
			{
				get
				{
					if (this.oleComponents == null)
					{
						this.oleComponents = new Hashtable();
						this.cookieCounter = 0;
					}
					return this.oleComponents;
				}
			}

			// Token: 0x06005506 RID: 21766 RVA: 0x00164C73 File Offset: 0x00162E73
			int UnsafeNativeMethods.IMsoComponentManager.QueryService(ref Guid guidService, ref Guid iid, out object ppvObj)
			{
				ppvObj = null;
				return -2147467262;
			}

			// Token: 0x06005507 RID: 21767 RVA: 0x0000E244 File Offset: 0x0000C444
			bool UnsafeNativeMethods.IMsoComponentManager.FDebugMessage(IntPtr hInst, int msg, IntPtr wparam, IntPtr lparam)
			{
				return true;
			}

			// Token: 0x06005508 RID: 21768 RVA: 0x00164C80 File Offset: 0x00162E80
			bool UnsafeNativeMethods.IMsoComponentManager.FRegisterComponent(UnsafeNativeMethods.IMsoComponent component, NativeMethods.MSOCRINFOSTRUCT pcrinfo, out IntPtr dwComponentID)
			{
				Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = new Application.ComponentManager.ComponentHashtableEntry();
				componentHashtableEntry.component = component;
				componentHashtableEntry.componentInfo = pcrinfo;
				Hashtable hashtable = this.OleComponents;
				int num = this.cookieCounter + 1;
				this.cookieCounter = num;
				hashtable.Add(num, componentHashtableEntry);
				dwComponentID = (IntPtr)this.cookieCounter;
				return true;
			}

			// Token: 0x06005509 RID: 21769 RVA: 0x00164CD4 File Offset: 0x00162ED4
			bool UnsafeNativeMethods.IMsoComponentManager.FRevokeComponent(IntPtr dwComponentID)
			{
				int num = (int)((long)dwComponentID);
				Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)this.OleComponents[num];
				if (componentHashtableEntry == null)
				{
					return false;
				}
				if (componentHashtableEntry.component == this.activeComponent)
				{
					this.activeComponent = null;
				}
				if (componentHashtableEntry.component == this.trackingComponent)
				{
					this.trackingComponent = null;
				}
				this.OleComponents.Remove(num);
				return true;
			}

			// Token: 0x0600550A RID: 21770 RVA: 0x00164D44 File Offset: 0x00162F44
			bool UnsafeNativeMethods.IMsoComponentManager.FUpdateComponentRegistration(IntPtr dwComponentID, NativeMethods.MSOCRINFOSTRUCT info)
			{
				int num = (int)((long)dwComponentID);
				Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)this.OleComponents[num];
				if (componentHashtableEntry == null)
				{
					return false;
				}
				componentHashtableEntry.componentInfo = info;
				return true;
			}

			// Token: 0x0600550B RID: 21771 RVA: 0x00164D80 File Offset: 0x00162F80
			bool UnsafeNativeMethods.IMsoComponentManager.FOnComponentActivate(IntPtr dwComponentID)
			{
				int num = (int)((long)dwComponentID);
				Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)this.OleComponents[num];
				if (componentHashtableEntry == null)
				{
					return false;
				}
				this.activeComponent = componentHashtableEntry.component;
				return true;
			}

			// Token: 0x0600550C RID: 21772 RVA: 0x00164DC0 File Offset: 0x00162FC0
			bool UnsafeNativeMethods.IMsoComponentManager.FSetTrackingComponent(IntPtr dwComponentID, bool fTrack)
			{
				int num = (int)((long)dwComponentID);
				Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)this.OleComponents[num];
				if (componentHashtableEntry == null)
				{
					return false;
				}
				if (componentHashtableEntry.component == this.trackingComponent ^ fTrack)
				{
					return false;
				}
				if (fTrack)
				{
					this.trackingComponent = componentHashtableEntry.component;
				}
				else
				{
					this.trackingComponent = null;
				}
				return true;
			}

			// Token: 0x0600550D RID: 21773 RVA: 0x00164E20 File Offset: 0x00163020
			void UnsafeNativeMethods.IMsoComponentManager.OnComponentEnterState(IntPtr dwComponentID, int uStateID, int uContext, int cpicmExclude, int rgpicmExclude, int dwReserved)
			{
				int num = (int)((long)dwComponentID);
				this.currentState |= uStateID;
				if (uContext == 0 || uContext == 1)
				{
					foreach (object obj in this.OleComponents.Values)
					{
						Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)obj;
						componentHashtableEntry.component.OnEnterState(uStateID, true);
					}
				}
			}

			// Token: 0x0600550E RID: 21774 RVA: 0x00164EA4 File Offset: 0x001630A4
			bool UnsafeNativeMethods.IMsoComponentManager.FOnComponentExitState(IntPtr dwComponentID, int uStateID, int uContext, int cpicmExclude, int rgpicmExclude)
			{
				int num = (int)((long)dwComponentID);
				this.currentState &= ~uStateID;
				if (uContext == 0 || uContext == 1)
				{
					foreach (object obj in this.OleComponents.Values)
					{
						Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)obj;
						componentHashtableEntry.component.OnEnterState(uStateID, false);
					}
				}
				return false;
			}

			// Token: 0x0600550F RID: 21775 RVA: 0x00164F28 File Offset: 0x00163128
			bool UnsafeNativeMethods.IMsoComponentManager.FInState(int uStateID, IntPtr pvoid)
			{
				return (this.currentState & uStateID) != 0;
			}

			// Token: 0x06005510 RID: 21776 RVA: 0x00164F38 File Offset: 0x00163138
			bool UnsafeNativeMethods.IMsoComponentManager.FContinueIdle()
			{
				NativeMethods.MSG msg = default(NativeMethods.MSG);
				return !UnsafeNativeMethods.PeekMessage(ref msg, NativeMethods.NullHandleRef, 0, 0, 0);
			}

			// Token: 0x06005511 RID: 21777 RVA: 0x00164F60 File Offset: 0x00163160
			bool UnsafeNativeMethods.IMsoComponentManager.FPushMessageLoop(IntPtr dwComponentID, int reason, int pvLoopData)
			{
				int num = (int)((long)dwComponentID);
				int num2 = this.currentState;
				bool flag = true;
				if (!this.OleComponents.ContainsKey(num))
				{
					return false;
				}
				UnsafeNativeMethods.IMsoComponent msoComponent = this.activeComponent;
				try
				{
					NativeMethods.MSG msg = default(NativeMethods.MSG);
					NativeMethods.MSG[] array = new NativeMethods.MSG[]
					{
						msg
					};
					Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)this.OleComponents[num];
					if (componentHashtableEntry == null)
					{
						return false;
					}
					UnsafeNativeMethods.IMsoComponent component = componentHashtableEntry.component;
					this.activeComponent = component;
					while (flag)
					{
						UnsafeNativeMethods.IMsoComponent msoComponent2;
						if (this.trackingComponent != null)
						{
							msoComponent2 = this.trackingComponent;
						}
						else if (this.activeComponent != null)
						{
							msoComponent2 = this.activeComponent;
						}
						else
						{
							msoComponent2 = component;
						}
						bool flag2 = UnsafeNativeMethods.PeekMessage(ref msg, NativeMethods.NullHandleRef, 0, 0, 0);
						if (flag2)
						{
							array[0] = msg;
							flag = msoComponent2.FContinueMessageLoop(reason, pvLoopData, array);
							if (flag)
							{
								bool flag3;
								if (msg.hwnd != IntPtr.Zero && SafeNativeMethods.IsWindowUnicode(new HandleRef(null, msg.hwnd)))
								{
									flag3 = true;
									UnsafeNativeMethods.GetMessageW(ref msg, NativeMethods.NullHandleRef, 0, 0);
								}
								else
								{
									flag3 = false;
									UnsafeNativeMethods.GetMessageA(ref msg, NativeMethods.NullHandleRef, 0, 0);
								}
								if (msg.message == 18)
								{
									Application.ThreadContext.FromCurrent().DisposeThreadWindows();
									if (reason != -1)
									{
										UnsafeNativeMethods.PostQuitMessage((int)msg.wParam);
									}
									flag = false;
									break;
								}
								if (!msoComponent2.FPreTranslateMessage(ref msg))
								{
									UnsafeNativeMethods.TranslateMessage(ref msg);
									if (flag3)
									{
										UnsafeNativeMethods.DispatchMessageW(ref msg);
									}
									else
									{
										UnsafeNativeMethods.DispatchMessageA(ref msg);
									}
								}
							}
						}
						else
						{
							if (reason == 2)
							{
								break;
							}
							if (reason == -2)
							{
								break;
							}
							bool flag4 = false;
							if (this.OleComponents != null)
							{
								foreach (object obj in this.OleComponents.Values)
								{
									Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry2 = (Application.ComponentManager.ComponentHashtableEntry)obj;
									flag4 |= componentHashtableEntry2.component.FDoIdle(-1);
								}
							}
							flag = msoComponent2.FContinueMessageLoop(reason, pvLoopData, null);
							if (flag)
							{
								if (flag4)
								{
									UnsafeNativeMethods.MsgWaitForMultipleObjectsEx(0, IntPtr.Zero, 100, 255, 4);
								}
								else if (!UnsafeNativeMethods.PeekMessage(ref msg, NativeMethods.NullHandleRef, 0, 0, 0))
								{
									UnsafeNativeMethods.WaitMessage();
								}
							}
						}
					}
				}
				finally
				{
					this.currentState = num2;
					this.activeComponent = msoComponent;
				}
				return !flag;
			}

			// Token: 0x06005512 RID: 21778 RVA: 0x001651D0 File Offset: 0x001633D0
			bool UnsafeNativeMethods.IMsoComponentManager.FCreateSubComponentManager(object punkOuter, object punkServProv, ref Guid riid, out IntPtr ppvObj)
			{
				ppvObj = IntPtr.Zero;
				return false;
			}

			// Token: 0x06005513 RID: 21779 RVA: 0x001651DB File Offset: 0x001633DB
			bool UnsafeNativeMethods.IMsoComponentManager.FGetParentComponentManager(out UnsafeNativeMethods.IMsoComponentManager ppicm)
			{
				ppicm = null;
				return false;
			}

			// Token: 0x06005514 RID: 21780 RVA: 0x001651E4 File Offset: 0x001633E4
			bool UnsafeNativeMethods.IMsoComponentManager.FGetActiveComponent(int dwgac, UnsafeNativeMethods.IMsoComponent[] ppic, NativeMethods.MSOCRINFOSTRUCT info, int dwReserved)
			{
				UnsafeNativeMethods.IMsoComponent msoComponent = null;
				if (dwgac == 0)
				{
					msoComponent = this.activeComponent;
				}
				else if (dwgac == 1)
				{
					msoComponent = this.trackingComponent;
				}
				else if (dwgac == 2)
				{
					if (this.trackingComponent != null)
					{
						msoComponent = this.trackingComponent;
					}
					else
					{
						msoComponent = this.activeComponent;
					}
				}
				if (ppic != null)
				{
					ppic[0] = msoComponent;
				}
				if (info != null && msoComponent != null)
				{
					foreach (object obj in this.OleComponents.Values)
					{
						Application.ComponentManager.ComponentHashtableEntry componentHashtableEntry = (Application.ComponentManager.ComponentHashtableEntry)obj;
						if (componentHashtableEntry.component == msoComponent)
						{
							info = componentHashtableEntry.componentInfo;
							break;
						}
					}
				}
				return msoComponent != null;
			}

			// Token: 0x0400376E RID: 14190
			private Hashtable oleComponents;

			// Token: 0x0400376F RID: 14191
			private int cookieCounter;

			// Token: 0x04003770 RID: 14192
			private UnsafeNativeMethods.IMsoComponent activeComponent;

			// Token: 0x04003771 RID: 14193
			private UnsafeNativeMethods.IMsoComponent trackingComponent;

			// Token: 0x04003772 RID: 14194
			private int currentState;

			// Token: 0x02000888 RID: 2184
			private class ComponentHashtableEntry
			{
				// Token: 0x040043E3 RID: 17379
				public UnsafeNativeMethods.IMsoComponent component;

				// Token: 0x040043E4 RID: 17380
				public NativeMethods.MSOCRINFOSTRUCT componentInfo;
			}
		}

		// Token: 0x02000546 RID: 1350
		internal sealed class ThreadContext : MarshalByRefObject, UnsafeNativeMethods.IMsoComponent
		{
			// Token: 0x06005516 RID: 21782 RVA: 0x00165298 File Offset: 0x00163498
			public ThreadContext()
			{
				IntPtr zero = IntPtr.Zero;
				UnsafeNativeMethods.DuplicateHandle(new HandleRef(null, SafeNativeMethods.GetCurrentProcess()), new HandleRef(null, SafeNativeMethods.GetCurrentThread()), new HandleRef(null, SafeNativeMethods.GetCurrentProcess()), ref zero, 0, false, 2);
				this.handle = zero;
				this.id = SafeNativeMethods.GetCurrentThreadId();
				this.messageLoopCount = 0;
				Application.ThreadContext.currentThreadContext = this;
				Application.ThreadContext.contextHash[this.id] = this;
			}

			// Token: 0x17001467 RID: 5223
			// (get) Token: 0x06005517 RID: 21783 RVA: 0x00165324 File Offset: 0x00163524
			public ApplicationContext ApplicationContext
			{
				get
				{
					return this.applicationContext;
				}
			}

			// Token: 0x17001468 RID: 5224
			// (get) Token: 0x06005518 RID: 21784 RVA: 0x0016532C File Offset: 0x0016352C
			internal UnsafeNativeMethods.IMsoComponentManager ComponentManager
			{
				get
				{
					if (this.componentManager == null)
					{
						if (this.fetchingComponentManager)
						{
							return null;
						}
						this.fetchingComponentManager = true;
						try
						{
							UnsafeNativeMethods.IMsoComponentManager msoComponentManager = null;
							Application.OleRequired();
							IntPtr intPtr = (IntPtr)0;
							if (NativeMethods.Succeeded(UnsafeNativeMethods.CoRegisterMessageFilter(NativeMethods.NullHandleRef, ref intPtr)) && intPtr != (IntPtr)0)
							{
								IntPtr intPtr2 = (IntPtr)0;
								UnsafeNativeMethods.CoRegisterMessageFilter(new HandleRef(null, intPtr), ref intPtr2);
								object obj = Marshal.GetObjectForIUnknown(intPtr);
								Marshal.Release(intPtr);
								UnsafeNativeMethods.IOleServiceProvider oleServiceProvider = obj as UnsafeNativeMethods.IOleServiceProvider;
								if (oleServiceProvider != null)
								{
									try
									{
										IntPtr zero = IntPtr.Zero;
										Guid guid = new Guid("000C060B-0000-0000-C000-000000000046");
										Guid guid2 = new Guid("{000C0601-0000-0000-C000-000000000046}");
										int hr = oleServiceProvider.QueryService(ref guid, ref guid2, out zero);
										if (NativeMethods.Succeeded(hr) && zero != IntPtr.Zero)
										{
											IntPtr intPtr3;
											try
											{
												Guid guid3 = typeof(UnsafeNativeMethods.IMsoComponentManager).GUID;
												hr = Marshal.QueryInterface(zero, ref guid3, out intPtr3);
											}
											finally
											{
												Marshal.Release(zero);
											}
											if (NativeMethods.Succeeded(hr) && intPtr3 != IntPtr.Zero)
											{
												try
												{
													msoComponentManager = ComponentManagerBroker.GetComponentManager(intPtr3);
												}
												finally
												{
													Marshal.Release(intPtr3);
												}
											}
											if (msoComponentManager != null)
											{
												if (intPtr == zero)
												{
													obj = null;
												}
												this.externalComponentManager = true;
												AppDomain.CurrentDomain.DomainUnload += this.OnDomainUnload;
												AppDomain.CurrentDomain.ProcessExit += this.OnDomainUnload;
											}
										}
									}
									catch
									{
									}
								}
								if (obj != null && Marshal.IsComObject(obj))
								{
									Marshal.ReleaseComObject(obj);
								}
							}
							if (msoComponentManager == null)
							{
								msoComponentManager = new Application.ComponentManager();
								this.externalComponentManager = false;
							}
							if (msoComponentManager != null && this.componentID == -1)
							{
								IntPtr value;
								bool flag = msoComponentManager.FRegisterComponent(this, new NativeMethods.MSOCRINFOSTRUCT
								{
									cbSize = Marshal.SizeOf(typeof(NativeMethods.MSOCRINFOSTRUCT)),
									uIdleTimeInterval = 0,
									grfcrf = 9,
									grfcadvf = 1
								}, out value);
								this.componentID = (int)((long)value);
								if (flag && !(msoComponentManager is Application.ComponentManager))
								{
									this.messageLoopCount++;
								}
								this.componentManager = msoComponentManager;
							}
						}
						finally
						{
							this.fetchingComponentManager = false;
						}
					}
					return this.componentManager;
				}
			}

			// Token: 0x17001469 RID: 5225
			// (get) Token: 0x06005519 RID: 21785 RVA: 0x001655B8 File Offset: 0x001637B8
			internal bool CustomThreadExceptionHandlerAttached
			{
				get
				{
					return this.threadExceptionHandler != null;
				}
			}

			// Token: 0x0600551A RID: 21786 RVA: 0x001655C4 File Offset: 0x001637C4
			internal Application.ParkingWindow GetParkingWindow(DpiAwarenessContext context)
			{
				Application.ParkingWindow result;
				lock (this)
				{
					Application.ParkingWindow parkingWindow = this.GetParkingWindowForContext(context);
					if (parkingWindow == null)
					{
						IntSecurity.ManipulateWndProcAndHandles.Assert();
						try
						{
							using (DpiHelper.EnterDpiAwarenessScope(context))
							{
								parkingWindow = new Application.ParkingWindow();
							}
							this.parkingWindows.Add(parkingWindow);
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
						}
					}
					result = parkingWindow;
				}
				return result;
			}

			// Token: 0x0600551B RID: 21787 RVA: 0x00165658 File Offset: 0x00163858
			internal Application.ParkingWindow GetParkingWindowForContext(DpiAwarenessContext context)
			{
				if (this.parkingWindows.Count == 0)
				{
					return null;
				}
				if (!DpiHelper.EnableDpiChangedHighDpiImprovements || CommonUnsafeNativeMethods.TryFindDpiAwarenessContextsEqual(context, DpiAwarenessContext.DPI_AWARENESS_CONTEXT_UNSPECIFIED))
				{
					return this.parkingWindows[0];
				}
				foreach (Application.ParkingWindow parkingWindow in this.parkingWindows)
				{
					if (CommonUnsafeNativeMethods.TryFindDpiAwarenessContextsEqual(parkingWindow.DpiAwarenessContext, context))
					{
						return parkingWindow;
					}
				}
				return null;
			}

			// Token: 0x1700146A RID: 5226
			// (get) Token: 0x0600551C RID: 21788 RVA: 0x001656E8 File Offset: 0x001638E8
			// (set) Token: 0x0600551D RID: 21789 RVA: 0x00165711 File Offset: 0x00163911
			internal Control ActivatingControl
			{
				get
				{
					if (this.activatingControlRef != null && this.activatingControlRef.IsAlive)
					{
						return this.activatingControlRef.Target as Control;
					}
					return null;
				}
				set
				{
					if (value != null)
					{
						this.activatingControlRef = new WeakReference(value);
						return;
					}
					this.activatingControlRef = null;
				}
			}

			// Token: 0x1700146B RID: 5227
			// (get) Token: 0x0600551E RID: 21790 RVA: 0x0016572C File Offset: 0x0016392C
			internal Control MarshalingControl
			{
				get
				{
					Control result;
					lock (this)
					{
						if (this.marshalingControl == null)
						{
							this.marshalingControl = new Application.MarshalingControl();
						}
						result = this.marshalingControl;
					}
					return result;
				}
			}

			// Token: 0x0600551F RID: 21791 RVA: 0x0016577C File Offset: 0x0016397C
			internal void AddMessageFilter(IMessageFilter f)
			{
				if (this.messageFilters == null)
				{
					this.messageFilters = new ArrayList();
				}
				if (f != null)
				{
					this.SetState(16, false);
					if (this.messageFilters.Count > 0 && f is IMessageModifyAndFilter)
					{
						this.messageFilters.Insert(0, f);
						return;
					}
					this.messageFilters.Add(f);
				}
			}

			// Token: 0x06005520 RID: 21792 RVA: 0x001657DC File Offset: 0x001639DC
			internal void BeginModalMessageLoop(ApplicationContext context)
			{
				bool flag = this.ourModalLoop;
				this.ourModalLoop = true;
				try
				{
					UnsafeNativeMethods.IMsoComponentManager msoComponentManager = this.ComponentManager;
					if (msoComponentManager != null)
					{
						msoComponentManager.OnComponentEnterState((IntPtr)this.componentID, 1, 0, 0, 0, 0);
					}
				}
				finally
				{
					this.ourModalLoop = flag;
				}
				this.DisableWindowsForModalLoop(false, context);
				this.modalCount++;
				if (this.enterModalHandler != null && this.modalCount == 1)
				{
					this.enterModalHandler(Thread.CurrentThread, EventArgs.Empty);
				}
			}

			// Token: 0x06005521 RID: 21793 RVA: 0x00165870 File Offset: 0x00163A70
			internal void DisableWindowsForModalLoop(bool onlyWinForms, ApplicationContext context)
			{
				Application.ThreadWindows previousThreadWindows = this.threadWindows;
				this.threadWindows = new Application.ThreadWindows(onlyWinForms);
				this.threadWindows.Enable(false);
				this.threadWindows.previousThreadWindows = previousThreadWindows;
				Application.ModalApplicationContext modalApplicationContext = context as Application.ModalApplicationContext;
				if (modalApplicationContext != null)
				{
					modalApplicationContext.DisableThreadWindows(true, onlyWinForms);
				}
			}

			// Token: 0x06005522 RID: 21794 RVA: 0x001658BC File Offset: 0x00163ABC
			internal void Dispose(bool postQuit)
			{
				lock (this)
				{
					try
					{
						int num = this.disposeCount;
						this.disposeCount = num + 1;
						if (num == 0)
						{
							if (this.messageLoopCount > 0 && postQuit)
							{
								this.PostQuit();
							}
							else
							{
								bool flag2 = SafeNativeMethods.GetCurrentThreadId() == this.id;
								try
								{
									if (flag2)
									{
										if (this.componentManager != null)
										{
											this.RevokeComponent();
										}
										this.DisposeThreadWindows();
										try
										{
											Application.RaiseThreadExit();
										}
										finally
										{
											if (this.GetState(1) && !this.GetState(2))
											{
												this.SetState(1, false);
												UnsafeNativeMethods.OleUninitialize();
											}
										}
									}
								}
								finally
								{
									if (this.handle != IntPtr.Zero)
									{
										UnsafeNativeMethods.CloseHandle(new HandleRef(this, this.handle));
										this.handle = IntPtr.Zero;
									}
									try
									{
										if (Application.ThreadContext.totalMessageLoopCount == 0)
										{
											Application.RaiseExit();
										}
									}
									finally
									{
										object obj = Application.ThreadContext.tcInternalSyncObject;
										lock (obj)
										{
											Application.ThreadContext.contextHash.Remove(this.id);
										}
										if (Application.ThreadContext.currentThreadContext == this)
										{
											Application.ThreadContext.currentThreadContext = null;
										}
									}
								}
							}
							GC.SuppressFinalize(this);
						}
					}
					finally
					{
						this.disposeCount--;
					}
				}
			}

			// Token: 0x06005523 RID: 21795 RVA: 0x00165A94 File Offset: 0x00163C94
			private void DisposeParkingWindow()
			{
				if (this.parkingWindows.Count != 0)
				{
					int num;
					int windowThreadProcessId = SafeNativeMethods.GetWindowThreadProcessId(new HandleRef(this.parkingWindows[0], this.parkingWindows[0].Handle), out num);
					int currentThreadId = SafeNativeMethods.GetCurrentThreadId();
					for (int i = 0; i < this.parkingWindows.Count; i++)
					{
						if (windowThreadProcessId == currentThreadId)
						{
							this.parkingWindows[i].Destroy();
						}
						else
						{
							this.parkingWindows[i] = null;
						}
					}
					this.parkingWindows.Clear();
				}
			}

			// Token: 0x06005524 RID: 21796 RVA: 0x00165B24 File Offset: 0x00163D24
			internal void DisposeThreadWindows()
			{
				try
				{
					if (this.applicationContext != null)
					{
						this.applicationContext.Dispose();
						this.applicationContext = null;
					}
					Application.ThreadWindows threadWindows = new Application.ThreadWindows(true);
					threadWindows.Dispose();
					this.DisposeParkingWindow();
				}
				catch
				{
				}
			}

			// Token: 0x06005525 RID: 21797 RVA: 0x00165B74 File Offset: 0x00163D74
			internal void EnableWindowsForModalLoop(bool onlyWinForms, ApplicationContext context)
			{
				if (this.threadWindows != null)
				{
					this.threadWindows.Enable(true);
					this.threadWindows = this.threadWindows.previousThreadWindows;
				}
				Application.ModalApplicationContext modalApplicationContext = context as Application.ModalApplicationContext;
				if (modalApplicationContext != null)
				{
					modalApplicationContext.DisableThreadWindows(false, onlyWinForms);
				}
			}

			// Token: 0x06005526 RID: 21798 RVA: 0x00165BB8 File Offset: 0x00163DB8
			internal void EndModalMessageLoop(ApplicationContext context)
			{
				this.EnableWindowsForModalLoop(false, context);
				bool flag = this.ourModalLoop;
				this.ourModalLoop = true;
				try
				{
					UnsafeNativeMethods.IMsoComponentManager msoComponentManager = this.ComponentManager;
					if (msoComponentManager != null)
					{
						msoComponentManager.FOnComponentExitState((IntPtr)this.componentID, 1, 0, 0, 0);
					}
				}
				finally
				{
					this.ourModalLoop = flag;
				}
				this.modalCount--;
				if (this.leaveModalHandler != null && this.modalCount == 0)
				{
					this.leaveModalHandler(Thread.CurrentThread, EventArgs.Empty);
				}
			}

			// Token: 0x06005527 RID: 21799 RVA: 0x00165C48 File Offset: 0x00163E48
			internal static void ExitApplication()
			{
				Application.ThreadContext.ExitCommon(true);
			}

			// Token: 0x06005528 RID: 21800 RVA: 0x00165C50 File Offset: 0x00163E50
			private static void ExitCommon(bool disposing)
			{
				object obj = Application.ThreadContext.tcInternalSyncObject;
				lock (obj)
				{
					if (Application.ThreadContext.contextHash != null)
					{
						Application.ThreadContext[] array = new Application.ThreadContext[Application.ThreadContext.contextHash.Values.Count];
						Application.ThreadContext.contextHash.Values.CopyTo(array, 0);
						for (int i = 0; i < array.Length; i++)
						{
							if (array[i].ApplicationContext != null)
							{
								array[i].ApplicationContext.ExitThread();
							}
							else
							{
								array[i].Dispose(disposing);
							}
						}
					}
				}
			}

			// Token: 0x06005529 RID: 21801 RVA: 0x00165CE8 File Offset: 0x00163EE8
			internal static void ExitDomain()
			{
				Application.ThreadContext.ExitCommon(false);
			}

			// Token: 0x0600552A RID: 21802 RVA: 0x00165CF0 File Offset: 0x00163EF0
			~ThreadContext()
			{
				if (this.handle != IntPtr.Zero)
				{
					UnsafeNativeMethods.CloseHandle(new HandleRef(this, this.handle));
					this.handle = IntPtr.Zero;
				}
			}

			// Token: 0x0600552B RID: 21803 RVA: 0x00165D48 File Offset: 0x00163F48
			internal void FormActivated(bool activate)
			{
				if (activate)
				{
					UnsafeNativeMethods.IMsoComponentManager msoComponentManager = this.ComponentManager;
					if (msoComponentManager != null && !(msoComponentManager is Application.ComponentManager))
					{
						msoComponentManager.FOnComponentActivate((IntPtr)this.componentID);
					}
				}
			}

			// Token: 0x0600552C RID: 21804 RVA: 0x00165D7C File Offset: 0x00163F7C
			internal void TrackInput(bool track)
			{
				if (track != this.GetState(32))
				{
					UnsafeNativeMethods.IMsoComponentManager msoComponentManager = this.ComponentManager;
					if (msoComponentManager != null && !(msoComponentManager is Application.ComponentManager))
					{
						msoComponentManager.FSetTrackingComponent((IntPtr)this.componentID, track);
						this.SetState(32, track);
					}
				}
			}

			// Token: 0x0600552D RID: 21805 RVA: 0x00165DC4 File Offset: 0x00163FC4
			internal static Application.ThreadContext FromCurrent()
			{
				Application.ThreadContext threadContext = Application.ThreadContext.currentThreadContext;
				if (threadContext == null)
				{
					threadContext = new Application.ThreadContext();
				}
				return threadContext;
			}

			// Token: 0x0600552E RID: 21806 RVA: 0x00165DE4 File Offset: 0x00163FE4
			internal static Application.ThreadContext FromId(int id)
			{
				Application.ThreadContext threadContext = (Application.ThreadContext)Application.ThreadContext.contextHash[id];
				if (threadContext == null && id == SafeNativeMethods.GetCurrentThreadId())
				{
					threadContext = new Application.ThreadContext();
				}
				return threadContext;
			}

			// Token: 0x0600552F RID: 21807 RVA: 0x00165E19 File Offset: 0x00164019
			internal bool GetAllowQuit()
			{
				return Application.ThreadContext.totalMessageLoopCount > 0 && Application.ThreadContext.baseLoopReason == -1;
			}

			// Token: 0x06005530 RID: 21808 RVA: 0x00165E2D File Offset: 0x0016402D
			internal IntPtr GetHandle()
			{
				return this.handle;
			}

			// Token: 0x06005531 RID: 21809 RVA: 0x00165E35 File Offset: 0x00164035
			internal int GetId()
			{
				return this.id;
			}

			// Token: 0x06005532 RID: 21810 RVA: 0x00165E3D File Offset: 0x0016403D
			internal CultureInfo GetCulture()
			{
				if (this.culture == null || this.culture.LCID != SafeNativeMethods.GetThreadLocale())
				{
					this.culture = new CultureInfo(SafeNativeMethods.GetThreadLocale());
				}
				return this.culture;
			}

			// Token: 0x06005533 RID: 21811 RVA: 0x00165E6F File Offset: 0x0016406F
			internal bool GetMessageLoop()
			{
				return this.GetMessageLoop(false);
			}

			// Token: 0x06005534 RID: 21812 RVA: 0x00165E78 File Offset: 0x00164078
			internal bool GetMessageLoop(bool mustBeActive)
			{
				if (this.messageLoopCount > ((mustBeActive && this.externalComponentManager) ? 1 : 0))
				{
					return true;
				}
				if (this.ComponentManager != null && this.externalComponentManager)
				{
					if (!mustBeActive)
					{
						return true;
					}
					UnsafeNativeMethods.IMsoComponent[] array = new UnsafeNativeMethods.IMsoComponent[1];
					if (this.ComponentManager.FGetActiveComponent(0, array, null, 0) && array[0] == this)
					{
						return true;
					}
				}
				Application.MessageLoopCallback messageLoopCallback = this.messageLoopCallback;
				return messageLoopCallback != null && messageLoopCallback();
			}

			// Token: 0x06005535 RID: 21813 RVA: 0x00165EE5 File Offset: 0x001640E5
			private bool GetState(int bit)
			{
				return (this.threadState & bit) != 0;
			}

			// Token: 0x06005536 RID: 21814 RVA: 0x0000DE8C File Offset: 0x0000C08C
			public override object InitializeLifetimeService()
			{
				return null;
			}

			// Token: 0x06005537 RID: 21815 RVA: 0x00165EF2 File Offset: 0x001640F2
			internal bool IsValidComponentId()
			{
				return this.componentID != -1;
			}

			// Token: 0x06005538 RID: 21816 RVA: 0x00165F00 File Offset: 0x00164100
			internal ApartmentState OleRequired()
			{
				Thread currentThread = Thread.CurrentThread;
				if (!this.GetState(1))
				{
					int num = UnsafeNativeMethods.OleInitialize();
					this.SetState(1, true);
					if (num == -2147417850)
					{
						this.SetState(2, true);
					}
				}
				if (this.GetState(2))
				{
					return ApartmentState.MTA;
				}
				return ApartmentState.STA;
			}

			// Token: 0x06005539 RID: 21817 RVA: 0x00165F46 File Offset: 0x00164146
			private void OnAppThreadExit(object sender, EventArgs e)
			{
				this.Dispose(true);
			}

			// Token: 0x0600553A RID: 21818 RVA: 0x00165F4F File Offset: 0x0016414F
			[PrePrepareMethod]
			private void OnDomainUnload(object sender, EventArgs e)
			{
				this.RevokeComponent();
				Application.ThreadContext.ExitDomain();
			}

			// Token: 0x0600553B RID: 21819 RVA: 0x00165F5C File Offset: 0x0016415C
			internal void OnThreadException(Exception t)
			{
				if (this.GetState(4))
				{
					return;
				}
				this.SetState(4, true);
				try
				{
					if (this.threadExceptionHandler != null)
					{
						this.threadExceptionHandler(Thread.CurrentThread, new ThreadExceptionEventArgs(t));
					}
					else if (SystemInformation.UserInteractive)
					{
						ThreadExceptionDialog threadExceptionDialog = new ThreadExceptionDialog(t);
						DialogResult dialogResult = DialogResult.OK;
						IntSecurity.ModifyFocus.Assert();
						try
						{
							dialogResult = threadExceptionDialog.ShowDialog();
						}
						finally
						{
							CodeAccessPermission.RevertAssert();
							threadExceptionDialog.Dispose();
						}
						if (dialogResult != DialogResult.Abort)
						{
							if (dialogResult == DialogResult.Yes)
							{
								WarningException ex = t as WarningException;
								if (ex != null)
								{
									Help.ShowHelp(null, ex.HelpUrl, ex.HelpTopic);
								}
							}
						}
						else
						{
							Application.ExitInternal();
							new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Assert();
							Environment.Exit(0);
						}
					}
				}
				finally
				{
					this.SetState(4, false);
				}
			}

			// Token: 0x0600553C RID: 21820 RVA: 0x00166030 File Offset: 0x00164230
			internal void PostQuit()
			{
				UnsafeNativeMethods.PostThreadMessage(this.id, 18, IntPtr.Zero, IntPtr.Zero);
				this.SetState(8, true);
			}

			// Token: 0x0600553D RID: 21821 RVA: 0x00166052 File Offset: 0x00164252
			internal void RegisterMessageLoop(Application.MessageLoopCallback callback)
			{
				this.messageLoopCallback = callback;
			}

			// Token: 0x0600553E RID: 21822 RVA: 0x0016605B File Offset: 0x0016425B
			internal void RemoveMessageFilter(IMessageFilter f)
			{
				if (this.messageFilters != null)
				{
					this.SetState(16, false);
					this.messageFilters.Remove(f);
				}
			}

			// Token: 0x0600553F RID: 21823 RVA: 0x0016607C File Offset: 0x0016427C
			internal void RunMessageLoop(int reason, ApplicationContext context)
			{
				IntPtr userCookie = IntPtr.Zero;
				if (Application.useVisualStyles)
				{
					userCookie = UnsafeNativeMethods.ThemingScope.Activate();
				}
				try
				{
					this.RunMessageLoopInner(reason, context);
				}
				finally
				{
					UnsafeNativeMethods.ThemingScope.Deactivate(userCookie);
				}
			}

			// Token: 0x06005540 RID: 21824 RVA: 0x001660C0 File Offset: 0x001642C0
			private void RunMessageLoopInner(int reason, ApplicationContext context)
			{
				if (reason == 4 && !SystemInformation.UserInteractive)
				{
					throw new InvalidOperationException(SR.GetString("CantShowModalOnNonInteractive"));
				}
				if (reason == -1)
				{
					this.SetState(8, false);
				}
				if (Application.ThreadContext.totalMessageLoopCount++ == 0)
				{
					Application.ThreadContext.baseLoopReason = reason;
				}
				this.messageLoopCount++;
				if (reason == -1)
				{
					if (this.messageLoopCount != 1)
					{
						throw new InvalidOperationException(SR.GetString("CantNestMessageLoops"));
					}
					this.applicationContext = context;
					this.applicationContext.ThreadExit += this.OnAppThreadExit;
					if (this.applicationContext.MainForm != null)
					{
						this.applicationContext.MainForm.Visible = true;
					}
					DpiHelper.InitializeDpiHelperForWinforms();
					AccessibilityImprovements.ValidateLevels();
				}
				Form form = this.currentForm;
				if (context != null)
				{
					this.currentForm = context.MainForm;
				}
				bool flag = false;
				bool flag2 = false;
				HandleRef hWnd = new HandleRef(null, IntPtr.Zero);
				if (reason == -2)
				{
					flag2 = true;
				}
				if (reason == 4 || reason == 5)
				{
					flag = true;
					bool flag3 = this.currentForm != null && this.currentForm.Enabled;
					this.BeginModalMessageLoop(context);
					hWnd = new HandleRef(null, UnsafeNativeMethods.GetWindowLong(new HandleRef(this.currentForm, this.currentForm.Handle), -8));
					if (hWnd.Handle != IntPtr.Zero)
					{
						if (SafeNativeMethods.IsWindowEnabled(hWnd))
						{
							SafeNativeMethods.EnableWindow(hWnd, false);
						}
						else
						{
							hWnd = new HandleRef(null, IntPtr.Zero);
						}
					}
					if (this.currentForm != null && this.currentForm.IsHandleCreated && SafeNativeMethods.IsWindowEnabled(new HandleRef(this.currentForm, this.currentForm.Handle)) != flag3)
					{
						SafeNativeMethods.EnableWindow(new HandleRef(this.currentForm, this.currentForm.Handle), flag3);
					}
				}
				try
				{
					if (this.messageLoopCount == 1)
					{
						WindowsFormsSynchronizationContext.InstallIfNeeded();
					}
					if (flag && this.currentForm != null)
					{
						this.currentForm.Visible = true;
					}
					if ((!flag && !flag2) || this.ComponentManager is Application.ComponentManager)
					{
						bool flag4 = this.ComponentManager.FPushMessageLoop((IntPtr)this.componentID, reason, 0);
					}
					else if (reason == 2 || reason == -2)
					{
						bool flag4 = this.LocalModalMessageLoop(null);
					}
					else
					{
						bool flag4 = this.LocalModalMessageLoop(this.currentForm);
					}
				}
				finally
				{
					if (flag)
					{
						this.EndModalMessageLoop(context);
						if (hWnd.Handle != IntPtr.Zero)
						{
							SafeNativeMethods.EnableWindow(hWnd, true);
						}
					}
					this.currentForm = form;
					Application.ThreadContext.totalMessageLoopCount--;
					this.messageLoopCount--;
					if (this.messageLoopCount == 0)
					{
						WindowsFormsSynchronizationContext.Uninstall(false);
					}
					if (reason == -1)
					{
						this.Dispose(true);
					}
					else if (this.messageLoopCount == 0 && this.componentManager != null)
					{
						this.RevokeComponent();
					}
				}
			}

			// Token: 0x06005541 RID: 21825 RVA: 0x00166384 File Offset: 0x00164584
			private bool LocalModalMessageLoop(Form form)
			{
				bool result;
				try
				{
					NativeMethods.MSG msg = default(NativeMethods.MSG);
					bool flag = true;
					while (flag)
					{
						bool flag2 = UnsafeNativeMethods.PeekMessage(ref msg, NativeMethods.NullHandleRef, 0, 0, 0);
						if (flag2)
						{
							bool flag3;
							if (msg.hwnd != IntPtr.Zero && SafeNativeMethods.IsWindowUnicode(new HandleRef(null, msg.hwnd)))
							{
								flag3 = true;
								if (!UnsafeNativeMethods.GetMessageW(ref msg, NativeMethods.NullHandleRef, 0, 0))
								{
									continue;
								}
							}
							else
							{
								flag3 = false;
								if (!UnsafeNativeMethods.GetMessageA(ref msg, NativeMethods.NullHandleRef, 0, 0))
								{
									continue;
								}
							}
							if (!this.PreTranslateMessage(ref msg))
							{
								UnsafeNativeMethods.TranslateMessage(ref msg);
								if (flag3)
								{
									UnsafeNativeMethods.DispatchMessageW(ref msg);
								}
								else
								{
									UnsafeNativeMethods.DispatchMessageA(ref msg);
								}
							}
							if (form != null)
							{
								flag = !form.CheckCloseDialog(false);
							}
						}
						else
						{
							if (form == null)
							{
								break;
							}
							if (!UnsafeNativeMethods.PeekMessage(ref msg, NativeMethods.NullHandleRef, 0, 0, 0))
							{
								UnsafeNativeMethods.WaitMessage();
							}
						}
					}
					result = flag;
				}
				catch
				{
					result = false;
				}
				return result;
			}

			// Token: 0x06005542 RID: 21826 RVA: 0x00166478 File Offset: 0x00164678
			internal bool ProcessFilters(ref NativeMethods.MSG msg, out bool modified)
			{
				bool result = false;
				modified = false;
				if (this.messageFilters != null && !this.GetState(16) && (LocalAppContextSwitches.DontSupportReentrantFilterMessage || this.inProcessFilters == 0))
				{
					if (this.messageFilters.Count > 0)
					{
						this.messageFilterSnapshot = new IMessageFilter[this.messageFilters.Count];
						this.messageFilters.CopyTo(this.messageFilterSnapshot);
					}
					else
					{
						this.messageFilterSnapshot = null;
					}
					this.SetState(16, true);
				}
				this.inProcessFilters++;
				try
				{
					if (this.messageFilterSnapshot != null)
					{
						int num = this.messageFilterSnapshot.Length;
						Message message = Message.Create(msg.hwnd, msg.message, msg.wParam, msg.lParam);
						for (int i = 0; i < num; i++)
						{
							IMessageFilter messageFilter = this.messageFilterSnapshot[i];
							bool flag = messageFilter.PreFilterMessage(ref message);
							if (messageFilter is IMessageModifyAndFilter)
							{
								msg.hwnd = message.HWnd;
								msg.message = message.Msg;
								msg.wParam = message.WParam;
								msg.lParam = message.LParam;
								modified = true;
							}
							if (flag)
							{
								result = true;
								break;
							}
						}
					}
				}
				finally
				{
					this.inProcessFilters--;
				}
				return result;
			}

			// Token: 0x06005543 RID: 21827 RVA: 0x001665C0 File Offset: 0x001647C0
			internal bool PreTranslateMessage(ref NativeMethods.MSG msg)
			{
				bool flag = false;
				if (this.ProcessFilters(ref msg, out flag))
				{
					return true;
				}
				if (msg.message >= 256 && msg.message <= 264)
				{
					if (msg.message == 258)
					{
						int num = 21364736;
						if ((int)((long)msg.wParam) == 3 && ((int)((long)msg.lParam) & num) == num && Debugger.IsAttached)
						{
							Debugger.Break();
						}
					}
					Control control = Control.FromChildHandleInternal(msg.hwnd);
					bool flag2 = false;
					Message message = Message.Create(msg.hwnd, msg.message, msg.wParam, msg.lParam);
					if (control != null)
					{
						if (NativeWindow.WndProcShouldBeDebuggable)
						{
							if (Control.PreProcessControlMessageInternal(control, ref message) == PreProcessControlState.MessageProcessed)
							{
								flag2 = true;
								goto IL_104;
							}
							goto IL_104;
						}
						else
						{
							try
							{
								if (Control.PreProcessControlMessageInternal(control, ref message) == PreProcessControlState.MessageProcessed)
								{
									flag2 = true;
								}
								goto IL_104;
							}
							catch (Exception t)
							{
								this.OnThreadException(t);
								goto IL_104;
							}
						}
					}
					IntPtr ancestor = UnsafeNativeMethods.GetAncestor(new HandleRef(null, msg.hwnd), 2);
					if (ancestor != IntPtr.Zero && UnsafeNativeMethods.IsDialogMessage(new HandleRef(null, ancestor), ref msg))
					{
						return true;
					}
					IL_104:
					msg.wParam = message.WParam;
					msg.lParam = message.LParam;
					if (flag2)
					{
						return true;
					}
				}
				return false;
			}

			// Token: 0x06005544 RID: 21828 RVA: 0x00166704 File Offset: 0x00164904
			private void RevokeComponent()
			{
				if (this.componentManager != null && this.componentID != -1)
				{
					int value = this.componentID;
					UnsafeNativeMethods.IMsoComponentManager msoComponentManager = this.componentManager;
					try
					{
						msoComponentManager.FRevokeComponent((IntPtr)value);
						if (Marshal.IsComObject(msoComponentManager))
						{
							Marshal.ReleaseComObject(msoComponentManager);
						}
					}
					finally
					{
						this.componentManager = null;
						this.componentID = -1;
					}
				}
			}

			// Token: 0x06005545 RID: 21829 RVA: 0x00166770 File Offset: 0x00164970
			internal void SetCulture(CultureInfo culture)
			{
				if (culture != null && culture.LCID != SafeNativeMethods.GetThreadLocale())
				{
					SafeNativeMethods.SetThreadLocale(culture.LCID);
				}
			}

			// Token: 0x06005546 RID: 21830 RVA: 0x0016678E File Offset: 0x0016498E
			private void SetState(int bit, bool value)
			{
				if (value)
				{
					this.threadState |= bit;
					return;
				}
				this.threadState &= ~bit;
			}

			// Token: 0x06005547 RID: 21831 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			bool UnsafeNativeMethods.IMsoComponent.FDebugMessage(IntPtr hInst, int msg, IntPtr wparam, IntPtr lparam)
			{
				return false;
			}

			// Token: 0x06005548 RID: 21832 RVA: 0x001667B1 File Offset: 0x001649B1
			bool UnsafeNativeMethods.IMsoComponent.FPreTranslateMessage(ref NativeMethods.MSG msg)
			{
				return this.PreTranslateMessage(ref msg);
			}

			// Token: 0x06005549 RID: 21833 RVA: 0x001667BA File Offset: 0x001649BA
			void UnsafeNativeMethods.IMsoComponent.OnEnterState(int uStateID, bool fEnter)
			{
				if (this.ourModalLoop)
				{
					return;
				}
				if (uStateID == 1)
				{
					if (fEnter)
					{
						this.DisableWindowsForModalLoop(true, null);
						return;
					}
					this.EnableWindowsForModalLoop(true, null);
				}
			}

			// Token: 0x0600554A RID: 21834 RVA: 0x0000704A File Offset: 0x0000524A
			void UnsafeNativeMethods.IMsoComponent.OnAppActivate(bool fActive, int dwOtherThreadID)
			{
			}

			// Token: 0x0600554B RID: 21835 RVA: 0x0000704A File Offset: 0x0000524A
			void UnsafeNativeMethods.IMsoComponent.OnLoseActivation()
			{
			}

			// Token: 0x0600554C RID: 21836 RVA: 0x0000704A File Offset: 0x0000524A
			void UnsafeNativeMethods.IMsoComponent.OnActivationChange(UnsafeNativeMethods.IMsoComponent component, bool fSameComponent, int pcrinfo, bool fHostIsActivating, int pchostinfo, int dwReserved)
			{
			}

			// Token: 0x0600554D RID: 21837 RVA: 0x001667DD File Offset: 0x001649DD
			bool UnsafeNativeMethods.IMsoComponent.FDoIdle(int grfidlef)
			{
				if (this.idleHandler != null)
				{
					this.idleHandler(Thread.CurrentThread, EventArgs.Empty);
				}
				return false;
			}

			// Token: 0x0600554E RID: 21838 RVA: 0x00166800 File Offset: 0x00164A00
			bool UnsafeNativeMethods.IMsoComponent.FContinueMessageLoop(int reason, int pvLoopData, NativeMethods.MSG[] msgPeeked)
			{
				bool result = true;
				if (msgPeeked == null && this.GetState(8))
				{
					result = false;
				}
				else
				{
					switch (reason)
					{
					case -2:
					case 2:
						if (!UnsafeNativeMethods.PeekMessage(ref this.tempMsg, NativeMethods.NullHandleRef, 0, 0, 0))
						{
							result = false;
						}
						break;
					case 1:
					{
						int num;
						SafeNativeMethods.GetWindowThreadProcessId(new HandleRef(null, UnsafeNativeMethods.GetActiveWindow()), out num);
						if (num == SafeNativeMethods.GetCurrentProcessId())
						{
							result = false;
						}
						break;
					}
					case 4:
					case 5:
						if (this.currentForm == null || this.currentForm.CheckCloseDialog(false))
						{
							result = false;
						}
						break;
					}
				}
				return result;
			}

			// Token: 0x0600554F RID: 21839 RVA: 0x0000E244 File Offset: 0x0000C444
			bool UnsafeNativeMethods.IMsoComponent.FQueryTerminate(bool fPromptUser)
			{
				return true;
			}

			// Token: 0x06005550 RID: 21840 RVA: 0x0016689B File Offset: 0x00164A9B
			void UnsafeNativeMethods.IMsoComponent.Terminate()
			{
				if (this.messageLoopCount > 0 && !(this.ComponentManager is Application.ComponentManager))
				{
					this.messageLoopCount--;
				}
				this.Dispose(false);
			}

			// Token: 0x06005551 RID: 21841 RVA: 0x000F17ED File Offset: 0x000EF9ED
			IntPtr UnsafeNativeMethods.IMsoComponent.HwndGetWindow(int dwWhich, int dwReserved)
			{
				return IntPtr.Zero;
			}

			// Token: 0x04003773 RID: 14195
			private const int STATE_OLEINITIALIZED = 1;

			// Token: 0x04003774 RID: 14196
			private const int STATE_EXTERNALOLEINIT = 2;

			// Token: 0x04003775 RID: 14197
			private const int STATE_INTHREADEXCEPTION = 4;

			// Token: 0x04003776 RID: 14198
			private const int STATE_POSTEDQUIT = 8;

			// Token: 0x04003777 RID: 14199
			private const int STATE_FILTERSNAPSHOTVALID = 16;

			// Token: 0x04003778 RID: 14200
			private const int STATE_TRACKINGCOMPONENT = 32;

			// Token: 0x04003779 RID: 14201
			private const int INVALID_ID = -1;

			// Token: 0x0400377A RID: 14202
			private static Hashtable contextHash = new Hashtable();

			// Token: 0x0400377B RID: 14203
			private static object tcInternalSyncObject = new object();

			// Token: 0x0400377C RID: 14204
			private static int totalMessageLoopCount;

			// Token: 0x0400377D RID: 14205
			private static int baseLoopReason;

			// Token: 0x0400377E RID: 14206
			[ThreadStatic]
			private static Application.ThreadContext currentThreadContext;

			// Token: 0x0400377F RID: 14207
			internal ThreadExceptionEventHandler threadExceptionHandler;

			// Token: 0x04003780 RID: 14208
			internal EventHandler idleHandler;

			// Token: 0x04003781 RID: 14209
			internal EventHandler enterModalHandler;

			// Token: 0x04003782 RID: 14210
			internal EventHandler leaveModalHandler;

			// Token: 0x04003783 RID: 14211
			private ApplicationContext applicationContext;

			// Token: 0x04003784 RID: 14212
			private List<Application.ParkingWindow> parkingWindows = new List<Application.ParkingWindow>();

			// Token: 0x04003785 RID: 14213
			private Control marshalingControl;

			// Token: 0x04003786 RID: 14214
			private CultureInfo culture;

			// Token: 0x04003787 RID: 14215
			private ArrayList messageFilters;

			// Token: 0x04003788 RID: 14216
			private IMessageFilter[] messageFilterSnapshot;

			// Token: 0x04003789 RID: 14217
			private int inProcessFilters;

			// Token: 0x0400378A RID: 14218
			private IntPtr handle;

			// Token: 0x0400378B RID: 14219
			private int id;

			// Token: 0x0400378C RID: 14220
			private int messageLoopCount;

			// Token: 0x0400378D RID: 14221
			private int threadState;

			// Token: 0x0400378E RID: 14222
			private int modalCount;

			// Token: 0x0400378F RID: 14223
			private WeakReference activatingControlRef;

			// Token: 0x04003790 RID: 14224
			private UnsafeNativeMethods.IMsoComponentManager componentManager;

			// Token: 0x04003791 RID: 14225
			private bool externalComponentManager;

			// Token: 0x04003792 RID: 14226
			private bool fetchingComponentManager;

			// Token: 0x04003793 RID: 14227
			private int componentID = -1;

			// Token: 0x04003794 RID: 14228
			private Form currentForm;

			// Token: 0x04003795 RID: 14229
			private Application.ThreadWindows threadWindows;

			// Token: 0x04003796 RID: 14230
			private NativeMethods.MSG tempMsg;

			// Token: 0x04003797 RID: 14231
			private int disposeCount;

			// Token: 0x04003798 RID: 14232
			private bool ourModalLoop;

			// Token: 0x04003799 RID: 14233
			private Application.MessageLoopCallback messageLoopCallback;
		}

		// Token: 0x02000547 RID: 1351
		internal sealed class MarshalingControl : Control
		{
			// Token: 0x06005553 RID: 21843 RVA: 0x001668DE File Offset: 0x00164ADE
			internal MarshalingControl() : base(false)
			{
				base.Visible = false;
				base.SetState2(8, false);
				base.SetTopLevel(true);
				base.CreateControl();
				this.CreateHandle();
			}

			// Token: 0x1700146C RID: 5228
			// (get) Token: 0x06005554 RID: 21844 RVA: 0x0016690C File Offset: 0x00164B0C
			protected override CreateParams CreateParams
			{
				get
				{
					CreateParams createParams = base.CreateParams;
					if (Environment.OSVersion.Platform == PlatformID.Win32NT)
					{
						createParams.Parent = (IntPtr)NativeMethods.HWND_MESSAGE;
					}
					return createParams;
				}
			}

			// Token: 0x06005555 RID: 21845 RVA: 0x0000704A File Offset: 0x0000524A
			protected override void OnLayout(LayoutEventArgs levent)
			{
			}

			// Token: 0x06005556 RID: 21846 RVA: 0x0000704A File Offset: 0x0000524A
			protected override void OnSizeChanged(EventArgs e)
			{
			}
		}

		// Token: 0x02000548 RID: 1352
		internal sealed class ParkingWindow : ContainerControl, IArrangedElement, IComponent, IDisposable
		{
			// Token: 0x06005557 RID: 21847 RVA: 0x0016693E File Offset: 0x00164B3E
			public ParkingWindow()
			{
				base.SetState2(8, false);
				base.SetState(524288, true);
				this.Text = "WindowsFormsParkingWindow";
				base.Visible = false;
			}

			// Token: 0x1700146D RID: 5229
			// (get) Token: 0x06005558 RID: 21848 RVA: 0x0016696C File Offset: 0x00164B6C
			protected override CreateParams CreateParams
			{
				get
				{
					CreateParams createParams = base.CreateParams;
					if (Environment.OSVersion.Platform == PlatformID.Win32NT)
					{
						createParams.Parent = (IntPtr)NativeMethods.HWND_MESSAGE;
					}
					return createParams;
				}
			}

			// Token: 0x06005559 RID: 21849 RVA: 0x0016699E File Offset: 0x00164B9E
			internal override void AddReflectChild()
			{
				if (this.childCount < 0)
				{
					this.childCount = 0;
				}
				this.childCount++;
			}

			// Token: 0x0600555A RID: 21850 RVA: 0x001669C0 File Offset: 0x00164BC0
			internal override void RemoveReflectChild()
			{
				this.childCount--;
				if (this.childCount < 0)
				{
					this.childCount = 0;
				}
				if (this.childCount == 0 && base.IsHandleCreated)
				{
					int num;
					int windowThreadProcessId = SafeNativeMethods.GetWindowThreadProcessId(new HandleRef(this, base.HandleInternal), out num);
					Application.ThreadContext threadContext = Application.ThreadContext.FromId(windowThreadProcessId);
					if (threadContext == null || threadContext != Application.ThreadContext.FromCurrent())
					{
						UnsafeNativeMethods.PostMessage(new HandleRef(this, base.HandleInternal), 1025, IntPtr.Zero, IntPtr.Zero);
						return;
					}
					this.CheckDestroy();
				}
			}

			// Token: 0x0600555B RID: 21851 RVA: 0x00166A4C File Offset: 0x00164C4C
			private void CheckDestroy()
			{
				if (this.childCount == 0)
				{
					IntPtr window = UnsafeNativeMethods.GetWindow(new HandleRef(this, base.Handle), 5);
					if (window == IntPtr.Zero)
					{
						this.DestroyHandle();
					}
				}
			}

			// Token: 0x0600555C RID: 21852 RVA: 0x00166A87 File Offset: 0x00164C87
			public void Destroy()
			{
				this.DestroyHandle();
			}

			// Token: 0x0600555D RID: 21853 RVA: 0x00166A8F File Offset: 0x00164C8F
			internal void ParkHandle(HandleRef handle)
			{
				if (!base.IsHandleCreated)
				{
					this.CreateHandle();
				}
				UnsafeNativeMethods.SetParent(handle, new HandleRef(this, base.Handle));
			}

			// Token: 0x0600555E RID: 21854 RVA: 0x00166AB2 File Offset: 0x00164CB2
			internal void UnparkHandle(HandleRef handle)
			{
				if (base.IsHandleCreated)
				{
					this.CheckDestroy();
				}
			}

			// Token: 0x0600555F RID: 21855 RVA: 0x0000704A File Offset: 0x0000524A
			protected override void OnLayout(LayoutEventArgs levent)
			{
			}

			// Token: 0x06005560 RID: 21856 RVA: 0x0000704A File Offset: 0x0000524A
			void IArrangedElement.PerformLayout(IArrangedElement affectedElement, string affectedProperty)
			{
			}

			// Token: 0x06005561 RID: 21857 RVA: 0x00166AC4 File Offset: 0x00164CC4
			protected override void WndProc(ref Message m)
			{
				if (m.Msg != 24)
				{
					base.WndProc(ref m);
					if (m.Msg == 528)
					{
						if (NativeMethods.Util.LOWORD((int)((long)m.WParam)) == 2)
						{
							UnsafeNativeMethods.PostMessage(new HandleRef(this, base.Handle), 1025, IntPtr.Zero, IntPtr.Zero);
							return;
						}
					}
					else if (m.Msg == 1025)
					{
						this.CheckDestroy();
					}
				}
			}

			// Token: 0x0400379A RID: 14234
			private const int WM_CHECKDESTROY = 1025;

			// Token: 0x0400379B RID: 14235
			private int childCount;
		}

		// Token: 0x02000549 RID: 1353
		private sealed class ThreadWindows
		{
			// Token: 0x06005562 RID: 21858 RVA: 0x00166B38 File Offset: 0x00164D38
			internal ThreadWindows(bool onlyWinForms)
			{
				this.windows = new IntPtr[16];
				this.onlyWinForms = onlyWinForms;
				UnsafeNativeMethods.EnumThreadWindows(SafeNativeMethods.GetCurrentThreadId(), new NativeMethods.EnumThreadWindowsCallback(this.Callback), NativeMethods.NullHandleRef);
			}

			// Token: 0x06005563 RID: 21859 RVA: 0x00166B78 File Offset: 0x00164D78
			private bool Callback(IntPtr hWnd, IntPtr lparam)
			{
				if (SafeNativeMethods.IsWindowVisible(new HandleRef(null, hWnd)) && SafeNativeMethods.IsWindowEnabled(new HandleRef(null, hWnd)))
				{
					bool flag = true;
					if (this.onlyWinForms && Control.FromHandleInternal(hWnd) == null)
					{
						flag = false;
					}
					if (flag)
					{
						if (this.windowCount == this.windows.Length)
						{
							IntPtr[] destinationArray = new IntPtr[this.windowCount * 2];
							Array.Copy(this.windows, 0, destinationArray, 0, this.windowCount);
							this.windows = destinationArray;
						}
						IntPtr[] array = this.windows;
						int num = this.windowCount;
						this.windowCount = num + 1;
						array[num] = hWnd;
					}
				}
				return true;
			}

			// Token: 0x06005564 RID: 21860 RVA: 0x00166C10 File Offset: 0x00164E10
			internal void Dispose()
			{
				for (int i = 0; i < this.windowCount; i++)
				{
					IntPtr handle = this.windows[i];
					if (UnsafeNativeMethods.IsWindow(new HandleRef(null, handle)))
					{
						Control control = Control.FromHandleInternal(handle);
						if (control != null)
						{
							control.Dispose();
						}
					}
				}
			}

			// Token: 0x06005565 RID: 21861 RVA: 0x00166C58 File Offset: 0x00164E58
			internal void Enable(bool state)
			{
				if (!this.onlyWinForms && !state)
				{
					this.activeHwnd = UnsafeNativeMethods.GetActiveWindow();
					Control activatingControl = Application.ThreadContext.FromCurrent().ActivatingControl;
					if (activatingControl != null)
					{
						this.focusedHwnd = activatingControl.Handle;
					}
					else
					{
						this.focusedHwnd = UnsafeNativeMethods.GetFocus();
					}
				}
				for (int i = 0; i < this.windowCount; i++)
				{
					IntPtr handle = this.windows[i];
					if (UnsafeNativeMethods.IsWindow(new HandleRef(null, handle)))
					{
						SafeNativeMethods.EnableWindow(new HandleRef(null, handle), state);
					}
				}
				if (!this.onlyWinForms && state)
				{
					if (this.activeHwnd != IntPtr.Zero && UnsafeNativeMethods.IsWindow(new HandleRef(null, this.activeHwnd)))
					{
						UnsafeNativeMethods.SetActiveWindow(new HandleRef(null, this.activeHwnd));
					}
					if (this.focusedHwnd != IntPtr.Zero && UnsafeNativeMethods.IsWindow(new HandleRef(null, this.focusedHwnd)))
					{
						UnsafeNativeMethods.SetFocus(new HandleRef(null, this.focusedHwnd));
					}
				}
			}

			// Token: 0x0400379C RID: 14236
			private IntPtr[] windows;

			// Token: 0x0400379D RID: 14237
			private int windowCount;

			// Token: 0x0400379E RID: 14238
			private IntPtr activeHwnd;

			// Token: 0x0400379F RID: 14239
			private IntPtr focusedHwnd;

			// Token: 0x040037A0 RID: 14240
			internal Application.ThreadWindows previousThreadWindows;

			// Token: 0x040037A1 RID: 14241
			private bool onlyWinForms = true;
		}

		// Token: 0x0200054A RID: 1354
		private class ModalApplicationContext : ApplicationContext
		{
			// Token: 0x06005566 RID: 21862 RVA: 0x00166D53 File Offset: 0x00164F53
			public ModalApplicationContext(Form modalForm) : base(modalForm)
			{
			}

			// Token: 0x06005567 RID: 21863 RVA: 0x00166D5C File Offset: 0x00164F5C
			public void DisableThreadWindows(bool disable, bool onlyWinForms)
			{
				Control control = null;
				if (base.MainForm != null && base.MainForm.IsHandleCreated)
				{
					IntPtr windowLong = UnsafeNativeMethods.GetWindowLong(new HandleRef(this, base.MainForm.Handle), -8);
					control = Control.FromHandleInternal(windowLong);
					if (control != null && control.InvokeRequired)
					{
						this.parentWindowContext = Application.GetContextForHandle(new HandleRef(this, windowLong));
					}
					else
					{
						this.parentWindowContext = null;
					}
				}
				if (this.parentWindowContext != null)
				{
					if (control == null)
					{
						control = this.parentWindowContext.ApplicationContext.MainForm;
					}
					if (disable)
					{
						control.Invoke(new Application.ModalApplicationContext.ThreadWindowCallback(this.DisableThreadWindowsCallback), new object[]
						{
							this.parentWindowContext,
							onlyWinForms
						});
						return;
					}
					control.Invoke(new Application.ModalApplicationContext.ThreadWindowCallback(this.EnableThreadWindowsCallback), new object[]
					{
						this.parentWindowContext,
						onlyWinForms
					});
				}
			}

			// Token: 0x06005568 RID: 21864 RVA: 0x00166E3C File Offset: 0x0016503C
			private void DisableThreadWindowsCallback(Application.ThreadContext context, bool onlyWinForms)
			{
				context.DisableWindowsForModalLoop(onlyWinForms, this);
			}

			// Token: 0x06005569 RID: 21865 RVA: 0x00166E46 File Offset: 0x00165046
			private void EnableThreadWindowsCallback(Application.ThreadContext context, bool onlyWinForms)
			{
				context.EnableWindowsForModalLoop(onlyWinForms, this);
			}

			// Token: 0x0600556A RID: 21866 RVA: 0x0000704A File Offset: 0x0000524A
			protected override void ExitThreadCore()
			{
			}

			// Token: 0x040037A2 RID: 14242
			private Application.ThreadContext parentWindowContext;

			// Token: 0x02000889 RID: 2185
			// (Invoke) Token: 0x0600707F RID: 28799
			private delegate void ThreadWindowCallback(Application.ThreadContext context, bool onlyWinForms);
		}
	}
}
