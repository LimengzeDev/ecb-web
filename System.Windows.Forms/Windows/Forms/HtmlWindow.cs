using System;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.Windows.Forms
{
	// Token: 0x02000275 RID: 629
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	public sealed class HtmlWindow
	{
		// Token: 0x060025F9 RID: 9721 RVA: 0x000B53C0 File Offset: 0x000B35C0
		[PermissionSet(SecurityAction.Demand, Name = "FullTrust")]
		internal HtmlWindow(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLWindow2 win)
		{
			this.htmlWindow2 = win;
			this.shimManager = shimManager;
		}

		// Token: 0x17000933 RID: 2355
		// (get) Token: 0x060025FA RID: 9722 RVA: 0x000B53D6 File Offset: 0x000B35D6
		internal UnsafeNativeMethods.IHTMLWindow2 NativeHtmlWindow
		{
			get
			{
				return this.htmlWindow2;
			}
		}

		// Token: 0x17000934 RID: 2356
		// (get) Token: 0x060025FB RID: 9723 RVA: 0x000B53DE File Offset: 0x000B35DE
		private HtmlShimManager ShimManager
		{
			get
			{
				return this.shimManager;
			}
		}

		// Token: 0x17000935 RID: 2357
		// (get) Token: 0x060025FC RID: 9724 RVA: 0x000B53E8 File Offset: 0x000B35E8
		private HtmlWindow.HtmlWindowShim WindowShim
		{
			get
			{
				if (this.ShimManager != null)
				{
					HtmlWindow.HtmlWindowShim windowShim = this.ShimManager.GetWindowShim(this);
					if (windowShim == null)
					{
						this.shimManager.AddWindowShim(this);
						windowShim = this.ShimManager.GetWindowShim(this);
					}
					return windowShim;
				}
				return null;
			}
		}

		// Token: 0x17000936 RID: 2358
		// (get) Token: 0x060025FD RID: 9725 RVA: 0x000B542C File Offset: 0x000B362C
		public HtmlDocument Document
		{
			get
			{
				UnsafeNativeMethods.IHTMLDocument ihtmldocument = this.NativeHtmlWindow.GetDocument() as UnsafeNativeMethods.IHTMLDocument;
				if (ihtmldocument == null)
				{
					return null;
				}
				return new HtmlDocument(this.ShimManager, ihtmldocument);
			}
		}

		// Token: 0x17000937 RID: 2359
		// (get) Token: 0x060025FE RID: 9726 RVA: 0x000B545B File Offset: 0x000B365B
		public object DomWindow
		{
			get
			{
				return this.NativeHtmlWindow;
			}
		}

		// Token: 0x17000938 RID: 2360
		// (get) Token: 0x060025FF RID: 9727 RVA: 0x000B5464 File Offset: 0x000B3664
		public HtmlWindowCollection Frames
		{
			get
			{
				UnsafeNativeMethods.IHTMLFramesCollection2 frames = this.NativeHtmlWindow.GetFrames();
				if (frames == null)
				{
					return null;
				}
				return new HtmlWindowCollection(this.ShimManager, frames);
			}
		}

		// Token: 0x17000939 RID: 2361
		// (get) Token: 0x06002600 RID: 9728 RVA: 0x000B5490 File Offset: 0x000B3690
		public HtmlHistory History
		{
			get
			{
				UnsafeNativeMethods.IOmHistory history = this.NativeHtmlWindow.GetHistory();
				if (history == null)
				{
					return null;
				}
				return new HtmlHistory(history);
			}
		}

		// Token: 0x1700093A RID: 2362
		// (get) Token: 0x06002601 RID: 9729 RVA: 0x000B54B4 File Offset: 0x000B36B4
		public bool IsClosed
		{
			get
			{
				return this.NativeHtmlWindow.GetClosed();
			}
		}

		// Token: 0x1700093B RID: 2363
		// (get) Token: 0x06002602 RID: 9730 RVA: 0x000B54C1 File Offset: 0x000B36C1
		// (set) Token: 0x06002603 RID: 9731 RVA: 0x000B54CE File Offset: 0x000B36CE
		public string Name
		{
			get
			{
				return this.NativeHtmlWindow.GetName();
			}
			set
			{
				this.NativeHtmlWindow.SetName(value);
			}
		}

		// Token: 0x1700093C RID: 2364
		// (get) Token: 0x06002604 RID: 9732 RVA: 0x000B54DC File Offset: 0x000B36DC
		public HtmlWindow Opener
		{
			get
			{
				UnsafeNativeMethods.IHTMLWindow2 ihtmlwindow = this.NativeHtmlWindow.GetOpener() as UnsafeNativeMethods.IHTMLWindow2;
				if (ihtmlwindow == null)
				{
					return null;
				}
				return new HtmlWindow(this.ShimManager, ihtmlwindow);
			}
		}

		// Token: 0x1700093D RID: 2365
		// (get) Token: 0x06002605 RID: 9733 RVA: 0x000B550C File Offset: 0x000B370C
		public HtmlWindow Parent
		{
			get
			{
				UnsafeNativeMethods.IHTMLWindow2 parent = this.NativeHtmlWindow.GetParent();
				if (parent == null)
				{
					return null;
				}
				return new HtmlWindow(this.ShimManager, parent);
			}
		}

		// Token: 0x1700093E RID: 2366
		// (get) Token: 0x06002606 RID: 9734 RVA: 0x000B5536 File Offset: 0x000B3736
		public Point Position
		{
			get
			{
				return new Point(((UnsafeNativeMethods.IHTMLWindow3)this.NativeHtmlWindow).GetScreenLeft(), ((UnsafeNativeMethods.IHTMLWindow3)this.NativeHtmlWindow).GetScreenTop());
			}
		}

		// Token: 0x1700093F RID: 2367
		// (get) Token: 0x06002607 RID: 9735 RVA: 0x000B5560 File Offset: 0x000B3760
		// (set) Token: 0x06002608 RID: 9736 RVA: 0x000B558F File Offset: 0x000B378F
		public Size Size
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement body = this.NativeHtmlWindow.GetDocument().GetBody();
				return new Size(body.GetOffsetWidth(), body.GetOffsetHeight());
			}
			set
			{
				this.ResizeTo(value.Width, value.Height);
			}
		}

		// Token: 0x17000940 RID: 2368
		// (get) Token: 0x06002609 RID: 9737 RVA: 0x000B55A5 File Offset: 0x000B37A5
		// (set) Token: 0x0600260A RID: 9738 RVA: 0x000B55B2 File Offset: 0x000B37B2
		public string StatusBarText
		{
			get
			{
				return this.NativeHtmlWindow.GetStatus();
			}
			set
			{
				this.NativeHtmlWindow.SetStatus(value);
			}
		}

		// Token: 0x17000941 RID: 2369
		// (get) Token: 0x0600260B RID: 9739 RVA: 0x000B55C0 File Offset: 0x000B37C0
		public Uri Url
		{
			get
			{
				UnsafeNativeMethods.IHTMLLocation location = this.NativeHtmlWindow.GetLocation();
				string text = (location == null) ? "" : location.GetHref();
				if (!string.IsNullOrEmpty(text))
				{
					return new Uri(text);
				}
				return null;
			}
		}

		// Token: 0x17000942 RID: 2370
		// (get) Token: 0x0600260C RID: 9740 RVA: 0x000B55FC File Offset: 0x000B37FC
		public HtmlElement WindowFrameElement
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement ihtmlelement = ((UnsafeNativeMethods.IHTMLWindow4)this.NativeHtmlWindow).frameElement() as UnsafeNativeMethods.IHTMLElement;
				if (ihtmlelement == null)
				{
					return null;
				}
				return new HtmlElement(this.ShimManager, ihtmlelement);
			}
		}

		// Token: 0x0600260D RID: 9741 RVA: 0x000B5630 File Offset: 0x000B3830
		public void Alert(string message)
		{
			this.NativeHtmlWindow.Alert(message);
		}

		// Token: 0x0600260E RID: 9742 RVA: 0x000B563E File Offset: 0x000B383E
		public void AttachEventHandler(string eventName, EventHandler eventHandler)
		{
			this.WindowShim.AttachEventHandler(eventName, eventHandler);
		}

		// Token: 0x0600260F RID: 9743 RVA: 0x000B564D File Offset: 0x000B384D
		public void Close()
		{
			this.NativeHtmlWindow.Close();
		}

		// Token: 0x06002610 RID: 9744 RVA: 0x000B565A File Offset: 0x000B385A
		public bool Confirm(string message)
		{
			return this.NativeHtmlWindow.Confirm(message);
		}

		// Token: 0x06002611 RID: 9745 RVA: 0x000B5668 File Offset: 0x000B3868
		public void DetachEventHandler(string eventName, EventHandler eventHandler)
		{
			this.WindowShim.DetachEventHandler(eventName, eventHandler);
		}

		// Token: 0x06002612 RID: 9746 RVA: 0x000B5677 File Offset: 0x000B3877
		public void Focus()
		{
			this.NativeHtmlWindow.Focus();
		}

		// Token: 0x06002613 RID: 9747 RVA: 0x000B5684 File Offset: 0x000B3884
		public void MoveTo(int x, int y)
		{
			this.NativeHtmlWindow.MoveTo(x, y);
		}

		// Token: 0x06002614 RID: 9748 RVA: 0x000B5693 File Offset: 0x000B3893
		public void MoveTo(Point point)
		{
			this.NativeHtmlWindow.MoveTo(point.X, point.Y);
		}

		// Token: 0x06002615 RID: 9749 RVA: 0x000B56AE File Offset: 0x000B38AE
		public void Navigate(Uri url)
		{
			this.NativeHtmlWindow.Navigate(url.ToString());
		}

		// Token: 0x06002616 RID: 9750 RVA: 0x000B56C1 File Offset: 0x000B38C1
		public void Navigate(string urlString)
		{
			this.NativeHtmlWindow.Navigate(urlString);
		}

		// Token: 0x06002617 RID: 9751 RVA: 0x000B56D0 File Offset: 0x000B38D0
		public HtmlWindow Open(string urlString, string target, string windowOptions, bool replaceEntry)
		{
			UnsafeNativeMethods.IHTMLWindow2 ihtmlwindow = this.NativeHtmlWindow.Open(urlString, target, windowOptions, replaceEntry);
			if (ihtmlwindow == null)
			{
				return null;
			}
			return new HtmlWindow(this.ShimManager, ihtmlwindow);
		}

		// Token: 0x06002618 RID: 9752 RVA: 0x000B56FF File Offset: 0x000B38FF
		public HtmlWindow Open(Uri url, string target, string windowOptions, bool replaceEntry)
		{
			return this.Open(url.ToString(), target, windowOptions, replaceEntry);
		}

		// Token: 0x06002619 RID: 9753 RVA: 0x000B5714 File Offset: 0x000B3914
		public HtmlWindow OpenNew(string urlString, string windowOptions)
		{
			UnsafeNativeMethods.IHTMLWindow2 ihtmlwindow = this.NativeHtmlWindow.Open(urlString, "_blank", windowOptions, true);
			if (ihtmlwindow == null)
			{
				return null;
			}
			return new HtmlWindow(this.ShimManager, ihtmlwindow);
		}

		// Token: 0x0600261A RID: 9754 RVA: 0x000B5746 File Offset: 0x000B3946
		public HtmlWindow OpenNew(Uri url, string windowOptions)
		{
			return this.OpenNew(url.ToString(), windowOptions);
		}

		// Token: 0x0600261B RID: 9755 RVA: 0x000B5755 File Offset: 0x000B3955
		public string Prompt(string message, string defaultInputValue)
		{
			return this.NativeHtmlWindow.Prompt(message, defaultInputValue).ToString();
		}

		// Token: 0x0600261C RID: 9756 RVA: 0x000B5769 File Offset: 0x000B3969
		public void RemoveFocus()
		{
			this.NativeHtmlWindow.Blur();
		}

		// Token: 0x0600261D RID: 9757 RVA: 0x000B5776 File Offset: 0x000B3976
		public void ResizeTo(int width, int height)
		{
			this.NativeHtmlWindow.ResizeTo(width, height);
		}

		// Token: 0x0600261E RID: 9758 RVA: 0x000B5785 File Offset: 0x000B3985
		public void ResizeTo(Size size)
		{
			this.NativeHtmlWindow.ResizeTo(size.Width, size.Height);
		}

		// Token: 0x0600261F RID: 9759 RVA: 0x000B57A0 File Offset: 0x000B39A0
		public void ScrollTo(int x, int y)
		{
			this.NativeHtmlWindow.ScrollTo(x, y);
		}

		// Token: 0x06002620 RID: 9760 RVA: 0x000B57AF File Offset: 0x000B39AF
		public void ScrollTo(Point point)
		{
			this.NativeHtmlWindow.ScrollTo(point.X, point.Y);
		}

		// Token: 0x140001C7 RID: 455
		// (add) Token: 0x06002621 RID: 9761 RVA: 0x000B57CA File Offset: 0x000B39CA
		// (remove) Token: 0x06002622 RID: 9762 RVA: 0x000B57DD File Offset: 0x000B39DD
		public event HtmlElementErrorEventHandler Error
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventError, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventError, value);
			}
		}

		// Token: 0x140001C8 RID: 456
		// (add) Token: 0x06002623 RID: 9763 RVA: 0x000B57F0 File Offset: 0x000B39F0
		// (remove) Token: 0x06002624 RID: 9764 RVA: 0x000B5803 File Offset: 0x000B3A03
		public event HtmlElementEventHandler GotFocus
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventGotFocus, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventGotFocus, value);
			}
		}

		// Token: 0x140001C9 RID: 457
		// (add) Token: 0x06002625 RID: 9765 RVA: 0x000B5816 File Offset: 0x000B3A16
		// (remove) Token: 0x06002626 RID: 9766 RVA: 0x000B5829 File Offset: 0x000B3A29
		public event HtmlElementEventHandler Load
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventLoad, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventLoad, value);
			}
		}

		// Token: 0x140001CA RID: 458
		// (add) Token: 0x06002627 RID: 9767 RVA: 0x000B583C File Offset: 0x000B3A3C
		// (remove) Token: 0x06002628 RID: 9768 RVA: 0x000B584F File Offset: 0x000B3A4F
		public event HtmlElementEventHandler LostFocus
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventLostFocus, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventLostFocus, value);
			}
		}

		// Token: 0x140001CB RID: 459
		// (add) Token: 0x06002629 RID: 9769 RVA: 0x000B5862 File Offset: 0x000B3A62
		// (remove) Token: 0x0600262A RID: 9770 RVA: 0x000B5875 File Offset: 0x000B3A75
		public event HtmlElementEventHandler Resize
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventResize, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventResize, value);
			}
		}

		// Token: 0x140001CC RID: 460
		// (add) Token: 0x0600262B RID: 9771 RVA: 0x000B5888 File Offset: 0x000B3A88
		// (remove) Token: 0x0600262C RID: 9772 RVA: 0x000B589B File Offset: 0x000B3A9B
		public event HtmlElementEventHandler Scroll
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventScroll, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventScroll, value);
			}
		}

		// Token: 0x140001CD RID: 461
		// (add) Token: 0x0600262D RID: 9773 RVA: 0x000B58AE File Offset: 0x000B3AAE
		// (remove) Token: 0x0600262E RID: 9774 RVA: 0x000B58C1 File Offset: 0x000B3AC1
		public event HtmlElementEventHandler Unload
		{
			add
			{
				this.WindowShim.AddHandler(HtmlWindow.EventUnload, value);
			}
			remove
			{
				this.WindowShim.RemoveHandler(HtmlWindow.EventUnload, value);
			}
		}

		// Token: 0x0600262F RID: 9775 RVA: 0x000B58D4 File Offset: 0x000B3AD4
		public static bool operator ==(HtmlWindow left, HtmlWindow right)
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
				intPtr = Marshal.GetIUnknownForObject(left.NativeHtmlWindow);
				intPtr2 = Marshal.GetIUnknownForObject(right.NativeHtmlWindow);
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

		// Token: 0x06002630 RID: 9776 RVA: 0x000B595C File Offset: 0x000B3B5C
		public static bool operator !=(HtmlWindow left, HtmlWindow right)
		{
			return !(left == right);
		}

		// Token: 0x06002631 RID: 9777 RVA: 0x000B5968 File Offset: 0x000B3B68
		public override int GetHashCode()
		{
			if (this.htmlWindow2 != null)
			{
				return this.htmlWindow2.GetHashCode();
			}
			return 0;
		}

		// Token: 0x06002632 RID: 9778 RVA: 0x000B597F File Offset: 0x000B3B7F
		public override bool Equals(object obj)
		{
			return this == (HtmlWindow)obj;
		}

		// Token: 0x0400102A RID: 4138
		internal static readonly object EventError = new object();

		// Token: 0x0400102B RID: 4139
		internal static readonly object EventGotFocus = new object();

		// Token: 0x0400102C RID: 4140
		internal static readonly object EventLoad = new object();

		// Token: 0x0400102D RID: 4141
		internal static readonly object EventLostFocus = new object();

		// Token: 0x0400102E RID: 4142
		internal static readonly object EventResize = new object();

		// Token: 0x0400102F RID: 4143
		internal static readonly object EventScroll = new object();

		// Token: 0x04001030 RID: 4144
		internal static readonly object EventUnload = new object();

		// Token: 0x04001031 RID: 4145
		private HtmlShimManager shimManager;

		// Token: 0x04001032 RID: 4146
		private UnsafeNativeMethods.IHTMLWindow2 htmlWindow2;

		// Token: 0x020005ED RID: 1517
		[ClassInterface(ClassInterfaceType.None)]
		private class HTMLWindowEvents2 : StandardOleMarshalObject, UnsafeNativeMethods.DHTMLWindowEvents2
		{
			// Token: 0x06005B90 RID: 23440 RVA: 0x0017F3AA File Offset: 0x0017D5AA
			public HTMLWindowEvents2(HtmlWindow htmlWindow)
			{
				this.parent = htmlWindow;
			}

			// Token: 0x06005B91 RID: 23441 RVA: 0x0017F3B9 File Offset: 0x0017D5B9
			private void FireEvent(object key, EventArgs e)
			{
				if (this.parent != null)
				{
					this.parent.WindowShim.FireEvent(key, e);
				}
			}

			// Token: 0x06005B92 RID: 23442 RVA: 0x0017F3DC File Offset: 0x0017D5DC
			public void onfocus(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventGotFocus, e);
			}

			// Token: 0x06005B93 RID: 23443 RVA: 0x0017F408 File Offset: 0x0017D608
			public void onblur(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventLostFocus, e);
			}

			// Token: 0x06005B94 RID: 23444 RVA: 0x0017F434 File Offset: 0x0017D634
			public bool onerror(string description, string urlString, int line)
			{
				HtmlElementErrorEventArgs htmlElementErrorEventArgs = new HtmlElementErrorEventArgs(description, urlString, line);
				this.FireEvent(HtmlWindow.EventError, htmlElementErrorEventArgs);
				return htmlElementErrorEventArgs.Handled;
			}

			// Token: 0x06005B95 RID: 23445 RVA: 0x0017F45C File Offset: 0x0017D65C
			public void onload(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventLoad, e);
			}

			// Token: 0x06005B96 RID: 23446 RVA: 0x0017F488 File Offset: 0x0017D688
			public void onunload(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventUnload, e);
				if (this.parent != null)
				{
					this.parent.WindowShim.OnWindowUnload();
				}
			}

			// Token: 0x06005B97 RID: 23447 RVA: 0x0017F4D4 File Offset: 0x0017D6D4
			public void onscroll(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventScroll, e);
			}

			// Token: 0x06005B98 RID: 23448 RVA: 0x0017F500 File Offset: 0x0017D700
			public void onresize(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs e = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				this.FireEvent(HtmlWindow.EventResize, e);
			}

			// Token: 0x06005B99 RID: 23449 RVA: 0x0017F52C File Offset: 0x0017D72C
			public bool onhelp(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
				HtmlElementEventArgs htmlElementEventArgs = new HtmlElementEventArgs(this.parent.ShimManager, evtObj);
				return htmlElementEventArgs.ReturnValue;
			}

			// Token: 0x06005B9A RID: 23450 RVA: 0x0000704A File Offset: 0x0000524A
			public void onbeforeunload(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B9B RID: 23451 RVA: 0x0000704A File Offset: 0x0000524A
			public void onbeforeprint(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x06005B9C RID: 23452 RVA: 0x0000704A File Offset: 0x0000524A
			public void onafterprint(UnsafeNativeMethods.IHTMLEventObj evtObj)
			{
			}

			// Token: 0x040039B7 RID: 14775
			private HtmlWindow parent;
		}

		// Token: 0x020005EE RID: 1518
		internal class HtmlWindowShim : HtmlShim
		{
			// Token: 0x06005B9D RID: 23453 RVA: 0x0017F551 File Offset: 0x0017D751
			public HtmlWindowShim(HtmlWindow window)
			{
				this.htmlWindow = window;
			}

			// Token: 0x170015F3 RID: 5619
			// (get) Token: 0x06005B9E RID: 23454 RVA: 0x0017F560 File Offset: 0x0017D760
			public UnsafeNativeMethods.IHTMLWindow2 NativeHtmlWindow
			{
				get
				{
					return this.htmlWindow.NativeHtmlWindow;
				}
			}

			// Token: 0x170015F4 RID: 5620
			// (get) Token: 0x06005B9F RID: 23455 RVA: 0x0017F560 File Offset: 0x0017D760
			public override UnsafeNativeMethods.IHTMLWindow2 AssociatedWindow
			{
				get
				{
					return this.htmlWindow.NativeHtmlWindow;
				}
			}

			// Token: 0x06005BA0 RID: 23456 RVA: 0x0017F570 File Offset: 0x0017D770
			public override void AttachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy pdisp = base.AddEventProxy(eventName, eventHandler);
				bool flag = ((UnsafeNativeMethods.IHTMLWindow3)this.NativeHtmlWindow).AttachEvent(eventName, pdisp);
			}

			// Token: 0x06005BA1 RID: 23457 RVA: 0x0017F59C File Offset: 0x0017D79C
			public override void ConnectToEvents()
			{
				if (this.cookie == null || !this.cookie.Connected)
				{
					this.cookie = new AxHost.ConnectionPointCookie(this.NativeHtmlWindow, new HtmlWindow.HTMLWindowEvents2(this.htmlWindow), typeof(UnsafeNativeMethods.DHTMLWindowEvents2), false);
					if (!this.cookie.Connected)
					{
						this.cookie = null;
					}
				}
			}

			// Token: 0x06005BA2 RID: 23458 RVA: 0x0017F5FC File Offset: 0x0017D7FC
			public override void DetachEventHandler(string eventName, EventHandler eventHandler)
			{
				HtmlToClrEventProxy htmlToClrEventProxy = base.RemoveEventProxy(eventHandler);
				if (htmlToClrEventProxy != null)
				{
					((UnsafeNativeMethods.IHTMLWindow3)this.NativeHtmlWindow).DetachEvent(eventName, htmlToClrEventProxy);
				}
			}

			// Token: 0x06005BA3 RID: 23459 RVA: 0x0017F626 File Offset: 0x0017D826
			public override void DisconnectFromEvents()
			{
				if (this.cookie != null)
				{
					this.cookie.Disconnect();
					this.cookie = null;
				}
			}

			// Token: 0x06005BA4 RID: 23460 RVA: 0x0017F642 File Offset: 0x0017D842
			protected override void Dispose(bool disposing)
			{
				base.Dispose(disposing);
				if (disposing)
				{
					if (this.htmlWindow != null && this.htmlWindow.NativeHtmlWindow != null)
					{
						Marshal.FinalReleaseComObject(this.htmlWindow.NativeHtmlWindow);
					}
					this.htmlWindow = null;
				}
			}

			// Token: 0x06005BA5 RID: 23461 RVA: 0x0017F681 File Offset: 0x0017D881
			protected override object GetEventSender()
			{
				return this.htmlWindow;
			}

			// Token: 0x06005BA6 RID: 23462 RVA: 0x0017F689 File Offset: 0x0017D889
			public void OnWindowUnload()
			{
				if (this.htmlWindow != null)
				{
					this.htmlWindow.ShimManager.OnWindowUnloaded(this.htmlWindow);
				}
			}

			// Token: 0x040039B8 RID: 14776
			private AxHost.ConnectionPointCookie cookie;

			// Token: 0x040039B9 RID: 14777
			private HtmlWindow htmlWindow;
		}
	}
}
