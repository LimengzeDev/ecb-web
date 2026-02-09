using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Security.Permissions;
using System.Threading;
using System.Threading.Tasks;
using System.Web.Compilation;
using System.Web.Util;
using System.Xml;

namespace System.Web.UI
{
	// Token: 0x0200030E RID: 782
	public abstract class TemplateControl : Control, INamingContainer, IFilterResolutionService
	{
		// Token: 0x0600240E RID: 9230 RVA: 0x00075A90 File Offset: 0x00073C90
		static TemplateControl()
		{
			TemplateControl._eventObjects = new Hashtable(16);
			TemplateControl._eventObjects.Add("Page_PreInit", Page.EventPreInit);
			TemplateControl._eventObjects.Add("Page_Init", Control.EventInit);
			TemplateControl._eventObjects.Add("Page_InitComplete", Page.EventInitComplete);
			TemplateControl._eventObjects.Add("Page_Load", Control.EventLoad);
			TemplateControl._eventObjects.Add("Page_PreLoad", Page.EventPreLoad);
			TemplateControl._eventObjects.Add("Page_LoadComplete", Page.EventLoadComplete);
			TemplateControl._eventObjects.Add("Page_PreRenderComplete", Page.EventPreRenderComplete);
			TemplateControl._eventObjects.Add("Page_DataBind", Control.EventDataBinding);
			TemplateControl._eventObjects.Add("Page_PreRender", Control.EventPreRender);
			TemplateControl._eventObjects.Add("Page_SaveStateComplete", Page.EventSaveStateComplete);
			TemplateControl._eventObjects.Add("Page_Unload", Control.EventUnload);
			TemplateControl._eventObjects.Add("Page_Error", TemplateControl.EventError);
			TemplateControl._eventObjects.Add("Page_AbortTransaction", TemplateControl.EventAbortTransaction);
			TemplateControl._eventObjects.Add("OnTransactionAbort", TemplateControl.EventAbortTransaction);
			TemplateControl._eventObjects.Add("Page_CommitTransaction", TemplateControl.EventCommitTransaction);
			TemplateControl._eventObjects.Add("OnTransactionCommit", TemplateControl.EventCommitTransaction);
		}

		// Token: 0x0600240F RID: 9231 RVA: 0x00075C25 File Offset: 0x00073E25
		protected TemplateControl()
		{
			this.Construct();
		}

		// Token: 0x06002410 RID: 9232 RVA: 0x00003A85 File Offset: 0x00001C85
		protected virtual void Construct()
		{
		}

