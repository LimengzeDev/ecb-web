using System;
using System.Collections;
using System.IO;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Security.Principal;
using Microsoft.Win32;
using Microsoft.Win32.SafeHandles;

namespace System.CodeDom.Compiler
{
	// Token: 0x02000683 RID: 1667
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	[Serializable]
	public class TempFileCollection : ICollection, IEnumerable, IDisposable
	{
		// Token: 0x06003D64 RID: 15716 RVA: 0x000FB6E5 File Offset: 0x000F98E5
		public TempFileCollection() : this(null, false)
		{
		}

		// Token: 0x06003D65 RID: 15717 RVA: 0x000FB6EF File Offset: 0x000F98EF
		public TempFileCollection(string tempDir) : this(tempDir, false)
		{
		}

		// Token: 0x06003D66 RID: 15718 RVA: 0x000FB6FC File Offset: 0x000F98FC
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true)]
		public TempFileCollection(string tempDir, bool keepFiles)
		{
			this.keepFiles = keepFiles;
			this.tempDir = tempDir;
			this.files = new Hashtable(StringComparer.OrdinalIgnoreCase);
			WindowsImpersonationContext impersonation = Executor.RevertImpersonation();
			try
			{
				this.currentIdentity = WindowsIdentity.GetCurrent();
			}
			finally
			{
				Executor.ReImpersonate(impersonation);
			}
		}

		// Token: 0x06003D67 RID: 15719 RVA: 0x000FB758 File Offset: 0x000F9958
		void IDisposable.Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06003D68 RID: 15720 RVA: 0x000FB767 File Offset: 0x000F9967
		protected virtual void Dispose(bool disposing)
		{
			this.Delete();
			this.DeleteHighIntegrityDirectory();
		}

		// Token: 0x06003D69 RID: 15721 RVA: 0x000FB778 File Offset: 0x000F9978
		~TempFileCollection()
		{
			this.Dispose(false);
		}

		// Token: 0x06003D6A RID: 15722 RVA: 0x000FB7A8 File Offset: 0x000F99A8
		public string AddExtension(string fileExtension)
		{
			return this.AddExtension(fileExtension, this.keepFiles);
		}

		// Token: 0x06003D6B RID: 15723 RVA: 0x000FB7B8 File Offset: 0x000F99B8
		public string AddExtension(string fileExtension, bool keepFile)
		{
			if (fileExtension == null || fileExtension.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
				{
					"fileExtension"
				}), "fileExtension");
			}
			string text = this.BasePath + "." + fileExtension;
			this.AddFile(text, keepFile);
			return text;
		}

		// Token: 0x06003D6C RID: 15724 RVA: 0x000FB810 File Offset: 0x000F9A10
		public void AddFile(string fileName, bool keepFile)
		{
			if (fileName == null || fileName.Length == 0)
			{
				throw new ArgumentException(SR.GetString("InvalidNullEmptyArgument", new object[]
				{
					"fileName"
				}), "fileName");
			}
			if (this.files[fileName] != null)
			{
				throw new ArgumentException(SR.GetString("DuplicateFileName", new object[]
				{
					fileName
				}), "fileName");
			}
			this.files.Add(fileName, keepFile);
		}

		// Token: 0x06003D6D RID: 15725 RVA: 0x000FB88A File Offset: 0x000F9A8A
		public IEnumerator GetEnumerator()
		{
			return this.files.Keys.GetEnumerator();
		}

		// Token: 0x06003D6E RID: 15726 RVA: 0x000FB89C File Offset: 0x000F9A9C
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.files.Keys.GetEnumerator();
		}

		// Token: 0x06003D6F RID: 15727 RVA: 0x000FB8AE File Offset: 0x000F9AAE
		void ICollection.CopyTo(Array array, int start)
		{
			this.files.Keys.CopyTo(array, start);
		}

		// Token: 0x06003D70 RID: 15728 RVA: 0x000FB8C2 File Offset: 0x000F9AC2
		public void CopyTo(string[] fileNames, int start)
		{
			this.files.Keys.CopyTo(fileNames, start);
		}

		// Token: 0x17000E96 RID: 3734
		// (get) Token: 0x06003D71 RID: 15729 RVA: 0x000FB8D6 File Offset: 0x000F9AD6
		public int Count
		{
			get
			{
				return this.files.Count;
			}
		}

		// Token: 0x17000E97 RID: 3735
		// (get) Token: 0x06003D72 RID: 15730 RVA: 0x000FB8E3 File Offset: 0x000F9AE3
		int ICollection.Count
		{
			get
			{
				return this.files.Count;
			}
		}

		// Token: 0x17000E98 RID: 3736
		// (get) Token: 0x06003D73 RID: 15731 RVA: 0x000FB8F0 File Offset: 0x000F9AF0
		object ICollection.SyncRoot
		{
			get
			{
				return null;
			}
		}

		// Token: 0x17000E99 RID: 3737
		// (get) Token: 0x06003D74 RID: 15732 RVA: 0x000FB8F3 File Offset: 0x000F9AF3
		bool ICollection.IsSynchronized
		{
			get
			{
				return false;
			}
		}

		// Token: 0x17000E9A RID: 3738
		// (get) Token: 0x06003D75 RID: 15733 RVA: 0x000FB8F6 File Offset: 0x000F9AF6
		public string TempDir
		{
			get
			{
				if (this.tempDir != null)
				{
					return this.tempDir;
				}
				return string.Empty;
			}
		}

		// Token: 0x17000E9B RID: 3739
		// (get) Token: 0x06003D76 RID: 15734 RVA: 0x000FB90C File Offset: 0x000F9B0C
		public string BasePath
		{
			get
			{
				this.EnsureTempNameCreated();
				return this.basePath;
			}
		}

		// Token: 0x06003D77 RID: 15735 RVA: 0x000FB91C File Offset: 0x000F9B1C
		private void EnsureTempNameCreated()
		{
			if (this.basePath == null)
			{
				string text = null;
				bool flag = false;
				int num = 5000;
				do
				{
					try
					{
						this.basePath = this.GetTempFileName(this.TempDir);
						string fullPath = Path.GetFullPath(this.basePath);
						new FileIOPermission(FileIOPermissionAccess.AllAccess, fullPath).Demand();
						text = this.basePath + ".tmp";
						using (new FileStream(text, FileMode.CreateNew, FileAccess.Write))
						{
						}
						flag = true;
					}
					catch (IOException e)
					{
						num--;
						uint num2 = 2147942480U;
						if (num == 0 || (long)Marshal.GetHRForException(e) != (long)((ulong)num2))
						{
							throw;
						}
						flag = false;
					}
				}
				while (!flag);
				this.files.Add(text, this.keepFiles);
			}
		}

		// Token: 0x17000E9C RID: 3740
		// (get) Token: 0x06003D78 RID: 15736 RVA: 0x000FB9F8 File Offset: 0x000F9BF8
		// (set) Token: 0x06003D79 RID: 15737 RVA: 0x000FBA00 File Offset: 0x000F9C00
		public bool KeepFiles
		{
			get
			{
				return this.keepFiles;
			}
			set
			{
				this.keepFiles = value;
			}
		}

		// Token: 0x06003D7A RID: 15738 RVA: 0x000FBA0C File Offset: 0x000F9C0C
		private bool KeepFile(string fileName)
		{
			object obj = this.files[fileName];
			return obj != null && (bool)obj;
		}

		// Token: 0x06003D7B RID: 15739 RVA: 0x000FBA34 File Offset: 0x000F9C34
		public void Delete()
		{
			if (this.files != null && this.files.Count > 0)
			{
				string[] array = new string[this.files.Count];
				this.files.Keys.CopyTo(array, 0);
				foreach (string text in array)
				{
					if (!this.KeepFile(text))
					{
						this.Delete(text);
						this.files.Remove(text);
					}
				}
			}
		}

		// Token: 0x06003D7C RID: 15740 RVA: 0x000FBAAC File Offset: 0x000F9CAC
		private void DeleteHighIntegrityDirectory()
		{
			try
			{
				if (this.currentIdentity != null && Directory.Exists(this.highIntegrityDirectory))
				{
					TempFileCollection.RemoveAceOnTempDirectory(this.highIntegrityDirectory, this.currentIdentity.User.ToString());
					if (Directory.GetFiles(this.highIntegrityDirectory).Length == 0)
					{
						Directory.Delete(this.highIntegrityDirectory, true);
					}
				}
			}
			catch
			{
			}
		}

		// Token: 0x06003D7D RID: 15741 RVA: 0x000FBB18 File Offset: 0x000F9D18
		internal void SafeDelete()
		{
			WindowsImpersonationContext impersonation = Executor.RevertImpersonation();
			try
			{
				this.Delete();
			}
			finally
			{
				Executor.ReImpersonate(impersonation);
			}
		}

		// Token: 0x06003D7E RID: 15742 RVA: 0x000FBB4C File Offset: 0x000F9D4C
		private void Delete(string fileName)
		{
			try
			{
				File.Delete(fileName);
			}
			catch
			{
			}
		}

		// Token: 0x06003D7F RID: 15743 RVA: 0x000FBB74 File Offset: 0x000F9D74
		private string GetTempFileName(string tempDir)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(Path.GetRandomFileName());
			if (string.IsNullOrEmpty(tempDir))
			{
				tempDir = Path.GetTempPath();
				if (!LocalAppContextSwitches.DisableTempFileCollectionDirectoryFeature && this.currentIdentity != null && new WindowsPrincipal(this.currentIdentity).IsInRole(WindowsBuiltInRole.Administrator))
				{
					tempDir = Path.Combine(tempDir, fileNameWithoutExtension);
					TempFileCollection.CreateTempDirectoryWithAce(tempDir, this.currentIdentity.User.ToString());
					this.highIntegrityDirectory = tempDir;
				}
			}
			string result;
			if (tempDir.EndsWith("\\", StringComparison.Ordinal))
			{
				result = tempDir + fileNameWithoutExtension;
			}
			else
			{
				result = tempDir + "\\" + fileNameWithoutExtension;
			}
			return result;
		}

		// Token: 0x06003D80 RID: 15744 RVA: 0x000FBC10 File Offset: 0x000F9E10
		private static void CreateTempDirectoryWithAce(string directory, string identity)
		{
			string stringSecurityDescriptor = "D:(D;OI;SD;;;" + identity + ")(A;OICI;FA;;;BA)S:(ML;OI;NW;;;HI)";
			SafeLocalMemHandle acl = null;
			SafeLocalMemHandle.ConvertStringSecurityDescriptorToSecurityDescriptor(stringSecurityDescriptor, 1, out acl, IntPtr.Zero);
			NativeMethods.CreateDirectory(directory, acl);
		}

		// Token: 0x06003D81 RID: 15745 RVA: 0x000FBC48 File Offset: 0x000F9E48
		private static void RemoveAceOnTempDirectory(string directory, string identity)
		{
			string stringSecurityDescriptor = "D:(A;OICI;FA;;;" + identity + ")(A;OICI;FA;;;BA)";
			SafeLocalMemHandle pDacl = null;
			SafeLocalMemHandle.ConvertStringSecurityDescriptorToSecurityDescriptor(stringSecurityDescriptor, 1, out pDacl, IntPtr.Zero);
			NativeMethods.SetNamedSecurityInfo(directory, pDacl);
		}

		// Token: 0x04002CA9 RID: 11433
		private string basePath;

		// Token: 0x04002CAA RID: 11434
		private string tempDir;

		// Token: 0x04002CAB RID: 11435
		private bool keepFiles;

		// Token: 0x04002CAC RID: 11436
		private Hashtable files;

		// Token: 0x04002CAD RID: 11437
		[NonSerialized]
		private WindowsIdentity currentIdentity;

		// Token: 0x04002CAE RID: 11438
		[NonSerialized]
		private string highIntegrityDirectory;
	}
}
