using System;
using System.Collections;
using System.Collections.Specialized;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Text;

namespace System.Diagnostics
{
	// Token: 0x020004B1 RID: 1201
	[HostProtection(SecurityAction.LinkDemand, Synchronization = true)]
	public abstract class TraceListener : MarshalByRefObject, IDisposable
	{
		// Token: 0x06002CAA RID: 11434 RVA: 0x000C8F70 File Offset: 0x000C7170
		protected TraceListener()
		{
		}

		// Token: 0x06002CAB RID: 11435 RVA: 0x000C8F86 File Offset: 0x000C7186
		protected TraceListener(string name)
		{
			this.listenerName = name;
		}

		// Token: 0x17000ACC RID: 2764
		// (get) Token: 0x06002CAC RID: 11436 RVA: 0x000C8FA3 File Offset: 0x000C71A3
		public StringDictionary Attributes
		{
			get
			{
				if (this.attributes == null)
				{
					this.attributes = new StringDictionary();
				}
				return this.attributes;
			}
		}

		// Token: 0x17000ACD RID: 2765
		// (get) Token: 0x06002CAD RID: 11437 RVA: 0x000C8FBE File Offset: 0x000C71BE
		// (set) Token: 0x06002CAE RID: 11438 RVA: 0x000C8FD4 File Offset: 0x000C71D4
		public virtual string Name
		{
			get
			{
				if (this.listenerName != null)
				{
					return this.listenerName;
				}
				return "";
			}
			set
			{
				this.listenerName = value;
			}
		}

		// Token: 0x17000ACE RID: 2766
		// (get) Token: 0x06002CAF RID: 11439 RVA: 0x000C8FDD File Offset: 0x000C71DD
		public virtual bool IsThreadSafe
		{
			get
			{
				return false;
			}
		}

		// Token: 0x06002CB0 RID: 11440 RVA: 0x000C8FE0 File Offset: 0x000C71E0
		public void Dispose()
		{
			this.Dispose(true);
			GC.SuppressFinalize(this);
		}

		// Token: 0x06002CB1 RID: 11441 RVA: 0x000C8FEF File Offset: 0x000C71EF
		protected virtual void Dispose(bool disposing)
		{
		}

		// Token: 0x06002CB2 RID: 11442 RVA: 0x000C8FF1 File Offset: 0x000C71F1
		public virtual void Close()
		{
		}

		// Token: 0x06002CB3 RID: 11443 RVA: 0x000C8FF3 File Offset: 0x000C71F3
		public virtual void Flush()
		{
		}

		// Token: 0x17000ACF RID: 2767
		// (get) Token: 0x06002CB4 RID: 11444 RVA: 0x000C8FF5 File Offset: 0x000C71F5
		// (set) Token: 0x06002CB5 RID: 11445 RVA: 0x000C8FFD File Offset: 0x000C71FD
		public int IndentLevel
		{
			get
			{
				return this.indentLevel;
			}
			set
			{
				this.indentLevel = ((value < 0) ? 0 : value);
			}
		}

		// Token: 0x17000AD0 RID: 2768
		// (get) Token: 0x06002CB6 RID: 11446 RVA: 0x000C900D File Offset: 0x000C720D
		// (set) Token: 0x06002CB7 RID: 11447 RVA: 0x000C9015 File Offset: 0x000C7215
		public int IndentSize
		{
			get
			{
				return this.indentSize;
			}
			set
			{
				if (value < 0)
				{
					throw new ArgumentOutOfRangeException("IndentSize", value, SR.GetString("TraceListenerIndentSize"));
				}
				this.indentSize = value;
			}
		}

		// Token: 0x17000AD1 RID: 2769
		// (get) Token: 0x06002CB8 RID: 11448 RVA: 0x000C903D File Offset: 0x000C723D
		// (set) Token: 0x06002CB9 RID: 11449 RVA: 0x000C9045 File Offset: 0x000C7245
		[ComVisible(false)]
		public TraceFilter Filter
		{
			get
			{
				return this.filter;
			}
			set
			{
				this.filter = value;
			}
		}

		// Token: 0x17000AD2 RID: 2770
		// (get) Token: 0x06002CBA RID: 11450 RVA: 0x000C904E File Offset: 0x000C724E
		// (set) Token: 0x06002CBB RID: 11451 RVA: 0x000C9056 File Offset: 0x000C7256
		protected bool NeedIndent
		{
			get
			{
				return this.needIndent;
			}
			set
			{
				this.needIndent = value;
			}
		}

		// Token: 0x17000AD3 RID: 2771
		// (get) Token: 0x06002CBC RID: 11452 RVA: 0x000C905F File Offset: 0x000C725F
		// (set) Token: 0x06002CBD RID: 11453 RVA: 0x000C9067 File Offset: 0x000C7267
		[ComVisible(false)]
		public TraceOptions TraceOutputOptions
		{
			get
			{
				return this.traceOptions;
			}
			set
			{
				if (value >> 6 != TraceOptions.None)
				{
					throw new ArgumentOutOfRangeException("value");
				}
				this.traceOptions = value;
			}
		}

