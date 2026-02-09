using System;
using System.Collections;
using System.Collections.Generic;

namespace System.Net
{
	// Token: 0x020001DF RID: 479
	internal abstract class ProxyChain : IEnumerable<Uri>, IEnumerable, IDisposable
	{
		// Token: 0x060012B0 RID: 4784 RVA: 0x00063318 File Offset: 0x00061518
		protected ProxyChain(Uri destination)
		{
			this.m_Destination = destination;
		}

		// Token: 0x060012B1 RID: 4785 RVA: 0x00063334 File Offset: 0x00061534
		public IEnumerator<Uri> GetEnumerator()
		{
			ProxyChain.ProxyEnumerator proxyEnumerator = new ProxyChain.ProxyEnumerator(this);
			if (this.m_MainEnumerator == null)
			{
				this.m_MainEnumerator = proxyEnumerator;
			}
			return proxyEnumerator;
		}

		// Token: 0x060012B2 RID: 4786 RVA: 0x00063358 File Offset: 0x00061558
		IEnumerator IEnumerable.GetEnumerator()
		{
			return this.GetEnumerator();
		}

		// Token: 0x060012B3 RID: 4787 RVA: 0x00063360 File Offset: 0x00061560
		public virtual void Dispose()
		{
		}

		// Token: 0x1700040A RID: 1034
		// (get) Token: 0x060012B4 RID: 4788 RVA: 0x00063364 File Offset: 0x00061564
		internal IEnumerator<Uri> Enumerator
		{
			get
			{
				if (this.m_MainEnumerator != null)
				{
					return this.m_MainEnumerator;
				}
				return this.GetEnumerator();
			}
		}

		// Token: 0x1700040B RID: 1035
		// (get) Token: 0x060012B5 RID: 4789 RVA: 0x00063388 File Offset: 0x00061588
		internal Uri Destination
		{
			get
			{
				return this.m_Destination;
			}
		}

		// Token: 0x060012B6 RID: 4790 RVA: 0x00063390 File Offset: 0x00061590
		internal virtual void Abort()
		{
		}

		// Token: 0x060012B7 RID: 4791 RVA: 0x00063392 File Offset: 0x00061592
		internal bool HttpAbort(HttpWebRequest request, WebException webException)
		{
			this.Abort();
			return true;
		}

		// Token: 0x1700040C RID: 1036
		// (get) Token: 0x060012B8 RID: 4792 RVA: 0x0006339B File Offset: 0x0006159B
		internal HttpAbortDelegate HttpAbortDelegate
		{
			get
			{
				if (this.m_HttpAbortDelegate == null)
				{
					this.m_HttpAbortDelegate = new HttpAbortDelegate(this.HttpAbort);
				}
				return this.m_HttpAbortDelegate;
			}
		}

		// Token: 0x060012B9 RID: 4793
		protected abstract bool GetNextProxy(out Uri proxy);

		// Token: 0x040014FD RID: 5373
		private List<Uri> m_Cache = new List<Uri>();

		// Token: 0x040014FE RID: 5374
		private bool m_CacheComplete;

		// Token: 0x040014FF RID: 5375
		private ProxyChain.ProxyEnumerator m_MainEnumerator;

		// Token: 0x04001500 RID: 5376
		private Uri m_Destination;

		// Token: 0x04001501 RID: 5377
		private HttpAbortDelegate m_HttpAbortDelegate;

		// Token: 0x02000753 RID: 1875
		private class ProxyEnumerator : IEnumerator<Uri>, IDisposable, IEnumerator
		{
			// Token: 0x060041DF RID: 16863 RVA: 0x00111451 File Offset: 0x0010F651
			internal ProxyEnumerator(ProxyChain chain)
			{
				this.m_Chain = chain;
			}

			// Token: 0x17000F0C RID: 3852
			// (get) Token: 0x060041E0 RID: 16864 RVA: 0x00111467 File Offset: 0x0010F667
			public Uri Current
			{
				get
				{
					if (this.m_Finished || this.m_CurrentIndex < 0)
					{
						throw new InvalidOperationException(SR.GetString("InvalidOperation_EnumOpCantHappen"));
					}
					return this.m_Chain.m_Cache[this.m_CurrentIndex];
				}
			}

			// Token: 0x17000F0D RID: 3853
			// (get) Token: 0x060041E1 RID: 16865 RVA: 0x001114A0 File Offset: 0x0010F6A0
			object IEnumerator.Current
			{
				get
				{
					return this.Current;
				}
			}

			// Token: 0x060041E2 RID: 16866 RVA: 0x001114A8 File Offset: 0x0010F6A8
			public bool MoveNext()
			{
				if (this.m_Finished)
				{
					return false;
				}
				checked
				{
					this.m_CurrentIndex++;
					if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
					{
						return true;
					}
					if (this.m_Chain.m_CacheComplete)
					{
						this.m_Finished = true;
						return false;
					}
					List<Uri> cache = this.m_Chain.m_Cache;
					bool result;
					lock (cache)
					{
						if (this.m_Chain.m_Cache.Count > this.m_CurrentIndex)
						{
							result = true;
						}
						else if (this.m_Chain.m_CacheComplete)
						{
							this.m_Finished = true;
							result = false;
						}
						else
						{
							Uri uri;
							while (this.m_Chain.GetNextProxy(out uri))
							{
								if (uri == null)
								{
									if (this.m_TriedDirect)
									{
										continue;
									}
									this.m_TriedDirect = true;
								}
								this.m_Chain.m_Cache.Add(uri);
								return true;
							}
							this.m_Finished = true;
							this.m_Chain.m_CacheComplete = true;
							result = false;
						}
					}
					return result;
				}
			}

			// Token: 0x060041E3 RID: 16867 RVA: 0x001115B8 File Offset: 0x0010F7B8
			public void Reset()
			{
				this.m_Finished = false;
				this.m_CurrentIndex = -1;
			}

			// Token: 0x060041E4 RID: 16868 RVA: 0x001115C8 File Offset: 0x0010F7C8
			public void Dispose()
			{
			}

			// Token: 0x040031EC RID: 12780
			private ProxyChain m_Chain;

			// Token: 0x040031ED RID: 12781
			private bool m_Finished;

			// Token: 0x040031EE RID: 12782
			private int m_CurrentIndex = -1;

			// Token: 0x040031EF RID: 12783
			private bool m_TriedDirect;
		}
	}
}
