using System;
using System.Collections.Generic;
using System.Linq;
using System.Web.Http.Properties;

namespace System.Web.Http.Controllers
{
	// Token: 0x0200009C RID: 156
	public abstract class ServicesContainer : IDisposable
	{
		// Token: 0x06000368 RID: 872
		public abstract object GetService(Type serviceType);

		// Token: 0x06000369 RID: 873
		public abstract IEnumerable<object> GetServices(Type serviceType);

		// Token: 0x0600036A RID: 874
		protected abstract List<object> GetServiceInstances(Type serviceType);

		// Token: 0x0600036B RID: 875 RVA: 0x0000DC7D File Offset: 0x0000BE7D
		protected virtual void ResetCache(Type serviceType)
		{
		}

		// Token: 0x0600036C RID: 876
		public abstract bool IsSingleService(Type serviceType);

		// Token: 0x0600036D RID: 877 RVA: 0x0000DC7F File Offset: 0x0000BE7F
		public void Add(Type serviceType, object service)
		{
			this.Insert(serviceType, int.MaxValue, service);
		}

		// Token: 0x0600036E RID: 878 RVA: 0x0000DC8E File Offset: 0x0000BE8E
		public void AddRange(Type serviceType, IEnumerable<object> services)
		{
			this.InsertRange(serviceType, int.MaxValue, services);
		}

		// Token: 0x0600036F RID: 879 RVA: 0x0000DC9D File Offset: 0x0000BE9D
		public virtual void Clear(Type serviceType)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (this.IsSingleService(serviceType))
			{
				this.ClearSingle(serviceType);
			}
			else
			{
				this.ClearMultiple(serviceType);
			}
			this.ResetCache(serviceType);
		}

		// Token: 0x06000370 RID: 880
		protected abstract void ClearSingle(Type serviceType);

		// Token: 0x06000371 RID: 881 RVA: 0x0000DCD4 File Offset: 0x0000BED4
		protected virtual void ClearMultiple(Type serviceType)
		{
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.Clear();
		}

		// Token: 0x06000372 RID: 882 RVA: 0x0000DCF0 File Offset: 0x0000BEF0
		public int FindIndex(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			return serviceInstances.FindIndex(match);
		}

		// Token: 0x06000373 RID: 883 RVA: 0x0000DD30 File Offset: 0x0000BF30
		public void Insert(Type serviceType, int index, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			if (!serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.Insert(index, service);
			this.ResetCache(serviceType);
		}

		// Token: 0x06000374 RID: 884 RVA: 0x0000DDEC File Offset: 0x0000BFEC
		public void InsertRange(Type serviceType, int index, IEnumerable<object> services)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			object[] array = (from svc in services
			where svc != null
			select svc).ToArray<object>();
			object obj = array.FirstOrDefault((object svc) => !serviceType.IsAssignableFrom(svc.GetType()));
			if (obj != null)
			{
				throw Error.Argument("services", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					obj.GetType().Name,
					serviceType.Name
				});
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			if (index == 2147483647)
			{
				index = serviceInstances.Count;
			}
			serviceInstances.InsertRange(index, array);
			this.ResetCache(serviceType);
		}

		// Token: 0x06000375 RID: 885 RVA: 0x0000DED8 File Offset: 0x0000C0D8
		public bool Remove(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service == null)
			{
				throw Error.ArgumentNull("service");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			bool result = serviceInstances.Remove(service);
			this.ResetCache(serviceType);
			return result;
		}

		// Token: 0x06000376 RID: 886 RVA: 0x0000DF20 File Offset: 0x0000C120
		public int RemoveAll(Type serviceType, Predicate<object> match)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (match == null)
			{
				throw Error.ArgumentNull("match");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			int result = serviceInstances.RemoveAll(match);
			this.ResetCache(serviceType);
			return result;
		}

		// Token: 0x06000377 RID: 887 RVA: 0x0000DF68 File Offset: 0x0000C168
		public void RemoveAt(Type serviceType, int index)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			List<object> serviceInstances = this.GetServiceInstances(serviceType);
			serviceInstances.RemoveAt(index);
			this.ResetCache(serviceType);
		}

		// Token: 0x06000378 RID: 888 RVA: 0x0000DFA0 File Offset: 0x0000C1A0
		public void Replace(Type serviceType, object service)
		{
			if (serviceType == null)
			{
				throw Error.ArgumentNull("serviceType");
			}
			if (service != null && !serviceType.IsAssignableFrom(service.GetType()))
			{
				throw Error.Argument("service", SRResources.Common_TypeMustDriveFromType, new object[]
				{
					service.GetType().Name,
					serviceType.Name
				});
			}
			if (this.IsSingleService(serviceType))
			{
				this.ReplaceSingle(serviceType, service);
			}
			else
			{
				this.ReplaceMultiple(serviceType, service);
			}
			this.ResetCache(serviceType);
		}

		// Token: 0x06000379 RID: 889
		protected abstract void ReplaceSingle(Type serviceType, object service);

		// Token: 0x0600037A RID: 890 RVA: 0x0000E026 File Offset: 0x0000C226
		protected virtual void ReplaceMultiple(Type serviceType, object service)
		{
			this.RemoveAll(serviceType, (object _) => true);
			this.Insert(serviceType, 0, service);
		}

		// Token: 0x0600037B RID: 891 RVA: 0x0000E059 File Offset: 0x0000C259
		public void ReplaceRange(Type serviceType, IEnumerable<object> services)
		{
			if (services == null)
			{
				throw Error.ArgumentNull("services");
			}
			this.RemoveAll(serviceType, (object _) => true);
			this.InsertRange(serviceType, 0, services);
		}

		// Token: 0x0600037C RID: 892 RVA: 0x0000E097 File Offset: 0x0000C297
		public virtual void Dispose()
		{
		}
	}
}
