using System;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000269 RID: 617
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class HtmlDocument
	{
		// Token: 0x060024EC RID: 9452 RVA: 0x000B2CF0 File Offset: 0x000B0EF0
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal HtmlDocument(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLDocument doc)
		{
			this.htmlDocument2 = (UnsafeNativeMethods.IHTMLDocument2)doc;
			this.shimManager = shimManager;
		}

		// Token: 0x170008E1 RID: 2273
		// (get) Token: 0x060024ED RID: 9453 RVA: 0x000B2D0B File Offset: 0x000B0F0B
		internal UnsafeNativeMethods.IHTMLDocument2 NativeHtmlDocument2
		{
			get
			{
				return this.htmlDocument2;
			}
		}

		// Token: 0x170008E2 RID: 2274
		// (get) Token: 0x060024EE RID: 9454 RVA: 0x000B2D14 File Offset: 0x000B0F14
		private HtmlDocument.HtmlDocumentShim DocumentShim
		{
			get
			{
				if (this.ShimManager != null)
				{
					HtmlDocument.HtmlDocumentShim documentShim = this.ShimManager.GetDocumentShim(this);
					if (documentShim == null)
					{
						this.shimManager.AddDocumentShim(this);
						documentShim = this.ShimManager.GetDocumentShim(this);
					}
					return documentShim;
				}
				return null;
			}
		}

		// Token: 0x170008E3 RID: 2275
		// (get) Token: 0x060024EF RID: 9455 RVA: 0x000B2D55 File Offset: 0x000B0F55
		private HtmlShimManager ShimManager
		{
			get
			{
				return this.shimManager;
			}
		}

		// Token: 0x170008E4 RID: 2276
		// (get) Token: 0x060024F0 RID: 9456 RVA: 0x000B2D60 File Offset: 0x000B0F60
		public HtmlElement ActiveElement
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement activeElement = this.NativeHtmlDocument2.GetActiveElement();
				if (activeElement == null)
				{
					return null;
				}
				return new HtmlElement(this.ShimManager, activeElement);
			}
		}

		// Token: 0x170008E5 RID: 2277
		// (get) Token: 0x060024F1 RID: 9457 RVA: 0x000B2D8C File Offset: 0x000B0F8C
		public HtmlElement Body
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement body = this.NativeHtmlDocument2.GetBody();
				if (body == null)
				{
					return null;
				}
				return new HtmlElement(this.ShimManager, body);
			}
		}

		// Token: 0x170008E6 RID: 2278
		// (get) Token: 0x060024F2 RID: 9458 RVA: 0x000B2DB6 File Offset: 0x000B0FB6
		// (set) Token: 0x060024F3 RID: 9459 RVA: 0x000B2DC4 File Offset: 0x000B0FC4
		public string Domain
		{
			get
			{
				return this.NativeHtmlDocument2.GetDomain();
			}
			set
			{
				try
				{
					this.NativeHtmlDocument2.SetDomain(value);
				}
				catch (ArgumentException)
				{
					throw new ArgumentException(SR.GetString("HtmlDocumentInvalidDomain"));
				}
			}
		}

		// Token: 0x170008E7 RID: 2279
		// (get) Token: 0x060024F4 RID: 9460 RVA: 0x000B2E00 File Offset: 0x000B1000
		// (set) Token: 0x060024F5 RID: 9461 RVA: 0x000B2E0D File Offset: 0x000B100D
		public string Title
		{
			get
			{
				return this.NativeHtmlDocument2.GetTitle();
			}
			set
			{
				this.NativeHtmlDocument2.SetTitle(value);
			}
		}

		// Token: 0x170008E8 RID: 2280
		// (get) Token: 0x060024F6 RID: 9462 RVA: 0x000B2E1C File Offset: 0x000B101C
		public Uri Url
		{
			get
			{
				UnsafeNativeMethods.IHTMLLocation location = this.NativeHtmlDocument2.GetLocation();
				string text = (location == null) ? "" : location.GetHref();
				if (!string.IsNullOrEmpty(text))
				{
					return new Uri(text);
				}
				return null;
			}
		}

		// Token: 0x170008E9 RID: 2281
		// (get) Token: 0x060024F7 RID: 9463 RVA: 0x000B2E58 File Offset: 0x000B1058
		public HtmlWindow Window
		{
			get
			{
				UnsafeNativeMethods.IHTMLWindow2 parentWindow = this.NativeHtmlDocument2.GetParentWindow();
				if (parentWindow == null)
				{
					return null;
				}
				return new HtmlWindow(this.ShimManager, parentWindow);
			}
		}

		// Token: 0x170008EA RID: 2282
		// (get) Token: 0x060024F8 RID: 9464 RVA: 0x000B2E84 File Offset: 0x000B1084
		// (set) Token: 0x060024F9 RID: 9465 RVA: 0x000B2ECC File Offset: 0x000B10CC
		public Color BackColor
		{
			get
			{
				Color result = Color.Empty;
				try
				{
					result = this.ColorFromObject(this.NativeHtmlDocument2.GetBgColor());
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return result;
			}
			set
			{
				int num = (int)value.R << 16 | (int)value.G << 8 | (int)value.B;
				this.NativeHtmlDocument2.SetBgColor(num);
			}
		}

		// Token: 0x170008EB RID: 2283
		// (get) Token: 0x060024FA RID: 9466 RVA: 0x000B2F08 File Offset: 0x000B1108
		// (set) Token: 0x060024FB RID: 9467 RVA: 0x000B2F50 File Offset: 0x000B1150
		public Color ForeColor
		{
			get
			{
				Color result = Color.Empty;
				try
				{
					result = this.ColorFromObject(this.NativeHtmlDocument2.GetFgColor());
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return result;
			}
			set
			{
				int num = (int)value.R << 16 | (int)value.G << 8 | (int)value.B;
				this.NativeHtmlDocument2.SetFgColor(num);
			}
		}

		// Token: 0x170008EC RID: 2284
		// (get) Token: 0x060024FC RID: 9468 RVA: 0x000B2F8C File Offset: 0x000B118C
		// (set) Token: 0x060024FD RID: 9469 RVA: 0x000B2FD4 File Offset: 0x000B11D4
		public Color LinkColor
		{
			get
			{
				Color result = Color.Empty;
				try
				{
					result = this.ColorFromObject(this.NativeHtmlDocument2.GetLinkColor());
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return result;
			}
			set
			{
				int num = (int)value.R << 16 | (int)value.G << 8 | (int)value.B;
				this.NativeHtmlDocument2.SetLinkColor(num);
			}
		}

		// Token: 0x170008ED RID: 2285
		// (get) Token: 0x060024FE RID: 9470 RVA: 0x000B3010 File Offset: 0x000B1210
		// (set) Token: 0x060024FF RID: 9471 RVA: 0x000B3058 File Offset: 0x000B1258
		public Color ActiveLinkColor
		{
			get
			{
				Color result = Color.Empty;
				try
				{
					result = this.ColorFromObject(this.NativeHtmlDocument2.GetAlinkColor());
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return result;
			}
			set
			{
				int num = (int)value.R << 16 | (int)value.G << 8 | (int)value.B;
				this.NativeHtmlDocument2.SetAlinkColor(num);
			}
		}

		// Token: 0x170008EE RID: 2286
		// (get) Token: 0x06002500 RID: 9472 RVA: 0x000B3094 File Offset: 0x000B1294
		// (set) Token: 0x06002501 RID: 9473 RVA: 0x000B30DC File Offset: 0x000B12DC
		public Color VisitedLinkColor
		{
			get
			{
				Color result = Color.Empty;
				try
				{
					result = this.ColorFromObject(this.NativeHtmlDocument2.GetVlinkColor());
				}
				catch (Exception ex)
				{
					if (ClientUtils.IsSecurityOrCriticalException(ex))
					{
						throw;
					}
				}
				return result;
			}
			set
			{
				int num = (int)value.R << 16 | (int)value.G << 8 | (int)value.B;
				this.NativeHtmlDocument2.SetVlinkColor(num);
			}
		}

		// Token: 0x170008EF RID: 2287
		// (get) Token: 0x06002502 RID: 9474 RVA: 0x000B3117 File Offset: 0x000B1317
		public bool Focused
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLDocument4)this.NativeHtmlDocument2).HasFocus();
			}
		}

		// Token: 0x170008F0 RID: 2288
		// (get) Token: 0x06002503 RID: 9475 RVA: 0x000B3129 File Offset: 0x000B1329
		public object DomDocument
		{
			get
			{
				return this.NativeHtmlDocument2;
			}
		}

		// Token: 0x170008F1 RID: 2289
		// (get) Token: 0x06002504 RID: 9476 RVA: 0x000B3131 File Offset: 0x000B1331
		// (set) Token: 0x06002505 RID: 9477 RVA: 0x000B313E File Offset: 0x000B133E
		public string Cookie
		{
			get
			{
				return this.NativeHtmlDocument2.GetCookie();
			}
			set
			{
				this.NativeHtmlDocument2.SetCookie(value);
			}
		}

		// Token: 0x170008F2 RID: 2290
		// (get) Token: 0x06002506 RID: 9478 RVA: 0x000B314C File Offset: 0x000B134C
		// (set) Token: 0x06002507 RID: 9479 RVA: 0x000B3168 File Offset: 0x000B1368
		public bool RightToLeft
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).GetDir() == "rtl";
			}
			set
			{
				((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).SetDir(value ? "rtl" : "ltr");
			}
		}

		// Token: 0x170008F3 RID: 2291
		// (get) Token: 0x06002508 RID: 9480 RVA: 0x000B3189 File Offset: 0x000B1389
		// (set) Token: 0x06002509 RID: 9481 RVA: 0x000B3196 File Offset: 0x000B1396
		public string Encoding
		{
			get
			{
				return this.NativeHtmlDocument2.GetCharset();
			}
			set
			{
				this.NativeHtmlDocument2.SetCharset(value);
			}
		}

		// Token: 0x170008F4 RID: 2292
		// (get) Token: 0x0600250A RID: 9482 RVA: 0x000B31A4 File Offset: 0x000B13A4
		public string DefaultEncoding
		{
			get
			{
				return this.NativeHtmlDocument2.GetDefaultCharset();
			}
		}

		// Token: 0x170008F5 RID: 2293
		// (get) Token: 0x0600250B RID: 9483 RVA: 0x000B31B4 File Offset: 0x000B13B4
		public HtmlElementCollection All
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection all = this.NativeHtmlDocument2.GetAll();
				if (all == null)
				{
					return new HtmlElementCollection(this.ShimManager);
				}
				return new HtmlElementCollection(this.ShimManager, all);
			}
		}

		// Token: 0x170008F6 RID: 2294
		// (get) Token: 0x0600250C RID: 9484 RVA: 0x000B31E8 File Offset: 0x000B13E8
		public HtmlElementCollection Links
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection links = this.NativeHtmlDocument2.GetLinks();
				if (links == null)
				{
					return new HtmlElementCollection(this.ShimManager);
				}
				return new HtmlElementCollection(this.ShimManager, links);
			}
		}

		// Token: 0x170008F7 RID: 2295
		// (get) Token: 0x0600250D RID: 9485 RVA: 0x000B321C File Offset: 0x000B141C
		public HtmlElementCollection Images
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection images = this.NativeHtmlDocument2.GetImages();
				if (images == null)
				{
					return new HtmlElementCollection(this.ShimManager);
				}
				return new HtmlElementCollection(this.ShimManager, images);
			}
		}

		// Token: 0x170008F8 RID: 2296
		// (get) Token: 0x0600250E RID: 9486 RVA: 0x000B3250 File Offset: 0x000B1450
		public HtmlElementCollection Forms
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection forms = this.NativeHtmlDocument2.GetForms();
				if (forms == null)
				{
					return new HtmlElementCollection(this.ShimManager);
				}
				return new HtmlElementCollection(this.ShimManager, forms);
			}
		}

		// Token: 0x0600250F RID: 9487 RVA: 0x000B3284 File Offset: 0x000B1484
		public void Write(string text)
		{
			object[] psarray = new object[]
			{
				text
			};
			this.NativeHtmlDocument2.Write(psarray);
		}

		// Token: 0x06002510 RID: 9488 RVA: 0x000B32A9 File Offset: 0x000B14A9
		public void ExecCommand(string command, bool showUI, object value)
		{
			this.NativeHtmlDocument2.ExecCommand(command, showUI, value);
		}

		// Token: 0x06002511 RID: 9489 RVA: 0x000B32BA File Offset: 0x000B14BA
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public void Focus()
		{
			((UnsafeNativeMethods.IHTMLDocument4)this.NativeHtmlDocument2).Focus();
			((UnsafeNativeMethods.IHTMLDocument4)this.NativeHtmlDocument2).Focus();
		}

		// Token: 0x06002512 RID: 9490 RVA: 0x000B32DC File Offset: 0x000B14DC
		public HtmlElement GetElementById(string id)
		{
			UnsafeNativeMethods.IHTMLElement elementById = ((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).GetElementById(id);
			if (elementById == null)
			{
				return null;
			}
			return new HtmlElement(this.ShimManager, elementById);
		}

		// Token: 0x06002513 RID: 9491 RVA: 0x000B330C File Offset: 0x000B150C
		public HtmlElement GetElementFromPoint(Point point)
		{
			UnsafeNativeMethods.IHTMLElement ihtmlelement = this.NativeHtmlDocument2.ElementFromPoint(point.X, point.Y);
			if (ihtmlelement == null)
			{
				return null;
			}
			return new HtmlElement(this.ShimManager, ihtmlelement);
		}

		// Token: 0x06002514 RID: 9492 RVA: 0x000B3344 File Offset: 0x000B1544
		public HtmlElementCollection GetElementsByTagName(string tagName)
		{
			UnsafeNativeMethods.IHTMLElementCollection elementsByTagName = ((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).GetElementsByTagName(tagName);
			if (elementsByTagName == null)
			{
				return new HtmlElementCollection(this.ShimManager);
			}
			return new HtmlElementCollection(this.ShimManager, elementsByTagName);
		}

		// Token: 0x06002515 RID: 9493 RVA: 0x000B3380 File Offset: 0x000B1580
		public HtmlDocument OpenNew(bool replaceInHistory)
		{
			object name = replaceInHistory ? "replace" : "";
			object obj = null;
			object obj2 = this.NativeHtmlDocument2.Open("text/html", name, obj, obj);
			UnsafeNativeMethods.IHTMLDocument ihtmldocument = obj2 as UnsafeNativeMethods.IHTMLDocument;
			if (ihtmldocument == null)
			{
				return null;
			}
			return new HtmlDocument(this.ShimManager, ihtmldocument);
		}

		// Token: 0x06002516 RID: 9494 RVA: 0x000B33CC File Offset: 0x000B15CC
		public HtmlElement CreateElement(string elementTag)
		{
			UnsafeNativeMethods.IHTMLElement ihtmlelement = this.NativeHtmlDocument2.CreateElement(elementTag);
			if (ihtmlelement == null)
			{
				return null;
			}
			return new HtmlElement(this.ShimManager, ihtmlelement);
		}

		// Token: 0x06002517 RID: 9495 RVA: 0x000B33F8 File Offset: 0x000B15F8
		public object InvokeScript(string scriptName, object[] args)
		{
			object result = null;
			NativeMethods.tagDISPPARAMS tagDISPPARAMS = new NativeMethods.tagDISPPARAMS();
			tagDISPPARAMS.rgvarg = IntPtr.Zero;
			try
			{
				UnsafeNativeMethods.IDispatch dispatch = this.NativeHtmlDocument2.GetScript() as UnsafeNativeMethods.IDispatch;
				if (dispatch != null)
				{
					Guid empty = Guid.Empty;
					string[] rgszNames = new string[]
					{
						scriptName
					};
					int[] array = new int[]
					{
						-1
					};
					int idsOfNames = dispatch.GetIDsOfNames(ref empty, rgszNames, 1, SafeNativeMethods.GetThreadLCID(), array);
					if (NativeMethods.Succeeded(idsOfNames) && array[0] != -1)
					{
						if (args != null)
						{
							Array.Reverse(args);
						}
						tagDISPPARAMS.rgvarg = ((args == null) ? IntPtr.Zero : HtmlDocument.ArrayToVARIANTVector(args));
						tagDISPPARAMS.cArgs = ((args == null) ? 0 : args.Length);
						tagDISPPARAMS.rgdispidNamedArgs = IntPtr.Zero;
						tagDISPPARAMS.cNamedArgs = 0;
						object[] array2 = new object[1];
						if (dispatch.Invoke(array[0], ref empty, SafeNativeMethods.GetThreadLCID(), 1, tagDISPPARAMS, array2, new NativeMethods.tagEXCEPINFO(), null) == 0)
						{
							result = array2[0];
						}
					}
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
			finally
			{
				if (tagDISPPARAMS.rgvarg != IntPtr.Zero)
				{
					HtmlDocument.FreeVARIANTVector(tagDISPPARAMS.rgvarg, args.Length);
				}
			}
			return result;
		}

		// Token: 0x06002518 RID: 9496 RVA: 0x000B3530 File Offset: 0x000B1730
		public object InvokeScript(string scriptName)
		{
			return this.InvokeScript(scriptName, null);
		}

		// Token: 0x06002519 RID: 9497 RVA: 0x000B353C File Offset: 0x000B173C
		public void AttachEventHandler(string eventName, EventHandler eventHandler)
		{
			HtmlDocument.HtmlDocumentShim documentShim = this.DocumentShim;
			if (documentShim != null)
			{
				documentShim.AttachEventHandler(eventName, eventHandler);
			}
		}

		// Token: 0x0600251A RID: 9498 RVA: 0x000B355C File Offset: 0x000B175C
		public void DetachEventHandler(string eventName, EventHandler eventHandler)
		{
			HtmlDocument.HtmlDocumentShim documentShim = this.DocumentShim;
			if (documentShim != null)
			{
				documentShim.DetachEventHandler(eventName, eventHandler);
			}
		}

		// Token: 0x140001AA RID: 426
		// (add) Token: 0x0600251B RID: 9499 RVA: 0x000B357B File Offset: 0x000B177B
		// (remove) Token: 0x0600251C RID: 9500 RVA: 0x000B358E File Offset: 0x000B178E
		public event HtmlElementEventHandler Click
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventClick, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventClick, value);
			}
		}

		// Token: 0x140001AB RID: 427
		// (add) Token: 0x0600251D RID: 9501 RVA: 0x000B35A1 File Offset: 0x000B17A1
		// (remove) Token: 0x0600251E RID: 9502 RVA: 0x000B35B4 File Offset: 0x000B17B4
		public event HtmlElementEventHandler ContextMenuShowing
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventContextMenuShowing, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventContextMenuShowing, value);
			}
		}

		// Token: 0x140001AC RID: 428
		// (add) Token: 0x0600251F RID: 9503 RVA: 0x000B35C7 File Offset: 0x000B17C7
		// (remove) Token: 0x06002520 RID: 9504 RVA: 0x000B35DA File Offset: 0x000B17DA
		public event HtmlElementEventHandler Focusing
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventFocusing, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventFocusing, value);
			}
		}

		// Token: 0x140001AD RID: 429
		// (add) Token: 0x06002521 RID: 9505 RVA: 0x000B35ED File Offset: 0x000B17ED
		// (remove) Token: 0x06002522 RID: 9506 RVA: 0x000B3600 File Offset: 0x000B1800
		public event HtmlElementEventHandler LosingFocus
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventLosingFocus, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventLosingFocus, value);
			}
		}

		// Token: 0x140001AE RID: 430
		// (add) Token: 0x06002523 RID: 9507 RVA: 0x000B3613 File Offset: 0x000B1813
		// (remove) Token: 0x06002524 RID: 9508 RVA: 0x000B3626 File Offset: 0x000B1826
		public event HtmlElementEventHandler MouseDown
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventMouseDown, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventMouseDown, value);
			}
		}

		// Token: 0x140001AF RID: 431
		// (add) Token: 0x06002525 RID: 9509 RVA: 0x000B3639 File Offset: 0x000B1839
		// (remove) Token: 0x06002526 RID: 9510 RVA: 0x000B364C File Offset: 0x000B184C
		public event HtmlElementEventHandler MouseLeave
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventMouseLeave, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventMouseLeave, value);
			}
		}

		// Token: 0x140001B0 RID: 432
		// (add) Token: 0x06002527 RID: 9511 RVA: 0x000B365F File Offset: 0x000B185F
		// (remove) Token: 0x06002528 RID: 9512 RVA: 0x000B3672 File Offset: 0x000B1872
		public event HtmlElementEventHandler MouseMove
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventMouseMove, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventMouseMove, value);
			}
		}

		// Token: 0x140001B1 RID: 433
		// (add) Token: 0x06002529 RID: 9513 RVA: 0x000B3685 File Offset: 0x000B1885
		// (remove) Token: 0x0600252A RID: 9514 RVA: 0x000B3698 File Offset: 0x000B1898
		public event HtmlElementEventHandler MouseOver
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventMouseOver, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventMouseOver, value);
			}
		}

		// Token: 0x140001B2 RID: 434
		// (add) Token: 0x0600252B RID: 9515 RVA: 0x000B36AB File Offset: 0x000B18AB
		// (remove) Token: 0x0600252C RID: 9516 RVA: 0x000B36BE File Offset: 0x000B18BE
		public event HtmlElementEventHandler MouseUp
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventMouseUp, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventMouseUp, value);
			}
		}

		// Token: 0x140001B3 RID: 435
		// (add) Token: 0x0600252D RID: 9517 RVA: 0x000B36D1 File Offset: 0x000B18D1
		// (remove) Token: 0x0600252E RID: 9518 RVA: 0x000B36E4 File Offset: 0x000B18E4
		public event HtmlElementEventHandler Stop
		{
			add
			{
				this.DocumentShim.AddHandler(HtmlDocument.EventStop, value);
			}
			remove
			{
				this.DocumentShim.RemoveHandler(HtmlDocument.EventStop, value);
			}
		}

		// Token: 0x0600252F RID: 9519 RVA: 0x000B36F8 File Offset: 0x000B18F8
		internal unsafe static IntPtr ArrayToVARIANTVector(object[] args)
		{
			int num = args.Length;
			IntPtr intPtr = Marshal.AllocCoTaskMem(num * HtmlDocument.VariantSize);
			byte* ptr = (byte*)((void*)intPtr);
			for (int i = 0; i < num; i++)
			{
				Marshal.GetNativeVariantForObject(args[i], (IntPtr)((void*)(ptr + HtmlDocument.VariantSize * i)));
			}
			return intPtr;
		}

		// Token: 0x06002530 RID: 9520 RVA: 0x000B3740 File Offset: 0x000B1940
		internal unsafe static void FreeVARIANTVector(IntPtr mem, int len)
		{
			byte* ptr = (byte*)((void*)mem);
			for (int i = 0; i < len; i++)
			{
				SafeNativeMethods.VariantClear(new HandleRef(null, (IntPtr)((void*)(ptr + HtmlDocument.VariantSize * i))));
			}
			Marshal.FreeCoTaskMem(mem);
		}

		// Token: 0x06002531 RID: 9521 RVA: 0x000B3780 File Offset: 0x000B1980
		private Color ColorFromObject(object oColor)
		{
			try
			{
				if (oColor is string)
				{
					string text = oColor as string;
					int num = text.IndexOf('#');
					if (num >= 0)
					{
						string s = text.Substring(num + 1);
						return Color.FromArgb(255, Color.FromArgb(int.Parse(s, NumberStyles.HexNumber, CultureInfo.InvariantCulture)));
					}
					return Color.FromName(text);
				}
				else if (oColor is int)
				{
					return Color.FromArgb(255, Color.FromArgb((int)oColor));
				}
			}
			catch (Exception ex)
			{
				if (ClientUtils.IsSecurityOrCriticalException(ex))
				{
					throw;
				}
			}
			return Color.Empty;
		}

		// Token: 0x06002532 RID: 9522 RVA: 0x000B3828 File Offset: 0x000B1A28
		public static bool operator ==(HtmlDocument left, HtmlDocument right)
		{
			if (left == null != (right == null))
			{
				return false;
			}
			if (left == null)
			{
				return true;
			}
			IntPtr intPtr = IntPtr.Zero;
			IntPtr intPtr2 = IntPtr.Zero;
			bool result;
			try
			{
				intPtr = Marshal.GetIUnknownForObject(left.NativeHtmlDocument2);
				intPtr2 = Marshal.GetIUnknownForObject(right.NativeHtmlDocument2);
				result = (intPtr == intPtr2);
			}
			finally
			{
				if (intPtr != IntPtr.Zero)
				{
					Marshal.Release(intPtr);
				}
				if (intPtr2 != IntPtr.Zero)
				{
					Marshal.Release(intPtr2);
				}
			}
			return result;
		}

		// Token: 0x06002533 RID: 9523 RVA: 0x000B38B0 File Offset: 0x000B1AB0
		public static bool operator !=(HtmlDocument left, HtmlDocument right)
		{
			return !(left == right);
		}

		// Token: 0x06002534 RID: 9524 RVA: 0x000B38BC File Offset: 0x000B1ABC
		public override int GetHashCode()
		{
			if (this.htmlDocument2 != null)
			{
				return this.htmlDocument2.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002535 RID: 9525 RVA: 0x000B38D3 File Offset: 0x000B1AD3
		public override bool Equals(object obj)
		{
			return this == (HtmlDocument)obj;
		}

		// Token: 0x04000FED RID: 4077
		internal static object EventClick = new object();

		// Token: 0x04000FEE RID: 4078
		internal static object EventContextMenuShowing = new object();

		// Token: 0x04000FEF RID: 4079
		internal static object EventFocusing = new object();

		// Token: 0x04000FF0 RID: 4080
		internal static object EventLosingFocus = new object();

		// Token: 0x04000FF1 RID: 4081
		internal static object EventMouseDown = new object();

		// Token: 0x04000FF2 RID: 4082
		internal static object EventMouseLeave = new object();

		// Token: 0x04000FF3 RID: 4083
		internal static object EventMouseMove = new object();

		// Token: 0x04000FF4 RID: 4084
		internal static object EventMouseOver = new object();

		// Token: 0x04000FF5 RID: 4085
		internal static object EventMouseUp = new object();

		// Token: 0x04000FF6 RID: 4086
		internal static object EventStop = new object();

		// Token: 0x04000FF7 RID: 4087
		private UnsafeNativeMethods.IHTMLDocument2 htmlDocument2;

		// Token: 0x04000FF8 RID: 4088
		private HtmlShimManager shimManager;

		// Token: 0x04000FF9 RID: 4089
		private static readonly int VariantSize = (int)Marshal.OffsetOf(typeof(HtmlDocument.FindSizeOfVariant), "b");

		// Token: 0x020005E8 RID: 1512
		[StructLayout(LayoutKind.Sequential, Pack = 1)]
		private struct FindSizeOfVariant
		{
			// Token: 0x040039AC RID: 14764
			[MarshalAs(UnmanagedType.Struct)]
			public object var;

			// Token: 0x040039AD RID: 14765
			public byte b;
		}

		// Token: 0x020005E9 RID: 1513
		internal class HtmlDocumentShim : HtmlShim
		{
			// Token: 0x06005B08 RID: 23304 RVA: 0x0017E440 File Offset: 0x0017C640
			internal HtmlDocumentShim(HtmlDocument htmlDocument)
			{
				this.htmlDocument = htmlDocument;
				if (this.htmlDocument != null)
				{
					HtmlWindow window = htmlDocument.Window;
					if (window != null)
					{
						this.associatedWindow = window.NativeHtmlWindow;
					}
				}
			}

			// Token: 0x170015ED RID: 5613
			// (get) Token: 0x06005B09 RID: 23305 RVA: 0x0017E484 File Offset: 0x0017C684
			public override UnsafeNativeMethods.IHTMLWindow2 AssociatedWindow
			{
				get
				{
					return this.associatedWindow;
				}
			}

			// Token: 0x170015EE RID: 5614
			// (get) Token: 0x06005B0A RID: 23306 RVA: 0x0017E48C File Offset: 0x0017C68C
			public UnsafeNativeMethods.IHTMLDocument2 NativeHtmlDocument2
			{
				get
				{
					return this.htmlDocument.NativeHtmlDocument2;
				}
			}

			// Token: 0x170015EF RID: 5615
			// (get) Token: 0x06005B0B RID: 23307 RVA: 0x0017E499 File Offset: 0x0017C699
			internal HtmlDocument Document
			{
				get
				{
					return this.htmlDocument;
				}
			}

			// Token: 0x06005B0C RID: 23308 RVA: 0x0017E4A4 File Offset: 0x0017C6A4
			public override void AttachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy pdisp = base.AddEventProxy(eventName, eventHandler);
				bool flag = ((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).AttachEvent(eventName, pdisp);
			}

			// Token: 0x06005B0D RID: 23309 RVA: 0x0017E4D0 File Offset: 0x0017C6D0
			public override void DetachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy htmlToClrEventProxy = base.RemoveEventProxy(eventHandler);
				if (htmlToClrEventProxy != null)
				{
					((UnsafeNativeMethods.IHTMLDocument3)this.NativeHtmlDocument2).DetachEvent(eventName, htmlToClrEventProxy);
				}
			}

			// Token: 0x06005B0E RID: 23310 RVA: 0x0017E4FC File Offset: 0x0017C6FC
			public override void ConnectToEvents()
			{
				if (this.cookie == null || !this.cookie.Connected)
				{
					this.cookie = new AxHost.ConnectionPointCookie(this.NativeHtmlDocument2, new HtmlDocument.HTMLDocumentEvents2(this.htmlDocument), typeof(UnsafeNativeMethods.DHTMLDocumentEvents2), false);
					if (!this.cookie.Connected)
					{
						this.cookie = null;
					}
				}
			}

			// Token: 0x06005B0F RID: 23311 RVA: 0x0017E559 File Offset: 0x0017C759
			public override void DisconnectFromEvents()
			{
				if (this.cookie != null)
				{
					this.cookie.Disconnect();
					this.cookie = null;
				}
			}

			// Token: 0x06005B10 RID: 23312 RVA: 0x0017E575 File Offset: 0x0017C775
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				if (disposing)
				{
					if (this.htmlDocument != null)
					{
						Marshal.FinalReleaseComObject(this.htmlDocument.NativeHtmlDocument2);
					}
					this.htmlDocument = null;
				}
			}

			// Token: 0x06005B11 RID: 23313 RVA: 0x0017E499 File Offset: 0x0017C699
			protected override object GetEventSender()
			{
				return this.htmlDocument;
			}

			// Token: 0x040039AE RID: 14766
			private AxHost.ConnectionPointCookie cookie;

			// Token: 0x040039AF RID: 14767
			private HtmlDocument htmlDocument;

			// Token: 0x040039B0 RID: 14768
			private UnsafeNativeMethods.IHTMLWindow2 associatedWindow;
		}

		// Token: 0x020005EA RID: 1514
		[ClassInterface(ClassInterfaceType.None)]
		private class HTMLDocumentEvents2 : StandardOleMarshalObject, UnsafeNativeMethods.DHTMLDocumentEvents2
		{
			// Token: 0x06005B12 RID: 23314 RVA: 0x0017E5A7 File Offset: 0x0017C7A7
			public HTMLDocumentEvents2(HtmlDocument htmlDocument)
			{
				this.parent = htmlDocument;
			}

			// Token: 0x06005B13 RID: 23315 RVA: 0x0017E5B6 File Offset: 0x0017C7B6
			private void FireEvent(object key, EventArgs e)
			{
				if (this.parent != null)
				{
					this.parent.DocumentShim.FireEvent(key, e);
				}
			}

			// Token: 0x06005B14 RID: 23316 RVA: 0x0017E5D8 File Offset: 0x0017C7D8
			public bool onclick(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventClick, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B15 RID: 23317 RVA: 0x0017E60C File Offset: 0x0017C80C
			public bool oncontextmenu(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventContextMenuShowing, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B16 RID: 23318 RVA: 0x0017E640 File Offset: 0x0017C840
			public void onfocusin(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventFocusing, e);
			}

			// Token: 0x06005B17 RID: 23319 RVA: 0x0017E66C File Offset: 0x0017C86C
			public void onfocusout(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventLosingFocus, e);
			}

			// Token: 0x06005B18 RID: 23320 RVA: 0x0017E698 File Offset: 0x0017C898
			public void onmousemove(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventMouseMove, e);
			}

			// Token: 0x06005B19 RID: 23321 RVA: 0x0017E6C4 File Offset: 0x0017C8C4
			public void onmousedown(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventMouseDown, e);
			}

			// Token: 0x06005B1A RID: 23322 RVA: 0x0017E6F0 File Offset: 0x0017C8F0
			public void onmouseout(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventMouseLeave, e);
			}

			// Token: 0x06005B1B RID: 23323 RVA: 0x0017E71C File Offset: 0x0017C91C
			public void onmouseover(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventMouseOver, e);
			}

			// Token: 0x06005B1C RID: 23324 RVA: 0x0017E748 File Offset: 0x0017C948
			public void onmouseup(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventMouseUp, e);
			}

			// Token: 0x06005B1D RID: 23325 RVA: 0x0017E774 File Offset: 0x0017C974
			public bool onstop(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlDocument.EventStop, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B1E RID: 23326 RVA: 0x0017E7A8 File Offset: 0x0017C9A8
			public bool onhelp(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B1F RID: 23327 RVA: 0x0017E7D0 File Offset: 0x0017C9D0
			public bool ondblclick(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B20 RID: 23328 RVA: 0x0000704A File Offset: 0x0000524A
			public void onkeydown(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B21 RID: 23329 RVA: 0x0000704A File Offset: 0x0000524A
			public void onkeyup(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B22 RID: 23330 RVA: 0x0017E7F8 File Offset: 0x0017C9F8
			public bool onkeypress(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B23 RID: 23331 RVA: 0x0000704A File Offset: 0x0000524A
			public void onreadystatechange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B24 RID: 23332 RVA: 0x0017E820 File Offset: 0x0017CA20
			public bool onbeforeupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B25 RID: 23333 RVA: 0x0000704A File Offset: 0x0000524A
			public void onafterupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B26 RID: 23334 RVA: 0x0017E848 File Offset: 0x0017CA48
			public bool onrowexit(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B27 RID: 23335 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowenter(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B28 RID: 23336 RVA: 0x0017E870 File Offset: 0x0017CA70
			public bool ondragstart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B29 RID: 23337 RVA: 0x0017E898 File Offset: 0x0017CA98
			public bool onselectstart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B2A RID: 23338 RVA: 0x0017E8C0 File Offset: 0x0017CAC0
			public bool onerrorupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B2B RID: 23339 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowsdelete(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B2C RID: 23340 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowsinserted(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B2D RID: 23341 RVA: 0x0000704A File Offset: 0x0000524A
			public void oncellchange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B2E RID: 23342 RVA: 0x0000704A File Offset: 0x0000524A
			public void onpropertychange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B2F RID: 23343 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondatasetchanged(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B30 RID: 23344 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondataavailable(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B31 RID: 23345 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondatasetcomplete(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B32 RID: 23346 RVA: 0x0000704A File Offset: 0x0000524A
			public void onbeforeeditfocus(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B33 RID: 23347 RVA: 0x0000704A File Offset: 0x0000524A
			public void onselectionchange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B34 RID: 23348 RVA: 0x0017E8E8 File Offset: 0x0017CAE8
			public bool oncontrolselect(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B35 RID: 23349 RVA: 0x0017E910 File Offset: 0x0017CB10
			public bool onmousewheel(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B36 RID: 23350 RVA: 0x0000704A File Offset: 0x0000524A
			public void onactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B37 RID: 23351 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B38 RID: 23352 RVA: 0x0017E938 File Offset: 0x0017CB38
			public bool onbeforeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B39 RID: 23353 RVA: 0x0017E960 File Offset: 0x0017CB60
			public bool onbeforedeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x040039B1 RID: 14769
			private HtmlDocument parent;
		}
	}
}
