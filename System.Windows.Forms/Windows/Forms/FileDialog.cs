using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Text;
using System.Threading;
using System.Windows.Forms.VisualStyles;

namespace System.Windows.Forms
{
	// Token: 0x0200023E RID: 574
	[DefaultEvent("FileOk")]
	[DefaultProperty("FileName")]
	public abstract class FileDialog : CommonDialog
	{
		// Token: 0x06002208 RID: 8712 RVA: 0x000A6329 File Offset: 0x000A4529
		internal FileDialog()
		{
			this.Reset();
		}

		// Token: 0x17000820 RID: 2080
		// (get) Token: 0x06002209 RID: 8713 RVA: 0x000A6349 File Offset: 0x000A4549
		// (set) Token: 0x0600220A RID: 8714 RVA: 0x000A6356 File Offset: 0x000A4556
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FDaddExtensionDescr")]
		public bool AddExtension
		{
			get
			{
				return this.GetOption(int.MinValue);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(int.MinValue, value);
			}
		}

		// Token: 0x17000821 RID: 2081
		// (get) Token: 0x0600220B RID: 8715 RVA: 0x000A636E File Offset: 0x000A456E
		// (set) Token: 0x0600220C RID: 8716 RVA: 0x000A637B File Offset: 0x000A457B
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FDcheckFileExistsDescr")]
		public virtual bool CheckFileExists
		{
			get
			{
				return this.GetOption(4096);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(4096, value);
			}
		}

		// Token: 0x17000822 RID: 2082
		// (get) Token: 0x0600220D RID: 8717 RVA: 0x000A6393 File Offset: 0x000A4593
		// (set) Token: 0x0600220E RID: 8718 RVA: 0x000A63A0 File Offset: 0x000A45A0
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FDcheckPathExistsDescr")]
		public bool CheckPathExists
		{
			get
			{
				return this.GetOption(2048);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(2048, value);
			}
		}

		// Token: 0x17000823 RID: 2083
		// (get) Token: 0x0600220F RID: 8719 RVA: 0x000A63B8 File Offset: 0x000A45B8
		// (set) Token: 0x06002210 RID: 8720 RVA: 0x000A63CE File Offset: 0x000A45CE
		[SRCategory("CatBehavior")]
		[DefaultValue("")]
		[SRDescription("FDdefaultExtDescr")]
		public string DefaultExt
		{
			get
			{
				if (this.defaultExt != null)
				{
					return this.defaultExt;
				}
				return "";
			}
			set
			{
				if (value != null)
				{
					if (value.StartsWith("."))
					{
						value = value.Substring(1);
					}
					else if (value.Length == 0)
					{
						value = null;
					}
				}
				this.defaultExt = value;
			}
		}

		// Token: 0x17000824 RID: 2084
		// (get) Token: 0x06002211 RID: 8721 RVA: 0x000A63FD File Offset: 0x000A45FD
		// (set) Token: 0x06002212 RID: 8722 RVA: 0x000A640D File Offset: 0x000A460D
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FDdereferenceLinksDescr")]
		public bool DereferenceLinks
		{
			get
			{
				return !this.GetOption(1048576);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(1048576, !value);
			}
		}

		// Token: 0x17000825 RID: 2085
		// (get) Token: 0x06002213 RID: 8723 RVA: 0x000A6428 File Offset: 0x000A4628
		internal string DialogCaption
		{
			get
			{
				int windowTextLength = SafeNativeMethods.GetWindowTextLength(new HandleRef(this, this.dialogHWnd));
				StringBuilder stringBuilder = new StringBuilder(windowTextLength + 1);
				UnsafeNativeMethods.GetWindowText(new HandleRef(this, this.dialogHWnd), stringBuilder, stringBuilder.Capacity);
				return stringBuilder.ToString();
			}
		}

		// Token: 0x17000826 RID: 2086
		// (get) Token: 0x06002214 RID: 8724 RVA: 0x000A6470 File Offset: 0x000A4670
		// (set) Token: 0x06002215 RID: 8725 RVA: 0x000A64C0 File Offset: 0x000A46C0
		[SRCategory("CatData")]
		[DefaultValue("")]
		[SRDescription("FDfileNameDescr")]
		public string FileName
		{
			get
			{
				if (this.fileNames == null)
				{
					return "";
				}
				if (this.fileNames[0].Length > 0)
				{
					if (this.securityCheckFileNames)
					{
						IntSecurity.DemandFileIO(FileIOPermissionAccess.AllAccess, this.fileNames[0]);
					}
					return this.fileNames[0];
				}
				return "";
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				if (value == null)
				{
					this.fileNames = null;
				}
				else
				{
					this.fileNames = new string[]
					{
						value
					};
				}
				this.securityCheckFileNames = false;
			}
		}

