using System;
using System.Runtime.InteropServices;
using System.Threading;
using System.Web.Util;

namespace System.Web.Compilation
{
	// Token: 0x02000831 RID: 2097
	internal sealed class CompilationMutex : IDisposable
	{
		// Token: 0x0600640F RID: 25615 RVA: 0x0015EC3C File Offset: 0x0015CE3C
		internal CompilationMutex(string name, string comment)
		{
			string text = (string)Misc.GetAspNetRegValue("CompilationMutexName", null, null);
			if (text != null)
			{
				this._name = string.Concat(new string[]
				{
					this._name,
					"Global\\",
					name,
					"-",
					text
				});
			}
			else
			{
				this._name = this._name + "Local\\" + name;
			}
			this._comment = comment;
			this._mutexHandle = new HandleRef(this, UnsafeNativeMethods.InstrumentedMutexCreate(this._name));
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Create"));
			}
		}

		// Token: 0x06006410 RID: 25616 RVA: 0x0015ECF4 File Offset: 0x0015CEF4
		~CompilationMutex()
		{
			this.Close();
		}

		// Token: 0x06006411 RID: 25617 RVA: 0x0015ED20 File Offset: 0x0015CF20
		void IDisposable.Dispose()
		{
			this.Close();
			GC.SuppressFinalize(this);
		}

		// Token: 0x06006412 RID: 25618 RVA: 0x0015ED2E File Offset: 0x0015CF2E
		internal void Close()
		{
			if (this._mutexHandle.Handle != IntPtr.Zero)
			{
				UnsafeNativeMethods.InstrumentedMutexDelete(this._mutexHandle);
				this._mutexHandle = new HandleRef(this, IntPtr.Zero);
			}
		}

		// Token: 0x06006413 RID: 25619 RVA: 0x0015ED64 File Offset: 0x0015CF64
		internal void WaitOne()
		{
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Null"));
			}
			for (;;)
			{
				int lockStatus = this._lockStatus;
				if (lockStatus == -1 || this._draining)
				{
					break;
				}
				if (Interlocked.CompareExchange(ref this._lockStatus, lockStatus + 1, lockStatus) == lockStatus)
				{
					goto Block_3;
				}
			}
			throw new InvalidOperationException(SR.GetString("CompilationMutex_Drained"));
			Block_3:
			if (UnsafeNativeMethods.InstrumentedMutexGetLock(this._mutexHandle, -1) == -1)
			{
				Interlocked.Decrement(ref this._lockStatus);
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Failed"));
			}
		}

		// Token: 0x06006414 RID: 25620 RVA: 0x0015EDF8 File Offset: 0x0015CFF8
		internal void ReleaseMutex()
		{
			if (this._mutexHandle.Handle == IntPtr.Zero)
			{
				throw new InvalidOperationException(SR.GetString("CompilationMutex_Null"));
			}
			if (UnsafeNativeMethods.InstrumentedMutexReleaseLock(this._mutexHandle) != 0)
			{
				Interlocked.Decrement(ref this._lockStatus);
			}
		}

		// Token: 0x17001C39 RID: 7225
		// (get) Token: 0x06006415 RID: 25621 RVA: 0x0015EE45 File Offset: 0x0015D045
		private string MutexDebugName
		{
			get
			{
				return this._name;
			}
		}

		// Token: 0x040033CD RID: 13261
		private string _name;

		// Token: 0x040033CE RID: 13262
		private string _comment;

		// Token: 0x040033CF RID: 13263
		private HandleRef _mutexHandle;

		// Token: 0x040033D0 RID: 13264
		private int _lockStatus;

		// Token: 0x040033D1 RID: 13265
		private bool _draining;
	}
}
