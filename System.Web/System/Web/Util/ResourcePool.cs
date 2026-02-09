using System;
using System.Collections;
using System.Threading;

namespace System.Web.Util
{
	// Token: 0x0200021A RID: 538
	internal class ResourcePool : IDisposable
	{
		// Token: 0x060019FB RID: 6651 RVA: 0x000510CE File Offset: 0x0004F2CE
		internal ResourcePool(TimeSpan interval, int max)
		{
			this._interval = interval;
			this._resources = new ArrayList(4);
			this._max = max;
			this._callback = new TimerCallback(this.TimerProc);
		}

		// Token: 0x060019FC RID: 6652 RVA: 0x00051102 File Offset: 0x0004F302
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x060019FD RID: 6653 RVA: 0x00051114 File Offset: 0x0004F314
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				lock (this)
				{
					if (!this._disposed)
					{
						if (this._resources != null)
						{
							foreach (object obj in this._resources)
							{
								IDisposable disposable = (IDisposable)obj;
								disposable.Dispose();
							}
							this._resources.Clear();
						}
						if (this._timer != null)
						{
							this._timer.Dispose();
						}
						this._disposed = true;
					}
				}
			}
		}

		// Token: 0x060019FE RID: 6654 RVA: 0x000511D0 File Offset: 0x0004F3D0
		internal object RetrieveResource()
		{
			object result = null;
			if (this._resources.Count != 0)
			{
				lock (this)
				{
					if (!this._disposed)
					{
						if (this._resources.Count == 0)
						{
							result = null;
						}
						else
						{
							result = this._resources[this._resources.Count - 1];
							this._resources.RemoveAt(this._resources.Count - 1);
							if (this._resources.Count < this._iDisposable)
							{
								this._iDisposable = this._resources.Count;
							}
						}
					}
				}
			}
			return result;
		}

		// Token: 0x060019FF RID: 6655 RVA: 0x00051288 File Offset: 0x0004F488
		internal void StoreResource(IDisposable o)
		{
			lock (this)
			{
				if (!this._disposed && this._resources.Count < this._max)
				{
					this._resources.Add(o);
					o = null;
					if (this._timer == null)
					{
						this._timer = new Timer(this._callback, null, this._interval, this._interval);
					}
				}
			}
			if (o != null)
			{
				o.Dispose();
			}
		}

		// Token: 0x06001A00 RID: 6656 RVA: 0x00051318 File Offset: 0x0004F518
		private void TimerProc(object userData)
		{
			IDisposable[] array = null;
			lock (this)
			{
				if (!this._disposed)
				{
					if (this._resources.Count == 0)
					{
						if (this._timer != null)
						{
							this._timer.Dispose();
							this._timer = null;
						}
						return;
					}
					array = new IDisposable[this._iDisposable];
					this._resources.CopyTo(0, array, 0, this._iDisposable);
					this._resources.RemoveRange(0, this._iDisposable);
					this._iDisposable = this._resources.Count;
				}
			}
			if (array != null)
			{
				for (int i = 0; i < array.Length; i++)
				{
					try
					{
						array[i].Dispose();
					}
					catch
					{
					}
				}
			}
		}

		// Token: 0x04001802 RID: 6146
		private ArrayList _resources;

		// Token: 0x04001803 RID: 6147
		private int _iDisposable;

		// Token: 0x04001804 RID: 6148
		private int _max;

		// Token: 0x04001805 RID: 6149
		private Timer _timer;

		// Token: 0x04001806 RID: 6150
		private TimerCallback _callback;

		// Token: 0x04001807 RID: 6151
		private TimeSpan _interval;

		// Token: 0x04001808 RID: 6152
		private bool _disposed;
	}
}
