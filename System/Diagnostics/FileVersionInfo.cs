using System;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;
using Microsoft.Win32;

namespace System.Diagnostics
{
	// Token: 0x020004D5 RID: 1237
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class FileVersionInfo
	{
		// Token: 0x06002EA8 RID: 11944 RVA: 0x000D1BF0 File Offset: 0x000CFDF0
		private FileVersionInfo(string fileName)
		{
			this.fileName = fileName;
		}

		// Token: 0x17000B43 RID: 2883
		// (get) Token: 0x06002EA9 RID: 11945 RVA: 0x000D1BFF File Offset: 0x000CFDFF
		public string Comments
		{
			get
			{
				return this.comments;
			}
		}

		// Token: 0x17000B44 RID: 2884
		// (get) Token: 0x06002EAA RID: 11946 RVA: 0x000D1C07 File Offset: 0x000CFE07
		public string CompanyName
		{
			get
			{
				return this.companyName;
			}
		}

		// Token: 0x17000B45 RID: 2885
		// (get) Token: 0x06002EAB RID: 11947 RVA: 0x000D1C0F File Offset: 0x000CFE0F
		public int FileBuildPart
		{
			get
			{
				return this.fileBuild;
			}
		}

		// Token: 0x17000B46 RID: 2886
		// (get) Token: 0x06002EAC RID: 11948 RVA: 0x000D1C17 File Offset: 0x000CFE17
		public string FileDescription
		{
			get
			{
				return this.fileDescription;
			}
		}

		// Token: 0x17000B47 RID: 2887
		// (get) Token: 0x06002EAD RID: 11949 RVA: 0x000D1C1F File Offset: 0x000CFE1F
		public int FileMajorPart
		{
			get
			{
				return this.fileMajor;
			}
		}

		// Token: 0x17000B48 RID: 2888
		// (get) Token: 0x06002EAE RID: 11950 RVA: 0x000D1C27 File Offset: 0x000CFE27
		public int FileMinorPart
		{
			get
			{
				return this.fileMinor;
			}
		}

		// Token: 0x17000B49 RID: 2889
		// (get) Token: 0x06002EAF RID: 11951 RVA: 0x000D1C2F File Offset: 0x000CFE2F
		public string FileName
		{
			get
			{
				new FileIOPermission(FileIOPermissionAccess.PathDiscovery, this.fileName).Demand();
				return this.fileName;
			}
		}

		// Token: 0x17000B4A RID: 2890
		// (get) Token: 0x06002EB0 RID: 11952 RVA: 0x000D1C48 File Offset: 0x000CFE48
		public int FilePrivatePart
		{
			get
			{
				return this.filePrivate;
			}
		}

		// Token: 0x17000B4B RID: 2891
		// (get) Token: 0x06002EB1 RID: 11953 RVA: 0x000D1C50 File Offset: 0x000CFE50
		public string FileVersion
		{
			get
			{
				return this.fileVersion;
			}
		}

		// Token: 0x17000B4C RID: 2892
		// (get) Token: 0x06002EB2 RID: 11954 RVA: 0x000D1C58 File Offset: 0x000CFE58
		public string InternalName
		{
			get
			{
				return this.internalName;
			}
		}

		// Token: 0x17000B4D RID: 2893
		// (get) Token: 0x06002EB3 RID: 11955 RVA: 0x000D1C60 File Offset: 0x000CFE60
		public bool IsDebug
		{
			get
			{
				return (this.fileFlags & 1) != 0;
			}
		}

		// Token: 0x17000B4E RID: 2894
		// (get) Token: 0x06002EB4 RID: 11956 RVA: 0x000D1C6D File Offset: 0x000CFE6D
		public bool IsPatched
		{
			get
			{
				return (this.fileFlags & 4) != 0;
			}
		}

		// Token: 0x17000B4F RID: 2895
		// (get) Token: 0x06002EB5 RID: 11957 RVA: 0x000D1C7A File Offset: 0x000CFE7A
		public bool IsPrivateBuild
		{
			get
			{
				return (this.fileFlags & 8) != 0;
			}
		}

		// Token: 0x17000B50 RID: 2896
		// (get) Token: 0x06002EB6 RID: 11958 RVA: 0x000D1C87 File Offset: 0x000CFE87
		public bool IsPreRelease
		{
			get
			{
				return (this.fileFlags & 2) != 0;
			}
		}

		// Token: 0x17000B51 RID: 2897
		// (get) Token: 0x06002EB7 RID: 11959 RVA: 0x000D1C94 File Offset: 0x000CFE94
		public bool IsSpecialBuild
		{
			get
			{
				return (this.fileFlags & 32) != 0;
			}
		}

		// Token: 0x17000B52 RID: 2898
		// (get) Token: 0x06002EB8 RID: 11960 RVA: 0x000D1CA2 File Offset: 0x000CFEA2
		public string Language
		{
			get
			{
				return this.language;
			}
		}

		// Token: 0x17000B53 RID: 2899
		// (get) Token: 0x06002EB9 RID: 11961 RVA: 0x000D1CAA File Offset: 0x000CFEAA
		public string LegalCopyright
		{
			get
			{
				return this.legalCopyright;
			}
		}

		// Token: 0x17000B54 RID: 2900
		// (get) Token: 0x06002EBA RID: 11962 RVA: 0x000D1CB2 File Offset: 0x000CFEB2
		public string LegalTrademarks
		{
			get
			{
				return this.legalTrademarks;
			}
		}

		// Token: 0x17000B55 RID: 2901
		// (get) Token: 0x06002EBB RID: 11963 RVA: 0x000D1CBA File Offset: 0x000CFEBA
		public string OriginalFilename
		{
			get
			{
				return this.originalFilename;
			}
		}

		// Token: 0x17000B56 RID: 2902
		// (get) Token: 0x06002EBC RID: 11964 RVA: 0x000D1CC2 File Offset: 0x000CFEC2
		public string PrivateBuild
		{
			get
			{
				return this.privateBuild;
			}
		}

		// Token: 0x17000B57 RID: 2903
		// (get) Token: 0x06002EBD RID: 11965 RVA: 0x000D1CCA File Offset: 0x000CFECA
		public int ProductBuildPart
		{
			get
			{
				return this.productBuild;
			}
		}

		// Token: 0x17000B58 RID: 2904
		// (get) Token: 0x06002EBE RID: 11966 RVA: 0x000D1CD2 File Offset: 0x000CFED2
		public int ProductMajorPart
		{
			get
			{
				return this.productMajor;
			}
		}

		// Token: 0x17000B59 RID: 2905
		// (get) Token: 0x06002EBF RID: 11967 RVA: 0x000D1CDA File Offset: 0x000CFEDA
		public int ProductMinorPart
		{
			get
			{
				return this.productMinor;
			}
		}

		// Token: 0x17000B5A RID: 2906
		// (get) Token: 0x06002EC0 RID: 11968 RVA: 0x000D1CE2 File Offset: 0x000CFEE2
		public string ProductName
		{
			get
			{
				return this.productName;
			}
		}

		// Token: 0x17000B5B RID: 2907
		// (get) Token: 0x06002EC1 RID: 11969 RVA: 0x000D1CEA File Offset: 0x000CFEEA
		public int ProductPrivatePart
		{
			get
			{
				return this.productPrivate;
			}
		}

		// Token: 0x17000B5C RID: 2908
		// (get) Token: 0x06002EC2 RID: 11970 RVA: 0x000D1CF2 File Offset: 0x000CFEF2
		public string ProductVersion
		{
			get
			{
				return this.productVersion;
			}
		}

		// Token: 0x17000B5D RID: 2909
		// (get) Token: 0x06002EC3 RID: 11971 RVA: 0x000D1CFA File Offset: 0x000CFEFA
		public string SpecialBuild
		{
			get
			{
				return this.specialBuild;
			}
		}

		// Token: 0x06002EC4 RID: 11972 RVA: 0x000D1D04 File Offset: 0x000CFF04
		private static string ConvertTo8DigitHex(int value)
		{
			string text = Convert.ToString(value, 16);
			text = text.ToUpper(CultureInfo.InvariantCulture);
			if (text.Length == 8)
			{
				return text;
			}
			StringBuilder stringBuilder = new StringBuilder(8);
			for (int i = text.Length; i < 8; i++)
			{
				stringBuilder.Append("0");
			}
			stringBuilder.Append(text);
			return stringBuilder.ToString();
		}

		// Token: 0x06002EC5 RID: 11973 RVA: 0x000D1D64 File Offset: 0x000CFF64
		private static NativeMethods.VS_FIXEDFILEINFO GetFixedFileInfo(IntPtr memPtr)
		{
			IntPtr zero = IntPtr.Zero;
			int num;
			if (UnsafeNativeMethods.VerQueryValue(new HandleRef(null, memPtr), "\\", ref zero, out num))
			{
				NativeMethods.VS_FIXEDFILEINFO vs_FIXEDFILEINFO = new NativeMethods.VS_FIXEDFILEINFO();
				Marshal.PtrToStructure(zero, vs_FIXEDFILEINFO);
				return vs_FIXEDFILEINFO;
			}
			return new NativeMethods.VS_FIXEDFILEINFO();
		}

		// Token: 0x06002EC6 RID: 11974 RVA: 0x000D1DA4 File Offset: 0x000CFFA4
		private static string GetFileVersionLanguage(IntPtr memPtr)
		{
			int langID = FileVersionInfo.GetVarEntry(memPtr) >> 16;
			StringBuilder stringBuilder = new StringBuilder(256);
			UnsafeNativeMethods.VerLanguageName(langID, stringBuilder, stringBuilder.Capacity);
			return stringBuilder.ToString();
		}

		// Token: 0x06002EC7 RID: 11975 RVA: 0x000D1DDC File Offset: 0x000CFFDC
		private static string GetFileVersionString(IntPtr memPtr, string name)
		{
			string result = "";
			IntPtr zero = IntPtr.Zero;
			int num;
			if (UnsafeNativeMethods.VerQueryValue(new HandleRef(null, memPtr), name, ref zero, out num) && zero != IntPtr.Zero)
			{
				result = Marshal.PtrToStringAuto(zero);
			}
			return result;
		}

		// Token: 0x06002EC8 RID: 11976 RVA: 0x000D1E20 File Offset: 0x000D0020
		private static int GetVarEntry(IntPtr memPtr)
		{
			IntPtr zero = IntPtr.Zero;
			int num;
			if (UnsafeNativeMethods.VerQueryValue(new HandleRef(null, memPtr), "\\VarFileInfo\\Translation", ref zero, out num))
			{
				return ((int)Marshal.ReadInt16(zero) << 16) + (int)Marshal.ReadInt16((IntPtr)((long)zero + 2L));
			}
			return 67699940;
		}

		// Token: 0x06002EC9 RID: 11977 RVA: 0x000D1E70 File Offset: 0x000D0070
		private bool GetVersionInfoForCodePage(IntPtr memIntPtr, string codepage)
		{
			string format = "\\\\StringFileInfo\\\\{0}\\\\{1}";
			this.companyName = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"CompanyName"
			}));
			this.fileDescription = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"FileDescription"
			}));
			this.fileVersion = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"FileVersion"
			}));
			this.internalName = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"InternalName"
			}));
			this.legalCopyright = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"LegalCopyright"
			}));
			this.originalFilename = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"OriginalFilename"
			}));
			this.productName = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"ProductName"
			}));
			this.productVersion = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"ProductVersion"
			}));
			this.comments = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"Comments"
			}));
			this.legalTrademarks = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"LegalTrademarks"
			}));
			this.privateBuild = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"PrivateBuild"
			}));
			this.specialBuild = FileVersionInfo.GetFileVersionString(memIntPtr, string.Format(CultureInfo.InvariantCulture, format, new object[]
			{
				codepage,
				"SpecialBuild"
			}));
			this.language = FileVersionInfo.GetFileVersionLanguage(memIntPtr);
			NativeMethods.VS_FIXEDFILEINFO fixedFileInfo = FileVersionInfo.GetFixedFileInfo(memIntPtr);
			this.fileMajor = FileVersionInfo.HIWORD(fixedFileInfo.dwFileVersionMS);
			this.fileMinor = FileVersionInfo.LOWORD(fixedFileInfo.dwFileVersionMS);
			this.fileBuild = FileVersionInfo.HIWORD(fixedFileInfo.dwFileVersionLS);
			this.filePrivate = FileVersionInfo.LOWORD(fixedFileInfo.dwFileVersionLS);
			this.productMajor = FileVersionInfo.HIWORD(fixedFileInfo.dwProductVersionMS);
			this.productMinor = FileVersionInfo.LOWORD(fixedFileInfo.dwProductVersionMS);
			this.productBuild = FileVersionInfo.HIWORD(fixedFileInfo.dwProductVersionLS);
			this.productPrivate = FileVersionInfo.LOWORD(fixedFileInfo.dwProductVersionLS);
			this.fileFlags = fixedFileInfo.dwFileFlags;
			return this.fileVersion != string.Empty;
		}

		// Token: 0x06002ECA RID: 11978 RVA: 0x000D2126 File Offset: 0x000D0326
		[FileIOPermission(SecurityAction.Assert, AllFiles = FileIOPermissionAccess.PathDiscovery)]
		private static string GetFullPathWithAssert(string fileName)
		{
			return Path.GetFullPath(fileName);
		}

		// Token: 0x06002ECB RID: 11979 RVA: 0x000D2130 File Offset: 0x000D0330
		public unsafe static FileVersionInfo GetVersionInfo(string fileName)
		{
			if (!File.Exists(fileName))
			{
				string fullPathWithAssert = FileVersionInfo.GetFullPathWithAssert(fileName);
				new FileIOPermission(FileIOPermissionAccess.Read, fullPathWithAssert).Demand();
				throw new FileNotFoundException(fileName);
			}
			int num;
			int fileVersionInfoSize = UnsafeNativeMethods.GetFileVersionInfoSize(fileName, out num);
			FileVersionInfo fileVersionInfo = new FileVersionInfo(fileName);
			if (fileVersionInfoSize != 0)
			{
				byte[] array = new byte[fileVersionInfoSize];
				fixed (byte* ptr = array)
				{
					IntPtr intPtr = new IntPtr((void*)ptr);
					if (UnsafeNativeMethods.GetFileVersionInfo(fileName, 0, fileVersionInfoSize, new HandleRef(null, intPtr)))
					{
						int varEntry = FileVersionInfo.GetVarEntry(intPtr);
						if (!fileVersionInfo.GetVersionInfoForCodePage(intPtr, FileVersionInfo.ConvertTo8DigitHex(varEntry)))
						{
							int[] array2 = new int[]
							{
								67699888,
								67699940,
								67698688
							};
							foreach (int num2 in array2)
							{
								if (num2 != varEntry && fileVersionInfo.GetVersionInfoForCodePage(intPtr, FileVersionInfo.ConvertTo8DigitHex(num2)))
								{
									break;
								}
							}
						}
					}
				}
			}
			return fileVersionInfo;
		}

		// Token: 0x06002ECC RID: 11980 RVA: 0x000D221D File Offset: 0x000D041D
		private static int HIWORD(int dword)
		{
			return NativeMethods.Util.HIWORD(dword);
		}

		// Token: 0x06002ECD RID: 11981 RVA: 0x000D2225 File Offset: 0x000D0425
		private static int LOWORD(int dword)
		{
			return NativeMethods.Util.LOWORD(dword);
		}

		// Token: 0x06002ECE RID: 11982 RVA: 0x000D2230 File Offset: 0x000D0430
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder(128);
			string value = "\r\n";
			stringBuilder.Append("File:             ");
			stringBuilder.Append(this.FileName);
			stringBuilder.Append(value);
			stringBuilder.Append("InternalName:     ");
			stringBuilder.Append(this.InternalName);
			stringBuilder.Append(value);
			stringBuilder.Append("OriginalFilename: ");
			stringBuilder.Append(this.OriginalFilename);
			stringBuilder.Append(value);
			stringBuilder.Append("FileVersion:      ");
			stringBuilder.Append(this.FileVersion);
			stringBuilder.Append(value);
			stringBuilder.Append("FileDescription:  ");
			stringBuilder.Append(this.FileDescription);
			stringBuilder.Append(value);
			stringBuilder.Append("Product:          ");
			stringBuilder.Append(this.ProductName);
			stringBuilder.Append(value);
			stringBuilder.Append("ProductVersion:   ");
			stringBuilder.Append(this.ProductVersion);
			stringBuilder.Append(value);
			stringBuilder.Append("Debug:            ");
			stringBuilder.Append(this.IsDebug.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append("Patched:          ");
			stringBuilder.Append(this.IsPatched.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append("PreRelease:       ");
			stringBuilder.Append(this.IsPreRelease.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append("PrivateBuild:     ");
			stringBuilder.Append(this.IsPrivateBuild.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append("SpecialBuild:     ");
			stringBuilder.Append(this.IsSpecialBuild.ToString());
			stringBuilder.Append(value);
			stringBuilder.Append("Language:         ");
			stringBuilder.Append(this.Language);
			stringBuilder.Append(value);
			return stringBuilder.ToString();
		}

		// Token: 0x04002769 RID: 10089
		private string fileName;

		// Token: 0x0400276A RID: 10090
		private string companyName;

		// Token: 0x0400276B RID: 10091
		private string fileDescription;

		// Token: 0x0400276C RID: 10092
		private string fileVersion;

		// Token: 0x0400276D RID: 10093
		private string internalName;

		// Token: 0x0400276E RID: 10094
		private string legalCopyright;

		// Token: 0x0400276F RID: 10095
		private string originalFilename;

		// Token: 0x04002770 RID: 10096
		private string productName;

		// Token: 0x04002771 RID: 10097
		private string productVersion;

		// Token: 0x04002772 RID: 10098
		private string comments;

		// Token: 0x04002773 RID: 10099
		private string legalTrademarks;

		// Token: 0x04002774 RID: 10100
		private string privateBuild;

		// Token: 0x04002775 RID: 10101
		private string specialBuild;

		// Token: 0x04002776 RID: 10102
		private string language;

		// Token: 0x04002777 RID: 10103
		private int fileMajor;

		// Token: 0x04002778 RID: 10104
		private int fileMinor;

		// Token: 0x04002779 RID: 10105
		private int fileBuild;

		// Token: 0x0400277A RID: 10106
		private int filePrivate;

		// Token: 0x0400277B RID: 10107
		private int productMajor;

		// Token: 0x0400277C RID: 10108
		private int productMinor;

		// Token: 0x0400277D RID: 10109
		private int productBuild;

		// Token: 0x0400277E RID: 10110
		private int productPrivate;

		// Token: 0x0400277F RID: 10111
		private int fileFlags;
	}
}
