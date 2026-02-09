using System;
using System.Runtime.InteropServices;

namespace System.Windows.Forms
{
	// Token: 0x020002A2 RID: 674
	[ComVisible(true)]
	public class KeyEventArgs : EventArgs
	{
		// Token: 0x0600272B RID: 10027 RVA: 0x000B7FC7 File Offset: 0x000B61C7
		public KeyEventArgs(Keys keyData)
		{
			this.keyData = keyData;
		}

		// Token: 0x17000977 RID: 2423
		// (get) Token: 0x0600272C RID: 10028 RVA: 0x000B7FD6 File Offset: 0x000B61D6
		public virtual bool Alt
		{
			get
			{
				return (this.keyData & Keys.Alt) == Keys.Alt;
			}
		}

		// Token: 0x17000978 RID: 2424
		// (get) Token: 0x0600272D RID: 10029 RVA: 0x000B7FEB File Offset: 0x000B61EB
		public bool Control
		{
			get
			{
				return (this.keyData & Keys.Control) == Keys.Control;
			}
		}

		// Token: 0x17000979 RID: 2425
		// (get) Token: 0x0600272E RID: 10030 RVA: 0x000B8000 File Offset: 0x000B6200
		// (set) Token: 0x0600272F RID: 10031 RVA: 0x000B8008 File Offset: 0x000B6208
		public bool Handled
		{
			get
			{
				return this.handled;
			}
			set
			{
				this.handled = value;
			}
		}

		// Token: 0x1700097A RID: 2426
		// (get) Token: 0x06002730 RID: 10032 RVA: 0x000B8014 File Offset: 0x000B6214
		public Keys KeyCode
		{
			get
			{
				Keys keys = this.keyData & Keys.KeyCode;
				if (!Enum.IsDefined(typeof(Keys), (int)keys))
				{
					return Keys.None;
				}
				return keys;
			}
		}

		// Token: 0x1700097B RID: 2427
		// (get) Token: 0x06002731 RID: 10033 RVA: 0x000B8048 File Offset: 0x000B6248
		public int KeyValue
		{
			get
			{
				return (int)(this.keyData & Keys.KeyCode);
			}
		}

		// Token: 0x1700097C RID: 2428
		// (get) Token: 0x06002732 RID: 10034 RVA: 0x000B8056 File Offset: 0x000B6256
		public Keys KeyData
		{
			get
			{
				return this.keyData;
			}
		}

		// Token: 0x1700097D RID: 2429
		// (get) Token: 0x06002733 RID: 10035 RVA: 0x000B805E File Offset: 0x000B625E
		public Keys Modifiers
		{
			get
			{
				return this.keyData & Keys.Modifiers;
			}
		}

		// Token: 0x1700097E RID: 2430
		// (get) Token: 0x06002734 RID: 10036 RVA: 0x000B806C File Offset: 0x000B626C
		public virtual bool Shift
		{
			get
			{
				return (this.keyData & Keys.Shift) == Keys.Shift;
			}
		}

		// Token: 0x1700097F RID: 2431
		// (get) Token: 0x06002735 RID: 10037 RVA: 0x000B8081 File Offset: 0x000B6281
		// (set) Token: 0x06002736 RID: 10038 RVA: 0x000B8089 File Offset: 0x000B6289
		public bool SuppressKeyPress
		{
			get
			{
				return this.suppressKeyPress;
			}
			set
			{
				this.suppressKeyPress = value;
				this.handled = value;
			}
		}

		// Token: 0x04001082 RID: 4226
		private readonly Keys keyData;

		// Token: 0x04001083 RID: 4227
		private bool handled;

		// Token: 0x04001084 RID: 4228
		private bool suppressKeyPress;
	}
}
