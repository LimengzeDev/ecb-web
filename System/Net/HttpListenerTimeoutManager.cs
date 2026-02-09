using System;
using System.Net.Configuration;

namespace System.Net
{
	// Token: 0x02000101 RID: 257
	public class HttpListenerTimeoutManager
	{
		// Token: 0x06000998 RID: 2456 RVA: 0x00035BF6 File Offset: 0x00033DF6
		internal HttpListenerTimeoutManager(HttpListener context)
		{
			this.listener = context;
			this.timeouts = new int[5];
			this.LoadConfigurationSettings();
		}

		// Token: 0x06000999 RID: 2457 RVA: 0x00035C18 File Offset: 0x00033E18
		private void LoadConfigurationSettings()
		{
			long[] httpListenerTimeouts = SettingsSectionInternal.Section.HttpListenerTimeouts;
			bool flag = false;
			for (int i = 0; i < this.timeouts.Length; i++)
			{
				if (httpListenerTimeouts[i] != 0L)
				{
					this.timeouts[i] = (int)httpListenerTimeouts[i];
					flag = true;
				}
			}
			if (httpListenerTimeouts[5] != 0L)
			{
				this.minSendBytesPerSecond = (uint)httpListenerTimeouts[5];
				flag = true;
			}
			if (flag)
			{
				this.listener.SetServerTimeout(this.timeouts, this.minSendBytesPerSecond);
			}
		}

		// Token: 0x0600099A RID: 2458 RVA: 0x00035C83 File Offset: 0x00033E83
		private TimeSpan GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE type)
		{
			return new TimeSpan(0, 0, this.timeouts[(int)type]);
		}

		// Token: 0x0600099B RID: 2459 RVA: 0x00035C94 File Offset: 0x00033E94
		private void SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE type, TimeSpan value)
		{
			long num = Convert.ToInt64(value.TotalSeconds);
			if (num < 0L || num > 65535L)
			{
				throw new ArgumentOutOfRangeException("value");
			}
			int[] array = this.timeouts;
			array[(int)type] = (int)num;
			this.listener.SetServerTimeout(array, this.minSendBytesPerSecond);
			this.timeouts[(int)type] = (int)num;
		}

		// Token: 0x17000203 RID: 515
		// (get) Token: 0x0600099C RID: 2460 RVA: 0x00035CEF File Offset: 0x00033EEF
		// (set) Token: 0x0600099D RID: 2461 RVA: 0x00035CF8 File Offset: 0x00033EF8
		public TimeSpan EntityBody
		{
			get
			{
				return this.GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.EntityBody);
			}
			set
			{
				this.SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.EntityBody, value);
			}
		}

		// Token: 0x17000204 RID: 516
		// (get) Token: 0x0600099E RID: 2462 RVA: 0x00035D02 File Offset: 0x00033F02
		// (set) Token: 0x0600099F RID: 2463 RVA: 0x00035D0B File Offset: 0x00033F0B
		public TimeSpan DrainEntityBody
		{
			get
			{
				return this.GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.DrainEntityBody);
			}
			set
			{
				this.SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.DrainEntityBody, value);
			}
		}

		// Token: 0x17000205 RID: 517
		// (get) Token: 0x060009A0 RID: 2464 RVA: 0x00035D15 File Offset: 0x00033F15
		// (set) Token: 0x060009A1 RID: 2465 RVA: 0x00035D1E File Offset: 0x00033F1E
		public TimeSpan RequestQueue
		{
			get
			{
				return this.GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.RequestQueue);
			}
			set
			{
				this.SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.RequestQueue, value);
			}
		}

		// Token: 0x17000206 RID: 518
		// (get) Token: 0x060009A2 RID: 2466 RVA: 0x00035D28 File Offset: 0x00033F28
		// (set) Token: 0x060009A3 RID: 2467 RVA: 0x00035D31 File Offset: 0x00033F31
		public TimeSpan IdleConnection
		{
			get
			{
				return this.GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.IdleConnection);
			}
			set
			{
				this.SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.IdleConnection, value);
			}
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x060009A4 RID: 2468 RVA: 0x00035D3B File Offset: 0x00033F3B
		// (set) Token: 0x060009A5 RID: 2469 RVA: 0x00035D44 File Offset: 0x00033F44
		public TimeSpan HeaderWait
		{
			get
			{
				return this.GetTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.HeaderWait);
			}
			set
			{
				this.SetTimespanTimeout(UnsafeNclNativeMethods.HttpApi.HTTP_TIMEOUT_TYPE.HeaderWait, value);
			}
		}

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x060009A6 RID: 2470 RVA: 0x00035D4E File Offset: 0x00033F4E
		// (set) Token: 0x060009A7 RID: 2471 RVA: 0x00035D57 File Offset: 0x00033F57
		public long MinSendBytesPerSecond
		{
			get
			{
				return (long)((ulong)this.minSendBytesPerSecond);
			}
			set
			{
				if (value < 0L || value > (long)((ulong)-1))
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.listener.SetServerTimeout(this.timeouts, (uint)value);
				this.minSendBytesPerSecond = (uint)value;
			}
		}

		// Token: 0x04000E44 RID: 3652
		private HttpListener listener;

		// Token: 0x04000E45 RID: 3653
		private int[] timeouts;

		// Token: 0x04000E46 RID: 3654
		private uint minSendBytesPerSecond;
	}
}
