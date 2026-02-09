using System;
using System.Collections;
using System.IO;

namespace System.Web.Util
{
	// Token: 0x020001FD RID: 509
	internal class FileEnumerator : FileData, IEnumerable, IEnumerator, IDisposable
	{
		// Token: 0x0600190D RID: 6413 RVA: 0x0004D914 File Offset: 0x0004BB14
		internal static FileEnumerator Create(string path)
		{
			return new FileEnumerator(path);
		}

		// Token: 0x0600190E RID: 6414 RVA: 0x0004D91C File Offset: 0x0004BB1C
		private FileEnumerator(string path)
		{
			this._path = Path.GetFullPath(path);
		}

		// Token: 0x0600190F RID: 6415 RVA: 0x0004D93C File Offset: 0x0004BB3C
		~FileEnumerator()
		{
			((IDisposable)this).Dispose();
		}

		// Token: 0x06001910 RID: 6416 RVA: 0x0004D968 File Offset: 0x0004BB68
		private bool SkipCurrent()
		{
			return this._wfd.cFileName == "." || this._wfd.cFileName == "..";
		}

		// Token: 0x06001911 RID: 6417 RVA: 0x00004441 File Offset: 0x00002641
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this;
		}

		// Token: 0x06001912 RID: 6418 RVA: 0x0004D99C File Offset: 0x0004BB9C
		bool IEnumerator.MoveNext()
		{
			for (;;)
			{
				if (this._hFindFile == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
				{
					this._hFindFile = UnsafeNativeMethods.FindFirstFile(this._path + "\\*.*", out this._wfd);
					if (this._hFindFile == UnsafeNativeMethods.INVALID_HANDLE_VALUE)
					{
						break;
					}
				}
				else if (!UnsafeNativeMethods.FindNextFile(this._hFindFile, out this._wfd))
				{
					return false;
				}
				if (!this.SkipCurrent())
				{
					return true;
				}
			}
			return false;
		}

		// Token: 0x17000751 RID: 1873
		// (get) Token: 0x06001913 RID: 6419 RVA: 0x00004441 File Offset: 0x00002641
		object IEnumerator.Current
		{
			get
			{
				return this;
			}
		}

		// Token: 0x06001914 RID: 6420 RVA: 0x0004DA10 File Offset: 0x0004BC10
		void IEnumerator.Reset()
		{
			throw new InvalidOperationException();
		}

		// Token: 0x06001915 RID: 6421 RVA: 0x0004DA17 File Offset: 0x0004BC17
		void IDisposable.Dispose()
		{
			if (this._hFindFile != UnsafeNativeMethods.INVALID_HANDLE_VALUE)
			{
				UnsafeNativeMethods.FindClose(this._hFindFile);
				this._hFindFile = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
			}
			GC.SuppressFinalize(this);
		}

		// Token: 0x040017A7 RID: 6055
		private IntPtr _hFindFile = UnsafeNativeMethods.INVALID_HANDLE_VALUE;
	}
}