		// Token: 0x06002CBE RID: 11454 RVA: 0x000C9080 File Offset: 0x000C7280
		internal void SetAttributes(Hashtable attribs)
		{
			TraceUtils.VerifyAttributes(attribs, this.GetSupportedAttributes(), this);
			this.attributes = new StringDictionary();
			this.attributes.ReplaceHashtable(attribs);
		}

		// Token: 0x06002CBF RID: 11455 RVA: 0x000C90A6 File Offset: 0x000C72A6
		public virtual void Fail(string message)
		{
			this.Fail(message, null);
		}

		// Token: 0x06002CC0 RID: 11456 RVA: 0x000C90B0 File Offset: 0x000C72B0
		public virtual void Fail(string message, string detailMessage)
		{
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append(SR.GetString("TraceListenerFail"));
			stringBuilder.Append(" ");
			stringBuilder.Append(message);
			if (detailMessage != null)
			{
				stringBuilder.Append(" ");
				stringBuilder.Append(detailMessage);
			}
			this.WriteLine(stringBuilder.ToString());
		}

		// Token: 0x06002CC1 RID: 11457 RVA: 0x000C910B File Offset: 0x000C730B
		protected internal virtual string[] GetSupportedAttributes()
		{
			return null;
		}

		// Token: 0x06002CC2 RID: 11458
		public abstract void Write(string message);

