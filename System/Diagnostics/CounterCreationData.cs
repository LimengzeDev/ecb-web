using System;
using System.ComponentModel;

namespace System.Diagnostics
{
	// Token: 0x020004BE RID: 1214
	[TypeConverter("System.Diagnostics.Design.CounterCreationDataConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[Serializable]
	public class CounterCreationData
	{
		// Token: 0x06002D5A RID: 11610 RVA: 0x000CC100 File Offset: 0x000CA300
		public CounterCreationData()
		{
		}

		// Token: 0x06002D5B RID: 11611 RVA: 0x000CC129 File Offset: 0x000CA329
		public CounterCreationData(string counterName, string counterHelp, PerformanceCounterType counterType)
		{
			this.CounterType = counterType;
			this.CounterName = counterName;
			this.CounterHelp = counterHelp;
		}

		// Token: 0x17000AEF RID: 2799
		// (get) Token: 0x06002D5C RID: 11612 RVA: 0x000CC167 File Offset: 0x000CA367
		// (set) Token: 0x06002D5D RID: 11613 RVA: 0x000CC16F File Offset: 0x000CA36F
		[DefaultValue(PerformanceCounterType.NumberOfItems32)]
		[MonitoringDescription("CounterType")]
		public PerformanceCounterType CounterType
		{
			get
			{
				return this.counterType;
			}
			set
			{
				if (!Enum.IsDefined(typeof(PerformanceCounterType), value))
				{
					throw new InvalidEnumArgumentException("value", (int)value, typeof(PerformanceCounterType));
				}
				this.counterType = value;
			}
		}

		// Token: 0x17000AF0 RID: 2800
		// (get) Token: 0x06002D5E RID: 11614 RVA: 0x000CC1A5 File Offset: 0x000CA3A5
		// (set) Token: 0x06002D5F RID: 11615 RVA: 0x000CC1AD File Offset: 0x000CA3AD
		[DefaultValue("")]
		[MonitoringDescription("CounterName")]
		[TypeConverter("System.Diagnostics.Design.StringValueConverter, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
		public string CounterName
		{
			get
			{
				return this.counterName;
			}
			set
			{
				PerformanceCounterCategory.CheckValidCounter(value);
				this.counterName = value;
			}
		}

		// Token: 0x17000AF1 RID: 2801
		// (get) Token: 0x06002D60 RID: 11616 RVA: 0x000CC1BC File Offset: 0x000CA3BC
		// (set) Token: 0x06002D61 RID: 11617 RVA: 0x000CC1C4 File Offset: 0x000CA3C4
		[DefaultValue("")]
		[MonitoringDescription("CounterHelp")]
		public string CounterHelp
		{
			get
			{
				return this.counterHelp;
			}
			set
			{
				PerformanceCounterCategory.CheckValidHelp(value);
				this.counterHelp = value;
			}
		}

		// Token: 0x04002705 RID: 9989
		private PerformanceCounterType counterType = PerformanceCounterType.NumberOfItems32;

		// Token: 0x04002706 RID: 9990
		private string counterName = string.Empty;

		// Token: 0x04002707 RID: 9991
		private string counterHelp = string.Empty;
	}
}
