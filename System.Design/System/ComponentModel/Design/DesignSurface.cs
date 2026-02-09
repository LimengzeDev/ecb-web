using System;
using System.Collections;
using System.ComponentModel.Design.Serialization;
using System.Design;
using System.Reflection;
using System.Security;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020001C5 RID: 453
	[SecurityCritical]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class DesignSurface : IDisposable, IServiceProvider
	{
		// Token: 0x060010B9 RID: 4281 RVA: 0x0005DB9C File Offset: 0x0005BD9C
		public DesignSurface() : this(null)
		{
		}

		// Token: 0x060010BA RID: 4282 RVA: 0x0005DBA8 File Offset: 0x0005BDA8
		public DesignSurface(IServiceProvider parentProvider)
		{
			this._parentProvider = parentProvider;
			this._serviceContainer = new DesignSurfaceServiceContainer(this._parentProvider);
			ServiceCreatorCallback callback = new ServiceCreatorCallback(this.OnCreateService);
			this.ServiceContainer.AddService(typeof(ISelectionService), callback);
			this.ServiceContainer.AddService(typeof(IExtenderProviderService), callback);
			this.ServiceContainer.AddService(typeof(IExtenderListService), callback);
			this.ServiceContainer.AddService(typeof(ITypeDescriptorFilterService), callback);
			this.ServiceContainer.AddService(typeof(IReferenceService), callback);
			this.ServiceContainer.AddService(typeof(DesignSurface), this);
			this._host = new DesignerHost(this);
		}

		// Token: 0x060010BB RID: 4283 RVA: 0x0005DC70 File Offset: 0x0005BE70
		public DesignSurface(Type rootComponentType) : this(null, rootComponentType)
		{
		}

		// Token: 0x060010BC RID: 4284 RVA: 0x0005DC7A File Offset: 0x0005BE7A
		public DesignSurface(IServiceProvider parentProvider, Type rootComponentType) : this(parentProvider)
		{
			if (rootComponentType == null)
			{
				throw new ArgumentNullException("rootComponentType");
			}
			this.BeginLoad(rootComponentType);
		}

		// Token: 0x170003DB RID: 987
		// (get) Token: 0x060010BD RID: 4285 RVA: 0x0005DC9E File Offset: 0x0005BE9E
		public IContainer ComponentContainer
		{
			get
			{
				if (this._host == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return ((IDesignerHost)this._host).Container;
			}
		}

		// Token: 0x170003DC RID: 988
		// (get) Token: 0x060010BE RID: 4286 RVA: 0x0005DCC4 File Offset: 0x0005BEC4
		public bool IsLoaded
		{
			get
			{
				return this._loaded;
			}
		}

		// Token: 0x170003DD RID: 989
		// (get) Token: 0x060010BF RID: 4287 RVA: 0x0005DCCC File Offset: 0x0005BECC
		public ICollection LoadErrors
		{
			get
			{
				if (this._loadErrors != null)
				{
					return this._loadErrors;
				}
				return new object[0];
			}
		}

		// Token: 0x170003DE RID: 990
		// (get) Token: 0x060010C0 RID: 4288 RVA: 0x0005DCE3 File Offset: 0x0005BEE3
		// (set) Token: 0x060010C1 RID: 4289 RVA: 0x0005DCEB File Offset: 0x0005BEEB
		public bool DtelLoading { get; set; }

		// Token: 0x170003DF RID: 991
		// (get) Token: 0x060010C2 RID: 4290 RVA: 0x0005DCF4 File Offset: 0x0005BEF4
		protected ServiceContainer ServiceContainer
		{
			get
			{
				if (this._serviceContainer == null)
				{
					throw new ObjectDisposedException(base.GetType().FullName);
				}
				return this._serviceContainer;
			}
		}

		// Token: 0x170003E0 RID: 992
		// (get) Token: 0x060010C3 RID: 4291 RVA: 0x0005DD18 File Offset: 0x0005BF18
		public object View
		{
			get
			{
				if (this._host == null)
				{
					throw new ObjectDisposedException(this.ToString());
				}
				IComponent rootComponent = ((IDesignerHost)this._host).RootComponent;
				if (rootComponent == null)
				{
					if (this._loadErrors != null)
					{
						using (IEnumerator enumerator = this._loadErrors.GetEnumerator())
						{
							if (enumerator.MoveNext())
							{
								object obj = enumerator.Current;
								Exception ex = obj as Exception;
								if (ex != null)
								{
									throw new InvalidOperationException(ex.Message, ex);
								}
								throw new InvalidOperationException(obj.ToString());
							}
						}
					}
					throw new InvalidOperationException(SR.GetString("DesignSurfaceNoRootComponent"))
					{
						HelpLink = "DesignSurfaceNoRootComponent"
					};
				}
				IRootDesigner rootDesigner = ((IDesignerHost)this._host).GetDesigner(rootComponent) as IRootDesigner;
				if (rootDesigner == null)
				{
					throw new InvalidOperationException(SR.GetString("DesignSurfaceDesignerNotLoaded"))
					{
						HelpLink = "DesignSurfaceDesignerNotLoaded"
					};
				}
				ViewTechnology[] supportedTechnologies = rootDesigner.SupportedTechnologies;
				ViewTechnology[] array = supportedTechnologies;
				int num = 0;
				if (num >= array.Length)
				{
					throw new NotSupportedException(SR.GetString("DesignSurfaceNoSupportedTechnology"))
					{
						HelpLink = "DesignSurfaceNoSupportedTechnology"
					};
				}
				ViewTechnology technology = array[num];
				return rootDesigner.GetView(technology);
			}
		}

		// Token: 0x14000030 RID: 48
		// (add) Token: 0x060010C4 RID: 4292 RVA: 0x0005DE54 File Offset: 0x0005C054
		// (remove) Token: 0x060010C5 RID: 4293 RVA: 0x0005DE8C File Offset: 0x0005C08C
		public event EventHandler Disposed;

		// Token: 0x14000031 RID: 49
		// (add) Token: 0x060010C6 RID: 4294 RVA: 0x0005DEC4 File Offset: 0x0005C0C4
		// (remove) Token: 0x060010C7 RID: 4295 RVA: 0x0005DEFC File Offset: 0x0005C0FC
		public event EventHandler Flushed;

		// Token: 0x14000032 RID: 50
		// (add) Token: 0x060010C8 RID: 4296 RVA: 0x0005DF34 File Offset: 0x0005C134
		// (remove) Token: 0x060010C9 RID: 4297 RVA: 0x0005DF6C File Offset: 0x0005C16C
		public event LoadedEventHandler Loaded;

		// Token: 0x14000033 RID: 51
		// (add) Token: 0x060010CA RID: 4298 RVA: 0x0005DFA4 File Offset: 0x0005C1A4
		// (remove) Token: 0x060010CB RID: 4299 RVA: 0x0005DFDC File Offset: 0x0005C1DC
		public event EventHandler Loading;

		// Token: 0x14000034 RID: 52
		// (add) Token: 0x060010CC RID: 4300 RVA: 0x0005E014 File Offset: 0x0005C214
		// (remove) Token: 0x060010CD RID: 4301 RVA: 0x0005E04C File Offset: 0x0005C24C
		public event EventHandler Unloaded;

		// Token: 0x14000035 RID: 53
		// (add) Token: 0x060010CE RID: 4302 RVA: 0x0005E084 File Offset: 0x0005C284
		// (remove) Token: 0x060010CF RID: 4303 RVA: 0x0005E0BC File Offset: 0x0005C2BC
		public event EventHandler Unloading;

		// Token: 0x14000036 RID: 54
		// (add) Token: 0x060010D0 RID: 4304 RVA: 0x0005E0F4 File Offset: 0x0005C2F4
		// (remove) Token: 0x060010D1 RID: 4305 RVA: 0x0005E12C File Offset: 0x0005C32C
		public event EventHandler ViewActivated;

		// Token: 0x060010D2 RID: 4306 RVA: 0x0005E161 File Offset: 0x0005C361
		public void BeginLoad(DesignerLoader loader)
		{
			if (loader == null)
			{
				throw new ArgumentNullException("loader");
			}
			if (this._host == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			this._loadErrors = null;
			this._host.BeginLoad(loader);
		}

		// Token: 0x060010D3 RID: 4307 RVA: 0x0005E19D File Offset: 0x0005C39D
		public void BeginLoad(Type rootComponentType)
		{
			if (rootComponentType == null)
			{
				throw new ArgumentNullException("rootComponentType");
			}
			if (this._host == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			this.BeginLoad(new DesignSurface.DefaultDesignerLoader(rootComponentType));
		}

		// Token: 0x060010D4 RID: 4308 RVA: 0x0005E1D8 File Offset: 0x0005C3D8
		[Obsolete("CreateComponent has been replaced by CreateInstance and will be removed after Beta2")]
		protected internal virtual IComponent CreateComponent(Type componentType)
		{
			return this.CreateInstance(componentType) as IComponent;
		}

		// Token: 0x060010D5 RID: 4309 RVA: 0x0005E1E8 File Offset: 0x0005C3E8
		protected internal virtual IDesigner CreateDesigner(IComponent component, bool rootDesigner)
		{
			if (component == null)
			{
				throw new ArgumentNullException("component");
			}
			if (this._host == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			IDesigner result;
			if (rootDesigner)
			{
				result = (TypeDescriptor.CreateDesigner(component, typeof(IRootDesigner)) as IRootDesigner);
			}
			else
			{
				result = TypeDescriptor.CreateDesigner(component, typeof(IDesigner));
			}
			return result;
		}

		// Token: 0x060010D6 RID: 4310 RVA: 0x0005E24C File Offset: 0x0005C44C
		protected internal virtual object CreateInstance(Type type)
		{
			if (type == null)
			{
				throw new ArgumentNullException("type");
			}
			object obj = null;
			ConstructorInfo constructor = TypeDescriptor.GetReflectionType(type).GetConstructor(new Type[0]);
			if (constructor != null)
			{
				obj = TypeDescriptor.CreateInstance(this, type, new Type[0], new object[0]);
			}
			else
			{
				if (typeof(IComponent).IsAssignableFrom(type))
				{
					constructor = TypeDescriptor.GetReflectionType(type).GetConstructor(BindingFlags.Instance | BindingFlags.Public | BindingFlags.ExactBinding, null, new Type[]
					{
						typeof(IContainer)
					}, null);
				}
				if (constructor != null)
				{
					obj = TypeDescriptor.CreateInstance(this, type, new Type[]
					{
						typeof(IContainer)
					}, new object[]
					{
						this.ComponentContainer
					});
				}
			}
			if (obj == null)
			{
				obj = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.CreateInstance, null, null, null);
			}
			return obj;
		}

		// Token: 0x060010D7 RID: 4311 RVA: 0x0005E320 File Offset: 0x0005C520
		public INestedContainer CreateNestedContainer(IComponent owningComponent)
		{
			return this.CreateNestedContainer(owningComponent, null);
		}

		// Token: 0x060010D8 RID: 4312 RVA: 0x0005E32A File Offset: 0x0005C52A
		public INestedContainer CreateNestedContainer(IComponent owningComponent, string containerName)
		{
			if (this._host == null)
			{
				throw new ObjectDisposedException(base.GetType().FullName);
			}
			if (owningComponent == null)
			{
				throw new ArgumentNullException("owningComponent");
			}
			return new SiteNestedContainer(owningComponent, containerName, this._host);
		}

		// Token: 0x060010D9 RID: 4313 RVA: 0x0005E360 File Offset: 0x0005C560
		public void Dispose()
		{
			this.Dispose(true);
		}

		// Token: 0x060010DA RID: 4314 RVA: 0x0005E36C File Offset: 0x0005C56C
		protected virtual void Dispose(bool disposing)
		{
			if (disposing)
			{
				if (this.Disposed != null)
				{
					this.Disposed(this, EventArgs.Empty);
				}
				try
				{
					try
					{
						if (this._host != null)
						{
							this._host.DisposeHost();
						}
					}
					finally
					{
						if (this._serviceContainer != null)
						{
							this._serviceContainer.RemoveService(typeof(DesignSurface));
							this._serviceContainer.Dispose();
						}
					}
				}
				finally
				{
					this._host = null;
					this._serviceContainer = null;
				}
			}
		}

		// Token: 0x060010DB RID: 4315 RVA: 0x0005E400 File Offset: 0x0005C600
		public void Flush()
		{
			if (this._host != null)
			{
				this._host.Flush();
			}
			if (this.Flushed != null)
			{
				this.Flushed(this, EventArgs.Empty);
			}
		}

		// Token: 0x060010DC RID: 4316 RVA: 0x0005E42E File Offset: 0x0005C62E
		public object GetService(Type serviceType)
		{
			if (this._serviceContainer != null)
			{
				return this._serviceContainer.GetService(serviceType);
			}
			return null;
		}

		// Token: 0x060010DD RID: 4317 RVA: 0x0005E446 File Offset: 0x0005C646
		internal void OnViewActivate()
		{
			this.OnViewActivate(EventArgs.Empty);
		}

		// Token: 0x060010DE RID: 4318 RVA: 0x0005E454 File Offset: 0x0005C654
		private object OnCreateService(IServiceContainer container, Type serviceType)
		{
			if (serviceType == typeof(ISelectionService))
			{
				return new SelectionService(container);
			}
			if (serviceType == typeof(IExtenderProviderService))
			{
				return new ExtenderProviderService();
			}
			if (serviceType == typeof(IExtenderListService))
			{
				return this.GetService(typeof(IExtenderProviderService));
			}
			if (serviceType == typeof(ITypeDescriptorFilterService))
			{
				return new TypeDescriptorFilterService();
			}
			if (serviceType == typeof(IReferenceService))
			{
				return new ReferenceService(container);
			}
			return null;
		}

		// Token: 0x060010DF RID: 4319 RVA: 0x0005E4E8 File Offset: 0x0005C6E8
		internal void OnLoaded(bool successful, ICollection errors)
		{
			this._loaded = successful;
			this._loadErrors = errors;
			if (successful && ((IDesignerHost)this._host).RootComponent == null)
			{
				ArrayList arrayList = new ArrayList();
				arrayList.Add(new InvalidOperationException(SR.GetString("DesignSurfaceNoRootComponent"))
				{
					HelpLink = "DesignSurfaceNoRootComponent"
				});
				if (errors != null)
				{
					arrayList.AddRange(errors);
				}
				errors = arrayList;
				successful = false;
			}
			this.OnLoaded(new LoadedEventArgs(successful, errors));
		}

		// Token: 0x060010E0 RID: 4320 RVA: 0x0005E55B File Offset: 0x0005C75B
		protected virtual void OnLoaded(LoadedEventArgs e)
		{
			if (this.Loaded != null)
			{
				this.Loaded(this, e);
			}
		}

		// Token: 0x060010E1 RID: 4321 RVA: 0x0005E572 File Offset: 0x0005C772
		internal void OnLoading()
		{
			this.OnLoading(EventArgs.Empty);
		}

		// Token: 0x060010E2 RID: 4322 RVA: 0x0005E57F File Offset: 0x0005C77F
		protected virtual void OnLoading(EventArgs e)
		{
			if (this.Loading != null)
			{
				this.Loading(this, e);
			}
		}

		// Token: 0x060010E3 RID: 4323 RVA: 0x0005E596 File Offset: 0x0005C796
		internal void OnUnloaded()
		{
			this.OnUnloaded(EventArgs.Empty);
		}

		// Token: 0x060010E4 RID: 4324 RVA: 0x0005E5A3 File Offset: 0x0005C7A3
		protected virtual void OnUnloaded(EventArgs e)
		{
			if (this.Unloaded != null)
			{
				this.Unloaded(this, e);
			}
		}

		// Token: 0x060010E5 RID: 4325 RVA: 0x0005E5BA File Offset: 0x0005C7BA
		internal void OnUnloading()
		{
			this.OnUnloading(EventArgs.Empty);
			this._loaded = false;
		}

		// Token: 0x060010E6 RID: 4326 RVA: 0x0005E5CE File Offset: 0x0005C7CE
		protected virtual void OnUnloading(EventArgs e)
		{
			if (this.Unloading != null)
			{
				this.Unloading(this, e);
			}
		}

		// Token: 0x060010E7 RID: 4327 RVA: 0x0005E5E5 File Offset: 0x0005C7E5
		protected virtual void OnViewActivate(EventArgs e)
		{
			if (this.ViewActivated != null)
			{
				this.ViewActivated(this, e);
			}
		}

		// Token: 0x04000995 RID: 2453
		private IServiceProvider _parentProvider;

		// Token: 0x04000996 RID: 2454
		private ServiceContainer _serviceContainer;

		// Token: 0x04000997 RID: 2455
		private DesignerHost _host;

		// Token: 0x04000998 RID: 2456
		private ICollection _loadErrors;

		// Token: 0x04000999 RID: 2457
		private bool _loaded;

		// Token: 0x0200049B RID: 1179
		private class DefaultDesignerLoader : DesignerLoader
		{
			// Token: 0x06002B72 RID: 11122 RVA: 0x00103945 File Offset: 0x00101B45
			public DefaultDesignerLoader(Type type)
			{
				this._type = type;
			}

			// Token: 0x06002B73 RID: 11123 RVA: 0x00103954 File Offset: 0x00101B54
			public DefaultDesignerLoader(ICollection components)
			{
				this._components = components;
			}

			// Token: 0x06002B74 RID: 11124 RVA: 0x00103964 File Offset: 0x00101B64
			public override void BeginLoad(IDesignerLoaderHost loaderHost)
			{
				string baseClassName = null;
				if (this._type != null)
				{
					loaderHost.CreateComponent(this._type);
					baseClassName = this._type.FullName;
				}
				else
				{
					foreach (object obj in this._components)
					{
						IComponent component = (IComponent)obj;
						loaderHost.Container.Add(component);
					}
				}
				loaderHost.EndLoad(baseClassName, true, null);
			}

			// Token: 0x06002B75 RID: 11125 RVA: 0x00003937 File Offset: 0x00001B37
			public override void Dispose()
			{
			}

			// Token: 0x04001E25 RID: 7717
			private Type _type;

			// Token: 0x04001E26 RID: 7718
			private ICollection _components;
		}
	}
}
