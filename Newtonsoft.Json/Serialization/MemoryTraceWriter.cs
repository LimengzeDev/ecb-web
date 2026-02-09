using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Text;

namespace Newtonsoft.Json.Serialization
{
	// Token: 0x02000034 RID: 52
	public class MemoryTraceWriter : ITraceWriter
	{
		// Token: 0x17000050 RID: 80
		// (get) Token: 0x060001CF RID: 463 RVA: 0x00007AB5 File Offset: 0x00005CB5
		// (set) Token: 0x060001D0 RID: 464 RVA: 0x00007ABD File Offset: 0x00005CBD
		public TraceLevel LevelFilter { get; set; }

		// Token: 0x060001D1 RID: 465 RVA: 0x00007AC6 File Offset: 0x00005CC6
		public MemoryTraceWriter()
		{
			this.LevelFilter = TraceLevel.Verbose;
			this._traceMessages = new Queue<string>();
		}

		// Token: 0x060001D2 RID: 466 RVA: 0x00007AE0 File Offset: 0x00005CE0
		public void Trace(TraceLevel level, string message, Exception ex)
		{
			string item = string.Concat(new string[]
			{
				DateTime.Now.ToString("yyyy'-'MM'-'dd'T'HH':'mm':'ss'.'fff", CultureInfo.InvariantCulture),
				" ",
				level.ToString("g"),
				" ",
				message
			});
			if (this._traceMessages.Count >= 1000)
			{
				this._traceMessages.Dequeue();
			}
			this._traceMessages.Enqueue(item);
		}

		// Token: 0x060001D3 RID: 467 RVA: 0x00007B66 File Offset: 0x00005D66
		public IEnumerable<string> GetTraceMessages()
		{
			return this._traceMessages;
		}

		// Token: 0x060001D4 RID: 468 RVA: 0x00007B70 File Offset: 0x00005D70
		public override string ToString()
		{
			StringBuilder stringBuilder = new StringBuilder();
			foreach (string value in this._traceMessages)
			{
				if (stringBuilder.Length > 0)
				{
					stringBuilder.AppendLine();
				}
				stringBuilder.Append(value);
			}
			return stringBuilder.ToString();
		}

		// Token: 0x040000C3 RID: 195
		private readonly Queue<string> _traceMessages;
	}
}