		// Token: 0x14000039 RID: 57
		// (add) Token: 0x06002411 RID: 9233 RVA: 0x00075C33 File Offset: 0x00073E33
		// (remove) Token: 0x06002412 RID: 9234 RVA: 0x00075C46 File Offset: 0x00073E46
		[WebSysDescription("Page_OnCommitTransaction")]
		public event EventHandler CommitTransaction
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventCommitTransaction, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventCommitTransaction, value);
			}
		}

		// Token: 0x17000A08 RID: 2568
		// (get) Token: 0x06002413 RID: 9235 RVA: 0x00075C59 File Offset: 0x00073E59
		// (set) Token: 0x06002414 RID: 9236 RVA: 0x00075C61 File Offset: 0x00073E61
		[Browsable(true)]
		public override bool EnableTheming
		{
			get
			{
				return base.EnableTheming;
			}
			set
			{
				base.EnableTheming = value;
			}
		}

		// Token: 0x06002415 RID: 9237 RVA: 0x00075C6C File Offset: 0x00073E6C
		protected virtual void OnCommitTransaction(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventCommitTransaction];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003A RID: 58
		// (add) Token: 0x06002416 RID: 9238 RVA: 0x00075C9A File Offset: 0x00073E9A
		// (remove) Token: 0x06002417 RID: 9239 RVA: 0x00075CAD File Offset: 0x00073EAD
		[WebSysDescription("Page_OnAbortTransaction")]
		public event EventHandler AbortTransaction
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventAbortTransaction, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventAbortTransaction, value);
			}
		}

		// Token: 0x06002418 RID: 9240 RVA: 0x00075CC0 File Offset: 0x00073EC0
		protected virtual void OnAbortTransaction(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventAbortTransaction];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x1400003B RID: 59
		// (add) Token: 0x06002419 RID: 9241 RVA: 0x00075CEE File Offset: 0x00073EEE
		// (remove) Token: 0x0600241A RID: 9242 RVA: 0x00075D01 File Offset: 0x00073F01
		[WebSysDescription("Page_Error")]
		public event EventHandler Error
		{
			add
			{
				base.Events.AddHandler(TemplateControl.EventError, value);
			}
			remove
			{
				base.Events.RemoveHandler(TemplateControl.EventError, value);
			}
		}

		// Token: 0x0600241B RID: 9243 RVA: 0x00075D14 File Offset: 0x00073F14
		protected virtual void OnError(EventArgs e)
		{
			EventHandler eventHandler = (EventHandler)base.Events[TemplateControl.EventError];
			if (eventHandler != null)
			{
				eventHandler(this, e);
			}
		}

		// Token: 0x0600241C RID: 9244 RVA: 0x00075D42 File Offset: 0x00073F42
		internal void SetNoCompileBuildResult(BuildResultNoCompileTemplateControl noCompileBuildResult)
		{
			this._noCompileBuildResult = noCompileBuildResult;
		}

		// Token: 0x17000A09 RID: 2569
		// (get) Token: 0x0600241D RID: 9245 RVA: 0x00075D4B File Offset: 0x00073F4B
		internal bool NoCompile
		{
			get
			{
				return this._noCompileBuildResult != null;
			}
		}

		// Token: 0x0600241E RID: 9246 RVA: 0x00075D56 File Offset: 0x00073F56
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual void FrameworkInitialize()
		{
			if (this.NoCompile)
			{
				if (!HttpRuntime.DisableProcessRequestInApplicationTrust && HttpRuntime.NamedPermissionSet != null && !HttpRuntime.ProcessRequestInApplicationTrust)
				{
					HttpRuntime.NamedPermissionSet.PermitOnly();
				}
				this._noCompileBuildResult.FrameworkInitialize(this);
			}
		}

		// Token: 0x17000A0A RID: 2570
		// (get) Token: 0x0600241F RID: 9247 RVA: 0x000098C3 File Offset: 0x00007AC3
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected virtual bool SupportAutoEvents
		{
			get
			{
				return true;
			}
		}

		// Token: 0x17000A0B RID: 2571
		// (get) Token: 0x06002420 RID: 9248 RVA: 0x00075D8B File Offset: 0x00073F8B
		internal IntPtr StringResourcePointer
		{
			get
			{
				return this._stringResourcePointer;
			}
		}

		// Token: 0x17000A0C RID: 2572
		// (get) Token: 0x06002421 RID: 9249 RVA: 0x00075D93 File Offset: 0x00073F93
		internal int MaxResourceOffset
		{
			get
			{
				return this._maxResourceOffset;
			}
		}

		// Token: 0x06002422 RID: 9250 RVA: 0x00075D9B File Offset: 0x00073F9B
		[EditorBrowsable(EditorBrowsableState.Never)]
		public static object ReadStringResource(Type t)
		{
			return StringResourceManager.ReadSafeStringResource(t);
		}

		// Token: 0x06002423 RID: 9251 RVA: 0x00075DA3 File Offset: 0x00073FA3
		[EditorBrowsable(EditorBrowsableState.Never)]
		public object ReadStringResource()
		{
			return StringResourceManager.ReadSafeStringResource(base.GetType());
		}

		// Token: 0x06002424 RID: 9252 RVA: 0x00075DB0 File Offset: 0x00073FB0
		protected LiteralControl CreateResourceBasedLiteralControl(int offset, int size, bool fAsciiOnly)
		{
			return new ResourceBasedLiteralControl(this, offset, size, fAsciiOnly);
		}

		// Token: 0x06002425 RID: 9253 RVA: 0x00075DBC File Offset: 0x00073FBC
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void SetStringResourcePointer(object stringResourcePointer, int maxResourceOffset)
		{
			SafeStringResource safeStringResource = (SafeStringResource)stringResourcePointer;
			this._stringResourcePointer = safeStringResource.StringResourcePointer;
			this._maxResourceOffset = safeStringResource.ResourceSize;
		}

		// Token: 0x17000A0D RID: 2573
		// (get) Token: 0x06002426 RID: 9254 RVA: 0x00075DE8 File Offset: 0x00073FE8
		internal VirtualPath VirtualPath
		{
			get
			{
				return this._virtualPath;
			}
		}

		// Token: 0x17000A0E RID: 2574
		// (get) Token: 0x06002427 RID: 9255 RVA: 0x00075DF0 File Offset: 0x00073FF0
		// (set) Token: 0x06002428 RID: 9256 RVA: 0x00075DFD File Offset: 0x00073FFD
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		[Browsable(false)]
		public string AppRelativeVirtualPath
		{
			get
			{
				return VirtualPath.GetAppRelativeVirtualPathString(this.TemplateControlVirtualPath);
			}
			set
			{
				this.TemplateControlVirtualPath = VirtualPath.CreateNonRelative(value);
			}
		}

		// Token: 0x17000A0F RID: 2575
		// (get) Token: 0x06002429 RID: 9257 RVA: 0x00075DE8 File Offset: 0x00073FE8
		// (set) Token: 0x0600242A RID: 9258 RVA: 0x00075E0B File Offset: 0x0007400B
		internal VirtualPath TemplateControlVirtualPath
		{
			get
			{
				return this._virtualPath;
			}
			set
			{
				this._virtualPath = value;
				base.TemplateControlVirtualDirectory = this._virtualPath.Parent;
			}
		}

		// Token: 0x0600242B RID: 9259 RVA: 0x00075E25 File Offset: 0x00074025
		public virtual bool TestDeviceFilter(string filterName)
		{
			return this.Context.Request.Browser.IsBrowser(filterName);
		}

		// Token: 0x0600242C RID: 9260 RVA: 0x00075E3D File Offset: 0x0007403D
		[EditorBrowsable(EditorBrowsableState.Never)]
		protected void WriteUTF8ResourceString(HtmlTextWriter output, int offset, int size, bool fAsciiOnly)
		{
			if (offset < 0 || size < 0 || checked(offset + size) > this._maxResourceOffset)
			{
				throw new ArgumentOutOfRangeException("offset");
			}
			output.WriteUTF8ResourceString(this.StringResourcePointer, offset, size, fAsciiOnly);
		}

		// Token: 0x17000A10 RID: 2576
		// (get) Token: 0x0600242D RID: 9261 RVA: 0x0000782E File Offset: 0x00005A2E
		// (set) Token: 0x0600242E RID: 9262 RVA: 0x00003A85 File Offset: 0x00001C85
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Obsolete("Use of this property is not recommended because it is no longer useful. http://go.microsoft.com/fwlink/?linkid=14202")]
		protected virtual int AutoHandlers
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		// Token: 0x0600242F RID: 9263 RVA: 0x00004441 File Offset: 0x00002641
		internal override TemplateControl GetTemplateControl()
		{
			return this;
		}

		// Token: 0x06002430 RID: 9264 RVA: 0x00075E70 File Offset: 0x00074070
		internal void HookUpAutomaticHandlers()
		{
			if (!this.SupportAutoEvents)
			{
				return;
			}
			object obj = TemplateControl._eventListCache[base.GetType()];
			TemplateControl.EventList eventList;
			if (obj == null)
			{
				object lockObject = TemplateControl._lockObject;
				lock (lockObject)
				{
					obj = (TemplateControl.EventList)TemplateControl._eventListCache[base.GetType()];
					if (obj == null)
					{
						eventList = new TemplateControl.EventList();
						this.GetDelegateInformation(eventList);
						if (eventList.IsEmpty)
						{
							obj = TemplateControl._emptyEventSingleton;
						}
						else
						{
							obj = eventList;
						}
						TemplateControl._eventListCache[base.GetType()] = obj;
					}
				}
			}
			if (obj == TemplateControl._emptyEventSingleton)
			{
				return;
			}
			eventList = (TemplateControl.EventList)obj;
			IDictionary<string, TemplateControl.SyncEventMethodInfo> syncEvents = eventList.SyncEvents;
			foreach (KeyValuePair<string, TemplateControl.SyncEventMethodInfo> keyValuePair in syncEvents)
			{
				string key = keyValuePair.Key;
				TemplateControl.SyncEventMethodInfo value = keyValuePair.Value;
				bool flag2 = false;
				MethodInfo methodInfo = value.MethodInfo;
				Delegate @delegate = base.Events[TemplateControl._eventObjects[key]];
				if (@delegate != null)
				{
					foreach (Delegate delegate2 in @delegate.GetInvocationList())
					{
						if (delegate2.Method.Equals(methodInfo))
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					IntPtr functionPointer = methodInfo.MethodHandle.GetFunctionPointer();
					EventHandler handler = new CalliEventHandlerDelegateProxy(this, functionPointer, value.IsArgless).Handler;
					base.Events.AddHandler(TemplateControl._eventObjects[key], handler);
				}
			}
			IDictionary<string, TemplateControl.AsyncEventMethodInfo> asyncEvents = eventList.AsyncEvents;
			TemplateControl.AsyncEventMethodInfo asyncEventMethodInfo;
			if (asyncEvents.TryGetValue("Page_PreRenderCompleteAsync", out asyncEventMethodInfo))
			{
				Page page = (Page)this;
				if (asyncEventMethodInfo.RequiresCancellationToken)
				{
					Func<CancellationToken, Task> handler2 = FastDelegateCreator<Func<CancellationToken, Task>>.BindTo(this, asyncEventMethodInfo.MethodInfo);
					page.RegisterAsyncTask(new PageAsyncTask(handler2));
					return;
				}
				Func<Task> handler3 = FastDelegateCreator<Func<Task>>.BindTo(this, asyncEventMethodInfo.MethodInfo);
				page.RegisterAsyncTask(new PageAsyncTask(handler3));
			}
		}

		// Token: 0x06002431 RID: 9265 RVA: 0x00076084 File Offset: 0x00074284
		private void GetDelegateInformation(TemplateControl.EventList eventList)
		{
			if (HttpRuntime.IsFullTrust)
			{
				this.GetDelegateInformationWithNoAssert(eventList);
				return;
			}
			this.GetDelegateInformationWithAssert(eventList);
		}

		// Token: 0x06002432 RID: 9266 RVA: 0x0007609C File Offset: 0x0007429C
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private void GetDelegateInformationWithAssert(TemplateControl.EventList eventList)
		{
			this.GetDelegateInformationWithNoAssert(eventList);
		}

		// Token: 0x06002433 RID: 9267 RVA: 0x000760A8 File Offset: 0x000742A8
		private void GetDelegateInformationWithNoAssert(TemplateControl.EventList eventList)
		{
			IDictionary<string, TemplateControl.SyncEventMethodInfo> syncEvents = eventList.SyncEvents;
			IDictionary<string, TemplateControl.AsyncEventMethodInfo> asyncEvents = eventList.AsyncEvents;
			if (this is Page)
			{
				this.GetDelegateInformationFromSyncMethod("Page_PreInit", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_PreLoad", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_LoadComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_PreRenderComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_InitComplete", syncEvents);
				this.GetDelegateInformationFromSyncMethod("Page_SaveStateComplete", syncEvents);
				this.GetDelegateInformationFromAsyncMethod("Page_PreRenderCompleteAsync", asyncEvents);
			}
			this.GetDelegateInformationFromSyncMethod("Page_Init", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Load", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_DataBind", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_PreRender", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Unload", syncEvents);
			this.GetDelegateInformationFromSyncMethod("Page_Error", syncEvents);
			if (!this.GetDelegateInformationFromSyncMethod("Page_AbortTransaction", syncEvents))
			{
				this.GetDelegateInformationFromSyncMethod("OnTransactionAbort", syncEvents);
			}
			if (!this.GetDelegateInformationFromSyncMethod("Page_CommitTransaction", syncEvents))
			{
				this.GetDelegateInformationFromSyncMethod("OnTransactionCommit", syncEvents);
			}
		}

		// Token: 0x06002434 RID: 9268 RVA: 0x000761AC File Offset: 0x000743AC
		private bool GetDelegateInformationFromAsyncMethod(string methodName, IDictionary<string, TemplateControl.AsyncEventMethodInfo> dictionary)
		{
			MethodInfo instanceMethodInfo = this.GetInstanceMethodInfo(typeof(Func<CancellationToken, Task>), methodName);
			if (instanceMethodInfo != null)
			{
				dictionary[methodName] = new TemplateControl.AsyncEventMethodInfo(instanceMethodInfo, true);
				return true;
			}
			MethodInfo instanceMethodInfo2 = this.GetInstanceMethodInfo(typeof(Func<Task>), methodName);
			if (instanceMethodInfo2 != null)
			{
				dictionary[methodName] = new TemplateControl.AsyncEventMethodInfo(instanceMethodInfo2, false);
				return true;
			}
			return false;
		}

		// Token: 0x06002435 RID: 9269 RVA: 0x00076210 File Offset: 0x00074410
		private bool GetDelegateInformationFromSyncMethod(string methodName, IDictionary<string, TemplateControl.SyncEventMethodInfo> dictionary)
		{
			MethodInfo instanceMethodInfo = this.GetInstanceMethodInfo(typeof(EventHandler), methodName);
			if (instanceMethodInfo != null)
			{
				dictionary[methodName] = new TemplateControl.SyncEventMethodInfo(instanceMethodInfo, false);
				return true;
			}
			MethodInfo instanceMethodInfo2 = this.GetInstanceMethodInfo(typeof(VoidMethod), methodName);
			if (instanceMethodInfo2 != null)
			{
				dictionary[methodName] = new TemplateControl.SyncEventMethodInfo(instanceMethodInfo2, true);
				return true;
			}
			return false;
		}

		// Token: 0x06002436 RID: 9270 RVA: 0x00076274 File Offset: 0x00074474
		private MethodInfo GetInstanceMethodInfo(Type delegateType, string methodName)
		{
			Delegate @delegate = Delegate.CreateDelegate(delegateType, this, methodName, true, false);
			if (@delegate == null)
			{
				return null;
			}
			return @delegate.Method;
		}

		// Token: 0x06002437 RID: 9271 RVA: 0x00076297 File Offset: 0x00074497
		public Control LoadControl(string virtualPath)
		{
			return this.LoadControl(VirtualPath.Create(virtualPath));
		}

		// Token: 0x06002438 RID: 9272 RVA: 0x000762A8 File Offset: 0x000744A8
		internal Control LoadControl(VirtualPath virtualPath)
		{
			virtualPath = VirtualPath.Combine(base.TemplateControlVirtualDirectory, virtualPath);
			BuildResult vpathBuildResult = BuildManager.GetVPathBuildResult(this.Context, virtualPath);
			return this.LoadControl((IWebObjectFactory)vpathBuildResult, virtualPath, null, null);
		}

		// Token: 0x06002439 RID: 9273 RVA: 0x000762E0 File Offset: 0x000744E0
		[ReflectionPermission(SecurityAction.Assert, Flags = ReflectionPermissionFlag.MemberAccess)]
		private void AddStackContextToHashCode(HashCodeCombiner combinedHashCode)
		{
			StackTrace stackTrace = new StackTrace();
			int num = 2;
			for (;;)
			{
				StackFrame frame = stackTrace.GetFrame(num);
				if (frame.GetMethod().DeclaringType != typeof(TemplateControl))
				{
					break;
				}
				num++;
			}
			for (int i = num; i < num + 2; i++)
			{
				StackFrame frame2 = stackTrace.GetFrame(i);
				MethodBase method = frame2.GetMethod();
				combinedHashCode.AddObject(method.DeclaringType.AssemblyQualifiedName);
				combinedHashCode.AddObject(method.Name);
				combinedHashCode.AddObject(frame2.GetNativeOffset());
			}
		}

		// Token: 0x0600243A RID: 9274 RVA: 0x0007636B File Offset: 0x0007456B
		public Control LoadControl(Type t, object[] parameters)
		{
			return this.LoadControl(null, null, t, parameters);
		}

		// Token: 0x0600243B RID: 9275 RVA: 0x00076378 File Offset: 0x00074578
		private Control LoadControl(IWebObjectFactory objectFactory, VirtualPath virtualPath, Type t, object[] parameters)
		{
			BuildResultNoCompileUserControl buildResultNoCompileUserControl = null;
			if (objectFactory != null)
			{
				BuildResultCompiledType buildResultCompiledType = objectFactory as BuildResultCompiledType;
				if (buildResultCompiledType != null)
				{
					t = buildResultCompiledType.ResultType;
					Util.CheckAssignableType(typeof(UserControl), t);
				}
				else
				{
					buildResultNoCompileUserControl = (BuildResultNoCompileUserControl)objectFactory;
				}
			}
			else if (t != null)
			{
				Util.CheckAssignableType(typeof(Control), t);
			}
			PartialCachingAttribute partialCachingAttribute;
			if (t != null)
			{
				partialCachingAttribute = (PartialCachingAttribute)TypeDescriptor.GetAttributes(t)[typeof(PartialCachingAttribute)];
			}
			else
			{
				partialCachingAttribute = buildResultNoCompileUserControl.CachingAttribute;
			}
			if (partialCachingAttribute == null)
			{
				Control control;
				if (objectFactory != null)
				{
					control = (Control)objectFactory.CreateInstance();
				}
				else
				{
					control = (Control)HttpRuntime.CreatePublicInstance(t, parameters);
				}
				UserControl userControl = control as UserControl;
				if (userControl != null)
				{
					if (virtualPath != null)
					{
						userControl.TemplateControlVirtualPath = virtualPath;
					}
					userControl.InitializeAsUserControl(this.Page);
				}
				return control;
			}
			HashCodeCombiner hashCodeCombiner = new HashCodeCombiner();
			if (objectFactory != null)
			{
				hashCodeCombiner.AddObject(objectFactory);
			}
			else
			{
				hashCodeCombiner.AddObject(t);
			}
			if (!partialCachingAttribute.Shared)
			{
				this.AddStackContextToHashCode(hashCodeCombiner);
			}
			string combinedHashString = hashCodeCombiner.CombinedHashString;
			return new PartialCachingControl(objectFactory, t, partialCachingAttribute, "_" + combinedHashString, parameters);
		}

		// Token: 0x0600243C RID: 9276 RVA: 0x00076497 File Offset: 0x00074697
		public ITemplate LoadTemplate(string virtualPath)
		{
			return this.LoadTemplate(VirtualPath.Create(virtualPath));
		}

		// Token: 0x0600243D RID: 9277 RVA: 0x000764A8 File Offset: 0x000746A8
		internal ITemplate LoadTemplate(VirtualPath virtualPath)
		{
			virtualPath = VirtualPath.Combine(base.TemplateControlVirtualDirectory, virtualPath);
			ITypedWebObjectFactory objectFactory = (ITypedWebObjectFactory)BuildManager.GetVPathBuildResult(this.Context, virtualPath);
			return new TemplateControl.SimpleTemplate(objectFactory);
		}

		// Token: 0x0600243E RID: 9278 RVA: 0x000764DB File Offset: 0x000746DB
		public Control ParseControl(string content)
		{
			return this.ParseControl(content, true);
		}

		// Token: 0x0600243F RID: 9279 RVA: 0x000764E5 File Offset: 0x000746E5
		public Control ParseControl(string content, bool ignoreParserFilter)
		{
			return TemplateParser.ParseControl(content, VirtualPath.Create(this.AppRelativeVirtualPath), ignoreParserFilter);
		}

		// Token: 0x06002440 RID: 9280 RVA: 0x000764F9 File Offset: 0x000746F9
		private void CheckPageExists()
		{
			if (this.Page == null)
			{
				throw new InvalidOperationException(SR.GetString("TemplateControl_DataBindingRequiresPage"));
			}
		}

		// Token: 0x06002441 RID: 9281 RVA: 0x00076513 File Offset: 0x00074713
		protected internal object Eval(string expression)
		{
			this.CheckPageExists();
			return DataBinder.Eval(this.Page.GetDataItem(), expression);
		}

		// Token: 0x06002442 RID: 9282 RVA: 0x0007652C File Offset: 0x0007472C
		protected internal string Eval(string expression, string format)
		{
			this.CheckPageExists();
			return DataBinder.Eval(this.Page.GetDataItem(), expression, format);
		}

		// Token: 0x06002443 RID: 9283 RVA: 0x00076546 File Offset: 0x00074746
		protected internal object XPath(string xPathExpression)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression);
		}

		// Token: 0x06002444 RID: 9284 RVA: 0x0007655F File Offset: 0x0007475F
		protected internal object XPath(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, resolver);
		}

		// Token: 0x06002445 RID: 9285 RVA: 0x00076579 File Offset: 0x00074779
		protected internal string XPath(string xPathExpression, string format)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, format);
		}

		// Token: 0x06002446 RID: 9286 RVA: 0x00076593 File Offset: 0x00074793
		protected internal string XPath(string xPathExpression, string format, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Eval(this.Page.GetDataItem(), xPathExpression, format, resolver);
		}

		// Token: 0x06002447 RID: 9287 RVA: 0x000765AE File Offset: 0x000747AE
		protected internal IEnumerable XPathSelect(string xPathExpression)
		{
			this.CheckPageExists();
			return XPathBinder.Select(this.Page.GetDataItem(), xPathExpression);
		}

		// Token: 0x06002448 RID: 9288 RVA: 0x000765C7 File Offset: 0x000747C7
		protected internal IEnumerable XPathSelect(string xPathExpression, IXmlNamespaceResolver resolver)
		{
			this.CheckPageExists();
			return XPathBinder.Select(this.Page.GetDataItem(), xPathExpression, resolver);
		}

		// Token: 0x06002449 RID: 9289 RVA: 0x000765E1 File Offset: 0x000747E1
		protected object GetLocalResourceObject(string resourceKey)
		{
			if (this._resourceProvider == null)
			{
				this._resourceProvider = ResourceExpressionBuilder.GetLocalResourceProvider(this);
			}
			return ResourceExpressionBuilder.GetResourceObject(this._resourceProvider, resourceKey, null);
		}

		// Token: 0x0600244A RID: 9290 RVA: 0x00076604 File Offset: 0x00074804
		protected object GetLocalResourceObject(string resourceKey, Type objType, string propName)
		{
			if (this._resourceProvider == null)
			{
				this._resourceProvider = ResourceExpressionBuilder.GetLocalResourceProvider(this);
			}
			return ResourceExpressionBuilder.GetResourceObject(this._resourceProvider, resourceKey, null, objType, propName);
		}

		// Token: 0x0600244B RID: 9291 RVA: 0x00076629 File Offset: 0x00074829
		protected object GetGlobalResourceObject(string className, string resourceKey)
		{
			return ResourceExpressionBuilder.GetGlobalResourceObject(className, resourceKey, null, null, null);
		}

		// Token: 0x0600244C RID: 9292 RVA: 0x00076635 File Offset: 0x00074835
		protected object GetGlobalResourceObject(string className, string resourceKey, Type objType, string propName)
		{
			return ResourceExpressionBuilder.GetGlobalResourceObject(className, resourceKey, objType, propName, null);
		}

		// Token: 0x0600244D RID: 9293 RVA: 0x00076642 File Offset: 0x00074842
		bool IFilterResolutionService.EvaluateFilter(string filterName)
		{
			return this.TestDeviceFilter(filterName);
		}

		// Token: 0x0600244E RID: 9294 RVA: 0x0007664B File Offset: 0x0007484B
		int IFilterResolutionService.CompareFilters(string filter1, string filter2)
		{
			return BrowserCapabilitiesCompiler.BrowserCapabilitiesFactory.CompareFilters(filter1, filter2);
		}

		// Token: 0x04001CE2 RID: 7394
		private IntPtr _stringResourcePointer;

		// Token: 0x04001CE3 RID: 7395
		private int _maxResourceOffset;

		// Token: 0x04001CE4 RID: 7396
		private static object _lockObject = new object();

		// Token: 0x04001CE5 RID: 7397
		private static Hashtable _eventListCache = new Hashtable();

		// Token: 0x04001CE6 RID: 7398
		private static object _emptyEventSingleton = new TemplateControl.EventList();

		// Token: 0x04001CE7 RID: 7399
		private VirtualPath _virtualPath;

		// Token: 0x04001CE8 RID: 7400
		private IResourceProvider _resourceProvider;

		// Token: 0x04001CE9 RID: 7401
		private const string _pagePreInitEventName = "Page_PreInit";

		// Token: 0x04001CEA RID: 7402
		private const string _pageInitEventName = "Page_Init";

		// Token: 0x04001CEB RID: 7403
		private const string _pageInitCompleteEventName = "Page_InitComplete";

		// Token: 0x04001CEC RID: 7404
		private const string _pageLoadEventName = "Page_Load";

		// Token: 0x04001CED RID: 7405
		private const string _pagePreLoadEventName = "Page_PreLoad";

		// Token: 0x04001CEE RID: 7406
		private const string _pageLoadCompleteEventName = "Page_LoadComplete";

		// Token: 0x04001CEF RID: 7407
		private const string _pagePreRenderCompleteEventName = "Page_PreRenderComplete";

		// Token: 0x04001CF0 RID: 7408
		private const string _pagePreRenderCompleteAsyncEventName = "Page_PreRenderCompleteAsync";

		// Token: 0x04001CF1 RID: 7409
		private const string _pageDataBindEventName = "Page_DataBind";

		// Token: 0x04001CF2 RID: 7410
		private const string _pagePreRenderEventName = "Page_PreRender";

		// Token: 0x04001CF3 RID: 7411
		private const string _pageSaveStateCompleteEventName = "Page_SaveStateComplete";

		// Token: 0x04001CF4 RID: 7412
		private const string _pageUnloadEventName = "Page_Unload";

		// Token: 0x04001CF5 RID: 7413
		private const string _pageErrorEventName = "Page_Error";

		// Token: 0x04001CF6 RID: 7414
		private const string _pageAbortTransactionEventName = "Page_AbortTransaction";

		// Token: 0x04001CF7 RID: 7415
		private const string _onTransactionAbortEventName = "OnTransactionAbort";

		// Token: 0x04001CF8 RID: 7416
		private const string _pageCommitTransactionEventName = "Page_CommitTransaction";

		// Token: 0x04001CF9 RID: 7417
		private const string _onTransactionCommitEventName = "OnTransactionCommit";

		// Token: 0x04001CFA RID: 7418
		private static IDictionary _eventObjects;

		// Token: 0x04001CFB RID: 7419
		private BuildResultNoCompileTemplateControl _noCompileBuildResult;

		// Token: 0x04001CFC RID: 7420
		private static readonly object EventCommitTransaction = new object();

		// Token: 0x04001CFD RID: 7421
		private static readonly object EventAbortTransaction = new object();

		// Token: 0x04001CFE RID: 7422
		private static readonly object EventError = new object();

		// Token: 0x0200098C RID: 2444
		internal class SimpleTemplate : ITemplate
		{
			// Token: 0x06006A5F RID: 27231 RVA: 0x0017B965 File Offset: 0x00179B65
			internal SimpleTemplate(ITypedWebObjectFactory objectFactory)
			{
				Util.CheckAssignableType(typeof(UserControl), objectFactory.InstantiatedType);
				this._objectFactory = objectFactory;
			}

			// Token: 0x06006A60 RID: 27232 RVA: 0x0017B98C File Offset: 0x00179B8C
			public virtual void InstantiateIn(Control control)
			{
				UserControl userControl = (UserControl)this._objectFactory.CreateInstance();
				userControl.InitializeAsUserControl(control.Page);
				control.Controls.Add(userControl);
			}

			// Token: 0x040038C8 RID: 14536
			private IWebObjectFactory _objectFactory;
		}

		// Token: 0x0200098D RID: 2445
		private class EventList
		{
			// Token: 0x17001D3D RID: 7485
			// (get) Token: 0x06006A61 RID: 27233 RVA: 0x0017B9C2 File Offset: 0x00179BC2
			internal bool IsEmpty
			{
				get
				{
					return this.AsyncEvents.Count == 0 && this.SyncEvents.Count == 0;
				}
			}

			// Token: 0x040038C9 RID: 14537
			internal readonly IDictionary<string, TemplateControl.AsyncEventMethodInfo> AsyncEvents = new Dictionary<string, TemplateControl.AsyncEventMethodInfo>(StringComparer.Ordinal);

			// Token: 0x040038CA RID: 14538
			internal readonly IDictionary<string, TemplateControl.SyncEventMethodInfo> SyncEvents = new Dictionary<string, TemplateControl.SyncEventMethodInfo>(StringComparer.Ordinal);
		}

		// Token: 0x0200098E RID: 2446
		private class SyncEventMethodInfo
		{
			// Token: 0x06006A63 RID: 27235 RVA: 0x0017BA09 File Offset: 0x00179C09
			internal SyncEventMethodInfo(MethodInfo methodInfo, bool isArgless)
			{
				if (TemplateControl.SyncEventMethodInfo.IsAsyncVoidMethod(methodInfo))
				{
					SynchronizationContextUtil.ValidateModeForPageAsyncVoidMethods();
				}
				this.MethodInfo = methodInfo;
				this.IsArgless = isArgless;
			}

			// Token: 0x17001D3E RID: 7486
			// (get) Token: 0x06006A64 RID: 27236 RVA: 0x0017BA2C File Offset: 0x00179C2C
			// (set) Token: 0x06006A65 RID: 27237 RVA: 0x0017BA34 File Offset: 0x00179C34
			internal bool IsArgless { get; private set; }

			// Token: 0x17001D3F RID: 7487
			// (get) Token: 0x06006A66 RID: 27238 RVA: 0x0017BA3D File Offset: 0x00179C3D
			// (set) Token: 0x06006A67 RID: 27239 RVA: 0x0017BA45 File Offset: 0x00179C45
			internal MethodInfo MethodInfo { get; private set; }

			// Token: 0x06006A68 RID: 27240 RVA: 0x0017BA4E File Offset: 0x00179C4E
			private static bool IsAsyncVoidMethod(MethodInfo methodInfo)
			{
				return methodInfo.IsDefined(typeof(AsyncStateMachineAttribute), false);
			}
		}

		// Token: 0x0200098F RID: 2447
		private class AsyncEventMethodInfo
		{
			// Token: 0x06006A69 RID: 27241 RVA: 0x0017BA61 File Offset: 0x00179C61
			internal AsyncEventMethodInfo(MethodInfo methodInfo, bool requiresCancellationToken)
			{
				this.MethodInfo = methodInfo;
				this.RequiresCancellationToken = requiresCancellationToken;
			}

			// Token: 0x17001D40 RID: 7488
			// (get) Token: 0x06006A6A RID: 27242 RVA: 0x0017BA77 File Offset: 0x00179C77
			// (set) Token: 0x06006A6B RID: 27243 RVA: 0x0017BA7F File Offset: 0x00179C7F
			internal MethodInfo MethodInfo { get; private set; }

			// Token: 0x17001D41 RID: 7489
			// (get) Token: 0x06006A6C RID: 27244 RVA: 0x0017BA88 File Offset: 0x00179C88
			// (set) Token: 0x06006A6D RID: 27245 RVA: 0x0017BA90 File Offset: 0x00179C90
			internal bool RequiresCancellationToken { get; private set; }
		}
	}
}
