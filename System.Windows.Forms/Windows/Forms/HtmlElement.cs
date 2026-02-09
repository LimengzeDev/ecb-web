using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x0200026A RID: 618
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class HtmlElement
	{
		// Token: 0x06002537 RID: 9527 RVA: 0x000B3973 File Offset: 0x000B1B73
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal HtmlElement(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLElement element)
		{
			this.htmlElement = element;
			this.shimManager = shimManager;
		}

		// Token: 0x170008F9 RID: 2297
		// (get) Token: 0x06002538 RID: 9528 RVA: 0x000B398C File Offset: 0x000B1B8C
		public HtmlElementCollection All
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection ihtmlelementCollection = this.NativeHtmlElement.GetAll() as UnsafeNativeMethods.IHTMLElementCollection;
				if (ihtmlelementCollection == null)
				{
					return new HtmlElementCollection(this.shimManager);
				}
				return new HtmlElementCollection(this.shimManager, ihtmlelementCollection);
			}
		}

		// Token: 0x170008FA RID: 2298
		// (get) Token: 0x06002539 RID: 9529 RVA: 0x000B39C8 File Offset: 0x000B1BC8
		public HtmlElementCollection Children
		{
			get
			{
				UnsafeNativeMethods.IHTMLElementCollection ihtmlelementCollection = this.NativeHtmlElement.GetChildren() as UnsafeNativeMethods.IHTMLElementCollection;
				if (ihtmlelementCollection == null)
				{
					return new HtmlElementCollection(this.shimManager);
				}
				return new HtmlElementCollection(this.shimManager, ihtmlelementCollection);
			}
		}

		// Token: 0x170008FB RID: 2299
		// (get) Token: 0x0600253A RID: 9530 RVA: 0x000B3A01 File Offset: 0x000B1C01
		public bool CanHaveChildren
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).CanHaveChildren();
			}
		}

		// Token: 0x170008FC RID: 2300
		// (get) Token: 0x0600253B RID: 9531 RVA: 0x000B3A14 File Offset: 0x000B1C14
		public Rectangle ClientRectangle
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement2 ihtmlelement = (UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement;
				return new Rectangle(ihtmlelement.ClientLeft(), ihtmlelement.ClientTop(), ihtmlelement.ClientWidth(), ihtmlelement.ClientHeight());
			}
		}

		// Token: 0x170008FD RID: 2301
		// (get) Token: 0x0600253C RID: 9532 RVA: 0x000B3A4C File Offset: 0x000B1C4C
		public HtmlDocument Document
		{
			get
			{
				UnsafeNativeMethods.IHTMLDocument ihtmldocument = this.NativeHtmlElement.GetDocument() as UnsafeNativeMethods.IHTMLDocument;
				if (ihtmldocument == null)
				{
					return null;
				}
				return new HtmlDocument(this.shimManager, ihtmldocument);
			}
		}

		// Token: 0x170008FE RID: 2302
		// (get) Token: 0x0600253D RID: 9533 RVA: 0x000B3A7B File Offset: 0x000B1C7B
		// (set) Token: 0x0600253E RID: 9534 RVA: 0x000B3A90 File Offset: 0x000B1C90
		public bool Enabled
		{
			get
			{
				return !((UnsafeNativeMethods.IHTMLElement3)this.NativeHtmlElement).GetDisabled();
			}
			set
			{
				((UnsafeNativeMethods.IHTMLElement3)this.NativeHtmlElement).SetDisabled(!value);
			}
		}

		// Token: 0x170008FF RID: 2303
		// (get) Token: 0x0600253F RID: 9535 RVA: 0x000B3AA8 File Offset: 0x000B1CA8
		private HtmlElement.HtmlElementShim ElementShim
		{
			get
			{
				if (this.ShimManager != null)
				{
					HtmlElement.HtmlElementShim elementShim = this.ShimManager.GetElementShim(this);
					if (elementShim == null)
					{
						this.shimManager.AddElementShim(this);
						elementShim = this.ShimManager.GetElementShim(this);
					}
					return elementShim;
				}
				return null;
			}
		}

		// Token: 0x17000900 RID: 2304
		// (get) Token: 0x06002540 RID: 9536 RVA: 0x000B3AEC File Offset: 0x000B1CEC
		public HtmlElement FirstChild
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement ihtmlelement = null;
				UnsafeNativeMethods.IHTMLDOMNode ihtmldomnode = this.NativeHtmlElement as UnsafeNativeMethods.IHTMLDOMNode;
				if (ihtmldomnode != null)
				{
					ihtmlelement = (ihtmldomnode.FirstChild() as UnsafeNativeMethods.IHTMLElement);
				}
				if (ihtmlelement == null)
				{
					return null;
				}
				return new HtmlElement(this.shimManager, ihtmlelement);
			}
		}

		// Token: 0x17000901 RID: 2305
		// (get) Token: 0x06002541 RID: 9537 RVA: 0x000B3B27 File Offset: 0x000B1D27
		// (set) Token: 0x06002542 RID: 9538 RVA: 0x000B3B34 File Offset: 0x000B1D34
		public string Id
		{
			get
			{
				return this.NativeHtmlElement.GetId();
			}
			set
			{
				this.NativeHtmlElement.SetId(value);
			}
		}

		// Token: 0x17000902 RID: 2306
		// (get) Token: 0x06002543 RID: 9539 RVA: 0x000B3B42 File Offset: 0x000B1D42
		// (set) Token: 0x06002544 RID: 9540 RVA: 0x000B3B50 File Offset: 0x000B1D50
		public string InnerHtml
		{
			get
			{
				return this.NativeHtmlElement.GetInnerHTML();
			}
			set
			{
				try
				{
					this.NativeHtmlElement.SetInnerHTML(value);
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode == -2146827688)
					{
						throw new NotSupportedException(SR.GetString("HtmlElementPropertyNotSupported"));
					}
					throw;
				}
			}
		}

		// Token: 0x17000903 RID: 2307
		// (get) Token: 0x06002545 RID: 9541 RVA: 0x000B3B9C File Offset: 0x000B1D9C
		// (set) Token: 0x06002546 RID: 9542 RVA: 0x000B3BAC File Offset: 0x000B1DAC
		public string InnerText
		{
			get
			{
				return this.NativeHtmlElement.GetInnerText();
			}
			set
			{
				try
				{
					this.NativeHtmlElement.SetInnerText(value);
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode == -2146827688)
					{
						throw new NotSupportedException(SR.GetString("HtmlElementPropertyNotSupported"));
					}
					throw;
				}
			}
		}

		// Token: 0x17000904 RID: 2308
		// (get) Token: 0x06002547 RID: 9543 RVA: 0x000B3BF8 File Offset: 0x000B1DF8
		// (set) Token: 0x06002548 RID: 9544 RVA: 0x000B3C05 File Offset: 0x000B1E05
		public string Name
		{
			get
			{
				return this.GetAttribute("Name");
			}
			set
			{
				this.SetAttribute("Name", value);
			}
		}

		// Token: 0x17000905 RID: 2309
		// (get) Token: 0x06002549 RID: 9545 RVA: 0x000B3C13 File Offset: 0x000B1E13
		private UnsafeNativeMethods.IHTMLElement NativeHtmlElement
		{
			get
			{
				return this.htmlElement;
			}
		}

		// Token: 0x17000906 RID: 2310
		// (get) Token: 0x0600254A RID: 9546 RVA: 0x000B3C1C File Offset: 0x000B1E1C
		public HtmlElement NextSibling
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement ihtmlelement = null;
				UnsafeNativeMethods.IHTMLDOMNode ihtmldomnode = this.NativeHtmlElement as UnsafeNativeMethods.IHTMLDOMNode;
				if (ihtmldomnode != null)
				{
					ihtmlelement = (ihtmldomnode.NextSibling() as UnsafeNativeMethods.IHTMLElement);
				}
				if (ihtmlelement == null)
				{
					return null;
				}
				return new HtmlElement(this.shimManager, ihtmlelement);
			}
		}

		// Token: 0x17000907 RID: 2311
		// (get) Token: 0x0600254B RID: 9547 RVA: 0x000B3C57 File Offset: 0x000B1E57
		public Rectangle OffsetRectangle
		{
			get
			{
				return new Rectangle(this.NativeHtmlElement.GetOffsetLeft(), this.NativeHtmlElement.GetOffsetTop(), this.NativeHtmlElement.GetOffsetWidth(), this.NativeHtmlElement.GetOffsetHeight());
			}
		}

		// Token: 0x17000908 RID: 2312
		// (get) Token: 0x0600254C RID: 9548 RVA: 0x000B3C8C File Offset: 0x000B1E8C
		public HtmlElement OffsetParent
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement offsetParent = this.NativeHtmlElement.GetOffsetParent();
				if (offsetParent == null)
				{
					return null;
				}
				return new HtmlElement(this.shimManager, offsetParent);
			}
		}

		// Token: 0x17000909 RID: 2313
		// (get) Token: 0x0600254D RID: 9549 RVA: 0x000B3CB6 File Offset: 0x000B1EB6
		// (set) Token: 0x0600254E RID: 9550 RVA: 0x000B3CC4 File Offset: 0x000B1EC4
		public string OuterHtml
		{
			get
			{
				return this.NativeHtmlElement.GetOuterHTML();
			}
			set
			{
				try
				{
					this.NativeHtmlElement.SetOuterHTML(value);
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode == -2146827688)
					{
						throw new NotSupportedException(SR.GetString("HtmlElementPropertyNotSupported"));
					}
					throw;
				}
			}
		}

		// Token: 0x1700090A RID: 2314
		// (get) Token: 0x0600254F RID: 9551 RVA: 0x000B3D10 File Offset: 0x000B1F10
		// (set) Token: 0x06002550 RID: 9552 RVA: 0x000B3D20 File Offset: 0x000B1F20
		public string OuterText
		{
			get
			{
				return this.NativeHtmlElement.GetOuterText();
			}
			set
			{
				try
				{
					this.NativeHtmlElement.SetOuterText(value);
				}
				catch (COMException ex)
				{
					if (ex.ErrorCode == -2146827688)
					{
						throw new NotSupportedException(SR.GetString("HtmlElementPropertyNotSupported"));
					}
					throw;
				}
			}
		}

		// Token: 0x1700090B RID: 2315
		// (get) Token: 0x06002551 RID: 9553 RVA: 0x000B3D6C File Offset: 0x000B1F6C
		public HtmlElement Parent
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement parentElement = this.NativeHtmlElement.GetParentElement();
				if (parentElement == null)
				{
					return null;
				}
				return new HtmlElement(this.shimManager, parentElement);
			}
		}

		// Token: 0x1700090C RID: 2316
		// (get) Token: 0x06002552 RID: 9554 RVA: 0x000B3D98 File Offset: 0x000B1F98
		public Rectangle ScrollRectangle
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement2 ihtmlelement = (UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement;
				return new Rectangle(ihtmlelement.GetScrollLeft(), ihtmlelement.GetScrollTop(), ihtmlelement.GetScrollWidth(), ihtmlelement.GetScrollHeight());
			}
		}

		// Token: 0x1700090D RID: 2317
		// (get) Token: 0x06002553 RID: 9555 RVA: 0x000B3DCE File Offset: 0x000B1FCE
		// (set) Token: 0x06002554 RID: 9556 RVA: 0x000B3DE0 File Offset: 0x000B1FE0
		public int ScrollLeft
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).GetScrollLeft();
			}
			set
			{
				((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).SetScrollLeft(value);
			}
		}

		// Token: 0x1700090E RID: 2318
		// (get) Token: 0x06002555 RID: 9557 RVA: 0x000B3DF3 File Offset: 0x000B1FF3
		// (set) Token: 0x06002556 RID: 9558 RVA: 0x000B3E05 File Offset: 0x000B2005
		public int ScrollTop
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).GetScrollTop();
			}
			set
			{
				((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).SetScrollTop(value);
			}
		}

		// Token: 0x1700090F RID: 2319
		// (get) Token: 0x06002557 RID: 9559 RVA: 0x000B3E18 File Offset: 0x000B2018
		private HtmlShimManager ShimManager
		{
			get
			{
				return this.shimManager;
			}
		}

		// Token: 0x17000910 RID: 2320
		// (get) Token: 0x06002558 RID: 9560 RVA: 0x000B3E20 File Offset: 0x000B2020
		// (set) Token: 0x06002559 RID: 9561 RVA: 0x000B3E32 File Offset: 0x000B2032
		public string Style
		{
			get
			{
				return this.NativeHtmlElement.GetStyle().GetCssText();
			}
			set
			{
				this.NativeHtmlElement.GetStyle().SetCssText(value);
			}
		}

		// Token: 0x17000911 RID: 2321
		// (get) Token: 0x0600255A RID: 9562 RVA: 0x000B3E45 File Offset: 0x000B2045
		public string TagName
		{
			get
			{
				return this.NativeHtmlElement.GetTagName();
			}
		}

		// Token: 0x17000912 RID: 2322
		// (get) Token: 0x0600255B RID: 9563 RVA: 0x000B3E52 File Offset: 0x000B2052
		// (set) Token: 0x0600255C RID: 9564 RVA: 0x000B3E64 File Offset: 0x000B2064
		public short TabIndex
		{
			get
			{
				return ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).GetTabIndex();
			}
			set
			{
				((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).SetTabIndex((int)value);
			}
		}

		// Token: 0x17000913 RID: 2323
		// (get) Token: 0x0600255D RID: 9565 RVA: 0x000B3E77 File Offset: 0x000B2077
		public object DomElement
		{
			get
			{
				return this.NativeHtmlElement;
			}
		}

		// Token: 0x0600255E RID: 9566 RVA: 0x000B3E7F File Offset: 0x000B207F
		public HtmlElement AppendChild(HtmlElement newElement)
		{
			return this.InsertAdjacentElement(HtmlElementInsertionOrientation.BeforeEnd, newElement);
		}

		// Token: 0x0600255F RID: 9567 RVA: 0x000B3E89 File Offset: 0x000B2089
		public void AttachEventHandler(string eventName, EventHandler eventHandler)
		{
			this.ElementShim.AttachEventHandler(eventName, eventHandler);
		}

		// Token: 0x06002560 RID: 9568 RVA: 0x000B3E98 File Offset: 0x000B2098
		public void DetachEventHandler(string eventName, EventHandler eventHandler)
		{
			this.ElementShim.DetachEventHandler(eventName, eventHandler);
		}

		// Token: 0x06002561 RID: 9569 RVA: 0x000B3EA8 File Offset: 0x000B20A8
		public void Focus()
		{
			try
			{
				((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).Focus();
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2146826178)
				{
					throw new NotSupportedException(SR.GetString("HtmlElementMethodNotSupported"));
				}
				throw;
			}
		}

		// Token: 0x06002562 RID: 9570 RVA: 0x000B3EF8 File Offset: 0x000B20F8
		public string GetAttribute(string attributeName)
		{
			object attribute = this.NativeHtmlElement.GetAttribute(attributeName, 0);
			if (attribute != null)
			{
				return attribute.ToString();
			}
			return "";
		}

		// Token: 0x06002563 RID: 9571 RVA: 0x000B3F24 File Offset: 0x000B2124
		public HtmlElementCollection GetElementsByTagName(string tagName)
		{
			UnsafeNativeMethods.IHTMLElementCollection elementsByTagName = ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).GetElementsByTagName(tagName);
			if (elementsByTagName == null)
			{
				return new HtmlElementCollection(this.shimManager);
			}
			return new HtmlElementCollection(this.shimManager, elementsByTagName);
		}

		// Token: 0x06002564 RID: 9572 RVA: 0x000B3F60 File Offset: 0x000B2160
		public HtmlElement InsertAdjacentElement(HtmlElementInsertionOrientation orient, HtmlElement newElement)
		{
			UnsafeNativeMethods.IHTMLElement ihtmlelement = ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).InsertAdjacentElement(orient.ToString(), (UnsafeNativeMethods.IHTMLElement)newElement.DomElement);
			if (ihtmlelement == null)
			{
				return null;
			}
			return new HtmlElement(this.shimManager, ihtmlelement);
		}

		// Token: 0x06002565 RID: 9573 RVA: 0x000B3FA7 File Offset: 0x000B21A7
		public object InvokeMember(string methodName)
		{
			return this.InvokeMember(methodName, null);
		}

		// Token: 0x06002566 RID: 9574 RVA: 0x000B3FB4 File Offset: 0x000B21B4
		public object InvokeMember(string methodName, params object[] parameter)
		{
			object result = null;
			NativeMethods.tagDISPPARAMS tagDISPPARAMS = new NativeMethods.tagDISPPARAMS();
			tagDISPPARAMS.rgvarg = IntPtr.Zero;
			try
			{
				UnsafeNativeMethods.IDispatch dispatch = this.NativeHtmlElement as UnsafeNativeMethods.IDispatch;
				if (dispatch != null)
				{
					Guid empty = Guid.Empty;
					string[] rgszNames = new string[]
					{
						methodName
					};
					int[] array = new int[]
					{
						-1
					};
					int idsOfNames = dispatch.GetIDsOfNames(ref empty, rgszNames, 1, SafeNativeMethods.GetThreadLCID(), array);
					if (NativeMethods.Succeeded(idsOfNames) && array[0] != -1)
					{
						if (parameter != null)
						{
							Array.Reverse(parameter);
						}
						tagDISPPARAMS.rgvarg = ((parameter == null) ? IntPtr.Zero : HtmlDocument.ArrayToVARIANTVector(parameter));
						tagDISPPARAMS.cArgs = ((parameter == null) ? 0 : parameter.Length);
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
					HtmlDocument.FreeVARIANTVector(tagDISPPARAMS.rgvarg, parameter.Length);
				}
			}
			return result;
		}

		// Token: 0x06002567 RID: 9575 RVA: 0x000B40E8 File Offset: 0x000B22E8
		public void RemoveFocus()
		{
			((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).Blur();
		}

		// Token: 0x06002568 RID: 9576 RVA: 0x000B40FA File Offset: 0x000B22FA
		public void RaiseEvent(string eventName)
		{
			((UnsafeNativeMethods.IHTMLElement3)this.NativeHtmlElement).FireEvent(eventName, IntPtr.Zero);
		}

		// Token: 0x06002569 RID: 9577 RVA: 0x000B4113 File Offset: 0x000B2313
		public void ScrollIntoView(bool alignWithTop)
		{
			this.NativeHtmlElement.ScrollIntoView(alignWithTop);
		}

		// Token: 0x0600256A RID: 9578 RVA: 0x000B4128 File Offset: 0x000B2328
		public void SetAttribute(string attributeName, string value)
		{
			try
			{
				this.NativeHtmlElement.SetAttribute(attributeName, value, 0);
			}
			catch (COMException ex)
			{
				if (ex.ErrorCode == -2147352567)
				{
					throw new NotSupportedException(SR.GetString("HtmlElementAttributeNotSupported"));
				}
				throw;
			}
		}

		// Token: 0x140001B4 RID: 436
		// (add) Token: 0x0600256B RID: 9579 RVA: 0x000B4178 File Offset: 0x000B2378
		// (remove) Token: 0x0600256C RID: 9580 RVA: 0x000B418B File Offset: 0x000B238B
		public event HtmlElementEventHandler Click
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventClick, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventClick, value);
			}
		}

		// Token: 0x140001B5 RID: 437
		// (add) Token: 0x0600256D RID: 9581 RVA: 0x000B419E File Offset: 0x000B239E
		// (remove) Token: 0x0600256E RID: 9582 RVA: 0x000B41B1 File Offset: 0x000B23B1
		public event HtmlElementEventHandler DoubleClick
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventDoubleClick, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventDoubleClick, value);
			}
		}

		// Token: 0x140001B6 RID: 438
		// (add) Token: 0x0600256F RID: 9583 RVA: 0x000B41C4 File Offset: 0x000B23C4
		// (remove) Token: 0x06002570 RID: 9584 RVA: 0x000B41D7 File Offset: 0x000B23D7
		public event HtmlElementEventHandler Drag
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventDrag, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventDrag, value);
			}
		}

		// Token: 0x140001B7 RID: 439
		// (add) Token: 0x06002571 RID: 9585 RVA: 0x000B41EA File Offset: 0x000B23EA
		// (remove) Token: 0x06002572 RID: 9586 RVA: 0x000B41FD File Offset: 0x000B23FD
		public event HtmlElementEventHandler DragEnd
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventDragEnd, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventDragEnd, value);
			}
		}

		// Token: 0x140001B8 RID: 440
		// (add) Token: 0x06002573 RID: 9587 RVA: 0x000B4210 File Offset: 0x000B2410
		// (remove) Token: 0x06002574 RID: 9588 RVA: 0x000B4223 File Offset: 0x000B2423
		public event HtmlElementEventHandler DragLeave
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventDragLeave, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventDragLeave, value);
			}
		}

		// Token: 0x140001B9 RID: 441
		// (add) Token: 0x06002575 RID: 9589 RVA: 0x000B4236 File Offset: 0x000B2436
		// (remove) Token: 0x06002576 RID: 9590 RVA: 0x000B4249 File Offset: 0x000B2449
		public event HtmlElementEventHandler DragOver
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventDragOver, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventDragOver, value);
			}
		}

		// Token: 0x140001BA RID: 442
		// (add) Token: 0x06002577 RID: 9591 RVA: 0x000B425C File Offset: 0x000B245C
		// (remove) Token: 0x06002578 RID: 9592 RVA: 0x000B426F File Offset: 0x000B246F
		public event HtmlElementEventHandler Focusing
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventFocusing, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventFocusing, value);
			}
		}

		// Token: 0x140001BB RID: 443
		// (add) Token: 0x06002579 RID: 9593 RVA: 0x000B4282 File Offset: 0x000B2482
		// (remove) Token: 0x0600257A RID: 9594 RVA: 0x000B4295 File Offset: 0x000B2495
		public event HtmlElementEventHandler GotFocus
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventGotFocus, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventGotFocus, value);
			}
		}

		// Token: 0x140001BC RID: 444
		// (add) Token: 0x0600257B RID: 9595 RVA: 0x000B42A8 File Offset: 0x000B24A8
		// (remove) Token: 0x0600257C RID: 9596 RVA: 0x000B42BB File Offset: 0x000B24BB
		public event HtmlElementEventHandler LosingFocus
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventLosingFocus, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventLosingFocus, value);
			}
		}

		// Token: 0x140001BD RID: 445
		// (add) Token: 0x0600257D RID: 9597 RVA: 0x000B42CE File Offset: 0x000B24CE
		// (remove) Token: 0x0600257E RID: 9598 RVA: 0x000B42E1 File Offset: 0x000B24E1
		public event HtmlElementEventHandler LostFocus
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventLostFocus, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventLostFocus, value);
			}
		}

		// Token: 0x140001BE RID: 446
		// (add) Token: 0x0600257F RID: 9599 RVA: 0x000B42F4 File Offset: 0x000B24F4
		// (remove) Token: 0x06002580 RID: 9600 RVA: 0x000B4307 File Offset: 0x000B2507
		public event HtmlElementEventHandler KeyDown
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventKeyDown, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventKeyDown, value);
			}
		}

		// Token: 0x140001BF RID: 447
		// (add) Token: 0x06002581 RID: 9601 RVA: 0x000B431A File Offset: 0x000B251A
		// (remove) Token: 0x06002582 RID: 9602 RVA: 0x000B432D File Offset: 0x000B252D
		public event HtmlElementEventHandler KeyPress
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventKeyPress, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventKeyPress, value);
			}
		}

		// Token: 0x140001C0 RID: 448
		// (add) Token: 0x06002583 RID: 9603 RVA: 0x000B4340 File Offset: 0x000B2540
		// (remove) Token: 0x06002584 RID: 9604 RVA: 0x000B4353 File Offset: 0x000B2553
		public event HtmlElementEventHandler KeyUp
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventKeyUp, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventKeyUp, value);
			}
		}

		// Token: 0x140001C1 RID: 449
		// (add) Token: 0x06002585 RID: 9605 RVA: 0x000B4366 File Offset: 0x000B2566
		// (remove) Token: 0x06002586 RID: 9606 RVA: 0x000B4379 File Offset: 0x000B2579
		public event HtmlElementEventHandler MouseMove
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseMove, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseMove, value);
			}
		}

		// Token: 0x140001C2 RID: 450
		// (add) Token: 0x06002587 RID: 9607 RVA: 0x000B438C File Offset: 0x000B258C
		// (remove) Token: 0x06002588 RID: 9608 RVA: 0x000B439F File Offset: 0x000B259F
		public event HtmlElementEventHandler MouseDown
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseDown, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseDown, value);
			}
		}

		// Token: 0x140001C3 RID: 451
		// (add) Token: 0x06002589 RID: 9609 RVA: 0x000B43B2 File Offset: 0x000B25B2
		// (remove) Token: 0x0600258A RID: 9610 RVA: 0x000B43C5 File Offset: 0x000B25C5
		public event HtmlElementEventHandler MouseOver
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseOver, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseOver, value);
			}
		}

		// Token: 0x140001C4 RID: 452
		// (add) Token: 0x0600258B RID: 9611 RVA: 0x000B43D8 File Offset: 0x000B25D8
		// (remove) Token: 0x0600258C RID: 9612 RVA: 0x000B43EB File Offset: 0x000B25EB
		public event HtmlElementEventHandler MouseUp
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseUp, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseUp, value);
			}
		}

		// Token: 0x140001C5 RID: 453
		// (add) Token: 0x0600258D RID: 9613 RVA: 0x000B43FE File Offset: 0x000B25FE
		// (remove) Token: 0x0600258E RID: 9614 RVA: 0x000B4411 File Offset: 0x000B2611
		public event HtmlElementEventHandler MouseEnter
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseEnter, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseEnter, value);
			}
		}

		// Token: 0x140001C6 RID: 454
		// (add) Token: 0x0600258F RID: 9615 RVA: 0x000B4424 File Offset: 0x000B2624
		// (remove) Token: 0x06002590 RID: 9616 RVA: 0x000B4437 File Offset: 0x000B2637
		public event HtmlElementEventHandler MouseLeave
		{
			add
			{
				this.ElementShim.AddHandler(HtmlElement.EventMouseLeave, value);
			}
			remove
			{
				this.ElementShim.RemoveHandler(HtmlElement.EventMouseLeave, value);
			}
		}

		// Token: 0x06002591 RID: 9617 RVA: 0x000B444C File Offset: 0x000B264C
		public static bool operator ==(HtmlElement left, HtmlElement right)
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
				intPtr = Marshal.GetIUnknownForObject(left.NativeHtmlElement);
				intPtr2 = Marshal.GetIUnknownForObject(right.NativeHtmlElement);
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

		// Token: 0x06002592 RID: 9618 RVA: 0x000B44D4 File Offset: 0x000B26D4
		public static bool operator !=(HtmlElement left, HtmlElement right)
		{
			return !(left == right);
		}

		// Token: 0x06002593 RID: 9619 RVA: 0x000B44E0 File Offset: 0x000B26E0
		public override int GetHashCode()
		{
			if (this.htmlElement != null)
			{
				return this.htmlElement.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002594 RID: 9620 RVA: 0x000B44F7 File Offset: 0x000B26F7
		public override bool Equals(object obj)
		{
			return this == obj as HtmlElement;
		}

		// Token: 0x04000FFA RID: 4090
		internal static readonly object EventClick = new object();

		// Token: 0x04000FFB RID: 4091
		internal static readonly object EventDoubleClick = new object();

		// Token: 0x04000FFC RID: 4092
		internal static readonly object EventDrag = new object();

		// Token: 0x04000FFD RID: 4093
		internal static readonly object EventDragEnd = new object();

		// Token: 0x04000FFE RID: 4094
		internal static readonly object EventDragLeave = new object();

		// Token: 0x04000FFF RID: 4095
		internal static readonly object EventDragOver = new object();

		// Token: 0x04001000 RID: 4096
		internal static readonly object EventFocusing = new object();

		// Token: 0x04001001 RID: 4097
		internal static readonly object EventGotFocus = new object();

		// Token: 0x04001002 RID: 4098
		internal static readonly object EventLosingFocus = new object();

		// Token: 0x04001003 RID: 4099
		internal static readonly object EventLostFocus = new object();

		// Token: 0x04001004 RID: 4100
		internal static readonly object EventKeyDown = new object();

		// Token: 0x04001005 RID: 4101
		internal static readonly object EventKeyPress = new object();

		// Token: 0x04001006 RID: 4102
		internal static readonly object EventKeyUp = new object();

		// Token: 0x04001007 RID: 4103
		internal static readonly object EventMouseDown = new object();

		// Token: 0x04001008 RID: 4104
		internal static readonly object EventMouseEnter = new object();

		// Token: 0x04001009 RID: 4105
		internal static readonly object EventMouseLeave = new object();

		// Token: 0x0400100A RID: 4106
		internal static readonly object EventMouseMove = new object();

		// Token: 0x0400100B RID: 4107
		internal static readonly object EventMouseOver = new object();

		// Token: 0x0400100C RID: 4108
		internal static readonly object EventMouseUp = new object();

		// Token: 0x0400100D RID: 4109
		private UnsafeNativeMethods.IHTMLElement htmlElement;

		// Token: 0x0400100E RID: 4110
		private HtmlShimManager shimManager;

		// Token: 0x020005EB RID: 1515
		[ClassInterface(ClassInterfaceType.None)]
		private class HTMLElementEvents2 : StandardOleMarshalObject, UnsafeNativeMethods.DHTMLElementEvents2, UnsafeNativeMethods.DHTMLAnchorEvents2, UnsafeNativeMethods.DHTMLAreaEvents2, UnsafeNativeMethods.DHTMLButtonElementEvents2, UnsafeNativeMethods.DHTMLControlElementEvents2, UnsafeNativeMethods.DHTMLFormElementEvents2, UnsafeNativeMethods.DHTMLFrameSiteEvents2, UnsafeNativeMethods.DHTMLImgEvents2, UnsafeNativeMethods.DHTMLInputFileElementEvents2, UnsafeNativeMethods.DHTMLInputImageEvents2, UnsafeNativeMethods.DHTMLInputTextElementEvents2, UnsafeNativeMethods.DHTMLLabelEvents2, UnsafeNativeMethods.DHTMLLinkElementEvents2, UnsafeNativeMethods.DHTMLMapEvents2, UnsafeNativeMethods.DHTMLMarqueeElementEvents2, UnsafeNativeMethods.DHTMLOptionButtonElementEvents2, UnsafeNativeMethods.DHTMLSelectElementEvents2, UnsafeNativeMethods.DHTMLStyleElementEvents2, UnsafeNativeMethods.DHTMLTableEvents2, UnsafeNativeMethods.DHTMLTextContainerEvents2, UnsafeNativeMethods.DHTMLScriptEvents2
		{
			// Token: 0x06005B3A RID: 23354 RVA: 0x0017E985 File Offset: 0x0017CB85
			public HTMLElementEvents2(HtmlElement htmlElement)
			{
				this.parent = htmlElement;
			}

			// Token: 0x06005B3B RID: 23355 RVA: 0x0017E994 File Offset: 0x0017CB94
			private void FireEvent(object key, EventArgs e)
			{
				if (this.parent != null)
				{
					this.parent.ElementShim.FireEvent(key, e);
				}
			}

			// Token: 0x06005B3C RID: 23356 RVA: 0x0017E9B8 File Offset: 0x0017CBB8
			public bool onclick(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventClick, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B3D RID: 23357 RVA: 0x0017E9EC File Offset: 0x0017CBEC
			public bool ondblclick(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventDoubleClick, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B3E RID: 23358 RVA: 0x0017EA20 File Offset: 0x0017CC20
			public bool onkeypress(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventKeyPress, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B3F RID: 23359 RVA: 0x0017EA54 File Offset: 0x0017CC54
			public void onkeydown(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventKeyDown, e);
			}

			// Token: 0x06005B40 RID: 23360 RVA: 0x0017EA80 File Offset: 0x0017CC80
			public void onkeyup(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventKeyUp, e);
			}

			// Token: 0x06005B41 RID: 23361 RVA: 0x0017EAAC File Offset: 0x0017CCAC
			public void onmouseover(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseOver, e);
			}

			// Token: 0x06005B42 RID: 23362 RVA: 0x0017EAD8 File Offset: 0x0017CCD8
			public void onmousemove(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseMove, e);
			}

			// Token: 0x06005B43 RID: 23363 RVA: 0x0017EB04 File Offset: 0x0017CD04
			public void onmousedown(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseDown, e);
			}

			// Token: 0x06005B44 RID: 23364 RVA: 0x0017EB30 File Offset: 0x0017CD30
			public void onmouseup(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseUp, e);
			}

			// Token: 0x06005B45 RID: 23365 RVA: 0x0017EB5C File Offset: 0x0017CD5C
			public void onmouseenter(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseEnter, e);
			}

			// Token: 0x06005B46 RID: 23366 RVA: 0x0017EB88 File Offset: 0x0017CD88
			public void onmouseleave(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventMouseLeave, e);
			}

			// Token: 0x06005B47 RID: 23367 RVA: 0x0017EBB4 File Offset: 0x0017CDB4
			public bool onerrorupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B48 RID: 23368 RVA: 0x0017EBDC File Offset: 0x0017CDDC
			public void onfocus(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventGotFocus, e);
			}

			// Token: 0x06005B49 RID: 23369 RVA: 0x0017EC08 File Offset: 0x0017CE08
			public bool ondrag(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventDrag, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B4A RID: 23370 RVA: 0x0017EC3C File Offset: 0x0017CE3C
			public void ondragend(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventDragEnd, e);
			}

			// Token: 0x06005B4B RID: 23371 RVA: 0x0017EC68 File Offset: 0x0017CE68
			public void ondragleave(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventDragLeave, e);
			}

			// Token: 0x06005B4C RID: 23372 RVA: 0x0017EC94 File Offset: 0x0017CE94
			public bool ondragover(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventDragOver, htmlElementEventArgs);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B4D RID: 23373 RVA: 0x0017ECC8 File Offset: 0x0017CEC8
			public void onfocusin(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventFocusing, e);
			}

			// Token: 0x06005B4E RID: 23374 RVA: 0x0017ECF4 File Offset: 0x0017CEF4
			public void onfocusout(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventLosingFocus, e);
			}

			// Token: 0x06005B4F RID: 23375 RVA: 0x0017ED20 File Offset: 0x0017CF20
			public void onblur(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlElement.EventLostFocus, e);
			}

			// Token: 0x06005B50 RID: 23376 RVA: 0x0000704A File Offset: 0x0000524A
			public void onresizeend(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B51 RID: 23377 RVA: 0x0017ED4C File Offset: 0x0017CF4C
			public bool onresizestart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B52 RID: 23378 RVA: 0x0017ED74 File Offset: 0x0017CF74
			public bool onhelp(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B53 RID: 23379 RVA: 0x0000704A File Offset: 0x0000524A
			public void onmouseout(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B54 RID: 23380 RVA: 0x0017ED9C File Offset: 0x0017CF9C
			public bool onselectstart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B55 RID: 23381 RVA: 0x0000704A File Offset: 0x0000524A
			public void onfilterchange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B56 RID: 23382 RVA: 0x0017EDC4 File Offset: 0x0017CFC4
			public bool ondragstart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B57 RID: 23383 RVA: 0x0017EDEC File Offset: 0x0017CFEC
			public bool onbeforeupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B58 RID: 23384 RVA: 0x0000704A File Offset: 0x0000524A
			public void onafterupdate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B59 RID: 23385 RVA: 0x0017EE14 File Offset: 0x0017D014
			public bool onrowexit(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B5A RID: 23386 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowenter(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B5B RID: 23387 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondatasetchanged(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B5C RID: 23388 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondataavailable(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B5D RID: 23389 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondatasetcomplete(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B5E RID: 23390 RVA: 0x0000704A File Offset: 0x0000524A
			public void onlosecapture(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B5F RID: 23391 RVA: 0x0000704A File Offset: 0x0000524A
			public void onpropertychange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B60 RID: 23392 RVA: 0x0000704A File Offset: 0x0000524A
			public void onscroll(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B61 RID: 23393 RVA: 0x0000704A File Offset: 0x0000524A
			public void onresize(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B62 RID: 23394 RVA: 0x0017EE3C File Offset: 0x0017D03C
			public bool ondragenter(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B63 RID: 23395 RVA: 0x0017EE64 File Offset: 0x0017D064
			public bool ondrop(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B64 RID: 23396 RVA: 0x0017EE8C File Offset: 0x0017D08C
			public bool onbeforecut(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B65 RID: 23397 RVA: 0x0017EEB4 File Offset: 0x0017D0B4
			public bool oncut(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B66 RID: 23398 RVA: 0x0017EEDC File Offset: 0x0017D0DC
			public bool onbeforecopy(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B67 RID: 23399 RVA: 0x0017EF04 File Offset: 0x0017D104
			public bool oncopy(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B68 RID: 23400 RVA: 0x0017EF2C File Offset: 0x0017D12C
			public bool onbeforepaste(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B69 RID: 23401 RVA: 0x0017EF54 File Offset: 0x0017D154
			public bool onpaste(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B6A RID: 23402 RVA: 0x0017EF7C File Offset: 0x0017D17C
			public bool oncontextmenu(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B6B RID: 23403 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowsdelete(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B6C RID: 23404 RVA: 0x0000704A File Offset: 0x0000524A
			public void onrowsinserted(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B6D RID: 23405 RVA: 0x0000704A File Offset: 0x0000524A
			public void oncellchange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B6E RID: 23406 RVA: 0x0000704A File Offset: 0x0000524A
			public void onreadystatechange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B6F RID: 23407 RVA: 0x0000704A File Offset: 0x0000524A
			public void onlayoutcomplete(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B70 RID: 23408 RVA: 0x0000704A File Offset: 0x0000524A
			public void onpage(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B71 RID: 23409 RVA: 0x0000704A File Offset: 0x0000524A
			public void onactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B72 RID: 23410 RVA: 0x0000704A File Offset: 0x0000524A
			public void ondeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B73 RID: 23411 RVA: 0x0017EFA4 File Offset: 0x0017D1A4
			public bool onbeforedeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B74 RID: 23412 RVA: 0x0017EFCC File Offset: 0x0017D1CC
			public bool onbeforeactivate(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B75 RID: 23413 RVA: 0x0000704A File Offset: 0x0000524A
			public void onmove(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B76 RID: 23414 RVA: 0x0017EFF4 File Offset: 0x0017D1F4
			public bool oncontrolselect(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B77 RID: 23415 RVA: 0x0017F01C File Offset: 0x0017D21C
			public bool onmovestart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B78 RID: 23416 RVA: 0x0000704A File Offset: 0x0000524A
			public void onmoveend(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B79 RID: 23417 RVA: 0x0017F044 File Offset: 0x0017D244
			public bool onmousewheel(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B7A RID: 23418 RVA: 0x0017F06C File Offset: 0x0017D26C
			public bool onchange(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B7B RID: 23419 RVA: 0x0000704A File Offset: 0x0000524A
			public void onselect(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B7C RID: 23420 RVA: 0x0000704A File Offset: 0x0000524A
			public void onload(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B7D RID: 23421 RVA: 0x0000704A File Offset: 0x0000524A
			public void onerror(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B7E RID: 23422 RVA: 0x0000704A File Offset: 0x0000524A
			public void onabort(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B7F RID: 23423 RVA: 0x0017F094 File Offset: 0x0017D294
			public bool onsubmit(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B80 RID: 23424 RVA: 0x0017F0BC File Offset: 0x0017D2BC
			public bool onreset(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B81 RID: 23425 RVA: 0x0000704A File Offset: 0x0000524A
			public void onchange_void(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B82 RID: 23426 RVA: 0x0000704A File Offset: 0x0000524A
			public void onbounce(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B83 RID: 23427 RVA: 0x0000704A File Offset: 0x0000524A
			public void onfinish(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B84 RID: 23428 RVA: 0x0000704A File Offset: 0x0000524A
			public void onstart(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x040039B2 RID: 14770
			private HtmlElement parent;
		}

		// Token: 0x020005EC RID: 1516
		internal class HtmlElementShim : HtmlShim
		{
			// Token: 0x06005B85 RID: 23429 RVA: 0x0017F0E4 File Offset: 0x0017D2E4
			public HtmlElementShim(HtmlElement element)
			{
				this.htmlElement = element;
				if (this.htmlElement != null)
				{
					HtmlDocument document = this.htmlElement.Document;
					if (document != null)
					{
						HtmlWindow window = document.Window;
						if (window != null)
						{
							this.associatedWindow = window.NativeHtmlWindow;
						}
					}
				}
			}

			// Token: 0x170015F0 RID: 5616
			// (get) Token: 0x06005B86 RID: 23430 RVA: 0x0017F13D File Offset: 0x0017D33D
			public UnsafeNativeMethods.IHTMLElement NativeHtmlElement
			{
				get
				{
					return this.htmlElement.NativeHtmlElement;
				}
			}

			// Token: 0x170015F1 RID: 5617
			// (get) Token: 0x06005B87 RID: 23431 RVA: 0x0017F14A File Offset: 0x0017D34A
			internal HtmlElement Element
			{
				get
				{
					return this.htmlElement;
				}
			}

			// Token: 0x170015F2 RID: 5618
			// (get) Token: 0x06005B88 RID: 23432 RVA: 0x0017F152 File Offset: 0x0017D352
			public override UnsafeNativeMethods.IHTMLWindow2 AssociatedWindow
			{
				get
				{
					return this.associatedWindow;
				}
			}

			// Token: 0x06005B89 RID: 23433 RVA: 0x0017F15C File Offset: 0x0017D35C
			public override void AttachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy pdisp = base.AddEventProxy(eventName, eventHandler);
				bool flag = ((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).AttachEvent(eventName, pdisp);
			}

			// Token: 0x06005B8A RID: 23434 RVA: 0x0017F188 File Offset: 0x0017D388
			public override void ConnectToEvents()
			{
				if (this.cookie == null || !this.cookie.Connected)
				{
					int num = 0;
					while (num < HtmlElement.HtmlElementShim.dispInterfaceTypes.Length && this.cookie == null)
					{
						this.cookie = new AxHost.ConnectionPointCookie(this.NativeHtmlElement, new HtmlElement.HTMLElementEvents2(this.htmlElement), HtmlElement.HtmlElementShim.dispInterfaceTypes[num], false);
						if (!this.cookie.Connected)
						{
							this.cookie = null;
						}
						num++;
					}
				}
			}

			// Token: 0x06005B8B RID: 23435 RVA: 0x0017F1FC File Offset: 0x0017D3FC
			public override void DetachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy htmlToClrEventProxy = base.RemoveEventProxy(eventHandler);
				if (htmlToClrEventProxy != null)
				{
					((UnsafeNativeMethods.IHTMLElement2)this.NativeHtmlElement).DetachEvent(eventName, htmlToClrEventProxy);
				}
			}

			// Token: 0x06005B8C RID: 23436 RVA: 0x0017F226 File Offset: 0x0017D426
			public override void DisconnectFromEvents()
			{
				if (this.cookie != null)
				{
					this.cookie.Disconnect();
					this.cookie = null;
				}
			}

			// Token: 0x06005B8D RID: 23437 RVA: 0x0017F242 File Offset: 0x0017D442
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				if (this.htmlElement != null)
				{
					Marshal.FinalReleaseComObject(this.htmlElement.NativeHtmlElement);
				}
				this.htmlElement = null;
			}

			// Token: 0x06005B8E RID: 23438 RVA: 0x0017F14A File Offset: 0x0017D34A
			protected override object GetEventSender()
			{
				return this.htmlElement;
			}

			// Token: 0x040039B3 RID: 14771
			private static Type[] dispInterfaceTypes = new Type[]
			{
				typeof(UnsafeNativeMethods.DHTMLElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLAnchorEvents2),
				typeof(UnsafeNativeMethods.DHTMLAreaEvents2),
				typeof(UnsafeNativeMethods.DHTMLButtonElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLControlElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLFormElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLFrameSiteEvents2),
				typeof(UnsafeNativeMethods.DHTMLImgEvents2),
				typeof(UnsafeNativeMethods.DHTMLInputFileElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLInputImageEvents2),
				typeof(UnsafeNativeMethods.DHTMLInputTextElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLLabelEvents2),
				typeof(UnsafeNativeMethods.DHTMLLinkElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLMapEvents2),
				typeof(UnsafeNativeMethods.DHTMLMarqueeElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLOptionButtonElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLSelectElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLStyleElementEvents2),
				typeof(UnsafeNativeMethods.DHTMLTableEvents2),
				typeof(UnsafeNativeMethods.DHTMLTextContainerEvents2),
				typeof(UnsafeNativeMethods.DHTMLScriptEvents2)
			};

			// Token: 0x040039B4 RID: 14772
			private AxHost.ConnectionPointCookie cookie;

			// Token: 0x040039B5 RID: 14773
			private HtmlElement htmlElement;

			// Token: 0x040039B6 RID: 14774
			private UnsafeNativeMethods.IHTMLWindow2 associatedWindow;
		}
	}
}