		// Token: 0x17000827 RID: 2087
		// (get) Token: 0x06002216 RID: 8726 RVA: 0x000A64F0 File Offset: 0x000A46F0
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[SRDescription("FDFileNamesDescr")]
		public string[] FileNames
		{
			get
			{
				string[] fileNamesInternal = this.FileNamesInternal;
				if (this.securityCheckFileNames)
				{
					foreach (string fileName in fileNamesInternal)
					{
						IntSecurity.DemandFileIO(FileIOPermissionAccess.AllAccess, fileName);
					}
				}
				return fileNamesInternal;
			}
		}

		// Token: 0x17000828 RID: 2088
		// (get) Token: 0x06002217 RID: 8727 RVA: 0x000A6529 File Offset: 0x000A4729
		internal string[] FileNamesInternal
		{
			get
			{
				if (this.fileNames == null)
				{
					return new string[0];
				}
				return (string[])this.fileNames.Clone();
			}
		}

		// Token: 0x17000829 RID: 2089
		// (get) Token: 0x06002218 RID: 8728 RVA: 0x000A654A File Offset: 0x000A474A
		// (set) Token: 0x06002219 RID: 8729 RVA: 0x000A6560 File Offset: 0x000A4760
		[SRCategory("CatBehavior")]
		[DefaultValue("")]
		[Localizable(true)]
		[SRDescription("FDfilterDescr")]
		public string Filter
		{
			get
			{
				if (this.filter != null)
				{
					return this.filter;
				}
				return "";
			}
			set
			{
				if (value != this.filter)
				{
					if (value != null && value.Length > 0)
					{
						string[] array = value.Split(new char[]
						{
							'|'
						});
						if (array == null || array.Length % 2 != 0)
						{
							throw new ArgumentException(SR.GetString("FileDialogInvalidFilter"));
						}
					}
					else
					{
						value = null;
					}
					this.filter = value;
				}
			}
		}

		// Token: 0x1700082A RID: 2090
		// (get) Token: 0x0600221A RID: 8730 RVA: 0x000A65C0 File Offset: 0x000A47C0
		private string[] FilterExtensions
		{
			get
			{
				string text = this.filter;
				ArrayList arrayList = new ArrayList();
				if (this.defaultExt != null)
				{
					arrayList.Add(this.defaultExt);
				}
				if (text != null)
				{
					string[] array = text.Split(new char[]
					{
						'|'
					});
					if (this.filterIndex * 2 - 1 >= array.Length)
					{
						throw new InvalidOperationException(SR.GetString("FileDialogInvalidFilterIndex"));
					}
					if (this.filterIndex > 0)
					{
						string[] array2 = array[this.filterIndex * 2 - 1].Split(new char[]
						{
							';'
						});
						foreach (string text2 in array2)
						{
							int num = this.supportMultiDottedExtensions ? text2.IndexOf('.') : text2.LastIndexOf('.');
							if (num >= 0)
							{
								arrayList.Add(text2.Substring(num + 1, text2.Length - (num + 1)));
							}
						}
					}
				}
				string[] array4 = new string[arrayList.Count];
				arrayList.CopyTo(array4, 0);
				return array4;
			}
		}

		// Token: 0x1700082B RID: 2091
		// (get) Token: 0x0600221B RID: 8731 RVA: 0x000A66C1 File Offset: 0x000A48C1
		// (set) Token: 0x0600221C RID: 8732 RVA: 0x000A66C9 File Offset: 0x000A48C9
		[SRCategory("CatBehavior")]
		[DefaultValue(1)]
		[SRDescription("FDfilterIndexDescr")]
		public int FilterIndex
		{
			get
			{
				return this.filterIndex;
			}
			set
			{
				this.filterIndex = value;
			}
		}

		// Token: 0x1700082C RID: 2092
		// (get) Token: 0x0600221D RID: 8733 RVA: 0x000A66D2 File Offset: 0x000A48D2
		// (set) Token: 0x0600221E RID: 8734 RVA: 0x000A66E8 File Offset: 0x000A48E8
		[SRCategory("CatData")]
		[DefaultValue("")]
		[SRDescription("FDinitialDirDescr")]
		public string InitialDirectory
		{
			get
			{
				if (this.initialDir != null)
				{
					return this.initialDir;
				}
				return "";
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.initialDir = value;
			}
		}

