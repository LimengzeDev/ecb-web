using System;
using System.Configuration;

namespace System.Net.Configuration
{
	// Token: 0x02000333 RID: 819
	public sealed class HttpListenerTimeoutsElement : ConfigurationElement
	{
		// Token: 0x06001D43 RID: 7491 RVA: 0x0008B420 File Offset: 0x00089620
		static HttpListenerTimeoutsElement()
		{
			HttpListenerTimeoutsElement.properties = new ConfigurationPropertyCollection();
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.entityBody);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.drainEntityBody);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.requestQueue);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.idleConnection);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.headerWait);
			HttpListenerTimeoutsElement.properties.Add(HttpListenerTimeoutsElement.minSendBytesPerSecond);
		}

		// Token: 0x06001D44 RID: 7492 RVA: 0x0008B503 File Offset: 0x00089703
		private static ConfigurationProperty CreateTimeSpanProperty(string name)
		{
			return new ConfigurationProperty(name, typeof(TimeSpan), TimeSpan.Zero, null, new HttpListenerTimeoutsElement.TimeSpanValidator(), ConfigurationPropertyOptions.None);
		}

		// Token: 0x17000744 RID: 1860
		// (get) Token: 0x06001D45 RID: 7493 RVA: 0x0008B526 File Offset: 0x00089726
		[ConfigurationProperty("entityBody", DefaultValue = 0, IsRequired = false)]
		public TimeSpan EntityBody
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.entityBody];
			}
		}

		// Token: 0x17000745 RID: 1861
		// (get) Token: 0x06001D46 RID: 7494 RVA: 0x0008B538 File Offset: 0x00089738
		[ConfigurationProperty("drainEntityBody", DefaultValue = 0, IsRequired = false)]
		public TimeSpan DrainEntityBody
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.drainEntityBody];
			}
		}

		// Token: 0x17000746 RID: 1862
		// (get) Token: 0x06001D47 RID: 7495 RVA: 0x0008B54A File Offset: 0x0008974A
		[ConfigurationProperty("requestQueue", DefaultValue = 0, IsRequired = false)]
		public TimeSpan RequestQueue
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.requestQueue];
			}
		}

		// Token: 0x17000747 RID: 1863
		// (get) Token: 0x06001D48 RID: 7496 RVA: 0x0008B55C File Offset: 0x0008975C
		[ConfigurationProperty("idleConnection", DefaultValue = 0, IsRequired = false)]
		public TimeSpan IdleConnection
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.idleConnection];
			}
		}

		// Token: 0x17000748 RID: 1864
		// (get) Token: 0x06001D49 RID: 7497 RVA: 0x0008B56E File Offset: 0x0008976E
		[ConfigurationProperty("headerWait", DefaultValue = 0, IsRequired = false)]
		public TimeSpan HeaderWait
		{
			get
			{
				return (TimeSpan)base[HttpListenerTimeoutsElement.headerWait];
			}
		}

		// Token: 0x17000749 RID: 1865
		// (get) Token: 0x06001D4A RID: 7498 RVA: 0x0008B580 File Offset: 0x00089780
		[ConfigurationProperty("minSendBytesPerSecond", DefaultValue = 0L, IsRequired = false)]
		public long MinSendBytesPerSecond
		{
			get
			{
				return (long)base[HttpListenerTimeoutsElement.minSendBytesPerSecond];
			}
		}

		// Token: 0x1700074A RID: 1866
		// (get) Token: 0x06001D4B RID: 7499 RVA: 0x0008B592 File Offset: 0x00089792
		protected override ConfigurationPropertyCollection Properties
		{
			get
			{
				return HttpListenerTimeoutsElement.properties;
			}
		}

		// Token: 0x06001D4C RID: 7500 RVA: 0x0008B59C File Offset: 0x0008979C
		internal long[] GetTimeouts()
		{
			return new long[]
			{
				Convert.ToInt64(this.EntityBody.TotalSeconds),
				Convert.ToInt64(this.DrainEntityBody.TotalSeconds),
				Convert.ToInt64(this.RequestQueue.TotalSeconds),
				Convert.ToInt64(this.IdleConnection.TotalSeconds),
				Convert.ToInt64(this.HeaderWait.TotalSeconds),
				this.MinSendBytesPerSecond
			};
		}

		// Token: 0x04001C1E RID: 7198
		private static ConfigurationPropertyCollection properties;

		// Token: 0x04001C1F RID: 7199
		private static readonly ConfigurationProperty entityBody = HttpListenerTimeoutsElement.CreateTimeSpanProperty("entityBody");

		// Token: 0x04001C20 RID: 7200
		private static readonly ConfigurationProperty drainEntityBody = HttpListenerTimeoutsElement.CreateTimeSpanProperty("drainEntityBody");

		// Token: 0x04001C21 RID: 7201
		private static readonly ConfigurationProperty requestQueue = HttpListenerTimeoutsElement.CreateTimeSpanProperty("requestQueue");

		// Token: 0x04001C22 RID: 7202
		private static readonly ConfigurationProperty idleConnection = HttpListenerTimeoutsElement.CreateTimeSpanProperty("idleConnection");

		// Token: 0x04001C23 RID: 7203
		private static readonly ConfigurationProperty headerWait = HttpListenerTimeoutsElement.CreateTimeSpanProperty("headerWait");

		// Token: 0x04001C24 RID: 7204
		private static readonly ConfigurationProperty minSendBytesPerSecond = new ConfigurationProperty("minSendBytesPerSecond", typeof(long), 0L, null, new HttpListenerTimeoutsElement.LongValidator(), ConfigurationPropertyOptions.None);

		// Token: 0x020007BE RID: 1982
		private class TimeSpanValidator : ConfigurationValidatorBase
		{
			// Token: 0x06004363 RID: 17251 RVA: 0x0011BE40 File Offset: 0x0011A040
			public override bool CanValidate(Type type)
			{
				return type == typeof(TimeSpan);
			}

			// Token: 0x06004364 RID: 17252 RVA: 0x0011BE54 File Offset: 0x0011A054
			public override void Validate(object value)
			{
				TimeSpan timeSpan = (TimeSpan)value;
				long num = Convert.ToInt64(timeSpan.TotalSeconds);
				if (num < 0L || num > 65535L)
				{
					throw new ArgumentOutOfRangeException("value", timeSpan, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[]
					{
						"0:0:0",
						"18:12:15"
					}));
				}
			}
		}

		// Token: 0x020007BF RID: 1983
		private class LongValidator : ConfigurationValidatorBase
		{
			// Token: 0x06004366 RID: 17254 RVA: 0x0011BEBC File Offset: 0x0011A0BC
			public override bool CanValidate(Type type)
			{
				return type == typeof(long);
			}

			// Token: 0x06004367 RID: 17255 RVA: 0x0011BED0 File Offset: 0x0011A0D0
			public override void Validate(object value)
			{
				long num = (long)value;
				if (num < 0L || num > (long)((ulong)-1))
				{
					throw new ArgumentOutOfRangeException("value", num, SR.GetString("ArgumentOutOfRange_Bounds_Lower_Upper", new object[]
					{
						0,
						uint.MaxValue
					}));
				}
			}
		}
	}
}
