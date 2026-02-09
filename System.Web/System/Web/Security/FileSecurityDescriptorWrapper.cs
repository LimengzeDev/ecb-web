using System;
using System.IO;
using System.Web.Caching;
using System.Web.Util;

namespace System.Web.Security
{
	// Token: 0x020005DA RID: 1498
	internal class FileSecurityDescriptorWrapper : IDisposable
	{
		// Token: 0x06004BB2 RID: 19378 RVA: 0x00101D1C File Offset: 0x000FFF1C
		~FileSecurityDescriptorWrapper()
		{
			this.FreeSecurityDescriptor();
		}

		// Token: 0x06004BB3 RID: 19379 RVA: 0x00101D48 File Offset: 0x000FFF48
		internal FileSecurityDescriptorWrapper(string strFile)
		{
			this._FileName = FileUtil.RemoveTrailingDirectoryBackSlash(strFile);
			this._securityDescriptor = UnsafeNativeMethods.GetFileSecurityDescriptor(this._FileName);
		}

		// Token: 0x06004BB4 RID: 19380 RVA: 0x00101D70 File Offset: 0x000FFF70
		internal bool IsAccessAllowed(IntPtr iToken, int iAccess)
		{
			if (iToken == IntPtr.Zero)
			{
				return true;
			}
			if (this._SecurityDescriptorBeingFreed)
			{
				return this.IsAccessAllowedUsingNewSecurityDescriptor(iToken, iAccess);
			}
			this._Lock.AcquireReaderLock();
			try
			{
				try
				{
					if (!this._SecurityDescriptorBeingFreed)
					{
						if (this._securityDescriptor == IntPtr.Zero)
						{
							return true;
						}
						if (this._securityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
						{
							return false;
						}
						return UnsafeNativeMethods.IsAccessToFileAllowed(this._securityDescriptor, iToken, iAccess) != 0;
					}
				}
				finally
				{
					this._Lock.ReleaseReaderLock();
				}
			}
			catch
			{
				throw;
			}
			return this.IsAccessAllowedUsingNewSecurityDescriptor(iToken, iAccess);
		}

		// Token: 0x06004BB5 RID: 19381 RVA: 0x00101E28 File Offset: 0x00100028
		private bool IsAccessAllowedUsingNewSecurityDescriptor(IntPtr iToken, int iAccess)
		{
			if (iToken == IntPtr.Zero)
			{
				return true;
			}
			IntPtr fileSecurityDescriptor = UnsafeNativeMethods.GetFileSecurityDescriptor(this._FileName);
			if (fileSecurityDescriptor == IntPtr.Zero)
			{
				return true;
			}
			if (fileSecurityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				return false;
			}
			bool result;
			try
			{
				try
				{
					result = (UnsafeNativeMethods.IsAccessToFileAllowed(fileSecurityDescriptor, iToken, iAccess) != 0);
				}
				finally
				{
					UnsafeNativeMethods.FreeFileSecurityDescriptor(fileSecurityDescriptor);
				}
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06004BB6 RID: 19382 RVA: 0x00101EA4 File Offset: 0x001000A4
		internal void OnCacheItemRemoved(string key, object value, CacheItemRemovedReason reason)
		{
			this.FreeSecurityDescriptor();
		}

		// Token: 0x06004BB7 RID: 19383 RVA: 0x00101EAC File Offset: 0x001000AC
		internal void FreeSecurityDescriptor()
		{
			if (!this.IsSecurityDescriptorValid())
			{
				return;
			}
			this._SecurityDescriptorBeingFreed = true;
			this._Lock.AcquireWriterLock();
			try
			{
				try
				{
					if (this.IsSecurityDescriptorValid())
					{
						IntPtr securityDescriptor = this._securityDescriptor;
						this._securityDescriptor = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
						UnsafeNativeMethods.FreeFileSecurityDescriptor(securityDescriptor);
					}
				}
				finally
				{
					this._Lock.ReleaseWriterLock();
				}
			}
			catch
			{
				throw;
			}
		}

		// Token: 0x06004BB8 RID: 19384 RVA: 0x00101F28 File Offset: 0x00100128
		internal bool IsSecurityDescriptorValid()
		{
			return this._securityDescriptor != UnsafeNativeMethods.INVALID_HANDLE_VALUE && this._securityDescriptor != IntPtr.Zero;
		}

		// Token: 0x06004BB9 RID: 19385 RVA: 0x00101F50 File Offset: 0x00100150
		internal string GetCacheDependencyPath()
		{
			if (this._securityDescriptor == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				return null;
			}
			if (this._securityDescriptor != IntPtr.Zero)
			{
				return this._FileName;
			}
			return FileUtil.GetFirstExistingDirectory(FileSecurityDescriptorWrapper.AppRoot, this._FileName);
		}

		// Token: 0x17001641 RID: 5697
		// (get) Token: 0x06004BBA RID: 19386 RVA: 0x00101F9C File Offset: 0x0010019C
		private static string AppRoot
		{
			get
			{
				string text = FileSecurityDescriptorWrapper._AppRoot;
				if (text == null)
				{
					InternalSecurityPermissions.AppPathDiscovery.Assert();
					text = Path.GetFullPath(HttpRuntime.AppDomainAppPathInternal);
					text = FileUtil.RemoveTrailingDirectoryBackSlash(text);
				}
				return text;
			}
		}

		// Token: 0x06004BBB RID: 19387 RVA: 0x00101FCF File Offset: 0x001001CF
		void IDisposable.Dispose()
		{
			this.FreeSecurityDescriptor();
			GC.SuppressFinalize(this);
		}

		// Token: 0x040028C5 RID: 10437
		private IntPtr _securityDescriptor;

		// Token: 0x040028C6 RID: 10438
		internal bool _AnonymousAccessChecked;

		// Token: 0x040028C7 RID: 10439
		internal bool _AnonymousAccess;

		// Token: 0x040028C8 RID: 10440
		private bool _SecurityDescriptorBeingFreed;

		// Token: 0x040028C9 RID: 10441
		private string _FileName;

		// Token: 0x040028CA RID: 10442
		private ReadWriteSpinLock _Lock;

		// Token: 0x040028CB RID: 10443
		private static string _AppRoot;
	}
}
