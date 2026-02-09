using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005FD RID: 1533
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	public class ServiceContainer : IServiceContainer, IServiceProvider, IDisposable
	{
		// Token: 0x0600386B RID: 14443 RVA: 0x000F0651 File Offset: 0x000EE851
		public ServiceContainer()
		{
		}

		// Token: 0x0600386C RID: 14444 RVA: 0x000F0659 File Offset: 0x000EE859
		public ServiceContainer(IServiceProvider parentProvider)
		{
			this.parentProvider = parentProvider;
		}

		// Token: 0x17000D7C RID: 3452
		// (get) Token: 0x0600386D RID: 14445 RVA: 0x000F0668 File Offset: 0x000EE868
		private IServiceContainer Container
		{
			get
			{
				IServiceContainer result = null;
				if (this.parentProvider != null)
				{
					result = (IServiceContainer)this.parentProvider.GetService(typeof(IServiceContainer));
				}
				return result;
			}
		}

		// Token: 0x17000D7D RID: 3453
		// (get) Token: 0x0600386E RID: 14446 RVA: 0x000F069B File Offset: 0x000EE89B
		protected virtual Type[] DefaultServices
		{
			get
			{
				return ServiceContainer._defaultServices;
			}
		}

		// Token: 0x17000D7E RID: 3454
		// (get) Token: 0x0600386F RID: 14447 RVA: 0x000F06A2 File Offset: 0x000EE8A2
		private ServiceContainer.ServiceCollection<object> Services
		{
			get
			{
				if (this.services == null)
				{
					this.services = new ServiceContainer.ServiceCollection<object>();
				}
				return this.services;
			}
		}

		// Token: 0x06003870 RID: 14448 RVA: 0x000F06BD File Offset: 0x000EE8BD
		public void AddService(Type serviceType, object serviceInstance)
		{
			this.AddService(serviceType, serviceInstance, false);
		}

		// Token: 0x06003871 RID: 14449 RVA: 0x000F06C8 File Offset: 0x000EE8C8
		public virtual void AddService(Type serviceType, object serviceInstance, bool promote)
		{
			if (promote)
			{
				IServiceContainer container = this.Container;
				if (container != null)
				{
					container.AddService(serviceType, serviceInstance, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (serviceInstance == null)
			{
				throw new ArgumentNullException("serviceInstance");
			}
			if (!(serviceInstance is ServiceCreatorCallback) && !serviceInstance.GetType().IsCOMObject && !serviceType.IsAssignableFrom(serviceInstance.GetType()))
			{
				throw new ArgumentException(SR.GetString("ErrorInvalidServiceInstance", new object[]
				{
					serviceType.FullName
				}));
			}
			if (this.Services.ContainsKey(serviceType))
			{
				throw new ArgumentException(SR.GetString("ErrorServiceExists", new object[]
				{
					serviceType.FullName
				}), "serviceType");
			}
			this.Services[serviceType] = serviceInstance;
		}

		// Token: 0x06003872 RID: 14450 RVA: 0x000F078F File Offset: 0x000EE98F
		public void AddService(Type serviceType, ServiceCreatorCallback callback)
		{
			this.AddService(serviceType, callback, false);
		}

		// Token: 0x06003873 RID: 14451 RVA: 0x000F079C File Offset: 0x000EE99C
		public virtual void AddService(Type serviceType, ServiceCreatorCallback callback, bool promote)
		{
			if (promote)
			{
				IServiceContainer container = this.Container;
				if (container != null)
				{
					container.AddService(serviceType, callback, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			if (callback == null)
			{
				throw new ArgumentNullException("callback");
			}
			if (this.Services.ContainsKey(serviceType))
			{
				throw new ArgumentException(SR.GetString("ErrorServiceExists", new object[]
				{
					serviceType.FullName
				}), "serviceType");
			}
			this.Services[serviceType] = callback;
		}

		// Token: 0x06003874 RID: 14452 RVA: 0x000F0821 File Offset: 0x000EEA21
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x06003875 RID: 14453 RVA: 0x000F082C File Offset: 0x000EEA2C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				ServiceContainer.ServiceCollection<object> serviceCollection = this.services;
				this.services = null;
				if (serviceCollection != null)
				{
					foreach (object obj in serviceCollection.Values)
					{
						if (obj is IDisposable)
						{
							((IDisposable)obj).Dispose();
						}
					}
				}
			}
		}

		// Token: 0x06003876 RID: 14454 RVA: 0x000F08A0 File Offset: 0x000EEAA0
		public virtual object GetService(Type serviceType)
		{
			object obj = null;
			Type[] defaultServices = this.DefaultServices;
			for (int i = 0; i < defaultServices.Length; i++)
			{
				if (serviceType.IsEquivalentTo(defaultServices[i]))
				{
					obj = this;
					break;
				}
			}
			if (obj == null)
			{
				this.Services.TryGetValue(serviceType, out obj);
			}
			if (obj is ServiceCreatorCallback)
			{
				obj = ((ServiceCreatorCallback)obj)(this, serviceType);
				if (obj != null && !obj.GetType().IsCOMObject && !serviceType.IsAssignableFrom(obj.GetType()))
				{
					obj = null;
				}
				this.Services[serviceType] = obj;
			}
			if (obj == null && this.parentProvider != null)
			{
				obj = this.parentProvider.GetService(serviceType);
			}
			return obj;
		}

		// Token: 0x06003877 RID: 14455 RVA: 0x000F0941 File Offset: 0x000EEB41
		public void RemoveService(Type serviceType)
		{
			this.RemoveService(serviceType, false);
		}

		// Token: 0x06003878 RID: 14456 RVA: 0x000F094C File Offset: 0x000EEB4C
		public virtual void RemoveService(Type serviceType, bool promote)
		{
			if (promote)
			{
				IServiceContainer container = this.Container;
				if (container != null)
				{
					container.RemoveService(serviceType, promote);
					return;
				}
			}
			if (serviceType == null)
			{
				throw new ArgumentNullException("serviceType");
			}
			this.Services.Remove(serviceType);
		}

		// Token: 0x04002B02 RID: 11010
		private ServiceContainer.ServiceCollection<object> services;

		// Token: 0x04002B03 RID: 11011
		private IServiceProvider parentProvider;

		// Token: 0x04002B04 RID: 11012
		private static Type[] _defaultServices = new Type[]
		{
			typeof(IServiceContainer),
			typeof(ServiceContainer)
		};

		// Token: 0x04002B05 RID: 11013
		private static TraceSwitch TRACESERVICE = new TraceSwitch("TRACESERVICE", "ServiceProvider: Trace service provider requests.");

		// Token: 0x020008AB RID: 2219
		private sealed class ServiceCollection<T> : Dictionary<Type, T>
		{
			// Token: 0x060045F6 RID: 17910 RVA: 0x00123A83 File Offset: 0x00121C83
			public ServiceCollection() : base(ServiceContainer.ServiceCollection<T>.serviceTypeComparer)
			{
			}

			// Token: 0x040037E6 RID: 14310
			private static ServiceContainer.ServiceCollection<T>.EmbeddedTypeAwareTypeComparer serviceTypeComparer = new ServiceContainer.ServiceCollection<T>.EmbeddedTypeAwareTypeComparer();

			// Token: 0x02000937 RID: 2359
			private sealed class EmbeddedTypeAwareTypeComparer : IEqualityComparer<Type>
			{
				// Token: 0x060046C2 RID: 18114 RVA: 0x001270B6 File Offset: 0x001252B6
				public bool Equals(Type x, Type y)
				{
					return x.IsEquivalentTo(y);
				}

				// Token: 0x060046C3 RID: 18115 RVA: 0x001270BF File Offset: 0x001252BF
				public int GetHashCode(Type obj)
				{
					return obj.FullName.GetHashCode();
				}
			}
		}
	}
}
