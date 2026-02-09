using System;
using System.Collections.Specialized;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Drawing;
using System.Globalization;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Permissions;
using System.Threading;

namespace System.Windows.Forms
{
	// Token: 0x02000427 RID: 1063
	[ComVisible(true)]
	[ClassInterface(ClassInterfaceType.AutoDispatch)]
	[DefaultProperty("Name")]
	[DefaultEvent("Enter")]
	[Designer("System.Windows.Forms.Design.AxDesigner, System.Design, Version=4.0.0.0, Culture=neutral, PublicKeyToken=b03f5f7f11d50a3a")]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class WebBrowserBase : Control
	{
		// Token: 0x060049E6 RID: 18918 RVA: 0x00133C14 File Offset: 0x00131E14
		internal WebBrowserBase(string clsidString)
		{
			if (Application.OleRequired() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.GetString("AXMTAThread", new object[]
				{
					clsidString
				}));
			}
			base.SetStyle(ControlStyles.UserPaint, false);
			this.clsid = new Guid(clsidString);
			this.webBrowserBaseChangingSize.Width = -1;
			this.SetAXHostState(WebBrowserHelper.isMaskEdit, this.clsid.Equals(WebBrowserHelper.maskEdit_Clsid));
		}

		// Token: 0x1700122D RID: 4653
		// (get) Token: 0x060049E7 RID: 18919 RVA: 0x00133C99 File Offset: 0x00131E99
		[Browsable(false)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public object ActiveXInstance
		{
			get
			{
				return this.activeXInstance;
			}
		}

		// Token: 0x060049E8 RID: 18920 RVA: 0x00133CA1 File Offset: 0x00131EA1
		protected virtual WebBrowserSiteBase CreateWebBrowserSiteBase()
		{
			return new WebBrowserSiteBase(this);
		}

		// Token: 0x060049E9 RID: 18921 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void AttachInterfaces(object nativeActiveXObject)
		{
		}

		// Token: 0x060049EA RID: 18922 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void DetachInterfaces()
		{
		}

		// Token: 0x060049EB RID: 18923 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void CreateSink()
		{
		}

		// Token: 0x060049EC RID: 18924 RVA: 0x0000704A File Offset: 0x0000524A
		protected virtual void DetachSink()
		{
		}

		// Token: 0x060049ED RID: 18925 RVA: 0x00012B7D File Offset: 0x00010D7D
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new void DrawToBitmap(Bitmap bitmap, Rectangle targetBounds)
		{
			base.DrawToBitmap(bitmap, targetBounds);
		}

		// Token: 0x1700122E RID: 4654
		// (set) Token: 0x060049EE RID: 18926 RVA: 0x00133CAC File Offset: 0x00131EAC
		public override ISite Site
		{
			set
			{
				bool flag = this.RemoveSelectionHandler();
				base.Site = value;
				if (flag)
				{
					this.AddSelectionHandler();
				}
			}
		}

		// Token: 0x060049EF RID: 18927 RVA: 0x00133CD0 File Offset: 0x00131ED0
		internal override void OnBoundsUpdate(int x, int y, int width, int height)
		{
			if (this.ActiveXState >= WebBrowserHelper.AXState.InPlaceActive)
			{
				try
				{
					this.webBrowserBaseChangingSize.Width = width;
					this.webBrowserBaseChangingSize.Height = height;
					this.AXInPlaceObject.SetObjectRects(new NativeMethods.COMRECT(new Rectangle(0, 0, width, height)), WebBrowserHelper.GetClipRect());
				}
				finally
				{
					this.webBrowserBaseChangingSize.Width = -1;
				}
			}
			base.OnBoundsUpdate(x, y, width, height);
		}

		// Token: 0x060049F0 RID: 18928 RVA: 0x00133D48 File Offset: 0x00131F48
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected override bool ProcessDialogKey(Keys keyData)
		{
			return !this.ignoreDialogKeys && base.ProcessDialogKey(keyData);
		}

		// Token: 0x060049F1 RID: 18929 RVA: 0x00133D5C File Offset: 0x00131F5C
		public override bool PreProcessMessage(ref Message msg)
		{
			if (this.IsUserMode)
			{
				if (this.GetAXHostState(WebBrowserHelper.siteProcessedInputKey))
				{
					return base.PreProcessMessage(ref msg);
				}
				NativeMethods.MSG msg2 = default(NativeMethods.MSG);
				msg2.message = msg.Msg;
				msg2.wParam = msg.WParam;
				msg2.lParam = msg.LParam;
				msg2.hwnd = msg.HWnd;
				this.SetAXHostState(WebBrowserHelper.siteProcessedInputKey, false);
				try
				{
					if (this.axOleInPlaceObject != null)
					{
						int num = this.axOleInPlaceActiveObject.TranslateAccelerator(ref msg2);
						if (num == 0)
						{
							return true;
						}
						msg.Msg = msg2.message;
						msg.WParam = msg2.wParam;
						msg.LParam = msg2.lParam;
						msg.HWnd = msg2.hwnd;
						if (num == 1)
						{
							bool result = false;
							this.ignoreDialogKeys = true;
							try
							{
								result = base.PreProcessMessage(ref msg);
							}
							finally
							{
								this.ignoreDialogKeys = false;
							}
							return result;
						}
						if (this.GetAXHostState(WebBrowserHelper.siteProcessedInputKey))
						{
							return base.PreProcessMessage(ref msg);
						}
						return false;
					}
				}
				finally
				{
					this.SetAXHostState(WebBrowserHelper.siteProcessedInputKey, false);
				}
				return false;
			}
			return false;
		}

		// Token: 0x060049F2 RID: 18930 RVA: 0x00133E90 File Offset: 0x00132090
		[UIPermission(SecurityAction.LinkDemand, Window = UIPermissionWindow.AllWindows)]
		protected internal override bool ProcessMnemonic(char charCode)
		{
			bool result = false;
			if (base.CanSelect)
			{
				try
				{
					NativeMethods.tagCONTROLINFO tagCONTROLINFO = new NativeMethods.tagCONTROLINFO();
					int controlInfo = this.axOleControl.GetControlInfo(tagCONTROLINFO);
					if (NativeMethods.Succeeded(controlInfo))
					{
						NativeMethods.MSG msg = default(NativeMethods.MSG);
						msg.hwnd = IntPtr.Zero;
						msg.message = 260;
						msg.wParam = (IntPtr)((int)char.ToUpper(charCode, CultureInfo.CurrentCulture));
						msg.lParam = (IntPtr)538443777;
						msg.time = SafeNativeMethods.GetTickCount();
						NativeMethods.POINT point = new NativeMethods.POINT();
						UnsafeNativeMethods.GetCursorPos(point);
						msg.pt_x = point.x;
						msg.pt_y = point.y;
						if (SafeNativeMethods.IsAccelerator(new HandleRef(tagCONTROLINFO, tagCONTROLINFO.hAccel), (int)tagCONTROLINFO.cAccel, ref msg, null))
						{
							this.axOleControl.OnMnemonic(ref msg);
							this.FocusInternal();
							result = true;
						}
					}
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
			return result;
		}

		// Token: 0x060049F3 RID: 18931 RVA: 0x00133F9C File Offset: 0x0013219C
		[SecurityPermission(SecurityAction.LinkDemand, Flags = SecurityPermissionFlag.UnmanagedCode)]
		[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
		[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
		protected override void WndProc(ref Message m)
		{
			int msg = m.Msg;
			if (msg <= 33)
			{
				if (msg <= 8)
				{
					if (msg != 2)
					{
						if (msg != 8)
						{
							goto IL_182;
						}
						this.hwndFocus = m.WParam;
						try
						{
							base.WndProc(ref m);
							return;
						}
						finally
						{
							this.hwndFocus = IntPtr.Zero;
						}
					}
					IntPtr handle;
					if (this.ActiveXState >= WebBrowserHelper.AXState.InPlaceActive && NativeMethods.Succeeded(this.AXInPlaceObject.GetWindow(out handle)))
					{
						Application.ParkHandle(new HandleRef(this.AXInPlaceObject, handle), DpiAwarenessContext.DPI_AWARENESS_CONTEXT_UNSPECIFIED);
					}
					if (base.RecreatingHandle)
					{
						this.axReloadingState = this.axState;
					}
					this.TransitionDownTo(WebBrowserHelper.AXState.Running);
					if (this.axWindow != null)
					{
						this.axWindow.ReleaseHandle();
					}
					this.OnHandleDestroyed(EventArgs.Empty);
					return;
				}
				if (msg - 20 > 1 && msg != 32)
				{
					if (msg != 33)
					{
						goto IL_182;
					}
					goto IL_C8;
				}
			}
			else if (msg <= 123)
			{
				if (msg != 43)
				{
					if (msg == 83)
					{
						base.WndProc(ref m);
						this.DefWndProc(ref m);
						return;
					}
					if (msg != 123)
					{
						goto IL_182;
					}
				}
			}
			else if (msg != 273)
			{
				switch (msg)
				{
				case 513:
				case 516:
				case 519:
					goto IL_C8;
				case 514:
				case 515:
				case 517:
				case 518:
				case 520:
				case 521:
					break;
				default:
					if (msg != 8277)
					{
						goto IL_182;
					}
					break;
				}
			}
			else
			{
				if (!Control.ReflectMessageInternal(m.LParam, ref m))
				{
					this.DefWndProc(ref m);
					return;
				}
				return;
			}
			this.DefWndProc(ref m);
			return;
			IL_C8:
			if (!base.DesignMode && this.containingControl != null && this.containingControl.ActiveControl != this)
			{
				this.FocusInternal();
			}
			this.DefWndProc(ref m);
			return;
			IL_182:
			if (m.Msg == WebBrowserHelper.REGMSG_MSG)
			{
				m.Result = (IntPtr)123;
				return;
			}
			base.WndProc(ref m);
		}

		// Token: 0x060049F4 RID: 18932 RVA: 0x00134160 File Offset: 0x00132360
		protected override void OnParentChanged(EventArgs e)
		{
			Control parentInternal = this.ParentInternal;
			if ((base.Visible && parentInternal != null && parentInternal.Visible) || base.IsHandleCreated)
			{
				this.TransitionUpTo(WebBrowserHelper.AXState.InPlaceActive);
			}
			base.OnParentChanged(e);
		}

		// Token: 0x060049F5 RID: 18933 RVA: 0x0013419D File Offset: 0x0013239D
		protected override void OnVisibleChanged(EventArgs e)
		{
			if (base.Visible && !base.Disposing && !base.IsDisposed)
			{
				this.TransitionUpTo(WebBrowserHelper.AXState.InPlaceActive);
			}
			base.OnVisibleChanged(e);
		}

		// Token: 0x060049F6 RID: 18934 RVA: 0x001341C5 File Offset: 0x001323C5
		protected override void OnGotFocus(EventArgs e)
		{
			if (this.ActiveXState < WebBrowserHelper.AXState.UIActive)
			{
				this.TransitionUpTo(WebBrowserHelper.AXState.UIActive);
			}
			base.OnGotFocus(e);
		}

		// Token: 0x060049F7 RID: 18935 RVA: 0x001341DE File Offset: 0x001323DE
		protected override void OnLostFocus(EventArgs e)
		{
			base.OnLostFocus(e);
			if (!base.ContainsFocus)
			{
				this.TransitionDownTo(WebBrowserHelper.AXState.InPlaceActive);
			}
		}

		// Token: 0x060049F8 RID: 18936 RVA: 0x0000704A File Offset: 0x0000524A
		protected override void OnRightToLeftChanged(EventArgs e)
		{
		}

		// Token: 0x060049F9 RID: 18937 RVA: 0x001341F6 File Offset: 0x001323F6
		internal override bool CanSelectCore()
		{
			return this.ActiveXState >= WebBrowserHelper.AXState.InPlaceActive && base.CanSelectCore();
		}

		// Token: 0x060049FA RID: 18938 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		internal override bool AllowsKeyboardToolTip()
		{
			return false;
		}

		// Token: 0x060049FB RID: 18939 RVA: 0x00134209 File Offset: 0x00132409
		protected override void OnFontChanged(EventArgs e)
		{
			base.OnFontChanged(e);
			this.AmbientChanged(-703);
		}

		// Token: 0x060049FC RID: 18940 RVA: 0x0013421D File Offset: 0x0013241D
		protected override void OnForeColorChanged(EventArgs e)
		{
			base.OnForeColorChanged(e);
			this.AmbientChanged(-704);
		}

		// Token: 0x060049FD RID: 18941 RVA: 0x00134231 File Offset: 0x00132431
		protected override void OnBackColorChanged(EventArgs e)
		{
			base.OnBackColorChanged(e);
			this.AmbientChanged(-701);
		}

		// Token: 0x060049FE RID: 18942 RVA: 0x00134245 File Offset: 0x00132445
		internal override void RecreateHandleCore()
		{
			if (!this.inRtlRecreate)
			{
				base.RecreateHandleCore();
			}
		}

		// Token: 0x060049FF RID: 18943 RVA: 0x00134255 File Offset: 0x00132455
		protected override void Dispose(bool disposing)
		{
			if (disposing)
			{
				this.TransitionDownTo(WebBrowserHelper.AXState.Passive);
			}
			base.Dispose(disposing);
		}

		// Token: 0x1700122F RID: 4655
		// (get) Token: 0x06004A00 RID: 18944 RVA: 0x00134268 File Offset: 0x00132468
		// (set) Token: 0x06004A01 RID: 18945 RVA: 0x00134270 File Offset: 0x00132470
		internal WebBrowserHelper.AXState ActiveXState
		{
			get
			{
				return this.axState;
			}
			set
			{
				this.axState = value;
			}
		}

		// Token: 0x06004A02 RID: 18946 RVA: 0x00134279 File Offset: 0x00132479
		internal bool GetAXHostState(int mask)
		{
			return this.axHostState[mask];
		}

		// Token: 0x06004A03 RID: 18947 RVA: 0x00134287 File Offset: 0x00132487
		internal void SetAXHostState(int mask, bool value)
		{
			this.axHostState[mask] = value;
		}

		// Token: 0x06004A04 RID: 18948 RVA: 0x00029274 File Offset: 0x00027474
		internal IntPtr GetHandleNoCreate()
		{
			if (!base.IsHandleCreated)
			{
				return IntPtr.Zero;
			}
			return base.Handle;
		}

		// Token: 0x06004A05 RID: 18949 RVA: 0x00134298 File Offset: 0x00132498
		internal void TransitionUpTo(WebBrowserHelper.AXState state)
		{
			if (!this.GetAXHostState(WebBrowserHelper.inTransition))
			{
				this.SetAXHostState(WebBrowserHelper.inTransition, true);
				try
				{
					while (state > this.ActiveXState)
					{
						switch (this.ActiveXState)
						{
						case WebBrowserHelper.AXState.Passive:
							this.TransitionFromPassiveToLoaded();
							continue;
						case WebBrowserHelper.AXState.Loaded:
							this.TransitionFromLoadedToRunning();
							continue;
						case WebBrowserHelper.AXState.Running:
							this.TransitionFromRunningToInPlaceActive();
							continue;
						case WebBrowserHelper.AXState.InPlaceActive:
							this.TransitionFromInPlaceActiveToUIActive();
							continue;
						}
						WebBrowserHelper.AXState activeXState = this.ActiveXState;
						this.ActiveXState = activeXState + 1;
					}
				}
				finally
				{
					this.SetAXHostState(WebBrowserHelper.inTransition, false);
				}
			}
		}

		// Token: 0x06004A06 RID: 18950 RVA: 0x0013433C File Offset: 0x0013253C
		internal void TransitionDownTo(WebBrowserHelper.AXState state)
		{
			if (!this.GetAXHostState(WebBrowserHelper.inTransition))
			{
				this.SetAXHostState(WebBrowserHelper.inTransition, true);
				try
				{
					while (state < this.ActiveXState)
					{
						WebBrowserHelper.AXState activeXState = this.ActiveXState;
						switch (activeXState)
						{
						case WebBrowserHelper.AXState.Loaded:
							this.TransitionFromLoadedToPassive();
							continue;
						case WebBrowserHelper.AXState.Running:
							this.TransitionFromRunningToLoaded();
							continue;
						case (WebBrowserHelper.AXState)3:
							break;
						case WebBrowserHelper.AXState.InPlaceActive:
							this.TransitionFromInPlaceActiveToRunning();
							continue;
						default:
							if (activeXState == WebBrowserHelper.AXState.UIActive)
							{
								this.TransitionFromUIActiveToInPlaceActive();
								continue;
							}
							break;
						}
						activeXState = this.ActiveXState;
						this.ActiveXState = activeXState - 1;
					}
				}
				finally
				{
					this.SetAXHostState(WebBrowserHelper.inTransition, false);
				}
			}
		}

		// Token: 0x06004A07 RID: 18951 RVA: 0x001343E0 File Offset: 0x001325E0
		internal bool DoVerb(int verb)
		{
			int num = this.axOleObject.DoVerb(verb, IntPtr.Zero, this.ActiveXSite, 0, base.Handle, new NativeMethods.COMRECT(base.Bounds));
			return num == 0;
		}

		// Token: 0x17001230 RID: 4656
		// (get) Token: 0x06004A08 RID: 18952 RVA: 0x0013441B File Offset: 0x0013261B
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		internal ContainerControl ContainingControl
		{
			get
			{
				if (this.containingControl == null || this.GetAXHostState(WebBrowserHelper.recomputeContainingControl))
				{
					this.containingControl = this.FindContainerControlInternal();
				}
				return this.containingControl;
			}
		}

		// Token: 0x06004A09 RID: 18953 RVA: 0x00134444 File Offset: 0x00132644
		internal WebBrowserContainer CreateWebBrowserContainer()
		{
			if (this.wbContainer == null)
			{
				this.wbContainer = new WebBrowserContainer(this);
			}
			return this.wbContainer;
		}

		// Token: 0x06004A0A RID: 18954 RVA: 0x00134460 File Offset: 0x00132660
		internal WebBrowserContainer GetParentContainer()
		{
			if (this.container == null)
			{
				this.container = WebBrowserContainer.FindContainerForControl(this);
			}
			if (this.container == null)
			{
				this.container = this.CreateWebBrowserContainer();
				this.container.AddControl(this);
			}
			return this.container;
		}

		// Token: 0x06004A0B RID: 18955 RVA: 0x0013449C File Offset: 0x0013269C
		internal void SetEditMode(WebBrowserHelper.AXEditMode em)
		{
			this.axEditMode = em;
		}

		// Token: 0x06004A0C RID: 18956 RVA: 0x001344A8 File Offset: 0x001326A8
		internal void SetSelectionStyle(WebBrowserHelper.SelectionStyle selectionStyle)
		{
			if (base.DesignMode)
			{
				ISelectionService selectionService = WebBrowserHelper.GetSelectionService(this);
				this.selectionStyle = selectionStyle;
				if (selectionService != null && selectionService.GetComponentSelected(this))
				{
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this)["SelectionStyle"];
					if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(int))
					{
						propertyDescriptor.SetValue(this, (int)selectionStyle);
					}
				}
			}
		}

		// Token: 0x06004A0D RID: 18957 RVA: 0x00134510 File Offset: 0x00132710
		internal void AddSelectionHandler()
		{
			if (!this.GetAXHostState(WebBrowserHelper.addedSelectionHandler))
			{
				this.SetAXHostState(WebBrowserHelper.addedSelectionHandler, true);
				ISelectionService selectionService = WebBrowserHelper.GetSelectionService(this);
				if (selectionService != null)
				{
					selectionService.SelectionChanging += this.SelectionChangeHandler;
				}
			}
		}

		// Token: 0x06004A0E RID: 18958 RVA: 0x0013454C File Offset: 0x0013274C
		internal bool RemoveSelectionHandler()
		{
			bool axhostState = this.GetAXHostState(WebBrowserHelper.addedSelectionHandler);
			if (axhostState)
			{
				this.SetAXHostState(WebBrowserHelper.addedSelectionHandler, false);
				ISelectionService selectionService = WebBrowserHelper.GetSelectionService(this);
				if (selectionService != null)
				{
					selectionService.SelectionChanging -= this.SelectionChangeHandler;
				}
			}
			return axhostState;
		}

		// Token: 0x06004A0F RID: 18959 RVA: 0x0013458C File Offset: 0x0013278C
		internal void AttachWindow(IntPtr hwnd)
		{
			UnsafeNativeMethods.SetParent(new HandleRef(null, hwnd), new HandleRef(this, base.Handle));
			if (this.axWindow != null)
			{
				this.axWindow.ReleaseHandle();
			}
			this.axWindow = new WebBrowserBase.WebBrowserBaseNativeWindow(this);
			this.axWindow.AssignHandle(hwnd, false);
			base.UpdateZOrder();
			base.UpdateBounds();
			Size size = base.Size;
			size = this.SetExtent(size.Width, size.Height);
			Point location = base.Location;
			base.Bounds = new Rectangle(location.X, location.Y, size.Width, size.Height);
		}

		// Token: 0x17001231 RID: 4657
		// (get) Token: 0x06004A10 RID: 18960 RVA: 0x00134634 File Offset: 0x00132834
		internal bool IsUserMode
		{
			get
			{
				return this.Site == null || !base.DesignMode;
			}
		}

		// Token: 0x06004A11 RID: 18961 RVA: 0x0013464C File Offset: 0x0013284C
		internal void MakeDirty()
		{
			ISite site = this.Site;
			if (site != null)
			{
				IComponentChangeService componentChangeService = (IComponentChangeService)site.GetService(typeof(IComponentChangeService));
				if (componentChangeService != null)
				{
					componentChangeService.OnComponentChanging(this, null);
					componentChangeService.OnComponentChanged(this, null, null, null);
				}
			}
		}

		// Token: 0x17001232 RID: 4658
		// (get) Token: 0x06004A12 RID: 18962 RVA: 0x0013468E File Offset: 0x0013288E
		// (set) Token: 0x06004A13 RID: 18963 RVA: 0x00134696 File Offset: 0x00132896
		internal int NoComponentChangeEvents
		{
			get
			{
				return this.noComponentChange;
			}
			set
			{
				this.noComponentChange = value;
			}
		}

		// Token: 0x06004A14 RID: 18964 RVA: 0x0013469F File Offset: 0x0013289F
		private void StartEvents()
		{
			if (!this.GetAXHostState(WebBrowserHelper.sinkAttached))
			{
				this.SetAXHostState(WebBrowserHelper.sinkAttached, true);
				this.CreateSink();
			}
			this.ActiveXSite.StartEvents();
		}

		// Token: 0x06004A15 RID: 18965 RVA: 0x001346CB File Offset: 0x001328CB
		private void StopEvents()
		{
			if (this.GetAXHostState(WebBrowserHelper.sinkAttached))
			{
				this.SetAXHostState(WebBrowserHelper.sinkAttached, false);
				this.DetachSink();
			}
			this.ActiveXSite.StopEvents();
		}

		// Token: 0x06004A16 RID: 18966 RVA: 0x001346F7 File Offset: 0x001328F7
		private void TransitionFromPassiveToLoaded()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.Passive)
			{
				this.activeXInstance = UnsafeNativeMethods.CoCreateInstance(ref this.clsid, null, 1, ref NativeMethods.ActiveX.IID_IUnknown);
				this.ActiveXState = WebBrowserHelper.AXState.Loaded;
				this.AttachInterfacesInternal();
			}
		}

		// Token: 0x06004A17 RID: 18967 RVA: 0x00134728 File Offset: 0x00132928
		private void TransitionFromLoadedToPassive()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.Loaded)
			{
				int noComponentChangeEvents = this.NoComponentChangeEvents;
				this.NoComponentChangeEvents = noComponentChangeEvents + 1;
				try
				{
					if (this.activeXInstance != null)
					{
						this.DetachInterfacesInternal();
						Marshal.FinalReleaseComObject(this.activeXInstance);
						this.activeXInstance = null;
					}
				}
				finally
				{
					noComponentChangeEvents = this.NoComponentChangeEvents;
					this.NoComponentChangeEvents = noComponentChangeEvents - 1;
				}
				this.ActiveXState = WebBrowserHelper.AXState.Passive;
			}
		}

		// Token: 0x06004A18 RID: 18968 RVA: 0x0013479C File Offset: 0x0013299C
		private void TransitionFromLoadedToRunning()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.Loaded)
			{
				int num = 0;
				int miscStatus = this.axOleObject.GetMiscStatus(1, out num);
				if (NativeMethods.Succeeded(miscStatus) && (num & 131072) != 0)
				{
					this.axOleObject.SetClientSite(this.ActiveXSite);
				}
				if (!base.DesignMode)
				{
					this.StartEvents();
				}
				this.ActiveXState = WebBrowserHelper.AXState.Running;
			}
		}

		// Token: 0x06004A19 RID: 18969 RVA: 0x001347FC File Offset: 0x001329FC
		private void TransitionFromRunningToLoaded()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.Running)
			{
				this.StopEvents();
				WebBrowserContainer parentContainer = this.GetParentContainer();
				if (parentContainer != null)
				{
					parentContainer.RemoveControl(this);
				}
				this.axOleObject.SetClientSite(null);
				this.ActiveXState = WebBrowserHelper.AXState.Loaded;
			}
		}

		// Token: 0x06004A1A RID: 18970 RVA: 0x00134840 File Offset: 0x00132A40
		private void TransitionFromRunningToInPlaceActive()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.Running)
			{
				try
				{
					this.DoVerb(-5);
				}
				catch (Exception inner)
				{
					throw new TargetInvocationException(SR.GetString("AXNohWnd", new object[]
					{
						base.GetType().Name
					}), inner);
				}
				base.CreateControl(true);
				this.ActiveXState = WebBrowserHelper.AXState.InPlaceActive;
			}
		}

		// Token: 0x06004A1B RID: 18971 RVA: 0x001348A8 File Offset: 0x00132AA8
		private void TransitionFromInPlaceActiveToRunning()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.InPlaceActive)
			{
				ContainerControl containerControl = this.ContainingControl;
				if (containerControl != null && containerControl.ActiveControl == this)
				{
					containerControl.SetActiveControlInternal(null);
				}
				this.AXInPlaceObject.InPlaceDeactivate();
				this.ActiveXState = WebBrowserHelper.AXState.Running;
			}
		}

		// Token: 0x06004A1C RID: 18972 RVA: 0x001348EC File Offset: 0x00132AEC
		private void TransitionFromInPlaceActiveToUIActive()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.InPlaceActive)
			{
				try
				{
					this.DoVerb(-4);
				}
				catch (Exception inner)
				{
					throw new TargetInvocationException(SR.GetString("AXNohWnd", new object[]
					{
						base.GetType().Name
					}), inner);
				}
				this.ActiveXState = WebBrowserHelper.AXState.UIActive;
			}
		}

		// Token: 0x06004A1D RID: 18973 RVA: 0x0013494C File Offset: 0x00132B4C
		private void TransitionFromUIActiveToInPlaceActive()
		{
			if (this.ActiveXState == WebBrowserHelper.AXState.UIActive)
			{
				int num = this.AXInPlaceObject.UIDeactivate();
				this.ActiveXState = WebBrowserHelper.AXState.InPlaceActive;
			}
		}

		// Token: 0x17001233 RID: 4659
		// (get) Token: 0x06004A1E RID: 18974 RVA: 0x00134975 File Offset: 0x00132B75
		internal WebBrowserSiteBase ActiveXSite
		{
			get
			{
				if (this.axSite == null)
				{
					this.axSite = this.CreateWebBrowserSiteBase();
				}
				return this.axSite;
			}
		}

		// Token: 0x06004A1F RID: 18975 RVA: 0x00134994 File Offset: 0x00132B94
		private void AttachInterfacesInternal()
		{
			this.axOleObject = (UnsafeNativeMethods.IOleObject)this.activeXInstance;
			this.axOleInPlaceObject = (UnsafeNativeMethods.IOleInPlaceObject)this.activeXInstance;
			this.axOleInPlaceActiveObject = (UnsafeNativeMethods.IOleInPlaceActiveObject)this.activeXInstance;
			this.axOleControl = (UnsafeNativeMethods.IOleControl)this.activeXInstance;
			this.AttachInterfaces(this.activeXInstance);
		}

		// Token: 0x06004A20 RID: 18976 RVA: 0x001349F1 File Offset: 0x00132BF1
		private void DetachInterfacesInternal()
		{
			this.axOleObject = null;
			this.axOleInPlaceObject = null;
			this.axOleInPlaceActiveObject = null;
			this.axOleControl = null;
			this.DetachInterfaces();
		}

		// Token: 0x17001234 RID: 4660
		// (get) Token: 0x06004A21 RID: 18977 RVA: 0x00134A15 File Offset: 0x00132C15
		private EventHandler SelectionChangeHandler
		{
			get
			{
				if (this.selectionChangeHandler == null)
				{
					this.selectionChangeHandler = new EventHandler(this.OnNewSelection);
				}
				return this.selectionChangeHandler;
			}
		}

		// Token: 0x06004A22 RID: 18978 RVA: 0x00134A38 File Offset: 0x00132C38
		private void OnNewSelection(object sender, EventArgs e)
		{
			if (base.DesignMode)
			{
				ISelectionService selectionService = WebBrowserHelper.GetSelectionService(this);
				if (selectionService != null)
				{
					if (!selectionService.GetComponentSelected(this))
					{
						if (this.EditMode)
						{
							this.GetParentContainer().OnExitEditMode(this);
							this.SetEditMode(WebBrowserHelper.AXEditMode.None);
						}
						this.SetSelectionStyle(WebBrowserHelper.SelectionStyle.Selected);
						this.RemoveSelectionHandler();
						return;
					}
					PropertyDescriptor propertyDescriptor = TypeDescriptor.GetProperties(this)["SelectionStyle"];
					if (propertyDescriptor != null && propertyDescriptor.PropertyType == typeof(int))
					{
						int num = (int)propertyDescriptor.GetValue(this);
						if (num != (int)this.selectionStyle)
						{
							propertyDescriptor.SetValue(this, this.selectionStyle);
						}
					}
				}
			}
		}

		// Token: 0x06004A23 RID: 18979 RVA: 0x00134AE4 File Offset: 0x00132CE4
		private Size SetExtent(int width, int height)
		{
			NativeMethods.tagSIZEL tagSIZEL = new NativeMethods.tagSIZEL();
			tagSIZEL.cx = width;
			tagSIZEL.cy = height;
			bool flag = base.DesignMode;
			try
			{
				this.Pixel2hiMetric(tagSIZEL, tagSIZEL);
				this.axOleObject.SetExtent(1, tagSIZEL);
			}
			catch (COMException)
			{
				flag = true;
			}
			if (flag)
			{
				this.axOleObject.GetExtent(1, tagSIZEL);
				try
				{
					this.axOleObject.SetExtent(1, tagSIZEL);
				}
				catch (COMException ex)
				{
				}
			}
			return this.GetExtent();
		}

		// Token: 0x06004A24 RID: 18980 RVA: 0x00134B70 File Offset: 0x00132D70
		private Size GetExtent()
		{
			NativeMethods.tagSIZEL tagSIZEL = new NativeMethods.tagSIZEL();
			this.axOleObject.GetExtent(1, tagSIZEL);
			this.HiMetric2Pixel(tagSIZEL, tagSIZEL);
			return new Size(tagSIZEL.cx, tagSIZEL.cy);
		}

		// Token: 0x06004A25 RID: 18981 RVA: 0x00134BAC File Offset: 0x00132DAC
		private void HiMetric2Pixel(NativeMethods.tagSIZEL sz, NativeMethods.tagSIZEL szout)
		{
			NativeMethods._POINTL pointl = new NativeMethods._POINTL();
			pointl.x = sz.cx;
			pointl.y = sz.cy;
			NativeMethods.tagPOINTF tagPOINTF = new NativeMethods.tagPOINTF();
			((UnsafeNativeMethods.IOleControlSite)this.ActiveXSite).TransformCoords(pointl, tagPOINTF, 6);
			szout.cx = (int)tagPOINTF.x;
			szout.cy = (int)tagPOINTF.y;
		}

		// Token: 0x06004A26 RID: 18982 RVA: 0x00134C08 File Offset: 0x00132E08
		private void Pixel2hiMetric(NativeMethods.tagSIZEL sz, NativeMethods.tagSIZEL szout)
		{
			NativeMethods.tagPOINTF tagPOINTF = new NativeMethods.tagPOINTF();
			tagPOINTF.x = (float)sz.cx;
			tagPOINTF.y = (float)sz.cy;
			NativeMethods._POINTL pointl = new NativeMethods._POINTL();
			((UnsafeNativeMethods.IOleControlSite)this.ActiveXSite).TransformCoords(pointl, tagPOINTF, 10);
			szout.cx = pointl.x;
			szout.cy = pointl.y;
		}

		// Token: 0x17001235 RID: 4661
		// (get) Token: 0x06004A27 RID: 18983 RVA: 0x00134C63 File Offset: 0x00132E63
		private bool EditMode
		{
			get
			{
				return this.axEditMode > WebBrowserHelper.AXEditMode.None;
			}
		}

		// Token: 0x06004A28 RID: 18984 RVA: 0x00134C70 File Offset: 0x00132E70
		internal ContainerControl FindContainerControlInternal()
		{
			if (this.Site != null)
			{
				IDesignerHost designerHost = (IDesignerHost)this.Site.GetService(typeof(IDesignerHost));
				if (designerHost != null)
				{
					IComponent rootComponent = designerHost.RootComponent;
					if (rootComponent != null && rootComponent is ContainerControl)
					{
						return (ContainerControl)rootComponent;
					}
				}
			}
			ContainerControl containerControl = null;
			for (Control control = this; control != null; control = control.ParentInternal)
			{
				ContainerControl containerControl2 = control as ContainerControl;
				if (containerControl2 != null)
				{
					containerControl = containerControl2;
				}
			}
			if (containerControl == null)
			{
				containerControl = (Control.FromHandle(UnsafeNativeMethods.GetParent(new HandleRef(this, base.Handle))) as ContainerControl);
			}
			if (containerControl is Application.ParkingWindow)
			{
				containerControl = null;
			}
			this.SetAXHostState(WebBrowserHelper.recomputeContainingControl, containerControl == null);
			return containerControl;
		}

		// Token: 0x06004A29 RID: 18985 RVA: 0x00134D14 File Offset: 0x00132F14
		private void AmbientChanged(int dispid)
		{
			if (this.activeXInstance != null)
			{
				try
				{
					base.Invalidate();
					this.axOleControl.OnAmbientPropertyChange(dispid);
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsCriticalException(ex))
					{
						throw;
					}
				}
			}
		}

		// Token: 0x17001236 RID: 4662
		// (get) Token: 0x06004A2A RID: 18986 RVA: 0x00134D5C File Offset: 0x00132F5C
		internal UnsafeNativeMethods.IOleInPlaceObject AXInPlaceObject
		{
			get
			{
				return this.axOleInPlaceObject;
			}
		}

		// Token: 0x17001237 RID: 4663
		// (get) Token: 0x06004A2B RID: 18987 RVA: 0x00012135 File Offset: 0x00010335
		protected override Size DefaultSize
		{
			get
			{
				return new Size(75, 23);
			}
		}

		// Token: 0x06004A2C RID: 18988 RVA: 0x0000E244 File Offset: 0x0000C444
		protected override bool IsInputChar(char charCode)
		{
			return true;
		}

		// Token: 0x06004A2D RID: 18989 RVA: 0x00134D64 File Offset: 0x00132F64
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		protected override void OnHandleCreated(EventArgs e)
		{
			if (Application.OleRequired() != ApartmentState.STA)
			{
				throw new ThreadStateException(SR.GetString("ThreadMustBeSTA"));
			}
			base.OnHandleCreated(e);
			if (this.axReloadingState != WebBrowserHelper.AXState.Passive && this.axReloadingState != this.axState)
			{
				if (this.axState < this.axReloadingState)
				{
					this.TransitionUpTo(this.axReloadingState);
				}
				else
				{
					this.TransitionDownTo(this.axReloadingState);
				}
				this.axReloadingState = WebBrowserHelper.AXState.Passive;
			}
		}

		// Token: 0x17001238 RID: 4664
		// (get) Token: 0x06004A2E RID: 18990 RVA: 0x00012091 File Offset: 0x00010291
		// (set) Token: 0x06004A2F RID: 18991 RVA: 0x00012099 File Offset: 0x00010299
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Color BackColor
		{
			get
			{
				return base.BackColor;
			}
			set
			{
				base.BackColor = value;
			}
		}

		// Token: 0x17001239 RID: 4665
		// (get) Token: 0x06004A30 RID: 18992 RVA: 0x00012151 File Offset: 0x00010351
		// (set) Token: 0x06004A31 RID: 18993 RVA: 0x00012159 File Offset: 0x00010359
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Font Font
		{
			get
			{
				return base.Font;
			}
			set
			{
				base.Font = value;
			}
		}

		// Token: 0x1700123A RID: 4666
		// (get) Token: 0x06004A32 RID: 18994 RVA: 0x00012162 File Offset: 0x00010362
		// (set) Token: 0x06004A33 RID: 18995 RVA: 0x0001216A File Offset: 0x0001036A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Color ForeColor
		{
			get
			{
				return base.ForeColor;
			}
			set
			{
				base.ForeColor = value;
			}
		}

		// Token: 0x1700123B RID: 4667
		// (get) Token: 0x06004A34 RID: 18996 RVA: 0x000120C4 File Offset: 0x000102C4
		// (set) Token: 0x06004A35 RID: 18997 RVA: 0x000120CC File Offset: 0x000102CC
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new ImeMode ImeMode
		{
			get
			{
				return base.ImeMode;
			}
			set
			{
				base.ImeMode = value;
			}
		}

		// Token: 0x1700123C RID: 4668
		// (get) Token: 0x06004A36 RID: 18998 RVA: 0x000B0E0D File Offset: 0x000AF00D
		// (set) Token: 0x06004A37 RID: 18999 RVA: 0x00134DD4 File Offset: 0x00132FD4
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override bool AllowDrop
		{
			get
			{
				return base.AllowDrop;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserAllowDropNotSupported"));
			}
		}

		// Token: 0x1700123D RID: 4669
		// (get) Token: 0x06004A38 RID: 19000 RVA: 0x000120A2 File Offset: 0x000102A2
		// (set) Token: 0x06004A39 RID: 19001 RVA: 0x00134DE5 File Offset: 0x00132FE5
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Image BackgroundImage
		{
			get
			{
				return base.BackgroundImage;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserBackgroundImageNotSupported"));
			}
		}

		// Token: 0x1700123E RID: 4670
		// (get) Token: 0x06004A3A RID: 19002 RVA: 0x000120B3 File Offset: 0x000102B3
		// (set) Token: 0x06004A3B RID: 19003 RVA: 0x00134DF6 File Offset: 0x00132FF6
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override ImageLayout BackgroundImageLayout
		{
			get
			{
				return base.BackgroundImageLayout;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserBackgroundImageLayoutNotSupported"));
			}
		}

		// Token: 0x1700123F RID: 4671
		// (get) Token: 0x06004A3C RID: 19004 RVA: 0x00012113 File Offset: 0x00010313
		// (set) Token: 0x06004A3D RID: 19005 RVA: 0x00134E07 File Offset: 0x00133007
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public override Cursor Cursor
		{
			get
			{
				return base.Cursor;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserCursorNotSupported"));
			}
		}

		// Token: 0x17001240 RID: 4672
		// (get) Token: 0x06004A3E RID: 19006 RVA: 0x00012140 File Offset: 0x00010340
		// (set) Token: 0x06004A3F RID: 19007 RVA: 0x00134E18 File Offset: 0x00133018
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool Enabled
		{
			get
			{
				return base.Enabled;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserEnabledNotSupported"));
			}
		}

		// Token: 0x17001241 RID: 4673
		// (get) Token: 0x06004A40 RID: 19008 RVA: 0x0000E0D4 File Offset: 0x0000C2D4
		// (set) Token: 0x06004A41 RID: 19009 RVA: 0x00134E29 File Offset: 0x00133029
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[Localizable(false)]
		public override RightToLeft RightToLeft
		{
			get
			{
				return RightToLeft.No;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserRightToLeftNotSupported"));
			}
		}

		// Token: 0x17001242 RID: 4674
		// (get) Token: 0x06004A42 RID: 19010 RVA: 0x000E93BC File Offset: 0x000E75BC
		// (set) Token: 0x06004A43 RID: 19011 RVA: 0x00134E3A File Offset: 0x0013303A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		[Bindable(false)]
		public override string Text
		{
			get
			{
				return "";
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserTextNotSupported"));
			}
		}

		// Token: 0x17001243 RID: 4675
		// (get) Token: 0x06004A44 RID: 19012 RVA: 0x00134E4B File Offset: 0x0013304B
		// (set) Token: 0x06004A45 RID: 19013 RVA: 0x00134E53 File Offset: 0x00133053
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		[DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
		public new bool UseWaitCursor
		{
			get
			{
				return base.UseWaitCursor;
			}
			set
			{
				throw new NotSupportedException(SR.GetString("WebBrowserUseWaitCursorNotSupported"));
			}
		}

		// Token: 0x140003C4 RID: 964
		// (add) Token: 0x06004A46 RID: 19014 RVA: 0x00012336 File Offset: 0x00010536
		// (remove) Token: 0x06004A47 RID: 19015 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageLayoutChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"BackgroundImageLayoutChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003C5 RID: 965
		// (add) Token: 0x06004A48 RID: 19016 RVA: 0x00134E64 File Offset: 0x00133064
		// (remove) Token: 0x06004A49 RID: 19017 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Enter
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"Enter"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003C6 RID: 966
		// (add) Token: 0x06004A4A RID: 19018 RVA: 0x00134E83 File Offset: 0x00133083
		// (remove) Token: 0x06004A4B RID: 19019 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Leave
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"Leave"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003C7 RID: 967
		// (add) Token: 0x06004A4C RID: 19020 RVA: 0x00134EA2 File Offset: 0x001330A2
		// (remove) Token: 0x06004A4D RID: 19021 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseCaptureChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseCaptureChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003C8 RID: 968
		// (add) Token: 0x06004A4E RID: 19022 RVA: 0x000120D5 File Offset: 0x000102D5
		// (remove) Token: 0x06004A4F RID: 19023 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseClick
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseClick"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003C9 RID: 969
		// (add) Token: 0x06004A50 RID: 19024 RVA: 0x000120F4 File Offset: 0x000102F4
		// (remove) Token: 0x06004A51 RID: 19025 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDoubleClick
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseDoubleClick"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CA RID: 970
		// (add) Token: 0x06004A52 RID: 19026 RVA: 0x000122F8 File Offset: 0x000104F8
		// (remove) Token: 0x06004A53 RID: 19027 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackColorChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"BackColorChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CB RID: 971
		// (add) Token: 0x06004A54 RID: 19028 RVA: 0x00012317 File Offset: 0x00010517
		// (remove) Token: 0x06004A55 RID: 19029 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BackgroundImageChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"BackgroundImageChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CC RID: 972
		// (add) Token: 0x06004A56 RID: 19030 RVA: 0x00012355 File Offset: 0x00010555
		// (remove) Token: 0x06004A57 RID: 19031 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler BindingContextChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"BindingContextChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CD RID: 973
		// (add) Token: 0x06004A58 RID: 19032 RVA: 0x00012393 File Offset: 0x00010593
		// (remove) Token: 0x06004A59 RID: 19033 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler CursorChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"CursorChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CE RID: 974
		// (add) Token: 0x06004A5A RID: 19034 RVA: 0x000123B2 File Offset: 0x000105B2
		// (remove) Token: 0x06004A5B RID: 19035 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler EnabledChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"EnabledChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003CF RID: 975
		// (add) Token: 0x06004A5C RID: 19036 RVA: 0x000123D1 File Offset: 0x000105D1
		// (remove) Token: 0x06004A5D RID: 19037 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler FontChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"FontChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D0 RID: 976
		// (add) Token: 0x06004A5E RID: 19038 RVA: 0x000123F0 File Offset: 0x000105F0
		// (remove) Token: 0x06004A5F RID: 19039 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ForeColorChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"ForeColorChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D1 RID: 977
		// (add) Token: 0x06004A60 RID: 19040 RVA: 0x0001240F File Offset: 0x0001060F
		// (remove) Token: 0x06004A61 RID: 19041 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler RightToLeftChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"RightToLeftChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D2 RID: 978
		// (add) Token: 0x06004A62 RID: 19042 RVA: 0x0001242E File Offset: 0x0001062E
		// (remove) Token: 0x06004A63 RID: 19043 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler TextChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"TextChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D3 RID: 979
		// (add) Token: 0x06004A64 RID: 19044 RVA: 0x0001244D File Offset: 0x0001064D
		// (remove) Token: 0x06004A65 RID: 19045 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler Click
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"Click"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D4 RID: 980
		// (add) Token: 0x06004A66 RID: 19046 RVA: 0x0001246C File Offset: 0x0001066C
		// (remove) Token: 0x06004A67 RID: 19047 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event DragEventHandler DragDrop
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"DragDrop"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D5 RID: 981
		// (add) Token: 0x06004A68 RID: 19048 RVA: 0x0001248B File Offset: 0x0001068B
		// (remove) Token: 0x06004A69 RID: 19049 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event DragEventHandler DragEnter
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"DragEnter"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D6 RID: 982
		// (add) Token: 0x06004A6A RID: 19050 RVA: 0x000124AA File Offset: 0x000106AA
		// (remove) Token: 0x06004A6B RID: 19051 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event DragEventHandler DragOver
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"DragOver"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D7 RID: 983
		// (add) Token: 0x06004A6C RID: 19052 RVA: 0x000124C9 File Offset: 0x000106C9
		// (remove) Token: 0x06004A6D RID: 19053 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DragLeave
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"DragLeave"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D8 RID: 984
		// (add) Token: 0x06004A6E RID: 19054 RVA: 0x000124E8 File Offset: 0x000106E8
		// (remove) Token: 0x06004A6F RID: 19055 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event GiveFeedbackEventHandler GiveFeedback
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"GiveFeedback"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003D9 RID: 985
		// (add) Token: 0x06004A70 RID: 19056 RVA: 0x00012507 File Offset: 0x00010707
		// (remove) Token: 0x06004A71 RID: 19057 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event HelpEventHandler HelpRequested
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"HelpRequested"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DA RID: 986
		// (add) Token: 0x06004A72 RID: 19058 RVA: 0x00012526 File Offset: 0x00010726
		// (remove) Token: 0x06004A73 RID: 19059 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event PaintEventHandler Paint
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"Paint"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DB RID: 987
		// (add) Token: 0x06004A74 RID: 19060 RVA: 0x00012545 File Offset: 0x00010745
		// (remove) Token: 0x06004A75 RID: 19061 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event QueryContinueDragEventHandler QueryContinueDrag
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"QueryContinueDrag"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DC RID: 988
		// (add) Token: 0x06004A76 RID: 19062 RVA: 0x00012564 File Offset: 0x00010764
		// (remove) Token: 0x06004A77 RID: 19063 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event QueryAccessibilityHelpEventHandler QueryAccessibilityHelp
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"QueryAccessibilityHelp"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DD RID: 989
		// (add) Token: 0x06004A78 RID: 19064 RVA: 0x00012583 File Offset: 0x00010783
		// (remove) Token: 0x06004A79 RID: 19065 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler DoubleClick
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"DoubleClick"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DE RID: 990
		// (add) Token: 0x06004A7A RID: 19066 RVA: 0x000125A2 File Offset: 0x000107A2
		// (remove) Token: 0x06004A7B RID: 19067 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler ImeModeChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"ImeModeChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003DF RID: 991
		// (add) Token: 0x06004A7C RID: 19068 RVA: 0x000125C1 File Offset: 0x000107C1
		// (remove) Token: 0x06004A7D RID: 19069 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyDown
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"KeyDown"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E0 RID: 992
		// (add) Token: 0x06004A7E RID: 19070 RVA: 0x000125E0 File Offset: 0x000107E0
		// (remove) Token: 0x06004A7F RID: 19071 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyPressEventHandler KeyPress
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"KeyPress"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E1 RID: 993
		// (add) Token: 0x06004A80 RID: 19072 RVA: 0x000125FF File Offset: 0x000107FF
		// (remove) Token: 0x06004A81 RID: 19073 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event KeyEventHandler KeyUp
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"KeyUp"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E2 RID: 994
		// (add) Token: 0x06004A82 RID: 19074 RVA: 0x0001261E File Offset: 0x0001081E
		// (remove) Token: 0x06004A83 RID: 19075 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event LayoutEventHandler Layout
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"Layout"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E3 RID: 995
		// (add) Token: 0x06004A84 RID: 19076 RVA: 0x0001263D File Offset: 0x0001083D
		// (remove) Token: 0x06004A85 RID: 19077 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseDown
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseDown"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E4 RID: 996
		// (add) Token: 0x06004A86 RID: 19078 RVA: 0x0001265C File Offset: 0x0001085C
		// (remove) Token: 0x06004A87 RID: 19079 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseEnter
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseEnter"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E5 RID: 997
		// (add) Token: 0x06004A88 RID: 19080 RVA: 0x0001267B File Offset: 0x0001087B
		// (remove) Token: 0x06004A89 RID: 19081 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseLeave
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseLeave"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E6 RID: 998
		// (add) Token: 0x06004A8A RID: 19082 RVA: 0x0001269A File Offset: 0x0001089A
		// (remove) Token: 0x06004A8B RID: 19083 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler MouseHover
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseHover"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E7 RID: 999
		// (add) Token: 0x06004A8C RID: 19084 RVA: 0x000126B9 File Offset: 0x000108B9
		// (remove) Token: 0x06004A8D RID: 19085 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseMove
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseMove"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E8 RID: 1000
		// (add) Token: 0x06004A8E RID: 19086 RVA: 0x000126D8 File Offset: 0x000108D8
		// (remove) Token: 0x06004A8F RID: 19087 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseUp
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseUp"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003E9 RID: 1001
		// (add) Token: 0x06004A90 RID: 19088 RVA: 0x000126F7 File Offset: 0x000108F7
		// (remove) Token: 0x06004A91 RID: 19089 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event MouseEventHandler MouseWheel
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"MouseWheel"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003EA RID: 1002
		// (add) Token: 0x06004A92 RID: 19090 RVA: 0x00012716 File Offset: 0x00010916
		// (remove) Token: 0x06004A93 RID: 19091 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event UICuesEventHandler ChangeUICues
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"ChangeUICues"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x140003EB RID: 1003
		// (add) Token: 0x06004A94 RID: 19092 RVA: 0x00012735 File Offset: 0x00010935
		// (remove) Token: 0x06004A95 RID: 19093 RVA: 0x0000704A File Offset: 0x0000524A
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Never)]
		public new event EventHandler StyleChanged
		{
			add
			{
				throw new NotSupportedException(SR.GetString("AXAddInvalidEvent", new object[]
				{
					"StyleChanged"
				}));
			}
			remove
			{
			}
		}

		// Token: 0x04002720 RID: 10016
		private WebBrowserHelper.AXState axState;

		// Token: 0x04002721 RID: 10017
		private WebBrowserHelper.AXState axReloadingState;

		// Token: 0x04002722 RID: 10018
		private WebBrowserHelper.AXEditMode axEditMode;

		// Token: 0x04002723 RID: 10019
		private bool inRtlRecreate;

		// Token: 0x04002724 RID: 10020
		private BitVector32 axHostState;

		// Token: 0x04002725 RID: 10021
		private WebBrowserHelper.SelectionStyle selectionStyle;

		// Token: 0x04002726 RID: 10022
		private int noComponentChange;

		// Token: 0x04002727 RID: 10023
		private WebBrowserSiteBase axSite;

		// Token: 0x04002728 RID: 10024
		private ContainerControl containingControl;

		// Token: 0x04002729 RID: 10025
		private IntPtr hwndFocus = IntPtr.Zero;

		// Token: 0x0400272A RID: 10026
		private EventHandler selectionChangeHandler;

		// Token: 0x0400272B RID: 10027
		private Guid clsid;

		// Token: 0x0400272C RID: 10028
		private UnsafeNativeMethods.IOleObject axOleObject;

		// Token: 0x0400272D RID: 10029
		private UnsafeNativeMethods.IOleInPlaceObject axOleInPlaceObject;

		// Token: 0x0400272E RID: 10030
		private UnsafeNativeMethods.IOleInPlaceActiveObject axOleInPlaceActiveObject;

		// Token: 0x0400272F RID: 10031
		private UnsafeNativeMethods.IOleControl axOleControl;

		// Token: 0x04002730 RID: 10032
		private WebBrowserBase.WebBrowserBaseNativeWindow axWindow;

		// Token: 0x04002731 RID: 10033
		private Size webBrowserBaseChangingSize = Size.Empty;

		// Token: 0x04002732 RID: 10034
		private WebBrowserContainer wbContainer;

		// Token: 0x04002733 RID: 10035
		private bool ignoreDialogKeys;

		// Token: 0x04002734 RID: 10036
		internal WebBrowserContainer container;

		// Token: 0x04002735 RID: 10037
		internal object activeXInstance;

		// Token: 0x020007FE RID: 2046
		private class WebBrowserBaseNativeWindow : NativeWindow
		{
			// Token: 0x06006E48 RID: 28232 RVA: 0x00193F79 File Offset: 0x00192179
			public WebBrowserBaseNativeWindow(WebBrowserBase ax)
			{
				this.WebBrowserBase = ax;
			}

			// Token: 0x06006E49 RID: 28233 RVA: 0x00193F88 File Offset: 0x00192188
			protected override void WndProc(ref Message m)
			{
				int msg = m.Msg;
				if (msg == 70)
				{
					this.WmWindowPosChanging(ref m);
					return;
				}
				base.WndProc(ref m);
			}

			// Token: 0x06006E4A RID: 28234 RVA: 0x00193FB0 File Offset: 0x001921B0
			private unsafe void WmWindowPosChanging(ref Message m)
			{
				NativeMethods.WINDOWPOS* ptr = (NativeMethods.WINDOWPOS*)((void*)m.LParam);
				ptr->x = 0;
				ptr->y = 0;
				Size webBrowserBaseChangingSize = this.WebBrowserBase.webBrowserBaseChangingSize;
				if (webBrowserBaseChangingSize.Width == -1)
				{
					ptr->cx = this.WebBrowserBase.Width;
					ptr->cy = this.WebBrowserBase.Height;
				}
				else
				{
					ptr->cx = webBrowserBaseChangingSize.Width;
					ptr->cy = webBrowserBaseChangingSize.Height;
				}
				m.Result = (IntPtr)0;
			}

			// Token: 0x0400422C RID: 16940
			private WebBrowserBase WebBrowserBase;
		}
	}
}