		// Token: 0x06002CC3 RID: 11459 RVA: 0x000C910E File Offset: 0x000C730E
		public virtual void Write(object o)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, null, null, o))
			{
				return;
			}
			if (o == null)
			{
				return;
			}
			this.Write(o.ToString());
		}

		// Token: 0x06002CC4 RID: 11460 RVA: 0x000C9144 File Offset: 0x000C7344
		public virtual void Write(string message, string category)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, message))
			{
				return;
			}
			if (category == null)
			{
				this.Write(message);
				return;
			}
			this.Write(category + ": " + ((message == null) ? string.Empty : message));
		}

		// Token: 0x06002CC5 RID: 11461 RVA: 0x000C9198 File Offset: 0x000C7398
		public virtual void Write(object o, string category)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, category, null, o))
			{
				return;
			}
			if (category == null)
			{
				this.Write(o);
				return;
			}
			this.Write((o == null) ? "" : o.ToString(), category);
		}

		// Token: 0x06002CC6 RID: 11462 RVA: 0x000C91EC File Offset: 0x000C73EC
		protected virtual void WriteIndent()
		{
			this.NeedIndent = false;
			for (int i = 0; i < this.indentLevel; i++)
			{
				if (this.indentSize == 4)
				{
					this.Write("    ");
				}
				else
				{
					for (int j = 0; j < this.indentSize; j++)
					{
						this.Write(" ");
					}
				}
			}
		}

		// Token: 0x06002CC7 RID: 11463
		public abstract void WriteLine(string message);

		// Token: 0x06002CC8 RID: 11464 RVA: 0x000C9243 File Offset: 0x000C7443
		public virtual void WriteLine(object o)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, null, null, o))
			{
				return;
			}
			this.WriteLine((o == null) ? "" : o.ToString());
		}

		// Token: 0x06002CC9 RID: 11465 RVA: 0x000C9280 File Offset: 0x000C7480
		public virtual void WriteLine(string message, string category)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, message))
			{
				return;
			}
			if (category == null)
			{
				this.WriteLine(message);
				return;
			}
			this.WriteLine(category + ": " + ((message == null) ? string.Empty : message));
		}

		// Token: 0x06002CCA RID: 11466 RVA: 0x000C92D4 File Offset: 0x000C74D4
		public virtual void WriteLine(object o, string category)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(null, "", TraceEventType.Verbose, 0, category, null, o))
			{
				return;
			}
			this.WriteLine((o == null) ? "" : o.ToString(), category);
		}

		// Token: 0x06002CCB RID: 11467 RVA: 0x000C9310 File Offset: 0x000C7510
		[ComVisible(false)]
		public virtual void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, object data)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, data))
			{
				return;
			}
			this.WriteHeader(source, eventType, id);
			string message = string.Empty;
			if (data != null)
			{
				message = data.ToString();
			}
			this.WriteLine(message);
			this.WriteFooter(eventCache);
		}

		// Token: 0x06002CCC RID: 11468 RVA: 0x000C9368 File Offset: 0x000C7568
		[ComVisible(false)]
		public virtual void TraceData(TraceEventCache eventCache, string source, TraceEventType eventType, int id, params object[] data)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(eventCache, source, eventType, id, null, null, null, data))
			{
				return;
			}
			this.WriteHeader(source, eventType, id);
			StringBuilder stringBuilder = new StringBuilder();
			if (data != null)
			{
				for (int i = 0; i < data.Length; i++)
				{
					if (i != 0)
					{
						stringBuilder.Append(", ");
					}
					if (data[i] != null)
					{
						stringBuilder.Append(data[i].ToString());
					}
				}
			}
			this.WriteLine(stringBuilder.ToString());
			this.WriteFooter(eventCache);
		}

		// Token: 0x06002CCD RID: 11469 RVA: 0x000C93F0 File Offset: 0x000C75F0
		[ComVisible(false)]
		public virtual void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id)
		{
			this.TraceEvent(eventCache, source, eventType, id, string.Empty);
		}

		// Token: 0x06002CCE RID: 11470 RVA: 0x000C9402 File Offset: 0x000C7602
		[ComVisible(false)]
		public virtual void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string message)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(eventCache, source, eventType, id, message))
			{
				return;
			}
			this.WriteHeader(source, eventType, id);
			this.WriteLine(message);
			this.WriteFooter(eventCache);
		}

		// Token: 0x06002CCF RID: 11471 RVA: 0x000C943C File Offset: 0x000C763C
		[ComVisible(false)]
		public virtual void TraceEvent(TraceEventCache eventCache, string source, TraceEventType eventType, int id, string format, params object[] args)
		{
			if (this.Filter != null && !this.Filter.ShouldTrace(eventCache, source, eventType, id, format, args))
			{
				return;
			}
			this.WriteHeader(source, eventType, id);
			if (args != null)
			{
				this.WriteLine(string.Format(CultureInfo.InvariantCulture, format, args));
			}
			else
			{
				this.WriteLine(format);
			}
			this.WriteFooter(eventCache);
		}

		// Token: 0x06002CD0 RID: 11472 RVA: 0x000C949B File Offset: 0x000C769B
		[ComVisible(false)]
		public virtual void TraceTransfer(TraceEventCache eventCache, string source, int id, string message, Guid relatedActivityId)
		{
			this.TraceEvent(eventCache, source, TraceEventType.Transfer, id, message + ", relatedActivityId=" + relatedActivityId.ToString());
		}

		// Token: 0x06002CD1 RID: 11473 RVA: 0x000C94C4 File Offset: 0x000C76C4
		private void WriteHeader(string source, TraceEventType eventType, int id)
		{
			this.Write(string.Format(CultureInfo.InvariantCulture, "{0} {1}: {2} : ", new object[]
			{
				source,
				eventType.ToString(),
				id.ToString(CultureInfo.InvariantCulture)
			}));
		}

		// Token: 0x06002CD2 RID: 11474 RVA: 0x000C9504 File Offset: 0x000C7704
		private void WriteFooter(TraceEventCache eventCache)
		{
			if (eventCache == null)
			{
				return;
			}
			this.indentLevel++;
			if (this.IsEnabled(TraceOptions.ProcessId))
			{
				this.WriteLine("ProcessId=" + eventCache.ProcessId);
			}
			if (this.IsEnabled(TraceOptions.LogicalOperationStack))
			{
				this.Write("LogicalOperationStack=");
				Stack logicalOperationStack = eventCache.LogicalOperationStack;
				bool flag = true;
				foreach (object obj in logicalOperationStack)
				{
					if (!flag)
					{
						this.Write(", ");
					}
					else
					{
						flag = false;
					}
					this.Write(obj.ToString());
				}
				this.WriteLine(string.Empty);
			}
			if (this.IsEnabled(TraceOptions.ThreadId))
			{
				this.WriteLine("ThreadId=" + eventCache.ThreadId);
			}
			if (this.IsEnabled(TraceOptions.DateTime))
			{
				this.WriteLine("DateTime=" + eventCache.DateTime.ToString("o", CultureInfo.InvariantCulture));
			}
			if (this.IsEnabled(TraceOptions.Timestamp))
			{
				this.WriteLine("Timestamp=" + eventCache.Timestamp);
			}
			if (this.IsEnabled(TraceOptions.Callstack))
			{
				this.WriteLine("Callstack=" + eventCache.Callstack);
			}
			this.indentLevel--;
		}

		// Token: 0x06002CD3 RID: 11475 RVA: 0x000C9670 File Offset: 0x000C7870
		internal bool IsEnabled(TraceOptions opts)
		{
			return (opts & this.TraceOutputOptions) > TraceOptions.None;
		}

		// Token: 0x040026CD RID: 9933
		private int indentLevel;

		// Token: 0x040026CE RID: 9934
		private int indentSize = 4;

		// Token: 0x040026CF RID: 9935
		private TraceOptions traceOptions;

		// Token: 0x040026D0 RID: 9936
		private bool needIndent = true;

		// Token: 0x040026D1 RID: 9937
		private string listenerName;

		// Token: 0x040026D2 RID: 9938
		private TraceFilter filter;

		// Token: 0x040026D3 RID: 9939
		private StringDictionary attributes;

		// Token: 0x040026D4 RID: 9940
		internal string initializeData;
	}
}
