using System;
using System.Runtime.Remoting.Lifetime;
using System.Transactions.Configuration;

namespace System.Transactions
{
	// Token: 0x02000010 RID: 16
	internal class ContextKey : MarshalByRefObject
	{
		// Token: 0x06000044 RID: 68 RVA: 0x00007028 File Offset: 0x00006428
		public override object InitializeLifetimeService()
		{
			ILease lease = (ILease)base.InitializeLifetimeService();
			int contextKeyRemotingLeaseLifetimeInMinutes = AppSettings.ContextKeyRemotingLeaseLifetimeInMinutes;
			if (lease != null && lease.CurrentState == LeaseState.Initial && contextKeyRemotingLeaseLifetimeInMinutes > 0)
			{
				lease.InitialLeaseTime = TimeSpan.FromMinutes((double)contextKeyRemotingLeaseLifetimeInMinutes);
				lease.RenewOnCallTime = TimeSpan.FromMinutes((double)contextKeyRemotingLeaseLifetimeInMinutes);
			}
			return lease;
		}
	}
}
