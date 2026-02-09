using System;
using System.Web.Caching;

namespace System.Web.UI
{
	// Token: 0x020002FE RID: 766
	internal sealed class SqlDataSourceCache : DataSourceCache
	{
		// Token: 0x170009E4 RID: 2532
		// (get) Token: 0x0600235F RID: 9055 RVA: 0x00073684 File Offset: 0x00071884
		// (set) Token: 0x06002360 RID: 9056 RVA: 0x000736B1 File Offset: 0x000718B1
		public string SqlCacheDependency
		{
			get
			{
				object obj = base.ViewState["SqlCacheDependency"];
				if (obj != null)
				{
					return (string)obj;
				}
				return string.Empty;
			}
			set
			{
				base.ViewState["SqlCacheDependency"] = value;
			}
		}

		// Token: 0x06002361 RID: 9057 RVA: 0x000736C4 File Offset: 0x000718C4
		protected override void SaveDataToCacheInternal(string key, object data, CacheDependency dependency)
		{
			string sqlCacheDependency = this.SqlCacheDependency;
			if (sqlCacheDependency.Length > 0 && !string.Equals(sqlCacheDependency, "CommandNotification", StringComparison.OrdinalIgnoreCase))
			{
				CacheDependency cacheDependency = System.Web.Caching.SqlCacheDependency.CreateOutputCacheDependency(sqlCacheDependency);
				if (dependency != null)
				{
					AggregateCacheDependency aggregateCacheDependency = new AggregateCacheDependency();
					aggregateCacheDependency.Add(new CacheDependency[]
					{
						cacheDependency,
						dependency
					});
					dependency = aggregateCacheDependency;
				}
				else
				{
					dependency = cacheDependency;
				}
			}
			base.SaveDataToCacheInternal(key, data, dependency);
		}

		// Token: 0x04001CBB RID: 7355
		internal const string Sql9CacheDependencyDirective = "CommandNotification";
	}
}
