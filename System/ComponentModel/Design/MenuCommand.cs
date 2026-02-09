using System;
using System.Collections;
using System.Collections.Specialized;
using System.Runtime.InteropServices;
using System.Security.Permissions;

namespace System.ComponentModel.Design
{
	// Token: 0x020005FA RID: 1530
	[ComVisible(true)]
	[HostProtection(SecurityAction.LinkDemand, SharedState = true)]
	[PermissionSet(SecurityAction.LinkDemand, Name = "FullTrust")]
	[PermissionSet(SecurityAction.InheritanceDemand, Name = "FullTrust")]
	public class MenuCommand
	{
		// Token: 0x06003854 RID: 14420 RVA: 0x000F044E File Offset: 0x000EE64E
		public MenuCommand(EventHandler handler, CommandID command)
		{
			this.execHandler = handler;
			this.commandID = command;
			this.status = 3;
		}

		// Token: 0x17000D75 RID: 3445
		// (get) Token: 0x06003855 RID: 14421 RVA: 0x000F046B File Offset: 0x000EE66B
		// (set) Token: 0x06003856 RID: 14422 RVA: 0x000F0478 File Offset: 0x000EE678
		public virtual bool Checked
		{
			get
			{
				return (this.status & 4) != 0;
			}
			set
			{
				this.SetStatus(4, value);
			}
		}

		// Token: 0x17000D76 RID: 3446
		// (get) Token: 0x06003857 RID: 14423 RVA: 0x000F0482 File Offset: 0x000EE682
		// (set) Token: 0x06003858 RID: 14424 RVA: 0x000F048F File Offset: 0x000EE68F
		public virtual bool Enabled
		{
			get
			{
				return (this.status & 2) != 0;
			}
			set
			{
				this.SetStatus(2, value);
			}
		}

		// Token: 0x06003859 RID: 14425 RVA: 0x000F049C File Offset: 0x000EE69C
		private void SetStatus(int mask, bool value)
		{
			int num = this.status;
			if (value)
			{
				num |= mask;
			}
			else
			{
				num &= ~mask;
			}
			if (num != this.status)
			{
				this.status = num;
				this.OnCommandChanged(EventArgs.Empty);
			}
		}

		// Token: 0x17000D77 RID: 3447
		// (get) Token: 0x0600385A RID: 14426 RVA: 0x000F04D9 File Offset: 0x000EE6D9
		public virtual IDictionary Properties
		{
			get
			{
				if (this.properties == null)
				{
					this.properties = new HybridDictionary();
				}
				return this.properties;
			}
		}

		// Token: 0x17000D78 RID: 3448
		// (get) Token: 0x0600385B RID: 14427 RVA: 0x000F04F4 File Offset: 0x000EE6F4
		// (set) Token: 0x0600385C RID: 14428 RVA: 0x000F0501 File Offset: 0x000EE701
		public virtual bool Supported
		{
			get
			{
				return (this.status & 1) != 0;
			}
			set
			{
				this.SetStatus(1, value);
			}
		}

		// Token: 0x17000D79 RID: 3449
		// (get) Token: 0x0600385D RID: 14429 RVA: 0x000F050B File Offset: 0x000EE70B
		// (set) Token: 0x0600385E RID: 14430 RVA: 0x000F0519 File Offset: 0x000EE719
		public virtual bool Visible
		{
			get
			{
				return (this.status & 16) == 0;
			}
			set
			{
				this.SetStatus(16, !value);
			}
		}

		// Token: 0x14000067 RID: 103
		// (add) Token: 0x0600385F RID: 14431 RVA: 0x000F0527 File Offset: 0x000EE727
		// (remove) Token: 0x06003860 RID: 14432 RVA: 0x000F0540 File Offset: 0x000EE740
		public event EventHandler CommandChanged
		{
			add
			{
				this.statusHandler = (EventHandler)Delegate.Combine(this.statusHandler, value);
			}
			remove
			{
				this.statusHandler = (EventHandler)Delegate.Remove(this.statusHandler, value);
			}
		}

		// Token: 0x17000D7A RID: 3450
		// (get) Token: 0x06003861 RID: 14433 RVA: 0x000F0559 File Offset: 0x000EE759
		public virtual CommandID CommandID
		{
			get
			{
				return this.commandID;
			}
		}

		// Token: 0x06003862 RID: 14434 RVA: 0x000F0564 File Offset: 0x000EE764
		public virtual void Invoke()
		{
			if (this.execHandler != null)
			{
				try
				{
					this.execHandler(this, EventArgs.Empty);
				}
				catch (CheckoutException ex)
				{
					if (ex != CheckoutException.Canceled)
					{
						throw;
					}
				}
			}
		}

		// Token: 0x06003863 RID: 14435 RVA: 0x000F05AC File Offset: 0x000EE7AC
		public virtual void Invoke(object arg)
		{
			this.Invoke();
		}

		// Token: 0x17000D7B RID: 3451
		// (get) Token: 0x06003864 RID: 14436 RVA: 0x000F05B4 File Offset: 0x000EE7B4
		public virtual int OleStatus
		{
			get
			{
				return this.status;
			}
		}

		// Token: 0x06003865 RID: 14437 RVA: 0x000F05BC File Offset: 0x000EE7BC
		protected virtual void OnCommandChanged(EventArgs e)
		{
			if (this.statusHandler != null)
			{
				this.statusHandler(this, e);
			}
		}

		// Token: 0x06003866 RID: 14438 RVA: 0x000F05D4 File Offset: 0x000EE7D4
		public override string ToString()
		{
			string text = this.CommandID.ToString() + " : ";
			if ((this.status & 1) != 0)
			{
				text += "Supported";
			}
			if ((this.status & 2) != 0)
			{
				text += "|Enabled";
			}
			if ((this.status & 16) == 0)
			{
				text += "|Visible";
			}
			if ((this.status & 4) != 0)
			{
				text += "|Checked";
			}
			return text;
		}

		// Token: 0x04002AED RID: 10989
		private EventHandler execHandler;

		// Token: 0x04002AEE RID: 10990
		private EventHandler statusHandler;

		// Token: 0x04002AEF RID: 10991
		private CommandID commandID;

		// Token: 0x04002AF0 RID: 10992
		private int status;

		// Token: 0x04002AF1 RID: 10993
		private IDictionary properties;

		// Token: 0x04002AF2 RID: 10994
		private const int ENABLED = 2;

		// Token: 0x04002AF3 RID: 10995
		private const int INVISIBLE = 16;

		// Token: 0x04002AF4 RID: 10996
		private const int CHECKED = 4;

		// Token: 0x04002AF5 RID: 10997
		private const int SUPPORTED = 1;
	}
}
