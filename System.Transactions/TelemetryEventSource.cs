using System;
using System.Diagnostics.Tracing;
using System.Runtime.CompilerServices;

namespace System
{
	// Token: 0x02000002 RID: 2
	internal sealed class TelemetryEventSource : EventSource
	{
		// Token: 0x06000001 RID: 1 RVA: 0x00005910 File Offset: 0x00004D10
		internal TelemetryEventSource(string eventSourceName) : base(eventSourceName, EventSourceSettings.EtwSelfDescribingEventFormat, TelemetryEventSource.telemetryTraits)
		{
		}

		// Token: 0x06000002 RID: 2 RVA: 0x0000592C File Offset: 0x00004D2C
		internal static EventSourceOptions TelemetryOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)35184372088832L
			};
		}

		// Token: 0x06000003 RID: 3 RVA: 0x00005954 File Offset: 0x00004D54
		internal static EventSourceOptions MeasuresOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)70368744177664L
			};
		}

		// Token: 0x06000004 RID: 4 RVA: 0x0000597C File Offset: 0x00004D7C
		internal static EventSourceOptions CriticalDataOptions()
		{
			return new EventSourceOptions
			{
				Keywords = (EventKeywords)140737488355328L
			};
		}

		// Token: 0x06000005 RID: 5 RVA: 0x000059A4 File Offset: 0x00004DA4
		private void WriteUsageEvent([CallerMemberName] string memberName = "")
		{
			base.Write(memberName, TelemetryEventSource.MeasuresOptions());
		}

		// Token: 0x06000006 RID: 6 RVA: 0x000059C0 File Offset: 0x00004DC0
		internal TelemetryEventSource() : this("Microsoft.DOTNET.System.Transactions")
		{
		}

		// Token: 0x06000007 RID: 7 RVA: 0x000059D8 File Offset: 0x00004DD8
		internal void InternalTransaction()
		{
			this.WriteUsageEvent("InternalTransaction");
		}

		// Token: 0x04000001 RID: 1
		internal const EventKeywords Reserved44Keyword = (EventKeywords)17592186044416L;

		// Token: 0x04000002 RID: 2
		internal const EventKeywords TelemetryKeyword = (EventKeywords)35184372088832L;

		// Token: 0x04000003 RID: 3
		internal const EventKeywords MeasuresKeyword = (EventKeywords)70368744177664L;

		// Token: 0x04000004 RID: 4
		internal const EventKeywords CriticalDataKeyword = (EventKeywords)140737488355328L;

		// Token: 0x04000005 RID: 5
		internal const EventTags CoreData = (EventTags)524288;

		// Token: 0x04000006 RID: 6
		internal const EventTags InjectXToken = (EventTags)1048576;

		// Token: 0x04000007 RID: 7
		internal const EventTags RealtimeLatency = (EventTags)2097152;

		// Token: 0x04000008 RID: 8
		internal const EventTags NormalLatency = (EventTags)4194304;

		// Token: 0x04000009 RID: 9
		internal const EventTags CriticalPersistence = (EventTags)8388608;

		// Token: 0x0400000A RID: 10
		internal const EventTags NormalPersistence = (EventTags)16777216;

		// Token: 0x0400000B RID: 11
		internal const EventTags DropPii = (EventTags)33554432;

		// Token: 0x0400000C RID: 12
		internal const EventTags HashPii = (EventTags)67108864;

		// Token: 0x0400000D RID: 13
		internal const EventTags MarkPii = (EventTags)134217728;

		// Token: 0x0400000E RID: 14
		internal const EventFieldTags DropPiiField = (EventFieldTags)67108864;

		// Token: 0x0400000F RID: 15
		internal const EventFieldTags HashPiiField = (EventFieldTags)134217728;

		// Token: 0x04000010 RID: 16
		private static readonly string[] telemetryTraits = new string[]
		{
			"ETW_GROUP",
			"{4f50731a-89cf-4782-b3e0-dce8c90476ba}"
		};

		// Token: 0x04000011 RID: 17
		private const string TxProviderName = "Microsoft.DOTNET.System.Transactions";
	}
}
