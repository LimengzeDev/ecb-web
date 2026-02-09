using System;
using System.ComponentModel;
using System.Drawing;

namespace System.Windows.Forms
{
	// Token: 0x0200026F RID: 623
	public sealed class HtmlElementEventArgs : EventArgs
	{
		// Token: 0x060025AC RID: 9644 RVA: 0x000B48C8 File Offset: 0x000B2AC8
		internal HtmlElementEventArgs(HtmlShimManager shimManager, UnsafeNativeMethods.IHTMLEventObj eventObj)
		{
			this.htmlEventObj = eventObj;
			this.shimManager = shimManager;
		}

		// Token: 0x1700091E RID: 2334
		// (get) Token: 0x060025AD RID: 9645 RVA: 0x000B48DE File Offset: 0x000B2ADE
		private UnsafeNativeMethods.IHTMLEventObj NativeHTMLEventObj
		{
			get
			{
				return this.htmlEventObj;
			}
		}

		// Token: 0x1700091F RID: 2335
		// (get) Token: 0x060025AE RID: 9646 RVA: 0x000B48E8 File Offset: 0x000B2AE8
		public MouseButtons MouseButtonsPressed
		{
			get
			{
				MouseButtons mouseButtons = MouseButtons.None;
				int button = this.NativeHTMLEventObj.GetButton();
				if ((button & 1) != 0)
				{
					mouseButtons |= MouseButtons.Left;
				}
				if ((button & 2) != 0)
				{
					mouseButtons |= MouseButtons.Right;
				}
				if ((button & 4) != 0)
				{
					mouseButtons |= MouseButtons.Middle;
				}
				return mouseButtons;
			}
		}

		// Token: 0x17000920 RID: 2336
		// (get) Token: 0x060025AF RID: 9647 RVA: 0x000B492B File Offset: 0x000B2B2B
		public Point ClientMousePosition
		{
			get
			{
				return new Point(this.NativeHTMLEventObj.GetClientX(), this.NativeHTMLEventObj.GetClientY());
			}
		}

		// Token: 0x17000921 RID: 2337
		// (get) Token: 0x060025B0 RID: 9648 RVA: 0x000B4948 File Offset: 0x000B2B48
		public Point OffsetMousePosition
		{
			get
			{
				return new Point(this.NativeHTMLEventObj.GetOffsetX(), this.NativeHTMLEventObj.GetOffsetY());
			}
		}

		// Token: 0x17000922 RID: 2338
		// (get) Token: 0x060025B1 RID: 9649 RVA: 0x000B4965 File Offset: 0x000B2B65
		public Point MousePosition
		{
			get
			{
				return new Point(this.NativeHTMLEventObj.GetX(), this.NativeHTMLEventObj.GetY());
			}
		}

		// Token: 0x17000923 RID: 2339
		// (get) Token: 0x060025B2 RID: 9650 RVA: 0x000B4982 File Offset: 0x000B2B82
		// (set) Token: 0x060025B3 RID: 9651 RVA: 0x000B4992 File Offset: 0x000B2B92
		public bool BubbleEvent
		{
			get
			{
				return !this.NativeHTMLEventObj.GetCancelBubble();
			}
			set
			{
				this.NativeHTMLEventObj.SetCancelBubble(!value);
			}
		}

		// Token: 0x17000924 RID: 2340
		// (get) Token: 0x060025B4 RID: 9652 RVA: 0x000B49A3 File Offset: 0x000B2BA3
		public int KeyPressedCode
		{
			get
			{
				return this.NativeHTMLEventObj.GetKeyCode();
			}
		}

		// Token: 0x17000925 RID: 2341
		// (get) Token: 0x060025B5 RID: 9653 RVA: 0x000B49B0 File Offset: 0x000B2BB0
		public bool AltKeyPressed
		{
			get
			{
				return this.NativeHTMLEventObj.GetAltKey();
			}
		}

		// Token: 0x17000926 RID: 2342
		// (get) Token: 0x060025B6 RID: 9654 RVA: 0x000B49BD File Offset: 0x000B2BBD
		public bool CtrlKeyPressed
		{
			get
			{
				return this.NativeHTMLEventObj.GetCtrlKey();
			}
		}

		// Token: 0x17000927 RID: 2343
		// (get) Token: 0x060025B7 RID: 9655 RVA: 0x000B49CA File Offset: 0x000B2BCA
		public bool ShiftKeyPressed
		{
			get
			{
				return this.NativeHTMLEventObj.GetShiftKey();
			}
		}

		// Token: 0x17000928 RID: 2344
		// (get) Token: 0x060025B8 RID: 9656 RVA: 0x000B49D7 File Offset: 0x000B2BD7
		public string EventType
		{
			get
			{
				return this.NativeHTMLEventObj.GetEventType();
			}
		}

		// Token: 0x17000929 RID: 2345
		// (get) Token: 0x060025B9 RID: 9657 RVA: 0x000B49E4 File Offset: 0x000B2BE4
		// (set) Token: 0x060025BA RID: 9658 RVA: 0x000B4A08 File Offset: 0x000B2C08
		public bool ReturnValue
		{
			get
			{
				object returnValue = this.NativeHTMLEventObj.GetReturnValue();
				return returnValue == null || (bool)returnValue;
			}
			set
			{
				object returnValue = value;
				this.NativeHTMLEventObj.SetReturnValue(returnValue);
			}
		}

		// Token: 0x1700092A RID: 2346
		// (get) Token: 0x060025BB RID: 9659 RVA: 0x000B4A28 File Offset: 0x000B2C28
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public HtmlElement FromElement
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement fromElement = this.NativeHTMLEventObj.GetFromElement();
				if (fromElement != null)
				{
					return new HtmlElement(this.shimManager, fromElement);
				}
				return null;
			}
		}

		// Token: 0x1700092B RID: 2347
		// (get) Token: 0x060025BC RID: 9660 RVA: 0x000B4A54 File Offset: 0x000B2C54
		[Browsable(false)]
		[EditorBrowsable(EditorBrowsableState.Advanced)]
		public HtmlElement ToElement
		{
			get
			{
				UnsafeNativeMethods.IHTMLElement toElement = this.NativeHTMLEventObj.GetToElement();
				if (toElement != null)
				{
					return new HtmlElement(this.shimManager, toElement);
				}
				return null;
			}
		}

		// Token: 0x0400101C RID: 4124
		private UnsafeNativeMethods.IHTMLEventObj htmlEventObj;

		// Token: 0x0400101D RID: 4125
		private HtmlShimManager shimManager;
	}
}
