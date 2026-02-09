using System;

namespace System.Diagnostics
{
	// Token: 0x020004A1 RID: 1185
	public class SourceFilter : TraceFilter
	{
		// Token: 0x06002BF1 RID: 11249 RVA: 0x000C6735 File Offset: 0x000C4935
		public SourceFilter(string source)
		{
			this.Source = source;
		}

		// Token: 0x06002BF2 RID: 11250 RVA: 0x000C6744 File Offset: 0x000C4944
		public override bool ShouldTrace(TraceEventCache cache, string source, TraceEventType eventType, int id, string formatOrMessage, object[] args, object data1, object[] data)
		{
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return string.Equals(this.src, source);
		}

		// Token: 0x17000AA0 RID: 2720
		// (get) Token: 0x06002BF3 RID: 11251 RVA: 0x000C6760 File Offset: 0x000C4960
		// (set) Token: 0x06002BF4 RID: 11252 RVA: 0x000C6768 File Offset: 0x000C4968
		public string Source
		{
			get
			{
				return this.src;
			}
			set
			{
				if (value == null)
				{
					throw new ArgumentNullException("source");
				}
				this.src = value;
			}
		}

		// Token: 0x04002686 RID: 9862
		private string src;
	}
}
