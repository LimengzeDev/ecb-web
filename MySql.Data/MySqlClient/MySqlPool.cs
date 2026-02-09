using System;
using System.Collections.Generic;
using System.Threading;

namespace MySql.Data.MySqlClient
{
	// Token: 0x02000059 RID: 89
	internal sealed class MySqlPool
	{
		// Token: 0x060004E6 RID: 1254 RVA: 0x0001EC08 File Offset: 0x0001DC08
		public MySqlPool(MySqlConnectionStringBuilder settings)
		{
			this.minSize = settings.MinimumPoolSize;
			this.maxSize = settings.MaximumPoolSize;
			if (this.minSize > this.maxSize)
			{
				this.minSize = this.maxSize;
			}
			this.settings = settings;
			this.inUsePool = new List<Driver>((int)this.maxSize);
			this.idlePool = new Queue<Driver>((int)this.maxSize);
			int num = 0;
			while ((long)num < (long)((ulong)this.minSize))
			{
				this.CreateNewPooledConnection();
				num++;
			}
			this.procedureCache = new ProcedureCache((int)settings.ProcedureCacheSize);
			this.poolGate = new Semaphore((int)this.maxSize, (int)this.maxSize);
			this.lockObject = new object();
		}

		// Token: 0x17000175 RID: 373
		// (get) Token: 0x060004E7 RID: 1255 RVA: 0x0001ECC2 File Offset: 0x0001DCC2
		// (set) Token: 0x060004E8 RID: 1256 RVA: 0x0001ECCA File Offset: 0x0001DCCA
		public MySqlConnectionStringBuilder Settings
		{
			get
			{
				return this.settings;
			}
			set
			{
				this.settings = value;
			}
		}

		// Token: 0x17000176 RID: 374
		// (get) Token: 0x060004E9 RID: 1257 RVA: 0x0001ECD3 File Offset: 0x0001DCD3
		public ProcedureCache ProcedureCache
		{
			get
			{
				return this.procedureCache;
			}
		}

		// Token: 0x17000177 RID: 375
		// (get) Token: 0x060004EA RID: 1258 RVA: 0x0001ECDB File Offset: 0x0001DCDB
		private bool HasIdleConnections
		{
			get
			{
				return this.idlePool.Count > 0;
			}
		}

		// Token: 0x060004EB RID: 1259 RVA: 0x0001ECEC File Offset: 0x0001DCEC
		private Driver CheckoutConnection()
		{
			Driver driver = this.idlePool.Dequeue();
			if (!driver.Ping())
			{
				driver.Close();
				return null;
			}
			if (this.settings.ConnectionReset)
			{
				driver.Reset();
			}
			this.inUsePool.Add(driver);
			return driver;
		}

		// Token: 0x060004EC RID: 1260 RVA: 0x0001ED38 File Offset: 0x0001DD38
		private Driver GetPooledConnection()
		{
			Driver driver;
			do
			{
				if (!this.HasIdleConnections)
				{
					this.CreateNewPooledConnection();
				}
				driver = this.CheckoutConnection();
			}
			while (driver == null);
			return driver;
		}

		// Token: 0x060004ED RID: 1261 RVA: 0x0001ED60 File Offset: 0x0001DD60
		private void CreateNewPooledConnection()
		{
			Driver item = Driver.Create(this.settings);
			this.idlePool.Enqueue(item);
		}

		// Token: 0x060004EE RID: 1262 RVA: 0x0001ED88 File Offset: 0x0001DD88
		public void ReleaseConnection(Driver driver)
		{
			lock (this.lockObject)
			{
				if (this.inUsePool.Contains(driver))
				{
					this.inUsePool.Remove(driver);
				}
				if (driver.IsTooOld())
				{
					driver.Close();
				}
				else
				{
					this.idlePool.Enqueue(driver);
				}
				this.poolGate.Release();
			}
		}

		// Token: 0x060004EF RID: 1263 RVA: 0x0001EE00 File Offset: 0x0001DE00
		public void RemoveConnection(Driver driver)
		{
			lock (this.lockObject)
			{
				if (this.inUsePool.Contains(driver))
				{
					this.inUsePool.Remove(driver);
					this.poolGate.Release();
				}
			}
		}

		// Token: 0x060004F0 RID: 1264 RVA: 0x0001EE5C File Offset: 0x0001DE5C
		public Driver GetConnection()
		{
			int millisecondsTimeout = (int)(this.settings.ConnectionTimeout * 1000U);
			if (!this.poolGate.WaitOne(millisecondsTimeout, false))
			{
				throw new MySqlException(Resources.TimeoutGettingConnection);
			}
			Driver result;
			lock (this.lockObject)
			{
				try
				{
					Driver pooledConnection = this.GetPooledConnection();
					result = pooledConnection;
				}
				catch (Exception ex)
				{
					if (this.settings.Logging)
					{
						Logger.LogException(ex);
					}
					this.poolGate.Release();
					throw;
				}
			}
			return result;
		}

		// Token: 0x04000344 RID: 836
		private List<Driver> inUsePool;

		// Token: 0x04000345 RID: 837
		private Queue<Driver> idlePool;

		// Token: 0x04000346 RID: 838
		private MySqlConnectionStringBuilder settings;

		// Token: 0x04000347 RID: 839
		private uint minSize;

		// Token: 0x04000348 RID: 840
		private uint maxSize;

		// Token: 0x04000349 RID: 841
		private ProcedureCache procedureCache;

		// Token: 0x0400034A RID: 842
		private object lockObject;

		// Token: 0x0400034B RID: 843
		private Semaphore poolGate;
	}
}
