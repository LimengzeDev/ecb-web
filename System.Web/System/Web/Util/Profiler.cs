using System;
using System.Collections;

namespace System.Web.Util
{
	// Token: 0x02000214 RID: 532
	internal class Profiler
	{
		// Token: 0x060019B6 RID: 6582 RVA: 0x000505FC File Offset: 0x0004E7FC
		internal Profiler()
		{
			this._requestsToProfile = 10;
			this._outputMode = TraceMode.SortByTime;
			this._localOnly = true;
			this._mostRecent = false;
			this._requests = new Queue(this._requestsToProfile);
		}

		// Token: 0x17000763 RID: 1891
		// (get) Token: 0x060019B7 RID: 6583 RVA: 0x00050632 File Offset: 0x0004E832
		// (set) Token: 0x060019B8 RID: 6584 RVA: 0x0005063A File Offset: 0x0004E83A
		internal bool IsEnabled
		{
			get
			{
				return this._isEnabled;
			}
			set
			{
				this._isEnabled = value;
				this._oldEnabled = value;
			}
		}

		// Token: 0x17000764 RID: 1892
		// (get) Token: 0x060019B9 RID: 6585 RVA: 0x0005064A File Offset: 0x0004E84A
		// (set) Token: 0x060019BA RID: 6586 RVA: 0x0005066F File Offset: 0x0004E86F
		internal bool PageOutput
		{
			get
			{
				return this._pageOutput && (!this._localOnly || HttpContext.Current.Request.IsLocal);
			}
			set
			{
				this._pageOutput = value;
			}
		}

		// Token: 0x17000765 RID: 1893
		// (get) Token: 0x060019BB RID: 6587 RVA: 0x00050678 File Offset: 0x0004E878
		// (set) Token: 0x060019BC RID: 6588 RVA: 0x00050680 File Offset: 0x0004E880
		internal TraceMode OutputMode
		{
			get
			{
				return this._outputMode;
			}
			set
			{
				this._outputMode = value;
			}
		}

		// Token: 0x17000766 RID: 1894
		// (get) Token: 0x060019BD RID: 6589 RVA: 0x00050689 File Offset: 0x0004E889
		// (set) Token: 0x060019BE RID: 6590 RVA: 0x00050691 File Offset: 0x0004E891
		internal bool LocalOnly
		{
			get
			{
				return this._localOnly;
			}
			set
			{
				this._localOnly = value;
			}
		}

		// Token: 0x17000767 RID: 1895
		// (get) Token: 0x060019BF RID: 6591 RVA: 0x0005069A File Offset: 0x0004E89A
		// (set) Token: 0x060019C0 RID: 6592 RVA: 0x000506A2 File Offset: 0x0004E8A2
		internal bool MostRecent
		{
			get
			{
				return this._mostRecent;
			}
			set
			{
				this._mostRecent = value;
			}
		}

		// Token: 0x17000768 RID: 1896
		// (get) Token: 0x060019C1 RID: 6593 RVA: 0x000506AB File Offset: 0x0004E8AB
		internal bool IsConfigEnabled
		{
			get
			{
				return this._oldEnabled;
			}
		}

		// Token: 0x17000769 RID: 1897
		// (get) Token: 0x060019C2 RID: 6594 RVA: 0x000506B3 File Offset: 0x0004E8B3
		// (set) Token: 0x060019C3 RID: 6595 RVA: 0x000506BB File Offset: 0x0004E8BB
		internal int RequestsToProfile
		{
			get
			{
				return this._requestsToProfile;
			}
			set
			{
				if (value > 10000)
				{
					value = 10000;
				}
				this._requestsToProfile = value;
			}
		}

		// Token: 0x1700076A RID: 1898
		// (get) Token: 0x060019C4 RID: 6596 RVA: 0x000506D3 File Offset: 0x0004E8D3
		internal int RequestsRemaining
		{
			get
			{
				return this._requestsToProfile - this._requests.Count;
			}
		}

		// Token: 0x060019C5 RID: 6597 RVA: 0x000506E7 File Offset: 0x0004E8E7
		internal void Reset()
		{
			this._requests = new Queue(this._requestsToProfile);
			if (this._requestsToProfile != 0)
			{
				this._isEnabled = this._oldEnabled;
				return;
			}
			this._isEnabled = false;
		}

		// Token: 0x060019C6 RID: 6598 RVA: 0x00050716 File Offset: 0x0004E916
		internal void StartRequest(HttpContext context)
		{
			context.Trace.VerifyStart();
		}

		// Token: 0x060019C7 RID: 6599 RVA: 0x00050724 File Offset: 0x0004E924
		internal void EndRequest(HttpContext context)
		{
			context.Trace.EndRequest();
			if (!this.IsEnabled)
			{
				return;
			}
			Queue requests = this._requests;
			lock (requests)
			{
				this._requests.Enqueue(context.Trace.GetData());
				if (this.MostRecent && this._requests.Count > this._requestsToProfile)
				{
					this._requests.Dequeue();
				}
			}
			if (!this.MostRecent && this._requests.Count >= this._requestsToProfile)
			{
				this.EndProfiling();
			}
		}

		// Token: 0x060019C8 RID: 6600 RVA: 0x000507D0 File Offset: 0x0004E9D0
		internal void EndProfiling()
		{
			this._isEnabled = false;
		}

		// Token: 0x060019C9 RID: 6601 RVA: 0x000507D9 File Offset: 0x0004E9D9
		internal IList GetData()
		{
			return this._requests.ToArray();
		}

		// Token: 0x040017E3 RID: 6115
		private int _requestsToProfile;

		// Token: 0x040017E4 RID: 6116
		private Queue _requests;

		// Token: 0x040017E5 RID: 6117
		private bool _pageOutput;

		// Token: 0x040017E6 RID: 6118
		private bool _isEnabled;

		// Token: 0x040017E7 RID: 6119
		private bool _oldEnabled;

		// Token: 0x040017E8 RID: 6120
		private bool _localOnly;

		// Token: 0x040017E9 RID: 6121
		private bool _mostRecent;

		// Token: 0x040017EA RID: 6122
		private TraceMode _outputMode;
	}
}