		// Token: 0x1700082D RID: 2093
		// (get) Token: 0x0600221F RID: 8735 RVA: 0x0001F08E File Offset: 0x0001D28E
		protected virtual IntPtr Instance
		{
			[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			[SecurityPermission(SecurityAction.InheritanceDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
			get
			{
				return UnsafeNativeMethods.GetModuleHandle(null);
			}
		}

		// Token: 0x1700082E RID: 2094
		// (get) Token: 0x06002220 RID: 8736 RVA: 0x000A66FB File Offset: 0x000A48FB
		protected int Options
		{
			get
			{
				return this.options & 1051421;
			}
		}

		// Token: 0x1700082F RID: 2095
		// (get) Token: 0x06002221 RID: 8737 RVA: 0x000A6709 File Offset: 0x000A4909
		// (set) Token: 0x06002222 RID: 8738 RVA: 0x000A6712 File Offset: 0x000A4912
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FDrestoreDirectoryDescr")]
		public bool RestoreDirectory
		{
			get
			{
				return this.GetOption(8);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(8, value);
			}
		}

		// Token: 0x17000830 RID: 2096
		// (get) Token: 0x06002223 RID: 8739 RVA: 0x000A6726 File Offset: 0x000A4926
		// (set) Token: 0x06002224 RID: 8740 RVA: 0x000A6730 File Offset: 0x000A4930
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FDshowHelpDescr")]
		public bool ShowHelp
		{
			get
			{
				return this.GetOption(16);
			}
			set
			{
				this.SetOption(16, value);
			}
		}

		// Token: 0x17000831 RID: 2097
		// (get) Token: 0x06002225 RID: 8741 RVA: 0x000A673B File Offset: 0x000A493B
		// (set) Token: 0x06002226 RID: 8742 RVA: 0x000A6743 File Offset: 0x000A4943
		[SRCategory("CatBehavior")]
		[DefaultValue(false)]
		[SRDescription("FDsupportMultiDottedExtensionsDescr")]
		public bool SupportMultiDottedExtensions
		{
			get
			{
				return this.supportMultiDottedExtensions;
			}
			set
			{
				this.supportMultiDottedExtensions = value;
			}
		}

		// Token: 0x17000832 RID: 2098
		// (get) Token: 0x06002227 RID: 8743 RVA: 0x000A674C File Offset: 0x000A494C
		// (set) Token: 0x06002228 RID: 8744 RVA: 0x000A6762 File Offset: 0x000A4962
		[SRCategory("CatAppearance")]
		[DefaultValue("")]
		[Localizable(true)]
		[SRDescription("FDtitleDescr")]
		public string Title
		{
			get
			{
				if (this.title != null)
				{
					return this.title;
				}
				return "";
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.title = value;
			}
		}

		// Token: 0x17000833 RID: 2099
		// (get) Token: 0x06002229 RID: 8745 RVA: 0x000A6775 File Offset: 0x000A4975
		// (set) Token: 0x0600222A RID: 8746 RVA: 0x000A6785 File Offset: 0x000A4985
		[SRCategory("CatBehavior")]
		[DefaultValue(true)]
		[SRDescription("FDvalidateNamesDescr")]
		public bool ValidateNames
		{
			get
			{
				return !this.GetOption(256);
			}
			set
			{
				IntSecurity.FileDialogCustomization.Demand();
				this.SetOption(256, !value);
			}
		}

		// Token: 0x1400017F RID: 383
		// (add) Token: 0x0600222B RID: 8747 RVA: 0x000A67A0 File Offset: 0x000A49A0
		// (remove) Token: 0x0600222C RID: 8748 RVA: 0x000A67B3 File Offset: 0x000A49B3
		[SRDescription("FDfileOkDescr")]
		public event CancelEventHandler FileOk
		{
			add
			{
				base.Events.AddHandler(FileDialog.EventFileOk, value);
			}
			remove
			{
				base.Events.RemoveHandler(FileDialog.EventFileOk, value);
			}
		}

		// Token: 0x0600222D RID: 8749 RVA: 0x000A67C8 File Offset: 0x000A49C8
		private bool DoFileOk(IntPtr lpOFN)
		{
			NativeMethods.OPENFILENAME_I openfilename_I = (NativeMethods.OPENFILENAME_I)UnsafeNativeMethods.PtrToStructure(lpOFN, typeof(NativeMethods.OPENFILENAME_I));
			int num = this.options;
			int num2 = this.filterIndex;
			string[] array = this.fileNames;
			bool flag = this.securityCheckFileNames;
			bool flag2 = false;
			try
			{
				this.options = ((this.options & -2) | (openfilename_I.Flags & 1));
				this.filterIndex = openfilename_I.nFilterIndex;
				this.charBuffer.PutCoTaskMem(openfilename_I.lpstrFile);
				this.securityCheckFileNames = true;
				Thread.MemoryBarrier();
				if ((this.options & 512) == 0)
				{
					this.fileNames = new string[]
					{
						this.charBuffer.GetString()
					};
				}
				else
				{
					this.fileNames = this.GetMultiselectFiles(this.charBuffer);
				}
				if (this.ProcessFileNames())
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					if (NativeWindow.WndProcShouldBeDebuggable)
					{
						this.OnFileOk(cancelEventArgs);
						flag2 = !cancelEventArgs.Cancel;
					}
					else
					{
						try
						{
							this.OnFileOk(cancelEventArgs);
							flag2 = !cancelEventArgs.Cancel;
						}
						catch (Exception t)
						{
							Application.OnThreadException(t);
						}
					}
				}
			}
			finally
			{
				if (!flag2)
				{
					this.securityCheckFileNames = flag;
					Thread.MemoryBarrier();
					this.fileNames = array;
					this.options = num;
					this.filterIndex = num2;
				}
			}
			return flag2;
		}

		// Token: 0x0600222E RID: 8750 RVA: 0x000A6920 File Offset: 0x000A4B20
		internal static bool FileExists(string fileName)
		{
			bool result = false;
			try
			{
				new FileIOPermission(FileIOPermissionAccess.Read, IntSecurity.UnsafeGetFullPath(fileName)).Assert();
				try
				{
					result = File.Exists(fileName);
				}
				finally
				{
					CodeAccessPermission.RevertAssert();
				}
			}
			catch (PathTooLongException)
			{
			}
			return result;
		}

		// Token: 0x0600222F RID: 8751 RVA: 0x000A6974 File Offset: 0x000A4B74
		private string[] GetMultiselectFiles(UnsafeNativeMethods.CharBuffer charBuffer)
		{
			string text = charBuffer.GetString();
			string text2 = charBuffer.GetString();
			if (text2.Length == 0)
			{
				return new string[]
				{
					text
				};
			}
			if (text[text.Length - 1] != '\\')
			{
				text += "\\";
			}
			ArrayList arrayList = new ArrayList();
			do
			{
				if (text2[0] != '\\' && (text2.Length <= 3 || text2[1] != ':' || text2[2] != '\\'))
				{
					text2 = text + text2;
				}
				arrayList.Add(text2);
				text2 = charBuffer.GetString();
			}
			while (text2.Length > 0);
			string[] array = new string[arrayList.Count];
			arrayList.CopyTo(array, 0);
			return array;
		}

		// Token: 0x06002230 RID: 8752 RVA: 0x000A6A25 File Offset: 0x000A4C25
		internal bool GetOption(int option)
		{
			return (this.options & option) != 0;
		}

		// Token: 0x06002231 RID: 8753 RVA: 0x000A6A34 File Offset: 0x000A4C34
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		protected override IntPtr HookProc(IntPtr hWnd, int msg, IntPtr wparam, IntPtr lparam)
		{
			if (msg == 78)
			{
				this.dialogHWnd = UnsafeNativeMethods.GetParent(new HandleRef(null, hWnd));
				try
				{
					UnsafeNativeMethods.OFNOTIFY ofnotify = (UnsafeNativeMethods.OFNOTIFY)UnsafeNativeMethods.PtrToStructure(lparam, typeof(UnsafeNativeMethods.OFNOTIFY));
					switch (ofnotify.hdr_code)
					{
					case -606:
						if (this.ignoreSecondFileOkNotification)
						{
							if (this.okNotificationCount != 0)
							{
								this.ignoreSecondFileOkNotification = false;
								UnsafeNativeMethods.SetWindowLong(new HandleRef(null, hWnd), 0, new HandleRef(null, NativeMethods.InvalidIntPtr));
								return NativeMethods.InvalidIntPtr;
							}
							this.okNotificationCount = 1;
						}
						if (!this.DoFileOk(ofnotify.lpOFN))
						{
							UnsafeNativeMethods.SetWindowLong(new HandleRef(null, hWnd), 0, new HandleRef(null, NativeMethods.InvalidIntPtr));
							return NativeMethods.InvalidIntPtr;
						}
						break;
					case -604:
						this.ignoreSecondFileOkNotification = true;
						this.okNotificationCount = 0;
						break;
					case -602:
					{
						NativeMethods.OPENFILENAME_I openfilename_I = (NativeMethods.OPENFILENAME_I)UnsafeNativeMethods.PtrToStructure(ofnotify.lpOFN, typeof(NativeMethods.OPENFILENAME_I));
						int num = (int)UnsafeNativeMethods.SendMessage(new HandleRef(this, this.dialogHWnd), 1124, IntPtr.Zero, IntPtr.Zero);
						if (num > openfilename_I.nMaxFile)
						{
							try
							{
								int num2 = num + 2048;
								UnsafeNativeMethods.CharBuffer charBuffer = UnsafeNativeMethods.CharBuffer.CreateBuffer(num2);
								IntPtr lpstrFile = charBuffer.AllocCoTaskMem();
								Marshal.FreeCoTaskMem(openfilename_I.lpstrFile);
								openfilename_I.lpstrFile = lpstrFile;
								openfilename_I.nMaxFile = num2;
								this.charBuffer = charBuffer;
								Marshal.StructureToPtr(openfilename_I, ofnotify.lpOFN, true);
								Marshal.StructureToPtr(ofnotify, lparam, true);
							}
							catch
							{
							}
						}
						this.ignoreSecondFileOkNotification = false;
						break;
					}
					case -601:
						CommonDialog.MoveToScreenCenter(this.dialogHWnd);
						break;
					}
				}
				catch
				{
					if (this.dialogHWnd != IntPtr.Zero)
					{
						UnsafeNativeMethods.EndDialog(new HandleRef(this, this.dialogHWnd), IntPtr.Zero);
					}
					throw;
				}
			}
			return IntPtr.Zero;
		}

		// Token: 0x06002232 RID: 8754 RVA: 0x000A6C50 File Offset: 0x000A4E50
		private static string MakeFilterString(string s, bool dereferenceLinks)
		{
			if (s == null || s.Length == 0)
			{
				if (dereferenceLinks && Environment.OSVersion.Version.Major >= 5)
				{
					s = " |*.*";
				}
				else if (s == null)
				{
					return null;
				}
			}
			int length = s.Length;
			char[] array = new char[length + 2];
			s.CopyTo(0, array, 0, length);
			for (int i = 0; i < length; i++)
			{
				if (array[i] == '|')
				{
					array[i] = '\0';
				}
			}
			array[length + 1] = '\0';
			return new string(array);
		}

		// Token: 0x06002233 RID: 8755 RVA: 0x000A6CC8 File Offset: 0x000A4EC8
		protected void OnFileOk(CancelEventArgs e)
		{
			CancelEventHandler cancelEventHandler = (CancelEventHandler)base.Events[FileDialog.EventFileOk];
			if (cancelEventHandler != null)
			{
				cancelEventHandler(this, e);
			}
		}

		// Token: 0x06002234 RID: 8756 RVA: 0x000A6CF8 File Offset: 0x000A4EF8
		private bool ProcessFileNames()
		{
			if ((this.options & 256) == 0)
			{
				string[] filterExtensions = this.FilterExtensions;
				for (int i = 0; i < this.fileNames.Length; i++)
				{
					string text = this.fileNames[i];
					if ((this.options & -2147483648) != 0 && !Path.HasExtension(text))
					{
						bool flag = (this.options & 4096) != 0;
						for (int j = 0; j < filterExtensions.Length; j++)
						{
							string extension = Path.GetExtension(text);
							string text2 = text.Substring(0, text.Length - extension.Length);
							if (filterExtensions[j].IndexOfAny(new char[]
							{
								'*',
								'?'
							}) == -1)
							{
								text2 = text2 + "." + filterExtensions[j];
							}
							if (!flag || FileDialog.FileExists(text2))
							{
								text = text2;
								break;
							}
						}
						this.fileNames[i] = text;
					}
					if (!this.PromptUserIfAppropriate(text))
					{
						return false;
					}
				}
			}
			return true;
		}

		// Token: 0x06002235 RID: 8757 RVA: 0x000A6DF0 File Offset: 0x000A4FF0
		internal bool MessageBoxWithFocusRestore(string message, string caption, MessageBoxButtons buttons, MessageBoxIcon icon)
		{
			IntPtr focus = UnsafeNativeMethods.GetFocus();
			bool result;
			try
			{
				result = (RTLAwareMessageBox.Show(null, message, caption, buttons, icon, MessageBoxDefaultButton.Button1, (MessageBoxOptions)0) == DialogResult.Yes);
			}
			finally
			{
				UnsafeNativeMethods.SetFocus(new HandleRef(null, focus));
			}
			return result;
		}

		// Token: 0x06002236 RID: 8758 RVA: 0x000A6E38 File Offset: 0x000A5038
		private void PromptFileNotFound(string fileName)
		{
			this.MessageBoxWithFocusRestore(SR.GetString("FileDialogFileNotFound", new object[]
			{
				fileName
			}), this.DialogCaption, MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
		}

		// Token: 0x06002237 RID: 8759 RVA: 0x000A6E5E File Offset: 0x000A505E
		internal virtual bool PromptUserIfAppropriate(string fileName)
		{
			if ((this.options & 4096) != 0 && !FileDialog.FileExists(fileName))
			{
				this.PromptFileNotFound(fileName);
				return false;
			}
			return true;
		}

		// Token: 0x06002238 RID: 8760 RVA: 0x000A6E80 File Offset: 0x000A5080
		public override void Reset()
		{
			this.options = -2147481596;
			this.title = null;
			this.initialDir = null;
			this.defaultExt = null;
			this.fileNames = null;
			this.filter = null;
			this.filterIndex = 1;
			this.supportMultiDottedExtensions = false;
			this._customPlaces.Clear();
		}

		// Token: 0x06002239 RID: 8761 RVA: 0x000A6ED4 File Offset: 0x000A50D4
		protected override bool RunDialog(IntPtr hWndOwner)
		{
			if (Control.CheckForIllegalCrossThreadCalls && Application.OleRequired() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.GetString("DebuggingExceptionOnly", new object[]
				{
					SR.GetString("ThreadMustBeSTA")
				}));
			}
			this.EnsureFileDialogPermission();
			if (this.UseVistaDialogInternal)
			{
				return this.RunDialogVista(hWndOwner);
			}
			return this.RunDialogOld(hWndOwner);
		}

		// Token: 0x0600223A RID: 8762
		internal abstract void EnsureFileDialogPermission();

		// Token: 0x0600223B RID: 8763 RVA: 0x000A6F30 File Offset: 0x000A5130
		private bool RunDialogOld(IntPtr hWndOwner)
		{
			NativeMethods.WndProc lpfnHook = new NativeMethods.WndProc(this.HookProc);
			NativeMethods.OPENFILENAME_I openfilename_I = new NativeMethods.OPENFILENAME_I();
			bool result;
			try
			{
				this.charBuffer = UnsafeNativeMethods.CharBuffer.CreateBuffer(8192);
				if (this.fileNames != null)
				{
					this.charBuffer.PutString(this.fileNames[0]);
				}
				openfilename_I.lStructSize = Marshal.SizeOf(typeof(NativeMethods.OPENFILENAME_I));
				if (Environment.OSVersion.Platform != PlatformID.Win32NT || Environment.OSVersion.Version.Major < 5)
				{
					openfilename_I.lStructSize = 76;
				}
				openfilename_I.hwndOwner = hWndOwner;
				openfilename_I.hInstance = this.Instance;
				openfilename_I.lpstrFilter = FileDialog.MakeFilterString(this.filter, this.DereferenceLinks);
				openfilename_I.nFilterIndex = this.filterIndex;
				openfilename_I.lpstrFile = this.charBuffer.AllocCoTaskMem();
				openfilename_I.nMaxFile = 8192;
				openfilename_I.lpstrInitialDir = this.initialDir;
				openfilename_I.lpstrTitle = this.title;
				openfilename_I.Flags = (this.Options | 8912928);
				openfilename_I.lpfnHook = lpfnHook;
				openfilename_I.FlagsEx = 16777216;
				if (this.defaultExt != null && this.AddExtension)
				{
					openfilename_I.lpstrDefExt = this.defaultExt;
				}
				result = this.RunFileDialog(openfilename_I);
			}
			finally
			{
				this.charBuffer = null;
				if (openfilename_I.lpstrFile != IntPtr.Zero)
				{
					Marshal.FreeCoTaskMem(openfilename_I.lpstrFile);
				}
			}
			return result;
		}

		// Token: 0x0600223C RID: 8764
		internal abstract bool RunFileDialog(NativeMethods.OPENFILENAME_I ofn);

		// Token: 0x0600223D RID: 8765 RVA: 0x000A70B0 File Offset: 0x000A52B0
		internal void SetOption(int option, bool value)
		{
			if (value)
			{
				this.options |= option;
				return;
			}
			this.options &= ~option;
		}

		// Token: 0x0600223E RID: 8766 RVA: 0x000A70D4 File Offset: 0x000A52D4
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(base.ToString() + ": Title: " + this.Title + ", FileName: ");
			try
			{
				stringBuilder.Append(this.FileName);
			}
			catch (Exception ex)
			{
				stringBuilder.Append("<");
				stringBuilder.Append(ex.GetType().FullName);
				stringBuilder.Append(">");
			}
			return stringBuilder.ToString();
		}

		// Token: 0x17000834 RID: 2100
		// (get) Token: 0x0600223F RID: 8767 RVA: 0x000A7154 File Offset: 0x000A5354
		internal virtual bool SettingsSupportVistaDialog
		{
			get
			{
				return !this.ShowHelp && (Application.VisualStyleState & VisualStyleState.ClientAreaEnabled) == VisualStyleState.ClientAreaEnabled;
			}
		}

		// Token: 0x17000835 RID: 2101
		// (get) Token: 0x06002240 RID: 8768 RVA: 0x000A716C File Offset: 0x000A536C
		internal bool UseVistaDialogInternal
		{
			get
			{
				if (UnsafeNativeMethods.IsVista && this._autoUpgradeEnabled && this.SettingsSupportVistaDialog)
				{
					new EnvironmentPermission(PermissionState.Unrestricted).Assert();
					try
					{
						return SystemInformation.BootMode == BootMode.Normal;
					}
					finally
					{
						CodeAccessPermission.RevertAssert();
					}
					return false;
				}
				return false;
			}
		}

		// Token: 0x06002241 RID: 8769
		internal abstract FileDialogNative.IFileDialog CreateVistaDialog();

		// Token: 0x06002242 RID: 8770 RVA: 0x000A71C0 File Offset: 0x000A53C0
		[SecurityPermission(SecurityAction.Assert, Flags = SecurityPermissionFlag.UnmanagedCode)]
		private bool RunDialogVista(IntPtr hWndOwner)
		{
			FileDialogNative.IFileDialog fileDialog = this.CreateVistaDialog();
			this.OnBeforeVistaDialog(fileDialog);
			FileDialog.VistaDialogEvents vistaDialogEvents = new FileDialog.VistaDialogEvents(this);
			uint dwCookie;
			fileDialog.Advise(vistaDialogEvents, out dwCookie);
			bool result;
			try
			{
				int num = fileDialog.Show(hWndOwner);
				result = (num == 0);
			}
			finally
			{
				fileDialog.Unadvise(dwCookie);
				GC.KeepAlive(vistaDialogEvents);
			}
			return result;
		}

		// Token: 0x06002243 RID: 8771 RVA: 0x000A721C File Offset: 0x000A541C
		internal virtual void OnBeforeVistaDialog(FileDialogNative.IFileDialog dialog)
		{
			dialog.SetDefaultExtension(this.DefaultExt);
			dialog.SetFileName(this.FileName);
			if (!string.IsNullOrEmpty(this.InitialDirectory))
			{
				try
				{
					FileDialogNative.IShellItem shellItemForPath = FileDialog.GetShellItemForPath(this.InitialDirectory);
					dialog.SetDefaultFolder(shellItemForPath);
					dialog.SetFolder(shellItemForPath);
				}
				catch (FileNotFoundException)
				{
				}
			}
			dialog.SetTitle(this.Title);
			dialog.SetOptions(this.GetOptions());
			this.SetFileTypes(dialog);
			this._customPlaces.Apply(dialog);
		}

		// Token: 0x06002244 RID: 8772 RVA: 0x000A72A8 File Offset: 0x000A54A8
		private FileDialogNative.FOS GetOptions()
		{
			FileDialogNative.FOS fos = (FileDialogNative.FOS)(this.options & 1063690);
			fos |= FileDialogNative.FOS.FOS_DEFAULTNOMINIMODE;
			return fos | FileDialogNative.FOS.FOS_FORCEFILESYSTEM;
		}

		// Token: 0x06002245 RID: 8773
		internal abstract string[] ProcessVistaFiles(FileDialogNative.IFileDialog dialog);

		// Token: 0x06002246 RID: 8774 RVA: 0x000A72D0 File Offset: 0x000A54D0
		private bool HandleVistaFileOk(FileDialogNative.IFileDialog dialog)
		{
			int num = this.options;
			int num2 = this.filterIndex;
			string[] array = this.fileNames;
			bool flag = this.securityCheckFileNames;
			bool flag2 = false;
			try
			{
				this.securityCheckFileNames = true;
				Thread.MemoryBarrier();
				uint num3;
				dialog.GetFileTypeIndex(out num3);
				this.filterIndex = (int)num3;
				this.fileNames = this.ProcessVistaFiles(dialog);
				if (this.ProcessFileNames())
				{
					CancelEventArgs cancelEventArgs = new CancelEventArgs();
					if (NativeWindow.WndProcShouldBeDebuggable)
					{
						this.OnFileOk(cancelEventArgs);
						flag2 = !cancelEventArgs.Cancel;
					}
					else
					{
						try
						{
							this.OnFileOk(cancelEventArgs);
							flag2 = !cancelEventArgs.Cancel;
						}
						catch (Exception t)
						{
							Application.OnThreadException(t);
						}
					}
				}
			}
			finally
			{
				if (!flag2)
				{
					this.securityCheckFileNames = flag;
					Thread.MemoryBarrier();
					this.fileNames = array;
					this.options = num;
					this.filterIndex = num2;
				}
				else if ((this.options & 4) != 0)
				{
					this.options &= -2;
				}
			}
			return flag2;
		}

		// Token: 0x06002247 RID: 8775 RVA: 0x000A73D4 File Offset: 0x000A55D4
		private void SetFileTypes(FileDialogNative.IFileDialog dialog)
		{
			FileDialogNative.COMDLG_FILTERSPEC[] filterItems = this.FilterItems;
			dialog.SetFileTypes((uint)filterItems.Length, filterItems);
			if (filterItems.Length != 0)
			{
				dialog.SetFileTypeIndex((uint)this.filterIndex);
			}
		}

		// Token: 0x17000836 RID: 2102
		// (get) Token: 0x06002248 RID: 8776 RVA: 0x000A7402 File Offset: 0x000A5602
		private FileDialogNative.COMDLG_FILTERSPEC[] FilterItems
		{
			get
			{
				return FileDialog.GetFilterItems(this.filter);
			}
		}

		// Token: 0x06002249 RID: 8777 RVA: 0x000A7410 File Offset: 0x000A5610
		private static FileDialogNative.COMDLG_FILTERSPEC[] GetFilterItems(string filter)
		{
			List<FileDialogNative.COMDLG_FILTERSPEC> list = new List<FileDialogNative.COMDLG_FILTERSPEC>();
			if (!string.IsNullOrEmpty(filter))
			{
				string[] array = filter.Split(new char[]
				{
					'|'
				});
				if (array.Length % 2 == 0)
				{
					for (int i = 1; i < array.Length; i += 2)
					{
						FileDialogNative.COMDLG_FILTERSPEC item;
						item.pszSpec = array[i];
						item.pszName = array[i - 1];
						list.Add(item);
					}
				}
			}
			return list.ToArray();
		}

		// Token: 0x0600224A RID: 8778 RVA: 0x000A7478 File Offset: 0x000A5678
		internal static FileDialogNative.IShellItem GetShellItemForPath(string path)
		{
			FileDialogNative.IShellItem result = null;
			IntPtr zero = IntPtr.Zero;
			uint num = 0U;
			if (0 <= UnsafeNativeMethods.Shell32.SHILCreateFromPath(path, out zero, ref num) && 0 <= UnsafeNativeMethods.Shell32.SHCreateShellItem(IntPtr.Zero, IntPtr.Zero, zero, out result))
			{
				return result;
			}
			throw new FileNotFoundException();
		}

		// Token: 0x0600224B RID: 8779 RVA: 0x000A74B8 File Offset: 0x000A56B8
		internal static string GetFilePathFromShellItem(FileDialogNative.IShellItem item)
		{
			string result;
			item.GetDisplayName((FileDialogNative.SIGDN)2147647488U, out result);
			return result;
		}

		// Token: 0x17000837 RID: 2103
		// (get) Token: 0x0600224C RID: 8780 RVA: 0x000A74D3 File Offset: 0x000A56D3
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public FileDialogCustomPlacesCollection CustomPlaces
		{
			get
			{
				return this._customPlaces;
			}
		}

		// Token: 0x17000838 RID: 2104
		// (get) Token: 0x0600224D RID: 8781 RVA: 0x000A74DB File Offset: 0x000A56DB
		// (set) Token: 0x0600224E RID: 8782 RVA: 0x000A74E3 File Offset: 0x000A56E3
		[DefaultValue(true)]
		public bool AutoUpgradeEnabled
		{
			get
			{
				return this._autoUpgradeEnabled;
			}
			set
			{
				this._autoUpgradeEnabled = value;
			}
		}

		// Token: 0x04000ED7 RID: 3799
		private const int FILEBUFSIZE = 8192;

		// Token: 0x04000ED8 RID: 3800
		protected static readonly object EventFileOk = new object();

		// Token: 0x04000ED9 RID: 3801
		internal const int OPTION_ADDEXTENSION = -2147483648;

		// Token: 0x04000EDA RID: 3802
		internal int options;

		// Token: 0x04000EDB RID: 3803
		private string title;

		// Token: 0x04000EDC RID: 3804
		private string initialDir;

		// Token: 0x04000EDD RID: 3805
		private string defaultExt;

		// Token: 0x04000EDE RID: 3806
		private string[] fileNames;

		// Token: 0x04000EDF RID: 3807
		private bool securityCheckFileNames;

		// Token: 0x04000EE0 RID: 3808
		private string filter;

		// Token: 0x04000EE1 RID: 3809
		private int filterIndex;

		// Token: 0x04000EE2 RID: 3810
		private bool supportMultiDottedExtensions;

		// Token: 0x04000EE3 RID: 3811
		private bool ignoreSecondFileOkNotification;

		// Token: 0x04000EE4 RID: 3812
		private int okNotificationCount;

		// Token: 0x04000EE5 RID: 3813
		private UnsafeNativeMethods.CharBuffer charBuffer;

		// Token: 0x04000EE6 RID: 3814
		private IntPtr dialogHWnd;

		// Token: 0x04000EE7 RID: 3815
		private bool _autoUpgradeEnabled = true;

		// Token: 0x04000EE8 RID: 3816
		private FileDialogCustomPlacesCollection _customPlaces = new FileDialogCustomPlacesCollection();

		// Token: 0x020005CF RID: 1487
		private class VistaDialogEvents : FileDialogNative.IFileDialogEvents
		{
			// Token: 0x06005A80 RID: 23168 RVA: 0x0017DB5C File Offset: 0x0017BD5C
			public VistaDialogEvents(FileDialog dialog)
			{
				this._dialog = dialog;
			}

			// Token: 0x06005A81 RID: 23169 RVA: 0x0017DB6B File Offset: 0x0017BD6B
			public int OnFileOk(FileDialogNative.IFileDialog pfd)
			{
				if (!this._dialog.HandleVistaFileOk(pfd))
				{
					return 1;
				}
				return 0;
			}

			// Token: 0x06005A82 RID: 23170 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
			public int OnFolderChanging(FileDialogNative.IFileDialog pfd, FileDialogNative.IShellItem psiFolder)
			{
				return 0;
			}

			// Token: 0x06005A83 RID: 23171 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnFolderChange(FileDialogNative.IFileDialog pfd)
			{
			}

			// Token: 0x06005A84 RID: 23172 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnSelectionChange(FileDialogNative.IFileDialog pfd)
			{
			}

			// Token: 0x06005A85 RID: 23173 RVA: 0x0017DB7E File Offset: 0x0017BD7E
			public void OnShareViolation(FileDialogNative.IFileDialog pfd, FileDialogNative.IShellItem psi, out FileDialogNative.FDE_SHAREVIOLATION_RESPONSE pResponse)
			{
				pResponse = FileDialogNative.FDE_SHAREVIOLATION_RESPONSE.FDESVR_DEFAULT;
			}

			// Token: 0x06005A86 RID: 23174 RVA: 0x0000704A File Offset: 0x0000524A
			public void OnTypeChange(FileDialogNative.IFileDialog pfd)
			{
			}

			// Token: 0x06005A87 RID: 23175 RVA: 0x0017DB7E File Offset: 0x0017BD7E
			public void OnOverwrite(FileDialogNative.IFileDialog pfd, FileDialogNative.IShellItem psi, out FileDialogNative.FDE_OVERWRITE_RESPONSE pResponse)
			{
				pResponse = FileDialogNative.FDE_OVERWRITE_RESPONSE.FDEOR_DEFAULT;
			}

			// Token: 0x0400396D RID: 14701
			private FileDialog _dialog;
		}
	}
}
